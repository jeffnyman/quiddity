/* Split from upstream/src/inform7/inform7.c by oracle/split.cs. */
#include "inform7.h"

#if defined(PLATFORM_POSIX)
#if defined(PLATFORM_MACOS)
#if defined(PLATFORM_POSIX)
#line 145 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void Platform__where_am_i(inchar32_t *p, size_t length) {
    char relative_path[4 * PATH_MAX + 1];
    char absolute_path[PATH_MAX + 1];
    size_t convert_len;
    uint32_t pathsize = sizeof(relative_path);
    uint32_t tempsize = pathsize;

    
    if (_NSGetExecutablePath(relative_path, &tempsize) != 0) 
{
#line 181 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
	p[0] = '\0';
	return;

}
#line 153 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
;

    
    if (realpath(relative_path, absolute_path) == NULL) 
{
#line 181 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
	p[0] = '\0';
	return;

}
#line 156 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
;

    

    convert_len = mbstowcs((wchar_t *) p, absolute_path, length);
    if (convert_len == (size_t)-1) 
{
#line 181 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
	p[0] = '\0';
	return;

}
#line 161 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
;
}
#endif
#endif
#endif

#if defined(PLATFORM_WINDOWS)
#if defined(PLATFORM_WINDOWS)
#line 46 "inweb/foundation-module/Chapter 1/Windows Platform.w"
char *Platform__getenv(const char *name) {
	char *env = getenv(name);
	if (env == 0) {
		char value[MAX_PATH];
		if (strcmp(name, "PWD") == 0) {
			if (GetCurrentDirectoryA(MAX_PATH, value) != 0)
				_putenv_s(name, value);
		} else if (strcmp(name, "HOME") == 0) {
			if (SHGetFolderPathA(0, CSIDL_PERSONAL, 0, SHGFP_TYPE_CURRENT, value) == 0)
				_putenv_s(name, value);
		}
		env = getenv(name);
	}
	return env;
}
#endif
#endif

#if defined(PLATFORM_WINDOWS)
#if defined(PLATFORM_WINDOWS)
#line 100 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int Platform__Win32_is_unix_cmd(const char* cmd) {
	char stop = ' ';
	int i = 0;

	if (cmd[0] == '\"') {
		stop = '\"';
		i = 1;
	}
	while ((cmd[i] != 0) && (cmd[i] != stop)) {
		if ((cmd[i] == '/') || (cmd[i] == '\\'))
			return 0;
		i++;
	}
	return 1;
}
#endif
#endif

#if defined(PLATFORM_WINDOWS)
#if defined(PLATFORM_WINDOWS)
#line 116 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int Platform__system(const char *cmd) {
	char cmd_line[10*MAX_PATH];

	

	int unix = Platform__Win32_is_unix_cmd(cmd);
	if (unix) {
		
		char *pcl;
		const char *pc;
		strcpy(cmd_line, "sh -c \"");
		for (pc = cmd, pcl = cmd_line+strlen(cmd_line); *pc != 0; ++pc, ++pcl) {
			if ((*pc == '\"') || (*pc == '\\'))
				*(pcl++) = '\\';
			*pcl = *pc;
		}
		*(pcl++) = '\"';
		*(pcl++) = 0;
	} else {
		
		strcpy(cmd_line, "cmd /s /c \"");
		strcat(cmd_line, cmd);
		strcat(cmd_line, "\"");
	}

	STARTUPINFOA start;
	memset(&start, 0, sizeof start);
	start.cb = sizeof start;
	start.dwFlags = STARTF_USESHOWWINDOW;
	start.wShowWindow = SW_HIDE;

	PROCESS_INFORMATION process;
	if (CreateProcessA(0, cmd_line, 0, 0, FALSE, CREATE_NO_WINDOW, 0, 0, &start, &process) == 0) {
		if (unix)
			fprintf(stderr, "A Unix-like shell \"sh\" (such as that from MSYS2 or Cygwin) must be in the path.\n");
		return -1;
	}

	CloseHandle(process.hThread);
	if (WaitForSingleObject(process.hProcess, INFINITE) != WAIT_OBJECT_0) {
		CloseHandle(process.hProcess);
		return -1;
	}

	DWORD code = 10;
	GetExitCodeProcess(process.hProcess, &code);
	CloseHandle(process.hProcess);

	return (int)code;
}
#endif
#endif

#if defined(PLATFORM_WINDOWS)
#if defined(PLATFORM_WINDOWS)
#line 418 "inweb/foundation-module/Chapter 1/Windows Platform.w"
foundation_thread_attributes;
#endif
#endif

#line 49 "inweb/foundation-module/Chapter 1/Foundation Module.w"
text_stream *DL = NULL; 

#line 90 "inweb/foundation-module/Chapter 1/Foundation Module.w"
void Foundation__start(int argc, char **argv) {
	CommandLine__set_locale(argc, argv);
	Platform__configure_terminal();
	Memory__start();
	
{
#line 111 "inweb/foundation-module/Chapter 1/Foundation Module.w"
	Writers__register_writer('f', &Filenames__writer);
	Writers__register_writer('p', &Pathnames__writer);
	Writers__register_writer('v', &VersionNumbers__writer);
	Writers__register_writer('S', &Streams__writer);

}
#line 94 "inweb/foundation-module/Chapter 1/Foundation Module.w"
;
	Inweb_InC_register_I_literals();
	Time__begin();
	Pathnames__start();
	MarkdownVariations__start();
	SPDXLicences__create();
	
{
#line 122 "inweb/foundation-module/Chapter 1/Foundation Module.w"
	Log__declare_aspect(DEBUGGING_LOG_INCLUSIONS_DA, U"debugging log inclusions", FALSE, FALSE);
	Log__declare_aspect(SHELL_USAGE_DA, U"shell usage", FALSE, FALSE);
	Log__declare_aspect(MEMORY_USAGE_DA, U"memory usage", FALSE, FALSE);
	Log__declare_aspect(TEXT_FILES_DA, U"text files", FALSE, FALSE);

}
#line 100 "inweb/foundation-module/Chapter 1/Foundation Module.w"
;
	
{
#line 133 "inweb/foundation-module/Chapter 1/Foundation Module.w"
	Writers__register_logger('a', &Tries__log_avinue);
	Writers__register_logger('S', &Streams__log);

}
#line 101 "inweb/foundation-module/Chapter 1/Foundation Module.w"
;
	
{
#line 153 "inweb/foundation-module/Chapter 1/Foundation Module.w"
	CommandLine__begin_group(FOUNDATION_CLSG, NULL);
	CommandLine__declare_switch(LOG_CLSW, U"log", 2,
		U"write the debugging log to include diagnostics on X");
	CommandLine__declare_switch(VERSION_CLSW, U"version", 1,
		U"print out version number");
	CommandLine__declare_boolean_switch(CRASH_CLSW, U"crash", 1,
		U"intentionally crash on internal errors, for backtracing", FALSE);
	CommandLine__declare_switch(HELP_CLSW, U"help", 1,
		U"print general help information");
	CommandLine__declare_boolean_switch(FIXTIME_CLSW, U"fixtime", 1,
		U"pretend the time is 11 a.m. on 28 March 2016 for testing", FALSE);
	CommandLine__declare_switch(AT_CLSW, U"at", 2,
		U"specify that this tool is installed at X");
	CommandLine__declare_switch(LOCALE_CLSW, U"locale", 2,
		U"set locales as 'L=E', L being shell or console, E platform, utf-8 or iso-latin1");
	CommandLine__end_group();

}
#line 102 "inweb/foundation-module/Chapter 1/Foundation Module.w"
;
}

#line 176 "inweb/foundation-module/Chapter 1/Foundation Module.w"
void Foundation__end(void) {
	if (Log__aspect_switched_on(MEMORY_USAGE_DA)) Memory__log_statistics();
	Log__close();
	Memory__free();
}

#if defined(PLATFORM_POSIX)
#line 82 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int Platform__is_folder_separator(inchar32_t c) {
	return (c == FOLDER_SEPARATOR);
}
#endif

#if defined(PLATFORM_POSIX)
#line 103 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
char *Platform__getenv(const char *name) {
	return getenv(name);
}
#endif

#if defined(PLATFORM_LINUX)
#if defined(PLATFORM_POSIX)
#line 116 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void Platform__where_am_i(inchar32_t *p, size_t length) {
    char buffer[PATH_MAX + 1];
    
{
#line 128 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
	ssize_t link_len = readlink("/proc/self/exe", buffer, PATH_MAX);
    if (link_len < 0) 
{
#line 181 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
	p[0] = '\0';
	return;

}
#line 129 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
; 
    buffer[link_len] = '\0';

}
#line 118 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
;
	
{
#line 137 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
    size_t convert_len = mbstowcs((wchar_t *) p, buffer, length);
    if (convert_len == (size_t)-1) 
{
#line 181 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
	p[0] = '\0';
	return;

}
#line 138 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
; 

}
#line 119 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
;
}
#endif
#endif

#if defined(PLATFORM_UNIX)
#if defined(PLATFORM_POSIX)
#line 167 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void Platform__where_am_i(inchar32_t *p, size_t length) {
	
{
#line 181 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
	p[0] = '\0';
	return;

}
#line 168 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
;
}
#endif
#endif

#if defined(PLATFORM_ANDROID)
#if defined(PLATFORM_POSIX)
#line 174 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void Platform__where_am_i(inchar32_t *p, size_t length) {
	
{
#line 181 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
	p[0] = '\0';
	return;

}
#line 175 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
;
}
#endif
#endif

#if !defined(PLATFORM_MACOS)
#if defined(PLATFORM_POSIX)
#line 187 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int Platform__system(const char *cmd) {
	return system(cmd);
}
#endif
#endif

#if defined(PLATFORM_MACOS)
#if defined(PLATFORM_POSIX)
#line 217 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int Platform__system(const char *cmd) {
    char *argv[] = {"sh", "-c", (char *) cmd, NULL};
    pid_t pid;
    int status = posix_spawn(&pid, "/bin/sh", NULL, NULL, argv, environ);
    if (status == 0) {
        if (waitpid(pid, &status, 0) != -1) return status;
    	internal_error("waitpid failed");
    } else {
        WRITE_TO(STDERR, "posix_spawn: %s\n", strerror(status));
        internal_error("posix_spawn failed");
    }
    return -1;
}
#endif
#endif

#if defined(PLATFORM_POSIX)
#line 234 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int Platform__mkdir(char *transcoded_pathname) {
	errno = 0;
	int rv = mkdir(transcoded_pathname, S_IRWXU | S_IRWXG | S_IROTH | S_IXOTH);
	if (rv == 0) return TRUE;
	if (errno == EEXIST) return TRUE;
	return FALSE;
}
#endif

#if defined(PLATFORM_POSIX)
#line 242 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void *Platform__opendir(char *dir_name) {
	DIR *dirp = opendir(dir_name);
	return (void *) dirp;
}
#endif

#if defined(PLATFORM_POSIX)
#line 247 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int Platform__readdir(void *D, char *dir_name, char *leafname) {
	char path_to[2*MAX_FILENAME_LENGTH+2];
	struct stat file_status;
	int rv;
	DIR *dirp = (DIR *) D;
	struct dirent *dp;
	do {
	  dp = readdir(dirp);
	  if (dp == NULL) return FALSE;
	  sprintf(path_to, "%s%c%s", dir_name, FOLDER_SEPARATOR, dp->d_name);
  	  errno = 0;
	  rv = stat(path_to, &file_status);
        } while (dp && (errno == ENOENT));
	if (rv != 0) return FALSE;
	if (S_ISDIR(file_status.st_mode)) sprintf(leafname, "%s/", dp->d_name);
	else strcpy(leafname, dp->d_name);
	return TRUE;
}
#endif

#if defined(PLATFORM_POSIX)
#line 266 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void Platform__closedir(void *D) {
	DIR *dirp = (DIR *) D;
	closedir(dirp);
}
#endif

#if defined(PLATFORM_POSIX)
#line 274 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int Platform__rename_file(char *old_transcoded_pathname, char *new_transcoded_pathname) {
	if (rename(old_transcoded_pathname, new_transcoded_pathname) != 0)
		return FALSE;
	return TRUE;
}
#endif

#if defined(PLATFORM_POSIX)
#line 280 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int Platform__rename_directory(char *old_transcoded_pathname, char *new_transcoded_pathname) {
	if (rename(old_transcoded_pathname, new_transcoded_pathname) != 0)
		return FALSE;
	return TRUE;
}
#endif

#if defined(PLATFORM_POSIX)
#line 289 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int Platform__delete_file(char *transcoded_pathname) {
	char rm_command[2*MAX_FILENAME_LENGTH];
	sprintf(rm_command, "rm -f ");
	Platform__quote_text(rm_command + strlen(rm_command), transcoded_pathname, FALSE);
	return Platform__system(rm_command);
}
#endif

#if defined(PLATFORM_POSIX)
#line 299 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void Platform__copy_file(char *from_transcoded_pathname, char *to_transcoded_pathname) {
	char cp_command[10*MAX_FILENAME_LENGTH];
	sprintf(cp_command, "cp -f ");
	Platform__quote_text(cp_command + strlen(cp_command), from_transcoded_pathname, FALSE);
	sprintf(cp_command + strlen(cp_command), " ");
	Platform__quote_text(cp_command + strlen(cp_command), to_transcoded_pathname, FALSE);
	Platform__system(cp_command);
}
#endif

#if defined(PLATFORM_POSIX)
#line 316 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
time_t Platform__never_time(void) {
	return (time_t) 0;
}
#endif

#if defined(PLATFORM_POSIX)
#line 320 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
time_t Platform__timestamp(char *transcoded_filename) {
	struct stat filestat;
	if (stat(transcoded_filename, &filestat) != -1) return filestat.st_mtime;
	return Platform__never_time();
}
#endif

#if defined(PLATFORM_POSIX)
#line 326 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
off_t Platform__size(char *transcoded_filename) {
	struct stat filestat;
	if (stat(transcoded_filename, &filestat) != -1) return filestat.st_size;
	return (off_t) 0;
}
#endif

#if defined(PLATFORM_POSIX)
#line 340 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int Platform__rsync(char *transcoded_source, char *transcoded_dest) {
	char rsync_command[10*MAX_FILENAME_LENGTH];
	sprintf(rsync_command, "rsync -a --delete ");
	Platform__quote_text(rsync_command + strlen(rsync_command), transcoded_source, TRUE);
	sprintf(rsync_command + strlen(rsync_command), " ");
	Platform__quote_text(rsync_command + strlen(rsync_command), transcoded_dest, FALSE);
	return Platform__system(rsync_command);
}
#endif

#if defined(PLATFORM_POSIX)
#line 349 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void Platform__quote_text(char *quoted, char *raw, int terminate) {
	quoted[0] = SHELL_QUOTE_CHARACTER;
	int qp = 1;
	for (int rp = 0; raw[rp]; rp++) {
		char c = raw[rp];
		if (c == SHELL_QUOTE_CHARACTER) quoted[qp++] = '\\';
		quoted[qp++] = c;
	}
	if (terminate) quoted[qp++] = FOLDER_SEPARATOR;
	quoted[qp++] = SHELL_QUOTE_CHARACTER;
	quoted[qp++] = 0;
}
#endif

#if defined(PLATFORM_POSIX)
#line 365 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void Platform__sleep(int seconds) {
	sleep((unsigned int) seconds);
}
#endif

#if defined(PLATFORM_MACOS)
#if defined(PLATFORM_POSIX)
#line 381 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void Platform__notification(text_stream *text, int happy) {
	char *sound_name = "Bell.aiff";
	if (happy == FALSE) sound_name = "Submarine.aiff";
	TEMPORARY_TEXT(TEMP)
	WRITE_TO(TEMP, "osascript -e 'display notification \"%S\" "
		"sound name \"%s\" with title \"intest Results\"'", text, sound_name);
	Shell__run(TEMP);
	DISCARD_TEXT(TEMP)
}
#endif
#endif

#if !defined(PLATFORM_MACOS)
#if defined(PLATFORM_POSIX)
#line 394 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void Platform__notification(text_stream *text, int happy) {
}
#endif
#endif

#if defined(PLATFORM_POSIX)
#line 407 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void Platform__configure_terminal(void) {
}
#endif

#if defined(PLATFORM_POSIX)
#line 419 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int Platform__create_thread(foundation_thread *pt,
	const foundation_thread_attributes *pa, void *(*fn)(void *), void *arg) {
	return pthread_create(pt, pa, fn, arg);
}
#endif

#if defined(PLATFORM_POSIX)
#line 424 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int Platform__join_thread(foundation_thread pt, void** rv) {
	return pthread_join(pt, rv);
}
#endif

#if defined(PLATFORM_POSIX)
#line 428 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void Platform__init_thread(foundation_thread_attributes *pa, size_t size) {
	if (pthread_attr_init(pa) != 0) internal_error("thread initialisation failed");
	if (pthread_attr_setstacksize(pa, size) != 0) internal_error("thread stack sizing failed");
}
#endif

#if defined(PLATFORM_POSIX)
#line 433 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
size_t Platform__get_thread_stack_size(foundation_thread_attributes *pa) {
	size_t mystacksize;
	pthread_attr_getstacksize(pa, &mystacksize);
	return mystacksize;
}
#endif

#if defined(PLATFORM_LINUX)
#if defined(PLATFORM_POSIX)
#line 454 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int Platform__get_core_count(void) {
	int N = get_nprocs();
	if (N < 1) return 1;
	return N;
}
#endif
#endif

#if defined(PLATFORM_MACOS)
#if defined(PLATFORM_POSIX)
#line 468 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int Platform__get_core_count(void) {
	int N;
	size_t N_size = sizeof(int);
	sysctlbyname("hw.logicalcpu", &N, &N_size, NULL, 0);
	if (N < 1) return 1;
	return N;
}
#endif
#endif

#if defined(PLATFORM_ANDROID)
#if defined(PLATFORM_POSIX)
#line 480 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int Platform__get_core_count(void) {
	return 1;
}
#endif
#endif

#if defined(PLATFORM_WINDOWS)
#line 39 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int Platform__is_folder_separator(inchar32_t c) {
	return ((c == '\\') || (c == '/'));
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 71 "inweb/foundation-module/Chapter 1/Windows Platform.w"
void Platform__where_am_i(inchar32_t *p, size_t length) {
	WCHAR path[_MAX_PATH];
	DWORD result = GetModuleFileNameW(NULL, path, _MAX_PATH);
	if ((result == 0) || (result >= _MAX_PATH))
	{
		p[0] = 0;
		return;
	}

	size_t i = 0;
	while (1)
	{
		if ((i >= length) || (i >= _MAX_PATH))
		{
			p[0] = 0;
			return;
		}
		p[i] = (inchar32_t)path[i];
		if (p[i] == '\0') return;
		i++;
	}
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 170 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int Platform__mkdir(char *transcoded_pathname) {
	errno = 0;
	int rv = mkdir(transcoded_pathname);
	if (rv == 0) return TRUE;
	if (errno == EEXIST) return TRUE;
	return FALSE;
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 178 "inweb/foundation-module/Chapter 1/Windows Platform.w"
void *Platform__opendir(char *dir_name) {
	DIR *dirp = opendir(dir_name);
	return (void *) dirp;
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 183 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int Platform__readdir(void *D, char *dir_name,
	char *leafname) {
	char path_to[2*MAX_FILENAME_LENGTH+2];
	struct _stat file_status;
	int rv;
	DIR *dirp = (DIR *) D;
	struct dirent *dp;
	if ((dp = readdir(dirp)) == NULL) return FALSE;
	sprintf(path_to, "%s%c%s", dir_name, FOLDER_SEPARATOR, dp->d_name);
	rv = _stat(path_to, &file_status);
	if (rv != 0) return FALSE;
	if (S_ISDIR(file_status.st_mode))
		sprintf(leafname, "%s%c", dp->d_name, FOLDER_SEPARATOR);
	else strcpy(leafname, dp->d_name);
	return TRUE;
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 200 "inweb/foundation-module/Chapter 1/Windows Platform.w"
void Platform__closedir(void *D) {
	DIR *dirp = (DIR *) D;
	closedir(dirp);
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 208 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int Platform__rename_file(char *old_transcoded_pathname, char *new_transcoded_pathname) {
	if (rename(old_transcoded_pathname, new_transcoded_pathname) != 0)
		return FALSE;
	return TRUE;
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 214 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int Platform__rename_directory(char *old_transcoded_pathname, char *new_transcoded_pathname) {
	if (rename(old_transcoded_pathname, new_transcoded_pathname) != 0)
		return FALSE;
	return TRUE;
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 223 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int Platform__delete_file(char *old_transcoded_pathname) {
	return remove(old_transcoded_pathname);
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 230 "inweb/foundation-module/Chapter 1/Windows Platform.w"
void Platform__copy_file(char *from_transcoded_pathname, char *to_transcoded_pathname) {
	CopyFile(from_transcoded_pathname, to_transcoded_pathname, FALSE);
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 237 "inweb/foundation-module/Chapter 1/Windows Platform.w"
void Platform__path_add(const char* base, const char* add, char* path) {
	char last;

	strcpy(path, base);
	last = path[strlen(path) - 1];
	if ((last != '/') && (last != '\\'))
		strcat(path, "\\");
	strcat(path, add);
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 247 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int Platform__rsync(char *transcoded_source, char *transcoded_dest) {
	char srcPath[MAX_PATH], destPath[MAX_PATH];
	WIN32_FIND_DATA findData = { 0 };

	if (GetFileAttributesA(transcoded_dest) == INVALID_FILE_ATTRIBUTES)
	{
		int result = SHCreateDirectoryExA(0, transcoded_dest, NULL);
		if (result != ERROR_SUCCESS)
			return result;
	}

	Platform__path_add(transcoded_dest, "*", destPath);
	HANDLE findHandle = FindFirstFileA(destPath, &findData);
	if (findHandle == INVALID_HANDLE_VALUE)
		return (int)GetLastError();
	do {
		if ((strcmp(findData.cFileName, ".") == 0) || (strcmp(findData.cFileName, "..") == 0))
			continue;

		Platform__path_add(transcoded_source, findData.cFileName, srcPath);

		int remove = 1;
		{
			DWORD srcAttrs = GetFileAttributesA(srcPath);
			if (srcAttrs != INVALID_FILE_ATTRIBUTES) {
				if ((findData.dwFileAttributes & FILE_ATTRIBUTE_DIRECTORY) == (srcAttrs & FILE_ATTRIBUTE_DIRECTORY))
					remove = 0;
			}
		}
		if (remove) {
			Platform__path_add(transcoded_dest, findData.cFileName, destPath);
			if (findData.dwFileAttributes & FILE_ATTRIBUTE_DIRECTORY) {
				SHFILEOPSTRUCTA oper = { 0 };
				oper.wFunc = FO_DELETE;
				oper.pFrom = destPath;
				oper.fFlags = FOF_NO_UI;
				int result = SHFileOperationA(&oper);
				if (result != 0) {
					FindClose(findHandle);
					return result;
				}
			}
			else
			{
				if (DeleteFileA(destPath) == 0) {
					FindClose(findHandle);
					return (int)GetLastError();
				}
			}
		}
	}
	while (FindNextFileA(findHandle, &findData) != 0);
	FindClose(findHandle);

	Platform__path_add(transcoded_source, "*", srcPath);
	findHandle = FindFirstFileA(srcPath, &findData);
	if (findHandle == INVALID_HANDLE_VALUE)
		return (int)GetLastError();
	do {
		if ((strcmp(findData.cFileName, ".") == 0) || (strcmp(findData.cFileName, "..") == 0))
			continue;

		Platform__path_add(transcoded_source, findData.cFileName, srcPath);
		Platform__path_add(transcoded_dest, findData.cFileName, destPath);

		if (findData.dwFileAttributes & FILE_ATTRIBUTE_DIRECTORY) {
			if (GetFileAttributesA(destPath) == INVALID_FILE_ATTRIBUTES) {
				if (CreateDirectoryA(destPath, 0) == 0) {
					FindClose(findHandle);
					return (int)GetLastError();
				}
			}
			Platform__rsync(srcPath, destPath);
		} else {
			int needCopy = 1;
			{
				WIN32_FIND_DATA destFindData = { 0 };
				HANDLE destFindHandle = FindFirstFileA(destPath, &destFindData);
				if (destFindHandle != INVALID_HANDLE_VALUE) {
					if ((findData.nFileSizeLow == destFindData.nFileSizeLow) && (findData.nFileSizeHigh == destFindData.nFileSizeHigh)) {
						if (CompareFileTime(&(findData.ftLastWriteTime), &(destFindData.ftLastWriteTime)) == 0)
							needCopy = 0;
					}
					FindClose(destFindHandle);
				}
			}

			if (needCopy) {
				if (CopyFileA(srcPath, destPath, 0) == 0) {
					FindClose(findHandle);
					return (int)GetLastError();
				}
			}
		}
	}
	while (FindNextFileA(findHandle, &findData) != 0);
	FindClose(findHandle);
	return 0;
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 351 "inweb/foundation-module/Chapter 1/Windows Platform.w"
void Platform__sleep(int seconds) {
	Sleep((DWORD)(1000*seconds));
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 358 "inweb/foundation-module/Chapter 1/Windows Platform.w"
void Platform__notification(text_stream *text, int happy) {
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 372 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int Win32_ResetConsole = 0;
#endif

#if defined(PLATFORM_WINDOWS)
#line 373 "inweb/foundation-module/Chapter 1/Windows Platform.w"
DWORD Win32_ConsoleMode = 0;
#endif

#if defined(PLATFORM_WINDOWS)
#line 374 "inweb/foundation-module/Chapter 1/Windows Platform.w"
UINT Win32_ConsoleOutCP = 0;
#endif

#if defined(PLATFORM_WINDOWS)
#line 376 "inweb/foundation-module/Chapter 1/Windows Platform.w"
void Platform__Win32_ResetConsole(void) {
	if (Win32_ResetConsole & WIN32CONS_RESET_MODE) {
		HANDLE cons = GetStdHandle(STD_ERROR_HANDLE);
		if (cons) SetConsoleMode(cons, Win32_ConsoleMode);
	}
	if (Win32_ResetConsole & WIN32CONS_RESET_OUTCP)
		SetConsoleOutputCP(Win32_ConsoleOutCP);
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 385 "inweb/foundation-module/Chapter 1/Windows Platform.w"
void Platform__configure_terminal(void) {
	HANDLE cons = GetStdHandle(STD_ERROR_HANDLE);
	if (cons) {
		if (GetConsoleMode(cons, &Win32_ConsoleMode)) {
			if ((Win32_ConsoleMode & ENABLE_VIRTUAL_TERMINAL_PROCESSING) == 0) {
				if (SetConsoleMode(cons, Win32_ConsoleMode | ENABLE_VIRTUAL_TERMINAL_PROCESSING)) {
					Win32_ResetConsole |= WIN32CONS_RESET_MODE;
				}
			}
		}
	}

	Win32_ConsoleOutCP = GetConsoleOutputCP();
	UINT newCP = 0;
	int loc = Locales__get(CONSOLE_LOCALE);
	if (loc == FILE_ENCODING_ISO_STRF)
		newCP = 28591; 
	else if (loc == FILE_ENCODING_UTF8_STRF)
		newCP = CP_UTF8;
	if ((newCP != 0) && SetConsoleOutputCP(newCP))
		Win32_ResetConsole |= WIN32CONS_RESET_OUTCP;

	if (Win32_ResetConsole != 0) atexit(Platform__Win32_ResetConsole);
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 424 "inweb/foundation-module/Chapter 1/Windows Platform.w"
DWORD WINAPI Platform__Win32_Thread_Func(LPVOID param) {
	struct Win32_Thread_Start* start = (struct Win32_Thread_Start*)param;
	(start->fn)(start->arg);
	free(start);
	return 0;
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 431 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int Platform__create_thread(foundation_thread *pt, const foundation_thread_attributes *pa,
	void *(*fn)(void *), void *arg) {
	struct Win32_Thread_Start* start = (struct Win32_Thread_Start*) malloc(sizeof (struct Win32_Thread_Start));
	start->fn = fn;
	start->arg = arg;
	HANDLE thread = CreateThread(0, pa->StackSize, Platform__Win32_Thread_Func, start, 0, 0);
	if (thread == 0) {
		free(start);
		return 1;
	} else {
		*pt = thread;
		return 0;
	}
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 446 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int Platform__join_thread(foundation_thread pt, void** rv) {
	return (WaitForSingleObject(pt, INFINITE) == WAIT_OBJECT_0) ? 0 : 1;
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 450 "inweb/foundation-module/Chapter 1/Windows Platform.w"
void Platform__init_thread(foundation_thread_attributes* pa, size_t size) {
	pa->StackSize = size;
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 454 "inweb/foundation-module/Chapter 1/Windows Platform.w"
size_t Platform__get_thread_stack_size(foundation_thread_attributes* pa) {
	return pa->StackSize;
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 464 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int Platform__get_core_count(void) {
	int count = 0;
	SYSTEM_INFO sysInfo;
	GetSystemInfo(&sysInfo);
	count = (int) sysInfo.dwNumberOfProcessors;

	
	if (count > 1)
		count--;

	return count;
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 485 "inweb/foundation-module/Chapter 1/Windows Platform.w"
time_t Platform__never_time(void) {
	return (time_t) 0;
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 489 "inweb/foundation-module/Chapter 1/Windows Platform.w"
time_t Platform__timestamp(char *transcoded_filename) {
	struct stat filestat;
	if (stat(transcoded_filename, &filestat) != -1) return filestat.st_mtime;
	return Platform__never_time();
}
#endif

#if defined(PLATFORM_WINDOWS)
#line 495 "inweb/foundation-module/Chapter 1/Windows Platform.w"
off_t Platform__size(char *transcoded_filename) {
	struct stat filestat;
	if (stat(transcoded_filename, &filestat) != -1) return filestat.st_size;
	return (off_t) 0;
}
#endif

#line 10 "inweb/foundation-module/Chapter 2/Debugging Log.w"
text_stream debug_log_file_struct; 
text_stream *debug_log_file = &debug_log_file_struct; 

#line 62 "inweb/foundation-module/Chapter 2/Debugging Log.w"
int das_created = FALSE;
debugging_aspect the_debugging_aspects[NO_DEFINED_DA_VALUES];

#line 65 "inweb/foundation-module/Chapter 2/Debugging Log.w"
void Log__declare_aspect(int a, inchar32_t *name, int def, int alt) {
	if (das_created == FALSE) {
		das_created = TRUE;
		
{
#line 77 "inweb/foundation-module/Chapter 2/Debugging Log.w"
	for (int a=0; a<NO_DEFINED_DA_VALUES; a++) {
		debugging_aspect *da = &(the_debugging_aspects[a]);
		da->hyphenated_name = Str__new();
		da->unhyphenated_name = Str__new();
		da->negated_name = Str__new();
		da->on_or_off = FALSE;
		da->alternate = FALSE;
	}

}
#line 68 "inweb/foundation-module/Chapter 2/Debugging Log.w"
;
	}
	if ((a < 0) || (a >= NO_DEFINED_DA_VALUES)) internal_error("aspect out of range");

	debugging_aspect *da = &(the_debugging_aspects[a]);
	
{
#line 87 "inweb/foundation-module/Chapter 2/Debugging Log.w"
	WRITE_TO(da->negated_name, "no-");
	for (int i=0; name[i]; i++) {
		inchar32_t c = name[i];
		PUT_TO(da->unhyphenated_name, c);
		if (Characters__is_space_or_tab(c)) c = '-';
		PUT_TO(da->hyphenated_name, c);
		PUT_TO(da->negated_name, c);
	}
	da->on_or_off = def;
	da->alternate = alt;

}
#line 73 "inweb/foundation-module/Chapter 2/Debugging Log.w"
;
}

#line 110 "inweb/foundation-module/Chapter 2/Debugging Log.w"
filename *debug_log_filename = NULL;

#line 112 "inweb/foundation-module/Chapter 2/Debugging Log.w"
filename *Log__get_debug_log_filename(void) {
	return debug_log_filename;
}

#line 116 "inweb/foundation-module/Chapter 2/Debugging Log.w"
void Log__set_debug_log_filename(filename *F) {
	debug_log_filename = F;
}

#line 120 "inweb/foundation-module/Chapter 2/Debugging Log.w"
int Log__open(void) {
	if ((debug_log_filename) && (DL == NULL)) {
		if (STREAM_OPEN_TO_FILE(debug_log_file, debug_log_filename, ISO_ENC) == FALSE)
			return FALSE;
		DL = debug_log_file;
		Streams__enable_debugging(DL);
		LOG("Debugging log of %s\n", PROGRAM_NAME);
		return TRUE;
	}
	return FALSE;
}

#line 132 "inweb/foundation-module/Chapter 2/Debugging Log.w"
int Log__open_alternative(filename *F, text_stream *at) {
	if (STREAM_OPEN_TO_FILE(at, F, ISO_ENC) == FALSE)
		return FALSE;
	DL = at;
	Streams__enable_debugging(DL);
	LOG("Debugging log of %s\n", PROGRAM_NAME);
	return TRUE;
}

#line 141 "inweb/foundation-module/Chapter 2/Debugging Log.w"
void Log__close(void) {
	if (DL) {
		Log__show_debugging_contents();
		STREAM_CLOSE(DL); DL = NULL;
	}
}

#line 154 "inweb/foundation-module/Chapter 2/Debugging Log.w"
char debug_log_phase[32];
int debug_log_subheading = 1;
void Log__new_phase(char *p, text_stream *q) {
	CStrings__truncated_strcpy(debug_log_phase, p, 32);
	LOG("\n\n-----------------------------------------------------\n");
	LOG("Phase %s ... %S", p, q);
	LOG("\n-----------------------------------------------------\n\n");
	STREAM_FLUSH(DL);
	debug_log_subheading = 1;
}

#line 165 "inweb/foundation-module/Chapter 2/Debugging Log.w"
void Log__new_stage(text_stream *p) {
	LOG("\n\n==== Phase %s.%d ... %S ====\n\n", debug_log_phase, debug_log_subheading, p);
	debug_log_subheading++;
	STREAM_FLUSH(DL);
}

#line 179 "inweb/foundation-module/Chapter 2/Debugging Log.w"
int Log__aspect_switched_on(int aspect) {
	int decision = the_debugging_aspects[aspect].on_or_off;
	if (aspect == DEBUGGING_LOG_INCLUSIONS_DA) decision = TRUE;
	if (decision) STREAM_FLUSH(DL);
	return decision;
}

#line 186 "inweb/foundation-module/Chapter 2/Debugging Log.w"
void Log__set_aspect(int aspect, int state) {
	the_debugging_aspects[aspect].on_or_off = state;
}

#line 193 "inweb/foundation-module/Chapter 2/Debugging Log.w"
void Log__set_all_aspects(int new_state) {
	if (DL) LOGIF(DEBUGGING_LOG_INCLUSIONS, "Set debugging aspect: everything -> %s\n",
		new_state?"TRUE":"FALSE");
	for (int a=0; a<NO_DEFINED_DA_VALUES; a++) {
		debugging_aspect *da = &(the_debugging_aspects[a]);
		da->on_or_off = new_state;
	}
}

#line 211 "inweb/foundation-module/Chapter 2/Debugging Log.w"
int Log__set_aspect_from_command_line(text_stream *name, int give_error) {
	int list_mode = FALSE;
	if (Str__eq_wide_string(name, U"everything")) { Log__set_all_aspects(TRUE); return TRUE; }
	if (Str__eq_wide_string(name, U"nothing")) { Log__set_all_aspects(FALSE); return TRUE; }
	if (Str__eq_wide_string(name, U"list")) list_mode = TRUE;

	for (int i=0; i<NO_DEFINED_DA_VALUES; i++) {
		debugging_aspect *da = &(the_debugging_aspects[i]);
		if (Str__eq(name, da->negated_name)) {
			da->on_or_off = FALSE; return TRUE;
		}
		if ((Str__eq(name, da->hyphenated_name)) ||
			(Str__eq(name, da->unhyphenated_name))) {
			da->on_or_off = TRUE; return TRUE;
		}
		if ((list_mode) && (Str__len(da->hyphenated_name) > 0)) {
			PRINT("--log %S  (%s)\n", da->hyphenated_name, (da->on_or_off)?"on":"off");
		}
	}
	if ((list_mode == FALSE) && (give_error))
		PRINT("No such debugging log aspect as '%S'.\n"
			"(Try running -log list for a list of the valid aspects.)\n", name);
	if (list_mode == TRUE) return TRUE;
	return FALSE;
}

#line 242 "inweb/foundation-module/Chapter 2/Debugging Log.w"
void Log__tracing_on(int starred, text_stream *heading) {
	if (starred) {
		LOG("\n*** Entering sentence trace mode: %S ***\n", heading);
	} else {
		LOG("\n*** Leaving sentence trace mode: %S ***\n\n", heading);
	}
	for (int i=0; i<NO_DEFINED_DA_VALUES; i++) {
		debugging_aspect *da = &(the_debugging_aspects[i]);
		int j = da->on_or_off;
		da->on_or_off = da->alternate;
		da->alternate = j;
	}
}

#line 262 "inweb/foundation-module/Chapter 2/Debugging Log.w"
void Log__show_debugging_settings_with_state(int state) {
	int c = 0;
	for (int i=0; i<NO_DEFINED_DA_VALUES; i++) {
		debugging_aspect *da = &(the_debugging_aspects[i]);
		if (da->on_or_off == state) {
			c++;
			LOG("  %S", da->hyphenated_name);
			if (c % 6 == 0) LOG("\n");
		}
	}
	if (c == 0) { LOG("  (nothing)\n"); } else { LOG("\n"); }
}

#line 275 "inweb/foundation-module/Chapter 2/Debugging Log.w"
void Log__show_debugging_contents(void) {
	if (Log__aspect_switched_on(DEBUGGING_LOG_INCLUSIONS_DA) == FALSE) return;
	LOG("\n\nThat concludes the debugging log from this run.\n"
		"Its contents were as follows -\n\n");
	LOG("Included:\n"); Log__show_debugging_settings_with_state(TRUE);
	LOG("Omitted:\n"); Log__show_debugging_settings_with_state(FALSE);
}

#line 79 "inweb/foundation-module/Chapter 2/Memory.w"
allocation_status_structure alloc_status[NO_DEFINED_CLASS_VALUES];

#line 81 "inweb/foundation-module/Chapter 2/Memory.w"
void Memory__start(void) {
	for (int i=0; i<NO_DEFINED_CLASS_VALUES; i++) {
		alloc_status[i].first_in_memory = NULL;
		alloc_status[i].last_in_memory = NULL;
		alloc_status[i].objects_allocated = 0;
		alloc_status[i].objects_count = 0;
		alloc_status[i].bytes_allocated = 0;
		alloc_status[i].no_allocated_together = 1;
		alloc_status[i].name_of_type = "unused";
	}
	Memory__name_fundamental_reasons();
}

#line 130 "inweb/foundation-module/Chapter 2/Memory.w"
int no_blocks_allocated = 0;
int total_objects_allocated = 0; 

#line 146 "inweb/foundation-module/Chapter 2/Memory.w"
memblock_header *first_memblock_header = NULL; 
memblock_header *current_memblock_header = NULL; 

#line 149 "inweb/foundation-module/Chapter 2/Memory.w"
int used_in_current_memblock = 0; 

#line 151 "inweb/foundation-module/Chapter 2/Memory.w"
CREATE_MUTEX(memory_single_allocation_mutex)
CREATE_MUTEX(memory_array_allocation_mutex)
CREATE_MUTEX(memory_statistics_mutex)

#line 159 "inweb/foundation-module/Chapter 2/Memory.w"
void Memory__allocate_another_block(void) {
	unsigned char *cp;
	memblock_header *mh;

	
{
#line 176 "inweb/foundation-module/Chapter 2/Memory.w"
	Memory__check_memory_integrity();
	cp = (unsigned char *) (Memory__paranoid_calloc(MEMORY_GRANULARITY, 1));
	if (cp == NULL) Errors__fatal("Run out of memory: malloc failed");
	for (int i=0; i<MEMORY_GRANULARITY; i++) cp[i] = 0;

}
#line 163 "inweb/foundation-module/Chapter 2/Memory.w"
;

	mh = (memblock_header *) cp;
	used_in_current_memblock = sizeof(memblock_header) + SAFETY_MARGIN;
	mh->the_memory = (void *) (cp + used_in_current_memblock);

	
{
#line 185 "inweb/foundation-module/Chapter 2/Memory.w"
	if (current_memblock_header == NULL) {
		mh->block_number = 0;
		first_memblock_header = mh;
	} else {
		mh->block_number = current_memblock_header->block_number + 1;
		current_memblock_header->next = mh;
	}
	current_memblock_header = mh;

}
#line 169 "inweb/foundation-module/Chapter 2/Memory.w"
;
}

#line 199 "inweb/foundation-module/Chapter 2/Memory.w"
void Memory__free(void) {
	CStrings__free_ssas();
	memblock_header *mh = first_memblock_header;
	while (mh != NULL) {
		memblock_header *next_mh = mh->next;
		void *p = (void *) mh;
		free(p);
		mh = next_mh;
	}
}

#line 232 "inweb/foundation-module/Chapter 2/Memory.w"
memory_frame *first_memory_frame = NULL; 
memory_frame *last_memory_frame = NULL;  

#line 243 "inweb/foundation-module/Chapter 2/Memory.w"
int calls_to_cmi = 0;
void Memory__check_memory_integrity(void) {
	int c;
	memory_frame *mf;
	c = calls_to_cmi++;
	if (!((c<10) || (c == 100) || (c == 1000) || (c == 10000))) return;

	for (c = 0, mf = first_memory_frame; mf; c++, mf = mf->next_frame)
		if (mf->integrity_check != INTEGRITY_NUMBER)
			Errors__fatal("Memory manager failed integrity check");
}

#line 255 "inweb/foundation-module/Chapter 2/Memory.w"
void Memory__debug_memory_frames(int from, int to) {
	int c;
	memory_frame *mf;
	for (c = 0, mf = first_memory_frame; (mf) && (c <= to); c++, mf = mf->next_frame)
		if (c >= from) {
			char *desc = "corrupt";
			if (mf->integrity_check == INTEGRITY_NUMBER)
				desc = alloc_status[mf->mem_type].name_of_type;
		}
}

#line 272 "inweb/foundation-module/Chapter 2/Memory.w"
void *Memory__allocate(int mem_type, int extent) {
	unsigned char *cp;
	memory_frame *mf;
	int bytes_free_in_current_memblock, extent_without_overheads = extent;

	extent += sizeof(memory_frame); 
	extent += SAFETY_MARGIN; 

	
{
#line 304 "inweb/foundation-module/Chapter 2/Memory.w"
	if (current_memblock_header == NULL) Memory__allocate_another_block();
	bytes_free_in_current_memblock = MEMORY_GRANULARITY - (used_in_current_memblock + extent);
	if (bytes_free_in_current_memblock < BLANK_END_SIZE) {
		Memory__allocate_another_block();
		if (extent+BLANK_END_SIZE >= MEMORY_GRANULARITY)
			Errors__fatal("Memory manager failed because granularity too low");
	}

}
#line 280 "inweb/foundation-module/Chapter 2/Memory.w"
;

	cp = ((unsigned char *) (current_memblock_header->the_memory)) + used_in_current_memblock;
	used_in_current_memblock += extent;

	mf = (memory_frame *) cp; 
	cp = cp + sizeof(memory_frame); 

	mf->integrity_check = INTEGRITY_NUMBER;
	mf->allocation_id = alloc_status[mem_type].objects_allocated;
	mf->mem_type = mem_type;

	
{
#line 315 "inweb/foundation-module/Chapter 2/Memory.w"
	mf->next_frame = NULL;
	if (first_memory_frame == NULL) first_memory_frame = mf;
	else last_memory_frame->next_frame = mf;
	last_memory_frame = mf;

}
#line 292 "inweb/foundation-module/Chapter 2/Memory.w"
;
	
{
#line 323 "inweb/foundation-module/Chapter 2/Memory.w"
	if (alloc_status[mem_type].first_in_memory == NULL)
		alloc_status[mem_type].first_in_memory = (void *) cp;
	alloc_status[mem_type].last_in_memory = (void *) cp;
	alloc_status[mem_type].objects_allocated++;
	alloc_status[mem_type].bytes_allocated += extent_without_overheads;

}
#line 293 "inweb/foundation-module/Chapter 2/Memory.w"
;

	total_objects_allocated++;
	return (void *) cp;
}

#line 471 "inweb/foundation-module/Chapter 2/Memory.w"
void Memory__name_fundamental_reasons(void) {
	Memory__reason_name(STREAM_MREASON, "text stream storage");
	Memory__reason_name(FILENAME_STORAGE_MREASON, "filename/pathname storage");
	Memory__reason_name(STRING_STORAGE_MREASON, "string storage");
	Memory__reason_name(DICTIONARY_MREASON, "dictionary storage");
	Memory__reason_name(ARRAY_SORTING_MREASON, "sorting");
}

#line 482 "inweb/foundation-module/Chapter 2/Memory.w"
char *memory_needs[NO_DEFINED_MREASON_VALUES];

#line 484 "inweb/foundation-module/Chapter 2/Memory.w"
void Memory__reason_name(int r, char *reason) {
	if ((r < 0) || (r >= NO_DEFINED_MREASON_VALUES)) internal_error("MR out of range");
	memory_needs[r] = reason;
}

#line 489 "inweb/foundation-module/Chapter 2/Memory.w"
char *Memory__description_of_reason(int r) {
	if ((r < 0) || (r >= NO_DEFINED_MREASON_VALUES)) internal_error("MR out of range");
	return memory_needs[r];
}

#line 502 "inweb/foundation-module/Chapter 2/Memory.w"
int max_memory_at_once_for_each_need[NO_DEFINED_MREASON_VALUES],
	memory_claimed_for_each_need[NO_DEFINED_MREASON_VALUES],
	number_of_claims_for_each_need[NO_DEFINED_MREASON_VALUES];
int total_claimed_simply = 0;

#line 514 "inweb/foundation-module/Chapter 2/Memory.w"
void *Memory__calloc(int how_many, int size_in_bytes, int reason) {
	return Memory__alloc_inner(how_many, size_in_bytes, reason);
}
void *Memory__malloc(int size_in_bytes, int reason) {
	return Memory__alloc_inner(-1, size_in_bytes, reason);
}

#line 524 "inweb/foundation-module/Chapter 2/Memory.w"
void *Memory__alloc_inner(int N, int S, int R) {
	void *pointer;
	int bytes_needed;
	if ((R < 0) || (R >= NO_DEFINED_MREASON_VALUES)) internal_error("no such memory reason");
	if (total_claimed_simply == 0) 
{
#line 555 "inweb/foundation-module/Chapter 2/Memory.w"
	LOCK_MUTEX(memory_statistics_mutex);
	for (int i=0; i<NO_DEFINED_MREASON_VALUES; i++) {
		max_memory_at_once_for_each_need[i] = 0;
		memory_claimed_for_each_need[i] = 0;
		number_of_claims_for_each_need[i] = 0;
	}
	UNLOCK_MUTEX(memory_statistics_mutex);

}
#line 528 "inweb/foundation-module/Chapter 2/Memory.w"
;
	
{
#line 539 "inweb/foundation-module/Chapter 2/Memory.w"
	if (N > 0) {
		pointer = Memory__paranoid_calloc((size_t) N, (size_t) S);
		bytes_needed = N*S;
	} else {
		pointer = Memory__paranoid_calloc(1, (size_t) S);
		bytes_needed = S;
	}
	if (pointer == NULL) {
		Errors__fatal_with_C_string("Out of memory for %s", Memory__description_of_reason(R));
	}

}
#line 529 "inweb/foundation-module/Chapter 2/Memory.w"
;
	
{
#line 564 "inweb/foundation-module/Chapter 2/Memory.w"
	LOCK_MUTEX(memory_statistics_mutex);
	memory_claimed_for_each_need[R] += bytes_needed;
	total_claimed_simply += bytes_needed;
	number_of_claims_for_each_need[R]++;
	if (memory_claimed_for_each_need[R] > max_memory_at_once_for_each_need[R])
		max_memory_at_once_for_each_need[R] = memory_claimed_for_each_need[R];
	UNLOCK_MUTEX(memory_statistics_mutex);

}
#line 530 "inweb/foundation-module/Chapter 2/Memory.w"
;
	return pointer;
}

#line 575 "inweb/foundation-module/Chapter 2/Memory.w"
void Memory__I7_free(void *pointer, int R, int bytes_freed) {
	if ((R < 0) || (R >= NO_DEFINED_MREASON_VALUES)) internal_error("no such memory reason");
	if (pointer == NULL) internal_error("can't free NULL memory");
	LOCK_MUTEX(memory_statistics_mutex);
	memory_claimed_for_each_need[R] -= bytes_freed;
	UNLOCK_MUTEX(memory_statistics_mutex);
	free(pointer);
}

#line 584 "inweb/foundation-module/Chapter 2/Memory.w"
void Memory__I7_array_free(void *pointer, int R, int num_cells, size_t cell_size) {
	Memory__I7_free(pointer, R, num_cells*((int) cell_size));
}

#line 592 "inweb/foundation-module/Chapter 2/Memory.w"
void Memory__log_statistics(void) {
	int total_for_objects = MEMORY_GRANULARITY*no_blocks_allocated; 
	int total_for_SMAs = Memory__log_usage(0); 
	int sorted_usage[NO_DEFINED_CLASS_VALUES]; 
	int total = (total_for_objects + total_for_SMAs)/1024; 

	
{
#line 625 "inweb/foundation-module/Chapter 2/Memory.w"
	for (int i=0; i<NO_DEFINED_CLASS_VALUES; i++) sorted_usage[i] = i;
	qsort(sorted_usage, (size_t) NO_DEFINED_CLASS_VALUES, sizeof(int), Memory__compare_usage);

}
#line 598 "inweb/foundation-module/Chapter 2/Memory.w"
;

	int total_for_objects_used = 0; 
	int total_objects = 0;
	
{
#line 608 "inweb/foundation-module/Chapter 2/Memory.w"
	int i, j;
	for (j=0; j<NO_DEFINED_CLASS_VALUES; j++) {
		i = sorted_usage[j];
		if (alloc_status[i].objects_allocated != 0) {
			if (alloc_status[i].no_allocated_together == 1)
				total_objects += alloc_status[i].objects_allocated;
			else
				total_objects += alloc_status[i].objects_allocated*
									alloc_status[i].no_allocated_together;
			total_for_objects_used += alloc_status[i].bytes_allocated;
		}
	}

}
#line 602 "inweb/foundation-module/Chapter 2/Memory.w"
;
	int overhead_for_objects = total_for_objects - total_for_objects_used; 
	
{
#line 631 "inweb/foundation-module/Chapter 2/Memory.w"
	LOG("Total memory consumption was %dK = %d MB\n\n",
		total, (total+512)/1024);

	Memory__log_percentage(total_for_objects, total);
	LOG(" was used for %d objects, in %d frames in %d x %dK = %dK = %d MB:\n\n",
		total_objects, total_objects_allocated, no_blocks_allocated,
		MEMORY_GRANULARITY/1024,
		total_for_objects/1024, (total_for_objects+512)/1024/1024);
	for (int j=0; j<NO_DEFINED_CLASS_VALUES; j++) {
		int i = sorted_usage[j];
		if (alloc_status[i].objects_allocated != 0) {
			LOG("    ");
			Memory__log_percentage(alloc_status[i].bytes_allocated, total);
			LOG("  %s", alloc_status[i].name_of_type);
			for (int n=(int) strlen(alloc_status[i].name_of_type); n<41; n++) LOG(" ");
			if (alloc_status[i].no_allocated_together == 1) {
				LOG("%d ", alloc_status[i].objects_count);
				if (alloc_status[i].objects_count != alloc_status[i].objects_allocated)
					LOG("(+%d deleted) ",
						alloc_status[i].objects_allocated - alloc_status[i].objects_count);
				LOG("object");
				if (alloc_status[i].objects_allocated > 1) LOG("s");
			} else {
				if (alloc_status[i].objects_allocated > 1)
					LOG("%d x %d = %d ",
					alloc_status[i].objects_allocated, alloc_status[i].no_allocated_together,
					alloc_status[i].objects_allocated*alloc_status[i].no_allocated_together);
				else
					LOG("1 x %d ", alloc_status[i].no_allocated_together);
				LOG("objects");
			}
			LOG(", %d bytes\n", alloc_status[i].bytes_allocated);
		}
	}
	LOG("\n");
	Memory__log_percentage(1024*total-total_for_objects, total);
	LOG(" was used for memory not allocated for objects:\n\n");
	Memory__log_usage(total);
	LOG("\n"); Memory__log_percentage(overhead_for_objects, total);
	LOG(" was overhead - %d bytes = %dK = %d MB\n\n", overhead_for_objects,
		overhead_for_objects/1024, (overhead_for_objects+512)/1024/1024);

}
#line 604 "inweb/foundation-module/Chapter 2/Memory.w"
;
}

#line 674 "inweb/foundation-module/Chapter 2/Memory.w"
int Memory__log_usage(int total) {
	if (total_claimed_simply == 0) return 0;
	int i, t = 0;
	for (i=0; i<NO_DEFINED_MREASON_VALUES; i++) {
		t += max_memory_at_once_for_each_need[i];
		if ((total > 0) && (max_memory_at_once_for_each_need[i] > 0)) {
			LOG("    ");
			Memory__log_percentage(max_memory_at_once_for_each_need[i], total);
			LOG("  %s", Memory__description_of_reason(i));
			for (int n=(int) strlen(Memory__description_of_reason(i)); n<41; n++) LOG(" ");
			LOG("%d bytes in %d claim%s\n",
				max_memory_at_once_for_each_need[i],
				number_of_claims_for_each_need[i],
				(number_of_claims_for_each_need[i] == 1)?"":"s");
		}
	}
	return t;
}

#line 694 "inweb/foundation-module/Chapter 2/Memory.w"
int Memory__compare_usage(const void *ent1, const void *ent2) {
	int ix1 = *((const int *) ent1);
	int ix2 = *((const int *) ent2);
	return alloc_status[ix2].bytes_allocated - alloc_status[ix1].bytes_allocated;
}

#line 704 "inweb/foundation-module/Chapter 2/Memory.w"
void Memory__log_percentage(int bytes, int total) {
	float B = (float) bytes, T = (float) total;
	float P = (1000*B)/(1024*T);
	int N = (int) P;
	if (N == 0) LOG(" ----");
	else LOG("%2d.%01d%%", N/10, N%10);
}

#line 717 "inweb/foundation-module/Chapter 2/Memory.w"
void *Memory__paranoid_calloc(size_t N, size_t S) {
	void *P = calloc(N, S);
	return P;
}

#line 749 "inweb/foundation-module/Chapter 2/Memory.w"
general_pointer Memory__store_gp_null(void) {
	general_pointer gp;
	gp.pointer_to_data = NULL;
	gp.run_time_type_code = -1; 
	return gp;
}
int Memory__test_gp_null(general_pointer gp) {
	if (gp.run_time_type_code == -1) return TRUE;
	return FALSE;
}

#line 809 "inweb/foundation-module/Chapter 2/Memory.w"
MAKE_REFERENCE_ROUTINES(char, 1000)

#line 811 "inweb/foundation-module/Chapter 2/Memory.w"
DECLARE_CLASS(debugging_aspect)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(text_stream, 100)
DECLARE_CLASS(method_set)
DECLARE_CLASS(method)
DECLARE_CLASS(linked_list)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(linked_list_item, 1000)
DECLARE_CLASS(dictionary)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(dict_entry, 100)
DECLARE_CLASS(heterogeneous_tree)
DECLARE_CLASS(tree_node)
DECLARE_CLASS(tree_type)
DECLARE_CLASS(tree_node_type)
DECLARE_CLASS(command_line_subcommand)
DECLARE_CLASS(command_line_switch)
DECLARE_CLASS(pathname)
DECLARE_CLASS(filename)
DECLARE_CLASS(scan_directory)
DECLARE_CLASS(stopwatch_timer)
DECLARE_CLASS(string_storage_area)
DECLARE_CLASS(textual_table)
DECLARE_CLASS(textual_table_row)
DECLARE_CLASS(preprocessor_error)
DECLARE_CLASS(preprocessor_variable)
DECLARE_CLASS(preprocessor_variable_set)
DECLARE_CLASS(preprocessor_macro)
DECLARE_CLASS(preprocessor_macro_parameter)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(match_trie, 1000)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(match_avinue, 1000)
DECLARE_CLASS(finite_state_machine)
DECLARE_CLASS(fsm_state)
DECLARE_CLASS(fsm_transition)
DECLARE_CLASS(JSON_value)
DECLARE_CLASS(JSON_requirement)
DECLARE_CLASS(JSON_single_requirement)
DECLARE_CLASS(JSON_type)
DECLARE_CLASS(JSON_pair_requirement)
DECLARE_CLASS(HTML_file_state)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(HTML_tag, 1000)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(markdown_item, 1000)
DECLARE_CLASS(md_links_dictionary)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(md_link_dictionary_entry, 100)
DECLARE_CLASS(md_doc_state)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(md_emphasis_delimiter, 1000)
DECLARE_CLASS(markdown_variation)
DECLARE_CLASS(markdown_feature)
DECLARE_CLASS(IFM_example)
DECLARE_CLASS(ebook)
DECLARE_CLASS(ebook_datum)
DECLARE_CLASS(ebook_volume)
DECLARE_CLASS(ebook_chapter)
DECLARE_CLASS(ebook_page)
DECLARE_CLASS(ebook_mark)
DECLARE_CLASS(ebook_image)
DECLARE_CLASS(semantic_version_number_holder)
DECLARE_CLASS(semver_range)
DECLARE_CLASS(open_source_licence)
DECLARE_CLASS(wcl_declaration)
DECLARE_CLASS(wcl_error)
DECLARE_CLASS(wcl_scanner)
DECLARE_CLASS(ls_colony)
DECLARE_CLASS(ls_colony_member)
DECLARE_CLASS(colony_reader_state)
DECLARE_CLASS(breadcrumb_request)
DECLARE_CLASS(ls_web)
DECLARE_CLASS(ls_chapter)
DECLARE_CLASS(ls_section)
DECLARE_CLASS(web_bibliographic_datum)
DECLARE_CLASS(web_contents_state)
DECLARE_CLASS(sfw_reader_state)
DECLARE_CLASS(ls_module)
DECLARE_CLASS(module_search)
DECLARE_CLASS(ls_conventions)
DECLARE_CLASS(ls_unit)
DECLARE_CLASS(ls_line)
DECLARE_CLASS(ls_paragraph)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(ls_chunk, 100)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(ls_footnote, 100)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(literate_source_tagging, 100)
DECLARE_CLASS(ls_class)
DECLARE_CLASS(ls_class_parsing)
DECLARE_CLASS(ls_classifier)
DECLARE_CLASS(ls_notation_rule)
DECLARE_CLASS(ls_classifier_context)
DECLARE_CLASS(ls_notation_rule_condition)
DECLARE_CLASS(ls_notation_rule_pattern)
DECLARE_CLASS(ls_srtoken)
DECLARE_CLASS(ls_notation_rule_outcome)
DECLARE_CLASS(ls_error)
DECLARE_CLASS(ls_notation)
DECLARE_CLASS(notation_rewriting_machine)
DECLARE_CLASS(notation_rewriter)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(ls_holon, 100)
DECLARE_CLASS(ls_holon_namespace)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(holon_usage, 1000)
DECLARE_CLASS(ls_holon_scanner)
DECLARE_CLASS(ls_code_excerpt)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(holon_splice, 100)
DECLARE_CLASS(ls_index_mark)
DECLARE_CLASS(ls_index)
DECLARE_CLASS(ls_index_lemma)
DECLARE_CLASS(programming_language)
DECLARE_CLASS(language_reader_state)
DECLARE_CLASS(colouring_language_block)
DECLARE_CLASS(colouring_rule)
DECLARE_CLASS(reserved_word)
DECLARE_CLASS(pl_regexp_set)
DECLARE_CLASS(ls_web_analysis)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(ls_paragraph_analysis, 100)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(ls_line_analysis, 1000)
DECLARE_CLASS(hash_table_entry_usage)
DECLARE_CLASS(enumeration_set)
DECLARE_CLASS(language_type)
DECLARE_CLASS(structure_element)
DECLARE_CLASS(language_function)
DECLARE_CLASS(hash_table)
DECLARE_CLASS(hash_table_entry)
DECLARE_CLASS(custom_colour)
DECLARE_CLASS(preform_nonterminal)
DECLARE_CLASS(nonterminal_variable)
DECLARE_CLASS(text_literal)
DECLARE_CLASS(tangle_target)
DECLARE_CLASS(tangle_docket)
DECLARE_CLASS(tangle_external_file)
DECLARE_CLASS(defined_constant)
DECLARE_CLASS(ls_web_weaving_details)
DECLARE_CLASS(ls_chapter_weaving_details)
DECLARE_CLASS(ls_section_weaving_details)
DECLARE_CLASS(weave_reporting)
DECLARE_CLASS(weave_copy_record)
DECLARE_CLASS(weave_order)
DECLARE_CLASS(ls_pattern)
DECLARE_CLASS(ls_pattern_pair)
DECLARE_CLASS(weave_plugin)
DECLARE_CLASS(colour_scheme)
DECLARE_CLASS(asset_rule)
DECLARE_CLASS(css_file_transformation)
DECLARE_CLASS(collater_state)
DECLARE_CLASS(weaver_state)
DECLARE_CLASS(weave_document_node)
DECLARE_CLASS(weave_head_node)
DECLARE_CLASS(weave_body_node)
DECLARE_CLASS(weave_tail_node)
DECLARE_CLASS(weave_chapter_header_node)
DECLARE_CLASS(weave_chapter_footer_node)
DECLARE_CLASS(weave_section_header_node)
DECLARE_CLASS(weave_section_footer_node)
DECLARE_CLASS(weave_section_purpose_node)
DECLARE_CLASS(weave_subheading_node)
DECLARE_CLASS(weave_subsubheading_node)
DECLARE_CLASS(weave_bar_node)
DECLARE_CLASS(weave_pagebreak_node)
DECLARE_CLASS(weave_linebreak_node)
DECLARE_CLASS(weave_paragraph_heading_node)
DECLARE_CLASS(weave_endnote_node)
DECLARE_CLASS(weave_figure_node)
DECLARE_CLASS(weave_extract_node)
DECLARE_CLASS(weave_audio_node)
DECLARE_CLASS(weave_video_node)
DECLARE_CLASS(weave_download_node)
DECLARE_CLASS(weave_material_node)
DECLARE_CLASS(weave_embed_node)
DECLARE_CLASS(weave_holon_usage_node)
DECLARE_CLASS(weave_tangler_command_node)
DECLARE_CLASS(weave_holon_declaration_node)
DECLARE_CLASS(weave_vskip_node)
DECLARE_CLASS(weave_chapter_node)
DECLARE_CLASS(weave_section_node)
DECLARE_CLASS(weave_code_line_node)
DECLARE_CLASS(weave_function_usage_node)
DECLARE_CLASS(weave_commentary_node)
DECLARE_CLASS(weave_carousel_slide_node)
DECLARE_CLASS(weave_toc_node)
DECLARE_CLASS(weave_toc_line_node)
DECLARE_CLASS(weave_chapter_title_page_node)
DECLARE_CLASS(weave_defn_node)
DECLARE_CLASS(weave_inline_node)
DECLARE_CLASS(weave_locale_node)
DECLARE_CLASS(weave_source_code_node)
DECLARE_CLASS(weave_comment_in_holon_node)
DECLARE_CLASS(weave_url_node)
DECLARE_CLASS(weave_footnote_cue_node)
DECLARE_CLASS(weave_begin_footnote_text_node)
DECLARE_CLASS(weave_display_line_node)
DECLARE_CLASS(weave_function_defn_node)
DECLARE_CLASS(weave_item_node)
DECLARE_CLASS(weave_grammar_index_node)
DECLARE_CLASS(weave_maths_node)
DECLARE_CLASS(weave_markdown_node)
DECLARE_CLASS(weave_verbatim_node)
DECLARE_CLASS(weave_index_marker_node)
DECLARE_CLASS(weave_format)
DECLARE_CLASS(PlainText_render_state)
DECLARE_CLASS(TeX_render_state)
DECLARE_CLASS(HTML_render_state)
DECLARE_CLASS(debugging_render_state)
DECLARE_CLASS(tex_results)
DECLARE_CLASS(makefile_specifics)
DECLARE_CLASS(inweb_reference_data)
DECLARE_CLASS(writeme_asset)
DECLARE_CLASS(build_file_data)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(vocabulary_entry, 100)
DECLARE_CLASS(source_file)
DECLARE_CLASS(nonterminal)
DECLARE_CLASS(production_list)
DECLARE_CLASS(production)
DECLARE_CLASS(ptoken)
DECLARE_CLASS(parse_node_tree)
DECLARE_CLASS(parse_node)
DECLARE_CLASS(parse_node_annotation_type)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(parse_node_annotation, 500)
DECLARE_CLASS(documentation_ref)
DECLARE_CLASS(localisation_dictionary)
DECLARE_CLASS(inter_architecture)
DECLARE_CLASS(target_vm)
DECLARE_CLASS(compatibility_specification)
DECLARE_CLASS(compiler_feature)
DECLARE_CLASS(plural_dictionary_entry)
DECLARE_CLASS(lexical_cluster)
DECLARE_CLASS(individual_form)
DECLARE_CLASS(verb_conjugation)
DECLARE_CLASS(excerpt_meaning)
DECLARE_CLASS(grammatical_category)
DECLARE_CLASS(linguistic_stock_item)
DECLARE_CLASS(grammatical_usage)
DECLARE_CLASS(small_word_set)
DECLARE_CLASS(adjective)
DECLARE_CLASS(article)
DECLARE_CLASS(article_usage)
DECLARE_CLASS(quantifier)
DECLARE_CLASS(determiner)
DECLARE_CLASS(noun)
DECLARE_CLASS(noun_usage)
DECLARE_CLASS(pronoun)
DECLARE_CLASS(pronoun_usage)
DECLARE_CLASS(verb)
DECLARE_CLASS(verb_form)
DECLARE_CLASS(verb_sense)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(verb_meaning, 100)
DECLARE_CLASS(special_meaning_holder)
DECLARE_CLASS(verb_usage)
DECLARE_CLASS(verb_usage_tier)
DECLARE_CLASS(preposition)
DECLARE_CLASS(time_period)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(kind, 1000)
DECLARE_CLASS(kind_variable_declaration)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(dimensional_rule, 100)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(unit_sequence, 50)
DECLARE_CLASS(additional_property_set)
DECLARE_CLASS(additional_property)
DECLARE_CLASS(kind_macro_definition)
DECLARE_CLASS(kind_template_definition)
DECLARE_CLASS(star_invention)
DECLARE_CLASS(kind_constructor)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(kind_constructor_casting_rule, 100)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(kind_constructor_instance_rule, 100)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(kind_constructor_comparison_schema, 100)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(kind_constructor_instance, 100)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(arithmetic_schema, 50)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(unary_predicate, 1000)
DECLARE_CLASS(up_family)
DECLARE_CLASS(bp_family)
DECLARE_CLASS(binary_predicate)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(i6_schema, 100)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(pcalc_term, 1000)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(pcalc_func, 1000)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(pcalc_prop, 1000)
DECLARE_CLASS(inter_tree)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(inter_error_stash, 1024)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(inter_tree_node, 8192)
DECLARE_CLASS(inter_warehouse)
DECLARE_CLASS(inter_warehouse_room)
DECLARE_CLASS(inter_package)
DECLARE_CLASS(inter_node_list)
DECLARE_CLASS(inter_node_array)
DECLARE_CLASS(inter_symbols_table)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(inter_symbol, 1024)
DECLARE_CLASS(inter_annotation_form)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(inter_annotation, 8192)
DECLARE_CLASS(inter_construct)
DECLARE_CLASS(inter_error_message)
DECLARE_CLASS(inbuild_genre)
DECLARE_CLASS(inbuild_work)
DECLARE_CLASS(inbuild_edition)
DECLARE_CLASS(inbuild_copy)
DECLARE_CLASS(copy_error)
DECLARE_CLASS(inbuild_requirement)
DECLARE_CLASS(inbuild_nest)
DECLARE_CLASS(inbuild_search_result)
DECLARE_CLASS(inbuild_registry)
DECLARE_CLASS(inbuild_licence)
DECLARE_CLASS(build_vertex)
DECLARE_CLASS(build_methodology)
DECLARE_CLASS(build_script)
DECLARE_CLASS(build_skill)
DECLARE_CLASS(build_step)
DECLARE_CLASS(inform_extension)
DECLARE_CLASS(inform_kit)
DECLARE_CLASS(inform_kit_ittt)
DECLARE_CLASS(element_activation)
DECLARE_CLASS(kit_configuration)
DECLARE_CLASS(inform_language)
DECLARE_CLASS(inform_pipeline)
DECLARE_CLASS(inform_project)
DECLARE_CLASS(kit_dependency)
DECLARE_CLASS(inform_template)
DECLARE_CLASS(heading_tree)
DECLARE_CLASS(heading)
DECLARE_CLASS(control_structure_phrase)
DECLARE_CLASS(extensions_key_item)
DECLARE_CLASS(compiled_documentation)
DECLARE_CLASS(cd_source_file)
DECLARE_CLASS(cd_volume)
DECLARE_CLASS(cd_pageset)
DECLARE_CLASS(cd_layout_error)
DECLARE_CLASS(cd_image)
DECLARE_CLASS(satellite_test_case)
DECLARE_CLASS(cd_manifest_item)
DECLARE_CLASS(indexing_category)
DECLARE_CLASS(index_lemma)
DECLARE_CLASS(index_reference)
DECLARE_CLASS(index_cross_reference)
DECLARE_CLASS(index_markup_notation)
DECLARE_CLASS(example_index_data)
DECLARE_CLASS(compile_task_data)
DECLARE_CLASS(compilation_subtask)
DECLARE_CLASS(internal_test_case)
DECLARE_CLASS(internal_test)
DECLARE_CLASS(use_option)
DECLARE_CLASS(target_pragma_setting)
DECLARE_CLASS(i6_memory_setting)
DECLARE_CLASS(parsed_use_option_setting)
DECLARE_CLASS(by_function_bp_data)
DECLARE_CLASS(equivalence_bp_data)
DECLARE_CLASS(source_text_intervention)
DECLARE_CLASS(generalisation)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(application, 100)
DECLARE_CLASS(implication)
DECLARE_CLASS(imperative_defn)
DECLARE_CLASS(id_body)
DECLARE_CLASS(imperative_defn_family)
DECLARE_CLASS(definition)
DECLARE_CLASS(to_family_data)
DECLARE_CLASS(constant_phrase)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(phrase_option, 100)
DECLARE_CLASS(rule_family_data)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(activity_list, 1000)
DECLARE_CLASS(rule)
DECLARE_CLASS(applicability_constraint)
DECLARE_CLASS(booking)
DECLARE_CLASS(booking_list)
DECLARE_CLASS(rulebook)
DECLARE_CLASS(rulebook_outcome)
DECLARE_CLASS(named_rulebook_outcome)
DECLARE_CLASS(activity)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(shared_variable, 100)
DECLARE_CLASS(shared_variable_set)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(shared_variable_access_list, 100)
DECLARE_CLASS(table_column)
DECLARE_CLASS(table)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(table_contribution, 100)
DECLARE_CLASS(equation)
DECLARE_CLASS(equation_symbol)
DECLARE_CLASS(equation_node)
DECLARE_CLASS(explicit_bp_data)
DECLARE_CLASS(adjective_meaning)
DECLARE_CLASS(adjective_meaning_family)
DECLARE_CLASS(literal_pattern)
DECLARE_CLASS(literal_pattern_element_value_set)
DECLARE_CLASS(literal_pattern_element_value_pair)
DECLARE_CLASS(literal_pattern_name)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(unicode_lookup_value, 1000)
DECLARE_CLASS(literal_list)
DECLARE_CLASS(llist_entry)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(invocation_options, 100)
DECLARE_CLASS(inv_token_problem_token)
DECLARE_CLASS(instance)
DECLARE_CLASS(nonlocal_variable)
DECLARE_CLASS(property)
DECLARE_CLASS(either_or_property_data)
DECLARE_CLASS(value_property_data)
DECLARE_CLASS(property_setting_bp_data)
DECLARE_CLASS(measurement_definition)
DECLARE_CLASS(comparative_bp_data)
DECLARE_CLASS(inference_subject_family)
DECLARE_CLASS(inference_subject)
DECLARE_CLASS(property_permission)
DECLARE_CLASS(condition_of_subject)
DECLARE_CLASS(inference)
DECLARE_CLASS(inference_family)
DECLARE_CLASS(property_inference_data)
DECLARE_CLASS(relation_inference_data)
DECLARE_CLASS(cached_understanding)
DECLARE_CLASS(stack_frame_box)
DECLARE_CLASS(local_block_value)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(local_variable, 100)
DECLARE_CLASS(local_parking_lot)
DECLARE_CLASS(label_namespace)
DECLARE_CLASS(to_phrase_request)
DECLARE_CLASS(default_closure_request)
DECLARE_CLASS(pcalc_prop_deferral)
DECLARE_CLASS(inter_pipeline)
DECLARE_CLASS(pipeline_step)
DECLARE_CLASS(pipeline_stage)
DECLARE_CLASS(function_body_request)
DECLARE_CLASS(attachment_instruction)
DECLARE_CLASS(uniqueness_count)
DECLARE_CLASS(tree_inventory)
DECLARE_CLASS(tree_inventory_item)
DECLARE_CLASS(code_generation)
DECLARE_CLASS(generated_segment)
DECLARE_CLASS(code_generator)
DECLARE_CLASS(text_literal_holder)
DECLARE_CLASS(vanilla_function)
DECLARE_CLASS(vanilla_dword)
DECLARE_CLASS(I6_generation_data)
DECLARE_CLASS(C_generation_data)
DECLARE_CLASS(C_supported_opcode)
DECLARE_CLASS(C_property_owner)
DECLARE_CLASS(C_property)
DECLARE_CLASS(C_pv_pair)
DECLARE_CLASS(compilation_unit)
DECLARE_CLASS(nascent_array)
DECLARE_CLASS(counting_data)
DECLARE_CLASS(cached_kind_declaration)
DECLARE_CLASS(short_name_notice)
DECLARE_CLASS(heading_compilation_data)
DECLARE_CLASS(contents_entry)
DECLARE_CLASS(text_substitution)
DECLARE_CLASS(response_message)
DECLARE_CLASS(deferred_response_iname)
DECLARE_CLASS(box_quotation)
DECLARE_CLASS(group_together_function)
DECLARE_CLASS(loop_over_scope)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(activity_crossref, 100)
DECLARE_CLASS(adjective_iname_holder)
DECLARE_CLASS(past_tense_condition_record)
DECLARE_CLASS(action_history_condition_record)
DECLARE_CLASS(door_dir_notice)
DECLARE_CLASS(door_to_notice)
DECLARE_CLASS(relation_guard)
DECLARE_CLASS(digit_manager)
DECLARE_CLASS(runtime_kind_structure)
DECLARE_CLASS(slash_gpr)
DECLARE_CLASS(noun_filter_token)
DECLARE_CLASS(module_request)
DECLARE_CLASS(submodule_identity)
DECLARE_CLASS(submodule_request)
DECLARE_CLASS(hierarchy_location)
DECLARE_CLASS(hierarchy_attachment_point)
DECLARE_CLASS(package_request)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(inter_name_generator, 1000)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(inter_name, 1000)
DECLARE_CLASS(inter_schema)
DECLARE_CLASS(inter_schema_node)
DECLARE_CLASS(inter_schema_token)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(I6_annotation, 100)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(I6_annotation_term, 100)
DECLARE_CLASS(schema_parsing_error)
DECLARE_CLASS(release_instructions)
DECLARE_CLASS(auxiliary_file)
DECLARE_CLASS(spatial_data)
DECLARE_CLASS(parentage_inference_data)
DECLARE_CLASS(parentage_here_inference_data)
DECLARE_CLASS(part_of_inference_data)
DECLARE_CLASS(backdrops_data)
DECLARE_CLASS(found_in_inference_data)
DECLARE_CLASS(regions_data)
DECLARE_CLASS(direction_inference_data)
DECLARE_CLASS(map_data)
DECLARE_CLASS(timed_rules_rfd_data)
DECLARE_CLASS(scene)
DECLARE_CLASS(scene_end)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(scene_connector, 1000)
DECLARE_CLASS(scenes_rcd_data)
DECLARE_CLASS(mapping_hint)
DECLARE_CLASS(action_name)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(action_pattern, 1000)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(action_name_list, 1000)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(anl_entry, 1000)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(anl_clause, 1000)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(ap_clause, 1000)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(explicit_action, 100)
DECLARE_CLASS(named_action_pattern)
DECLARE_CLASS(named_action_pattern_entry)
DECLARE_CLASS(actions_rcd_data)
DECLARE_CLASS(parsing_data)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(understanding_item, 100)
DECLARE_CLASS_ALLOCATED_IN_ARRAYS(understanding_reference, 100)
DECLARE_CLASS(command_grammar)
DECLARE_CLASS(cg_line)
DECLARE_CLASS(cg_token)
DECLARE_CLASS(parsing_pp_data)
DECLARE_CLASS(test_scenario)
DECLARE_CLASS(dialogue_beat)
DECLARE_CLASS(dialogue_line)
DECLARE_CLASS(dialogue_choice)
DECLARE_CLASS(dialogue_node)
DECLARE_CLASS(dialogue_decision)
DECLARE_CLASS(performance_style)
DECLARE_CLASS(figures_data)
DECLARE_CLASS(sounds_data)
DECLARE_CLASS(files_data)
DECLARE_CLASS(internal_files_data)
DECLARE_CLASS(index_session)
DECLARE_CLASS(index_page)
DECLARE_CLASS(index_element)
DECLARE_CLASS(index_lexicon_entry)
DECLARE_CLASS(inter_lexicon)
DECLARE_CLASS(faux_instance)
DECLARE_CLASS(faux_instance_set)
DECLARE_CLASS(simplified_scene)
DECLARE_CLASS(simplified_end)
DECLARE_CLASS(simplified_connector)
DECLARE_CLASS(command_index_entry)
DECLARE_CLASS(rubric_holder)
DECLARE_CLASS(EPS_map_level)
DECLARE_CLASS(connected_submap)

#line 12 "inweb/foundation-module/Chapter 2/Locales.w"
char *Locales__name(int L) {
	switch (L) {
		case SHELL_LOCALE: return "shell";
		case CONSOLE_LOCALE: return "console";
	}
	return "";
}

#line 20 "inweb/foundation-module/Chapter 2/Locales.w"
int Locales__parse_locale(char *name) {
	for (int i=0; i<NO_DEFINED_LOCALE_VALUES; i++)
		if (strcmp(name, Locales__name(i)) == 0)
			return i;
	return -1;
}

#line 32 "inweb/foundation-module/Chapter 2/Locales.w"
int locales_unset = TRUE;
int locale_settings[NO_DEFINED_LOCALE_VALUES];

#line 35 "inweb/foundation-module/Chapter 2/Locales.w"
int Locales__get(int L) {
	if ((L < 0) || (L >= NO_DEFINED_LOCALE_VALUES)) Errors__fatal("locale out of range");
	if (locales_unset) return Locales__platform_locale();
	if (locale_settings[L] >= 0) return locale_settings[L];
	return Locales__platform_locale();
}

#line 42 "inweb/foundation-module/Chapter 2/Locales.w"
void Locales__set(int L, int E) {
	if ((L < 0) || (L >= NO_DEFINED_LOCALE_VALUES)) Errors__fatal("locale out of range");
	if (locales_unset) {
		for (int i=0; i<NO_DEFINED_LOCALE_VALUES; i++) locale_settings[i] = -1;
		locales_unset = FALSE;
	}
	locale_settings[L] = E;
}

#line 60 "inweb/foundation-module/Chapter 2/Locales.w"
int Locales__parse_encoding(char *name) {
	if (strcmp(name, "platform") == 0) return -1;
	if (strcmp(name, "iso-latin1") == 0) return FILE_ENCODING_ISO_STRF;
	if (strcmp(name, "utf-8") == 0) return FILE_ENCODING_UTF8_STRF;
	return 0;
}

#line 72 "inweb/foundation-module/Chapter 2/Locales.w"
void Locales__write_locales(OUTPUT_STREAM) {
	WRITE("Locales are: ");
	for (int i=0; i<NO_DEFINED_LOCALE_VALUES; i++) {
		if (i > 0) WRITE(", ");
		WRITE("%s = ", Locales__name(i));
		Locales__write_locale(OUT, Locales__get(i));
	}
	WRITE("\n");
}

#line 82 "inweb/foundation-module/Chapter 2/Locales.w"
void Locales__write_locale(OUTPUT_STREAM, int L) {
	switch (L) {
		case -1:
			WRITE("platform (= ");
			Locales__write_locale(OUT, Locales__platform_locale());
			WRITE(")"); break;
		case FILE_ENCODING_ISO_STRF: WRITE("iso-latin1"); break;
		case FILE_ENCODING_UTF8_STRF: WRITE("utf-8"); break;
		default: WRITE("?"); break;
	}
}

#line 98 "inweb/foundation-module/Chapter 2/Locales.w"
int Locales__platform_locale(void) {
	#ifdef LOCALE_IS_ISO
	return FILE_ENCODING_ISO_STRF;
	#endif
	#ifndef LOCALE_IS_ISO
		#ifdef LOCALE_IS_UTF8
		return FILE_ENCODING_UTF8_STRF;
		#endif
		#ifndef LOCALE_IS_UTF8
		Errors__fatal("built without either LOCALE_IS_ISO or LOCALE_IS_UTF8");
		return FILE_ENCODING_UTF8_STRF;
		#endif
	#endif
}

#line 118 "inweb/foundation-module/Chapter 2/Locales.w"
int Locales__set_locales(char *text) {
	if (text == NULL) return FALSE;
	for (int at=0; ((at >= 0) && (text[at])); ) {
		int c = -1;
		for (int i=at; text[i]; i++) if (text[i] == '=') { c = i; break; }
		if (c == -1) return FALSE;
		if (c-at >= 16) return FALSE;
		char L1[16], L2[16];
		for (int i=0; i<16; i++) { L1[i] = 0; L2[i] = 0; }
		for (int i=0; i<c-at; i++) L1[i] = (char) tolower((int) text[at+i]);
		int next_at = -1;
		for (int i=0; (text[c+1+i]) && (i<16); i++) {
			if (text[c+1+i] == ',') { next_at = c+1+i+1; break; }
			L2[i] = (char) tolower((int) text[c+1+i]);
		}
		int L = Locales__parse_locale(L1), E = Locales__parse_encoding(L2);
		if ((L < 0) || (L >= NO_DEFINED_LOCALE_VALUES)) return FALSE;
		if (E == 0) return FALSE;
		Locales__set(L, E);
		at = next_at;
	}
	return TRUE;
}

#line 260 "inweb/foundation-module/Chapter 2/Streams.w"
int total_file_writes = 0; 

#line 274 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__initialise(text_stream *stream, int from) {
	if (stream == NULL) internal_error("tried to initialise NULL stream");
	stream->stream_flags = from;
	stream->write_to_file = NULL;
	stream->write_to_memory = NULL;
	stream->chars_written = 0;
	stream->chars_capacity = 2147483647;
	stream->stream_continues = NULL;
	stream->as_HTML = NULL;
	stream->file_written = NULL;
}

#line 292 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__enable_XML_escapes(text_stream *stream) {
	if (stream) stream->stream_flags |= USES_XML_ESCAPES_STRF;
}

#line 296 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__disable_XML_escapes(text_stream *stream) {
	if ((stream) && (stream->stream_flags & USES_XML_ESCAPES_STRF))
		stream->stream_flags -= USES_XML_ESCAPES_STRF;
}

#line 301 "inweb/foundation-module/Chapter 2/Streams.w"
int I6_escapes_globally_enabled = FALSE;
void Streams__enable_I6_escapes(text_stream *stream) {
	if (stream) stream->stream_flags |= USES_I6_ESCAPES_STRF;
	I6_escapes_globally_enabled = TRUE;
}

#line 307 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__disable_I6_escapes(text_stream *stream) {
	if ((stream) && (stream->stream_flags & USES_I6_ESCAPES_STRF))
		stream->stream_flags -= USES_I6_ESCAPES_STRF;
	I6_escapes_globally_enabled = FALSE;
}

#line 313 "inweb/foundation-module/Chapter 2/Streams.w"
int Streams__I6_escapes_enabled(text_stream *stream) {
	return I6_escapes_globally_enabled;
}

#line 317 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__enable_debugging(text_stream *stream) {
	if (stream) stream->stream_flags |= USES_LOG_ESCAPES_STRF;
}

#line 321 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__disable_debugging(text_stream *stream) {
	if ((stream) && (stream->stream_flags & USES_LOG_ESCAPES_STRF))
		stream->stream_flags -= USES_LOG_ESCAPES_STRF;
}

#line 326 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__mark_as_read_only(text_stream *stream) {
	if (stream) stream->stream_flags |= READ_ONLY_STRF;
}

#line 330 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__declare_as_HTML(text_stream *stream, HTML_file_state *hs) {
	if (stream) stream->as_HTML = hs;
}

#line 334 "inweb/foundation-module/Chapter 2/Streams.w"
HTML_file_state *Streams__get_HTML_file_state(text_stream *stream) {
	return stream->as_HTML;
}

#line 341 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__log(OUTPUT_STREAM, void *vS) {
	text_stream *stream = (text_stream *) vS;
	if (stream == NULL) {
		WRITE("NULL");
	} else if (stream->write_to_file) {
		WRITE("F'%f'(%d)", stream->file_written, stream->chars_written);
	} else {
		WRITE("S(");
		while (stream) {
			WRITE("%d/%d", stream->chars_written, stream->chars_capacity);
			if (stream->stream_continues) WRITE("+");
			stream = stream->stream_continues;
		}
		WRITE(")");
	}
}

#line 363 "inweb/foundation-module/Chapter 2/Streams.w"
text_stream STDOUT_struct; int stdout_wrapper_initialised = FALSE;
text_stream *Streams__get_stdout(void) {
	if (stdout_wrapper_initialised == FALSE) {
		Streams__initialise(&STDOUT_struct, 0); STDOUT_struct.write_to_file = stdout;
		stdout_wrapper_initialised = TRUE;
		#ifdef STDOUT_LOCALE_TEST
		STDOUT_struct.stream_flags |= ECHO_BYTES_STRF;
		#endif
		if (Locales__get(CONSOLE_LOCALE) == FILE_ENCODING_ISO_STRF)
			STDOUT_struct.stream_flags |= FILE_ENCODING_ISO_STRF;
		if (Locales__get(CONSOLE_LOCALE) == FILE_ENCODING_UTF8_STRF)
			STDOUT_struct.stream_flags |= FILE_ENCODING_UTF8_STRF;
	}
	return &STDOUT_struct;
}

#line 382 "inweb/foundation-module/Chapter 2/Streams.w"
text_stream STDERR_struct; int stderr_wrapper_initialised = FALSE;
text_stream *Streams__get_stderr(void) {
	if (stderr_wrapper_initialised == FALSE) {
		Streams__initialise(&STDERR_struct, 0); STDERR_struct.write_to_file = stderr;
		stderr_wrapper_initialised = TRUE;
		if (Locales__get(CONSOLE_LOCALE) == FILE_ENCODING_ISO_STRF)
			STDERR_struct.stream_flags |= FILE_ENCODING_ISO_STRF;
		if (Locales__get(CONSOLE_LOCALE) == FILE_ENCODING_UTF8_STRF)
			STDERR_struct.stream_flags |= FILE_ENCODING_UTF8_STRF;
	}
	return &STDERR_struct;
}

#line 400 "inweb/foundation-module/Chapter 2/Streams.w"
int Streams__open_to_file(text_stream *stream, filename *name, int encoding) {
	if (stream == NULL) internal_error("tried to open NULL stream");
	if (name == NULL) internal_error("stream_open_to_file on null filename");
	Streams__initialise(stream, FOR_FI_STRF);
	switch(encoding) {
		case UTF8_ENC: stream->stream_flags |= FILE_ENCODING_UTF8_STRF; break;
		case ISO_ENC: stream->stream_flags |= FILE_ENCODING_ISO_STRF; break;
		default: internal_error("stream has unknown text encoding");
	}
	stream->write_to_file = Filenames__fopen(name, "w");
	if (stream->write_to_file == NULL) return FALSE;
	stream->file_written = name;
	total_file_writes++;
	return TRUE;
}

#line 419 "inweb/foundation-module/Chapter 2/Streams.w"
int Streams__open_to_file_append(text_stream *stream, filename *name, int encoding) {
	if (stream == NULL) internal_error("tried to open NULL stream");
	if (name == NULL) internal_error("stream_open_to_file on null filename");
	Streams__initialise(stream, FOR_FI_STRF);
	switch(encoding) {
		case UTF8_ENC: stream->stream_flags |= FILE_ENCODING_UTF8_STRF; break;
		case ISO_ENC: stream->stream_flags |= FILE_ENCODING_ISO_STRF; break;
		default: internal_error("stream has unknown text encoding");
	}
	stream->write_to_file = Filenames__fopen(name, "a");
	if (stream->write_to_file == NULL) return FALSE;
	total_file_writes++;
	return TRUE;
}

#line 440 "inweb/foundation-module/Chapter 2/Streams.w"
int Streams__open_to_memory(text_stream *stream, int capacity) {
	if (stream == NULL) internal_error("tried to open NULL stream");
	capacity += SPACE_AT_END_OF_STREAM;
	Streams__initialise(stream, FOR_OM_STRF);
	stream->write_to_memory = Memory__calloc(capacity, sizeof(inchar32_t), STREAM_MREASON);
	if (stream->write_to_memory == NULL) return FALSE;
	(stream->write_to_memory)[0] = 0;
	stream->stream_flags |= MALLOCED_STRF;
	stream->chars_capacity = capacity;
	return TRUE;
}

#line 456 "inweb/foundation-module/Chapter 2/Streams.w"
text_stream Streams__new_buffer(int capacity, inchar32_t *at) {
	if (at == NULL) internal_error("tried to make stream wrapper for NULL string");
	if (capacity < SPACE_AT_END_OF_STREAM)
		internal_error("memory stream too small");
	text_stream stream;
	Streams__initialise(&stream, FOR_TT_STRF);
	stream.write_to_memory = at;
	(stream.write_to_memory)[0] = 0;
	stream.chars_capacity = capacity - SPACE_AT_END_OF_STREAM;
	return stream;
}

#line 474 "inweb/foundation-module/Chapter 2/Streams.w"
int Streams__open_from_wide_string(text_stream *stream, const inchar32_t *c_string, int capacity) {
	if (stream == NULL) internal_error("tried to open NULL stream");
	
{
#line 522 "inweb/foundation-module/Chapter 2/Streams.w"
	if (capacity < 8) capacity = 8;
	capacity += 1+SPACE_AT_END_OF_STREAM;
	int rv = Streams__open_to_memory(stream, capacity);
	if (rv == FALSE) return FALSE;

}
#line 476 "inweb/foundation-module/Chapter 2/Streams.w"
;
	if (c_string) Streams__write_wide_string(stream, c_string);
	return TRUE;
}

#line 481 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__write_wide_string(text_stream *stream, const inchar32_t *c_string) {
	for (int i=0; c_string[i]; i++) Streams__putc(c_string[i], stream);
}

#line 489 "inweb/foundation-module/Chapter 2/Streams.w"
int Streams__open_from_ISO_string(text_stream *stream, const char *c_string) {
	if (stream == NULL) internal_error("tried to open NULL stream");
	int capacity = (c_string)?((int) strlen(c_string)):0;
	
{
#line 522 "inweb/foundation-module/Chapter 2/Streams.w"
	if (capacity < 8) capacity = 8;
	capacity += 1+SPACE_AT_END_OF_STREAM;
	int rv = Streams__open_to_memory(stream, capacity);
	if (rv == FALSE) return FALSE;

}
#line 492 "inweb/foundation-module/Chapter 2/Streams.w"
;
	if (c_string) Streams__write_ISO_string(stream, c_string);
	return TRUE;
}

#line 497 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__write_ISO_string(text_stream *stream, const char *c_string) {
	for (int i=0; c_string[i]; i++) Streams__putci(c_string[i], stream);
}

#line 504 "inweb/foundation-module/Chapter 2/Streams.w"
int Streams__open_from_UTF8_string(text_stream *stream, const char *c_string) {
	if (stream == NULL) internal_error("tried to open NULL stream");
	int capacity = (c_string)?((int) strlen(c_string)):0;
	
{
#line 522 "inweb/foundation-module/Chapter 2/Streams.w"
	if (capacity < 8) capacity = 8;
	capacity += 1+SPACE_AT_END_OF_STREAM;
	int rv = Streams__open_to_memory(stream, capacity);
	if (rv == FALSE) return FALSE;

}
#line 507 "inweb/foundation-module/Chapter 2/Streams.w"
;
	if (c_string) Streams__write_UTF8_string(stream, c_string);
	return TRUE;
}

#line 512 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__write_UTF8_string(text_stream *stream, const char *c_string) {
	unicode_file_buffer ufb = TextFiles__create_ufb();
	inchar32_t c;
	while ((c = TextFiles__utf8_fgetc(NULL, &c_string, &ufb)) != 0)
		Streams__putc(c, stream);
}

#line 531 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__write_as_wide_string(inchar32_t *C_string, text_stream *stream, int buffer_size) {
	if (buffer_size == 0) return;
	if (stream == NULL) { C_string[0] = 0; return; }
	if (stream->write_to_file) internal_error("stream_get_text on file stream");
	int i = 0;
	while (stream) {
		for (int j=0; j<stream->chars_written; j++) {
			if (i >= buffer_size-1) break;
			C_string[i++] = stream->write_to_memory[j];
		}
		stream = stream->stream_continues;
	}
	C_string[i] = 0;
}

#line 550 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__write_as_ISO_string(char *C_string, text_stream *stream, int buffer_size) {
	if (buffer_size == 0) return;
	if (stream == NULL) { C_string[0] = 0; return; }
	if (stream->write_to_file) internal_error("stream_get_text on file stream");
	int i = 0;
	while (stream) {
		for (int j=0; j<stream->chars_written; j++) {
			if (i >= buffer_size-1) break;
			inchar32_t c = stream->write_to_memory[j];
			if (c < 256) C_string[i++] = (char) c; else C_string[i++] = '?';
		}
		stream = stream->stream_continues;
	}
	C_string[i] = 0;
}

#line 567 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__write_as_UTF8_string(char *C_string, text_stream *stream, int buffer_size) {
	if (buffer_size == 0) return;
	if (stream == NULL) { C_string[0] = 0; return; }
	if (stream->write_to_file) internal_error("stream_get_text on file stream");
	unsigned char *to = (unsigned char *) C_string;
	int i = 0;
	while (stream) {
		for (int j=0; j<stream->chars_written; j++) {
			unsigned int c = (unsigned int) stream->write_to_memory[j];
			if (c >= 0x200000) { 
				if (i >= buffer_size-1) break;
				to[i++] = '?';
			} else if (c >= 0x10000) {
				if (i >= buffer_size-4) break;
				to[i++] = 0xF0 + (unsigned char) (c >> 18);
				to[i++] = 0x80 + (unsigned char) ((c >> 12) & 0x3f);
				to[i++] = 0x80 + (unsigned char) ((c >> 6) & 0x3f);
				to[i++] = 0x80 + (unsigned char) (c & 0x3f);
			} else if (c >= 0x800) {
				if (i >= buffer_size-3) break;
				to[i++] = 0xE0 + (unsigned char) (c >> 12);
				to[i++] = 0x80 + (unsigned char) ((c >> 6) & 0x3f);
				to[i++] = 0x80 + (unsigned char) (c & 0x3f);
			} else if (c >= 0x80) {
				if (i >= buffer_size-2) break;
				to[i++] = 0xC0 + (unsigned char) (c >> 6);
				to[i++] = 0x80 + (unsigned char) (c & 0x3f);
			} else {
				if (i >= buffer_size-1) break;
				to[i++] = (unsigned char) c;
			}
		}
		stream = stream->stream_continues;
	}
	to[i] = 0;
}

#line 607 "inweb/foundation-module/Chapter 2/Streams.w"
int Streams__open_from_locale_string(text_stream *stream, const char *C_string) {
	if (Locales__get(SHELL_LOCALE) == FILE_ENCODING_UTF8_STRF)
		return Streams__open_from_UTF8_string(stream, C_string);
	if (Locales__get(SHELL_LOCALE) == FILE_ENCODING_ISO_STRF)
		return Streams__open_from_ISO_string(stream, C_string);
	Errors__fatal("unknown command line locale");
	return FALSE;
}

#line 616 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__write_as_locale_string(char *C_string, text_stream *stream, int buffer_size) {
	if (Locales__get(SHELL_LOCALE) == FILE_ENCODING_UTF8_STRF)
		Streams__write_as_UTF8_string(C_string, stream, buffer_size);
	else if (Locales__get(SHELL_LOCALE) == FILE_ENCODING_ISO_STRF)
		Streams__write_as_ISO_string(C_string, stream, buffer_size);
	else Errors__fatal("unknown command line locale");
}

#line 624 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__write_locale_string(text_stream *stream, char *C_string) {
	if (Locales__get(SHELL_LOCALE) == FILE_ENCODING_UTF8_STRF)
		Streams__write_UTF8_string(stream, C_string);
	else if (Locales__get(SHELL_LOCALE) == FILE_ENCODING_ISO_STRF)
		Streams__write_ISO_string(stream, C_string);
	else Errors__fatal("unknown command line locale");
}

#line 637 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__flush(text_stream *stream) {
	if (stream == NULL) return;
	if (stream->write_to_file) fflush(stream->write_to_file);
}

#line 645 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__close(text_stream *stream) {
	if (stream == NULL) internal_error("tried to close NULL stream");
	if (stream == &STDOUT_struct) internal_error("tried to close STDOUT stream");
	if (stream == &STDERR_struct) internal_error("tried to close STDERR stream");
	if (stream->chars_capacity == -1) internal_error("stream closed twice");
	if (stream->stream_continues) {
		Streams__close(stream->stream_continues);
		stream->stream_continues = NULL;
	}
	stream->chars_capacity = -1; 
	if (stream->write_to_file) 
{
#line 666 "inweb/foundation-module/Chapter 2/Streams.w"
	if ((ferror(stream->write_to_file)) || (fclose(stream->write_to_file) == EOF))
		Errors__fatal("The host computer reported an error trying to write a text file");
	if (stream != DL)
		LOGIF(TEXT_FILES, "Text file '%f' (%s): %d characters written\n",
			stream->file_written,
			(stream->stream_flags & FILE_ENCODING_UTF8_STRF)?"UTF8":"ISO",
			stream->chars_written);
	stream->write_to_file = NULL;

}
#line 655 "inweb/foundation-module/Chapter 2/Streams.w"
;
	if (stream->write_to_memory) 
{
#line 685 "inweb/foundation-module/Chapter 2/Streams.w"
	if ((stream->stream_flags) & MALLOCED_STRF) {
		inchar32_t *mem = stream->write_to_memory;
		stream->write_to_memory = NULL;
		Memory__I7_free(mem, STREAM_MREASON, stream->chars_capacity*((int) sizeof(inchar32_t)));
		stream = NULL;
	}

}
#line 656 "inweb/foundation-module/Chapter 2/Streams.w"
;
}

#line 696 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__putc(inchar32_t c, text_stream *stream) {
	if (stream == NULL) return;
	text_stream *first_stream = stream;
	if (c != '\n') 
{
#line 770 "inweb/foundation-module/Chapter 2/Streams.w"
	if (first_stream->stream_flags & INDENT_PENDING_STRF) {
		first_stream->stream_flags -= INDENT_PENDING_STRF;
		int L = (first_stream->stream_flags & INDENTATION_MASK_STRF)/INDENTATION_BASE_STRF;
		for (int i=0; i<L; i++) {
			Streams__putc(' ', first_stream); Streams__putc(' ', first_stream);
			Streams__putc(' ', first_stream); Streams__putc(' ', first_stream);
		}
	}

}
#line 699 "inweb/foundation-module/Chapter 2/Streams.w"
;
	if (stream->stream_flags & READ_ONLY_STRF) internal_error("modifying read-only stream");
	if ((stream->stream_flags) & USES_XML_ESCAPES_STRF) {
		switch(c) {
			case NEWLINE_IN_STRING: Streams__literal(stream, "<br>"); return;
			case '&': Streams__literal(stream, "&amp;"); return;
			case '<': Streams__literal(stream, "&lt;"); return;
			case '>': Streams__literal(stream, "&gt;"); return;
		}
	}
	while (stream->stream_continues) stream = stream->stream_continues;
	
{
#line 797 "inweb/foundation-module/Chapter 2/Streams.w"
	if (stream->chars_written + SPACE_AT_END_OF_STREAM >= stream->chars_capacity) {
		if (stream->write_to_file) return; 
		if (stream->write_to_memory) {
			int offset = (32 + 2*(stream->chars_capacity))*((int) sizeof(inchar32_t));
			int needed = offset + ((int) sizeof(text_stream)) + 32;
			void *further_allocation = Memory__malloc(needed, STREAM_MREASON);
			if (further_allocation == NULL) Errors__fatal("Out of memory");
			text_stream *continuation = (text_stream *) (further_allocation + offset);
			Streams__initialise(continuation, FOR_CO_STRF);
			continuation->write_to_memory = further_allocation;
			continuation->chars_capacity = 2*stream->chars_capacity;
			(continuation->write_to_memory)[0] = 0;
			stream->stream_continues = continuation;
			stream = continuation;
		}
	}

}
#line 710 "inweb/foundation-module/Chapter 2/Streams.w"
;
	if (stream->write_to_file) {
		if (stream->stream_flags & FILE_ENCODING_UTF8_STRF)
			
{
#line 753 "inweb/foundation-module/Chapter 2/Streams.w"
	if (c >= 0x200000) { 
		fputc('?', stream->write_to_file);
	} else if (c >= 0x10000) {
		fputc(0xF0 + (c >> 18), stream->write_to_file);
		fputc(0x80 + ((c >> 12) & 0x3f), stream->write_to_file);
		fputc(0x80 + ((c >> 6) & 0x3f), stream->write_to_file);
		fputc(0x80 + (c & 0x3f), stream->write_to_file);
	} else if (c >= 0x800) {
		fputc(0xE0 + (c >> 12), stream->write_to_file);
		fputc(0x80 + ((c >> 6) & 0x3f), stream->write_to_file);
		fputc(0x80 + (c & 0x3f), stream->write_to_file);
	} else if (c >= 0x80) {
		fputc(0xC0 + (c >> 6), stream->write_to_file);
		fputc(0x80 + (c & 0x3f), stream->write_to_file);
	} else fputc((int) c, stream->write_to_file);

}
#line 713 "inweb/foundation-module/Chapter 2/Streams.w"

		else if (stream->stream_flags & FILE_ENCODING_ISO_STRF) {
		 	if (c >= 0x100) c = '?';
			fputc((int) c, stream->write_to_file);
		} else internal_error("stream has unknown text encoding");
		if (stream->stream_flags & ECHO_BYTES_STRF) {
			fputc(' ', stream->write_to_file);
			fputc('0'+(c/100), stream->write_to_file);
			fputc('0'+(c%100)/10, stream->write_to_file);
			fputc('0'+(c%10), stream->write_to_file);
			if (stream->stream_flags & FILE_ENCODING_UTF8_STRF)
				fputc('u', stream->write_to_file);
			if (stream->stream_flags & FILE_ENCODING_ISO_STRF)
				fputc('i', stream->write_to_file);
			fputc(' ', stream->write_to_file);
		}
	} else if (stream->write_to_memory) {
		if ((c >= 0x0300) && (c <= 0x036F) && (stream->chars_written > 0)) {
			unsigned int newc = (unsigned int) Characters__combine_accent(
				c, (stream->write_to_memory)[stream->chars_written - 1]);
			if (newc) {
				c = newc;
				stream->chars_written--;
			}
		}
		(stream->write_to_memory)[stream->chars_written] = c;
	}
	if (c == '\n') first_stream->stream_flags |= INDENT_PENDING_STRF;
	stream->chars_written++;
}

#line 744 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__putci(int c_int, text_stream *stream) {
	inchar32_t c;
	if (c_int >= 0) c = (inchar32_t) c_int; else c = (inchar32_t) (c_int + 256);
	Streams__putc(c, stream);
}

#line 817 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__literal(text_stream *stream, char *p) {
	if (stream == NULL) return;
	int i, x = ((stream->stream_flags) & USES_XML_ESCAPES_STRF);
	if (x) stream->stream_flags -= USES_XML_ESCAPES_STRF;
	for (i=0; p[i]; i++) Streams__putci(p[i], stream);
	if (x) stream->stream_flags += USES_XML_ESCAPES_STRF;
}

#line 831 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__indent(text_stream *stream) {
	if (stream == NULL) return;
	stream->stream_flags += INDENTATION_BASE_STRF;
}

#line 836 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__outdent(text_stream *stream) {
	if (stream == NULL) return;
	if ((stream->stream_flags & INDENTATION_MASK_STRF) == 0) {
		if (Errors__have_occurred() == FALSE) internal_error("stream indentation negative");
		return;
	}
	stream->stream_flags -= INDENTATION_BASE_STRF;
}

#line 845 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__set_indentation(text_stream *stream, int N) {
	if (stream == NULL) return;
	int B = stream->stream_flags & INDENTATION_MASK_STRF;
	stream->stream_flags -= B;
	stream->stream_flags += N*INDENTATION_BASE_STRF;
}

#line 852 "inweb/foundation-module/Chapter 2/Streams.w"
int Streams__get_indentation(text_stream *stream) {
	if (stream == NULL) return 0;
	return (stream->stream_flags & INDENTATION_MASK_STRF)/INDENTATION_BASE_STRF;
}

#line 864 "inweb/foundation-module/Chapter 2/Streams.w"
int Streams__get_position(text_stream *stream) {
	int t = 0;
	while (stream) {
		t += stream->chars_written;
		stream = stream->stream_continues;
	}
	return t;
}

#line 878 "inweb/foundation-module/Chapter 2/Streams.w"
int Streams__latest(text_stream *stream) {
	if (stream == NULL) return 0;
	if (stream->write_to_file) internal_error("stream_latest on file stream");
	while ((stream->stream_continues) && (stream->stream_continues->chars_written > 0))
		stream = stream->stream_continues;
	if (stream->write_to_memory) {
		if (stream->chars_written > 0)
			return (int) ((stream->write_to_memory)[stream->chars_written - 1]);
	}
	return 0;
}

#line 894 "inweb/foundation-module/Chapter 2/Streams.w"
inchar32_t Streams__get_char_at_index(text_stream *stream, int position) {
	if (stream == NULL) internal_error("examining null stream");
	if (stream->write_to_file) internal_error("examining file stream");
	while (position >= stream->chars_written) {
		position = position - stream->chars_written;
		stream = stream->stream_continues;
		if (stream == NULL) return 0;
	}
	if (stream->write_to_memory == NULL) return 0;
	return (stream->write_to_memory)[position];
}

#line 906 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__put_char_at_index(text_stream *stream, int position, inchar32_t C) {
	if (stream == NULL) internal_error("modifying null stream");
	if (stream->write_to_file) internal_error("modifying file stream");
	if (stream->stream_flags & READ_ONLY_STRF) internal_error("modifying read-only stream");
	while (position >= stream->chars_written) {
		position = position - stream->chars_written;
		stream = stream->stream_continues;
		if (stream == NULL) internal_error("overrun memory stream");
	}
	(stream->write_to_memory)[position] = C;
	if (C == 0) {
		stream->chars_written = position;
		if (stream->stream_continues) {
			Streams__close(stream->stream_continues);
			stream->stream_continues = NULL;
		}
	}
}

#line 932 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__set_position(text_stream *stream, int position) {
	if (stream == NULL) return;
	if (position < 0) position = 0; 
	if (stream->write_to_file) internal_error("stream_set_position on file stream");
	if (stream->stream_flags & READ_ONLY_STRF) internal_error("modifying read-only stream");
	if (stream->write_to_memory) {
		while (position > stream->chars_written) {
			position = position - stream->chars_written;
			stream = stream->stream_continues;
			if (stream == NULL) internal_error("can't set position forwards");
		}
		stream->chars_written = position;
		(stream->write_to_memory)[stream->chars_written] = 0;
		if (stream->stream_continues) {
			Streams__close(stream->stream_continues);
			stream->stream_continues = NULL;
		}
	}
}

#line 956 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__copy(text_stream *to, text_stream *from) {
	if ((from == NULL) || (to == NULL)) return;
	if (from == to) internal_error("tried to copy a stream to itself");
	if (from->write_to_file) internal_error("stream_copy from file stream");
	if (from->write_to_memory) {
		for (int i=0; i<from->chars_written; i++) {
			inchar32_t c = (from->write_to_memory)[i];
			Streams__putc(c, to);
		}
		if (from->stream_continues) Streams__copy(to, from->stream_continues);
	}
}

#line 973 "inweb/foundation-module/Chapter 2/Streams.w"
void Streams__writer(OUTPUT_STREAM, char *format_string, void *vS) {
	text_stream *S = (text_stream *) vS;
	Streams__copy(OUT, S);
}

#line 37 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
int escapes_registered = FALSE;
int escapes_category[2][128]; 
void *the_escapes[2][128]; 

#line 51 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
void Writers__log_escape_usage(void) {
	for (int cat = 0; cat < 2; cat++) {
		char *alphanum = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
		LOG("Vacant escapes: %s: ", (cat == 0)?"%":"$");
		for (int i=0; alphanum[i]; i++)
			if (escapes_category[cat][(int) alphanum[i]] == VACANT_ECAT)
				LOG("%c", alphanum[i]);
			else
				LOG(".");
		LOG("\n");
	}
}

#line 67 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
void Writers__register_writer(int esc, void (*f)(text_stream *, char *, void *)) {
	Writers__register_writer_p(0, esc, (void *) f, POINTER_ECAT);
}
void Writers__register_logger(int esc, void (*f)(text_stream *, void *)) {
	Writers__register_writer_p(1, esc, (void *) f, POINTER_ECAT);
}
void Writers__register_writer_I(int esc, void (*f)(text_stream *, char *, int)) {
	Writers__register_writer_p(0, esc, (void *) f, INTSIZED_ECAT);
}
void Writers__register_logger_I(int esc, void (*f)(text_stream *, int)) {
	Writers__register_writer_p(1, esc, (void *) f, INTSIZED_ECAT);
}

#line 87 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
void Writers__register_writer_p(int set, int esc, void *f, int cat) {
	if (escapes_registered == FALSE) 
{
#line 108 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
	escapes_registered = TRUE;
	for (int e=0; e<2; e++)
		for (int i=0; i<128; i++) {
			the_escapes[e][i] = NULL; escapes_category[e][i] = VACANT_ECAT;
		}
	escapes_category[0]['c'] = DIRECT_ECAT;
	escapes_category[0]['d'] = DIRECT_ECAT;
	escapes_category[0]['g'] = DIRECT_ECAT;
	escapes_category[0]['i'] = DIRECT_ECAT;
	escapes_category[0]['s'] = DIRECT_ECAT;
	escapes_category[0]['w'] = DIRECT_ECAT;
	escapes_category[0]['x'] = DIRECT_ECAT;
	escapes_category[0]['%'] = DIRECT_ECAT;
	escapes_category[0]['$'] = DIRECT_ECAT;
	escapes_category[1]['%'] = DIRECT_ECAT;
	escapes_category[1]['$'] = DIRECT_ECAT;

}
#line 88 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
;
	if ((esc < 0) || (esc >= 128) ||
		((Characters__isalpha((inchar32_t) esc) == FALSE) &&
			(Characters__isdigit((inchar32_t) esc) == FALSE)))
		internal_error("nonalphabetic escape");
	if (escapes_category[set][esc] != VACANT_ECAT) {
		WRITE_TO(STDERR, "Clashing escape is %s%c\n", (set == 0)?"%":"$", esc);
		internal_error("clash of escapes");
	}
	escapes_category[set][esc] = cat;
	the_escapes[set][esc] = f;
}

#line 130 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
void Writers__printf(text_stream *stream, char *fmt, ...) {
	va_list ap; 
	char *p;
	if (stream == NULL) return;
	va_start(ap, fmt); 
	for (p = fmt; *p; p++) {
		switch (*p) {
			case '%': {
				int set = 0; 
{
#line 163 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
	char format_string[8];
	int esc_number = ' ';
	int i = 0;
	format_string[i++] = *(p++);
	while (*p) {
		format_string[i++] = *p;
		if ((islower(*p)) || (isupper(*p)) || ((set == 1) && (isdigit(*p))) ||
			(*p == '%')) esc_number = (int) *p;
		p++;
		if ((esc_number != ' ') || (i==6)) break;
	}
	format_string[i] = 0; p--;
	if ((esc_number<0) || (esc_number > 255)) esc_number = 0;
	switch (escapes_category[set][esc_number]) {
		case POINTER_ECAT: {
			if (set == 0) {
				writer_function f = (writer_function) the_escapes[0][esc_number];
				void *q = va_arg(ap, void *);
				(*f)(stream, format_string+1, q);
			} else {
				log_function f = (log_function) the_escapes[1][esc_number];
				void *q = va_arg(ap, void *);
				(*f)(stream, q);
			}
			break;
		}
		case INTSIZED_ECAT: {
			if (set == 0) {
				writer_function_I f = (writer_function_I) the_escapes[0][esc_number];
				int N = va_arg(ap, int);
				(*f)(stream, format_string+1, N);
			} else {
				log_function_I f = (log_function_I) the_escapes[1][esc_number];
				int N = va_arg(ap, int);
				(*f)(stream, N);
			}
			break;
		}
		case WORDING_ECAT: {
			#ifdef WORDS_MODULE
			if (set == 0) {
				writer_function_W f = (writer_function_W) the_escapes[0][esc_number];
				wording W = va_arg(ap, wording);
				(*f)(stream, format_string+1, W);
			} else {
				log_function_W f = (log_function_W) the_escapes[1][esc_number];
				wording W = va_arg(ap, wording);
				(*f)(stream, W);
			}
			#endif
			break;
		}
		case DIRECT_ECAT: 
{
#line 237 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
	#pragma clang diagnostic push
	#pragma clang diagnostic ignored "-Wformat-nonliteral"
	switch (esc_number) {
		case 'c': { 
			int ival = va_arg(ap, int);
			Streams__putci(ival, stream);
			break;
		}
		case 'd': case 'i': case 'x': {
			int ival = va_arg(ap, int);
			char temp[256];
			if (snprintf(temp, 255, format_string, ival) >= 255) strcpy(temp, "?");
			for (int j = 0; temp[j]; j++) Streams__putci(temp[j], stream);
			break;
		}
		case 'g': {
			double dval = va_arg(ap, double);
			char temp[256];
			if (snprintf(temp, 255, format_string, dval) >= 255) strcpy(temp, "?");
			for (int j = 0; temp[j]; j++) Streams__putci(temp[j], stream);
			break;
		}
		case 's':
			for (char *sval = va_arg(ap, char *); *sval; sval++) Streams__putci(*sval, stream);
			break;
		case 'w': {
			inchar32_t *W = (inchar32_t *) va_arg(ap, inchar32_t *);
			for (int j = 0; W[j]; j++) Streams__putc(W[j], stream);
			break;
		}
		case '%': Streams__putc('%', stream); break;
		case '$': Streams__putc('$', stream); break;
	}
	#pragma clang diagnostic pop

}
#line 215 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
; break;
		case VACANT_ECAT:
			WRITE_TO(STDERR, "*** Bad WRITE escape: <%s> ***\n", format_string);
			internal_error("Unknown string escape");
			break;
	}

}
#line 138 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
;
				break;
			}
			case '$': {
				int set = 1;
				if ((stream->stream_flags) & USES_LOG_ESCAPES_STRF)
					
{
#line 163 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
	char format_string[8];
	int esc_number = ' ';
	int i = 0;
	format_string[i++] = *(p++);
	while (*p) {
		format_string[i++] = *p;
		if ((islower(*p)) || (isupper(*p)) || ((set == 1) && (isdigit(*p))) ||
			(*p == '%')) esc_number = (int) *p;
		p++;
		if ((esc_number != ' ') || (i==6)) break;
	}
	format_string[i] = 0; p--;
	if ((esc_number<0) || (esc_number > 255)) esc_number = 0;
	switch (escapes_category[set][esc_number]) {
		case POINTER_ECAT: {
			if (set == 0) {
				writer_function f = (writer_function) the_escapes[0][esc_number];
				void *q = va_arg(ap, void *);
				(*f)(stream, format_string+1, q);
			} else {
				log_function f = (log_function) the_escapes[1][esc_number];
				void *q = va_arg(ap, void *);
				(*f)(stream, q);
			}
			break;
		}
		case INTSIZED_ECAT: {
			if (set == 0) {
				writer_function_I f = (writer_function_I) the_escapes[0][esc_number];
				int N = va_arg(ap, int);
				(*f)(stream, format_string+1, N);
			} else {
				log_function_I f = (log_function_I) the_escapes[1][esc_number];
				int N = va_arg(ap, int);
				(*f)(stream, N);
			}
			break;
		}
		case WORDING_ECAT: {
			#ifdef WORDS_MODULE
			if (set == 0) {
				writer_function_W f = (writer_function_W) the_escapes[0][esc_number];
				wording W = va_arg(ap, wording);
				(*f)(stream, format_string+1, W);
			} else {
				log_function_W f = (log_function_W) the_escapes[1][esc_number];
				wording W = va_arg(ap, wording);
				(*f)(stream, W);
			}
			#endif
			break;
		}
		case DIRECT_ECAT: 
{
#line 237 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
	#pragma clang diagnostic push
	#pragma clang diagnostic ignored "-Wformat-nonliteral"
	switch (esc_number) {
		case 'c': { 
			int ival = va_arg(ap, int);
			Streams__putci(ival, stream);
			break;
		}
		case 'd': case 'i': case 'x': {
			int ival = va_arg(ap, int);
			char temp[256];
			if (snprintf(temp, 255, format_string, ival) >= 255) strcpy(temp, "?");
			for (int j = 0; temp[j]; j++) Streams__putci(temp[j], stream);
			break;
		}
		case 'g': {
			double dval = va_arg(ap, double);
			char temp[256];
			if (snprintf(temp, 255, format_string, dval) >= 255) strcpy(temp, "?");
			for (int j = 0; temp[j]; j++) Streams__putci(temp[j], stream);
			break;
		}
		case 's':
			for (char *sval = va_arg(ap, char *); *sval; sval++) Streams__putci(*sval, stream);
			break;
		case 'w': {
			inchar32_t *W = (inchar32_t *) va_arg(ap, inchar32_t *);
			for (int j = 0; W[j]; j++) Streams__putc(W[j], stream);
			break;
		}
		case '%': Streams__putc('%', stream); break;
		case '$': Streams__putc('$', stream); break;
	}
	#pragma clang diagnostic pop

}
#line 215 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
; break;
		case VACANT_ECAT:
			WRITE_TO(STDERR, "*** Bad WRITE escape: <%s> ***\n", format_string);
			internal_error("Unknown string escape");
			break;
	}

}
#line 144 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"

				else Streams__putc('$', stream);
				break;
			}
			case '"':
				if (stream->stream_flags & USES_I6_ESCAPES_STRF)
					Streams__putc('~', stream);
				else Streams__putci(*p, stream);
				break;
			case '\n':
				Streams__putci(*p, stream);
				break;
			default: Streams__putci(*p, stream); break;
		}
	}
	va_end(ap); 
}

#line 30 "inweb/foundation-module/Chapter 2/Methods.w"
method_set *Methods__new_set(void) {
	method_set *S = CREATE(method_set);
	S->first_method = NULL;
	return S;
}

#line 73 "inweb/foundation-module/Chapter 2/Methods.w"
void Methods__add(method_set *S, int ID, void *function) {
	method *M = CREATE(method);
	M->method_id = ID;
	M->method_function = function;
	M->next_method = NULL;

	if (S->first_method == NULL) S->first_method = M;
	else {
		method *existing = S->first_method;
		while ((existing) && (existing->next_method)) existing = existing->next_method;
		existing->next_method = M;
	}
}

#line 87 "inweb/foundation-module/Chapter 2/Methods.w"
int Methods__provided(method_set *S, int ID) {
	if (S == NULL) return FALSE;
	for (method *M = S->first_method; M; M = M->next_method)
		if (M->method_id == ID)
			return TRUE;
	return FALSE;
}

#line 29 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
linked_list *LinkedLists__new(void) {
	linked_list *ll = CREATE(linked_list);
	LinkedLists__empty(ll);
	return ll;
}

#line 35 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
void LinkedLists__empty(linked_list *ll) {
	ll->linked_list_length = 0;
	ll->early_items_used = 0;
	ll->first_list_item = NULL;
	ll->last_list_item = NULL;
}

#line 46 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
void LinkedLists__add(linked_list *L, void *P, int to_end) {
	if (L == NULL) internal_error("null list");
	linked_list_item *item = NULL;
	if (L->early_items_used < NO_LL_EARLY_ITEMS)
		item = &(L->early_items[L->early_items_used++]);
	else
		item = CREATE(linked_list_item);
	item->item_contents = P;
	if (to_end) {
		item->next_list_item = NULL;
		if (L->last_list_item == NULL) {
			L->first_list_item = item;
			L->last_list_item = item;
		} else {
			L->last_list_item->next_list_item = item;
			L->last_list_item = item;
		}
	} else {
		item->next_list_item = L->first_list_item;
		L->first_list_item = item;
		if (L->last_list_item == NULL) L->last_list_item = item;
	}
	L->linked_list_length++;
}

#line 74 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
void *LinkedLists__remove_from_front(linked_list *L) {
	if (L == NULL) internal_error("null list");
	linked_list_item *front = L->first_list_item;
	if (front == NULL) internal_error("empty list can't have item 0 removed");
	L->first_list_item = front->next_list_item;
	if (L->first_list_item == NULL) L->last_list_item = NULL;
	L->linked_list_length--;
	return front->item_contents;
}

#line 87 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
void *LinkedLists__delete(int N, linked_list *L) {
	if (L == NULL) internal_error("null list");
	if ((N < 0) || (N >= L->linked_list_length)) internal_error("index not valid");
	if (N == 0) return LinkedLists__remove_from_front(L);

	for (linked_list_item *item = L->first_list_item; item; item = item->next_list_item) {
		N--;
		if (N == 0) {
			if (L->last_list_item == item->next_list_item) L->last_list_item = item;
			void *contents_deleted = item->next_list_item->item_contents;
			item->next_list_item = item->next_list_item->next_list_item;
			L->linked_list_length--;
			return contents_deleted;
		}
	}

	internal_error("index not found");
	return NULL;
}

#line 111 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
void LinkedLists__insert(linked_list *L, int N, void *P) {
	if (N <= 0) LinkedLists__add(L, P, FALSE);
	else {
		linked_list_item *prev = NULL;
		for (linked_list_item *I = L->first_list_item; I; I = I->next_list_item) {
			if (N-- == 0) break;
			prev = I;
		}
		if (prev == NULL) LinkedLists__add(L, P, FALSE);
		else {
			linked_list_item *item = NULL;
			if (L->early_items_used < NO_LL_EARLY_ITEMS)
				item = &(L->early_items[L->early_items_used++]);
			else
				item = CREATE(linked_list_item);
			item->item_contents = P;

			linked_list_item *subs = prev->next_list_item;
			prev->next_list_item = item;
			item->next_list_item = subs;
			L->linked_list_length++;
		}
	}
}

#line 139 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
int LinkedLists__len(linked_list *L) {
	return L?(L->linked_list_length):0;
}
linked_list_item *LinkedLists__first(linked_list *L) {
	return L?(L->first_list_item):NULL;
}
void *LinkedLists__entry(int N, linked_list *L) {
	if ((N < 0) || (L == NULL) || (N >= L->linked_list_length)) return NULL;
	for (linked_list_item *I = L->first_list_item; I; I = I->next_list_item)
		if (N-- == 0)
			return I->item_contents;
	return NULL;
}
void LinkedLists__set_entry(int N, linked_list *L, void *P) {
	if ((N < 0) || (L == NULL) || (N >= L->linked_list_length)) return;
	for (linked_list_item *I = L->first_list_item; I; I = I->next_list_item)
		if (N-- == 0) {
			I->item_contents = P; return;
		}
}
linked_list_item *LinkedLists__last(linked_list *L) {
	return L?(L->last_list_item):NULL;
}
linked_list_item *LinkedLists__next(linked_list_item *I) {
	return I?(I->next_list_item):NULL;
}
void *LinkedLists__content(linked_list_item *I) {
	return I?(I->item_contents):NULL;
}

#line 32 "inweb/foundation-module/Chapter 2/Dictionaries.w"
dictionary *Dictionaries__new(int S, int textual) {
	if (S < 2) internal_error("dictionary too small");
	dictionary *D = CREATE(dictionary);
	D->textual = textual;
	D->hash_table_size = S;
	D->no_entries = 0;
	D->hash_table = Memory__calloc(S, sizeof(dict_entry), DICTIONARY_MREASON);
	for (int i=0; i<S; i++) {
		D->hash_table[i].vacant = TRUE;
		D->hash_table[i].value = NULL;
		D->hash_table[i].next_in_entry = NULL;
	}
	return D;
}

#line 50 "inweb/foundation-module/Chapter 2/Dictionaries.w"
void Dictionaries__log(OUTPUT_STREAM, dictionary *D) {
	WRITE("Dictionary:\n"); INDENT;
	for (int i=0; i<D->hash_table_size; i++) {
		WRITE("Slot %02d:", i);
		for (dict_entry *E = &(D->hash_table[i]); E; E = E->next_in_entry)
			if (E->vacant) WRITE(" vacant");
			else if (D->textual) WRITE(" %S='%S'", E->key, E->value);
			else WRITE(" %S=<binary>", E->key);
		WRITE("\n");
	}
	OUTDENT;
}

#line 70 "inweb/foundation-module/Chapter 2/Dictionaries.w"
int Dictionaries__hash(text_stream *K, int N) {
	unsigned int hash = 0;
	LOOP_THROUGH_TEXT(P, K)
		hash = 16339*hash + ((unsigned int) Str__get(P));
	return (int) (hash % ((unsigned int) N));
}

#line 84 "inweb/foundation-module/Chapter 2/Dictionaries.w"
dict_entry *Dictionaries__find(dictionary *D, text_stream *K) {
	return Dictionaries__find_p(D, K, 0);
}
dict_entry *Dictionaries__create(dictionary *D, text_stream *K) {
	return Dictionaries__find_p(D, K, 1);
}
void Dictionaries__destroy(dictionary *D, text_stream *K) {
	Dictionaries__find_p(D, K, -1);
}

#line 99 "inweb/foundation-module/Chapter 2/Dictionaries.w"
dict_entry *Dictionaries__find_literal(dictionary *D, inchar32_t *lit) {
	TEMPORARY_TEXT(K)
	WRITE_TO(K, "%w", lit);
	dict_entry *E = Dictionaries__find(D, K);
	DISCARD_TEXT(K)
	return E;
}
dict_entry *Dictionaries__create_literal(dictionary *D, inchar32_t *lit) {
	TEMPORARY_TEXT(K)
	WRITE_TO(K, "%w", lit);
	dict_entry *E = Dictionaries__create(D, K);
	DISCARD_TEXT(K)
	return E;
}
void Dictionaries__destroy_literal(dictionary *D, inchar32_t *lit) {
	TEMPORARY_TEXT(K)
	WRITE_TO(K, "%w", lit);
	Dictionaries__destroy(D, K);
	DISCARD_TEXT(K)
}

#line 124 "inweb/foundation-module/Chapter 2/Dictionaries.w"
dict_entry *Dictionaries__find_p(dictionary *D, text_stream *K, int change) {
	if (D == NULL) 
{
#line 133 "inweb/foundation-module/Chapter 2/Dictionaries.w"
	if (change == 0) return NULL;
	internal_error("tried to create or destroy in a null dictionary");

}
#line 125 "inweb/foundation-module/Chapter 2/Dictionaries.w"
;
	if (change == 1) 
{
#line 142 "inweb/foundation-module/Chapter 2/Dictionaries.w"
	if (D->no_entries > D->hash_table_size) {
		dictionary *D2 = Dictionaries__new(2*D->hash_table_size, D->textual);
		for (int i=0; i<D->hash_table_size; i++)
			for (dict_entry *E = &(D->hash_table[i]); E; E = E->next_in_entry)
				if (E->vacant == FALSE) {
					dict_entry *E2 = Dictionaries__find_p(D2, E->key, 1);
					E2->value = E->value;
				}
		Memory__I7_free(D->hash_table, DICTIONARY_MREASON,
			D->hash_table_size*((int) sizeof(dict_entry)));
		D->hash_table_size = D2->hash_table_size;
		D->hash_table = D2->hash_table;
	}

}
#line 126 "inweb/foundation-module/Chapter 2/Dictionaries.w"
;
	
{
#line 157 "inweb/foundation-module/Chapter 2/Dictionaries.w"
	dict_entry *last_E = NULL;
	for (dict_entry *E = &(D->hash_table[Dictionaries__hash(K, D->hash_table_size)]);
		E; E = E->next_in_entry) {
		last_E = E;
		if (E->vacant) {
			if (change == 1) { 
{
#line 182 "inweb/foundation-module/Chapter 2/Dictionaries.w"
	E->vacant = FALSE;
	if (D->textual) E->value = Str__new(); else E->value = NULL;
	E->key = Str__duplicate(K);
	D->no_entries++;

}
#line 162 "inweb/foundation-module/Chapter 2/Dictionaries.w"
; return E; }
		} else {
			if (Str__eq(K, E->key)) {
				if (change == -1) 
{
#line 192 "inweb/foundation-module/Chapter 2/Dictionaries.w"
	E->vacant = TRUE; D->no_entries--;
	if ((D->textual) && (E->value)) Str__dispose_of(E->value);
	E->value = NULL;

}
#line 165 "inweb/foundation-module/Chapter 2/Dictionaries.w"
;
				return E;
			}
		}
	}
	if (change == 1) {
		dict_entry *E = CREATE(dict_entry);
		
{
#line 182 "inweb/foundation-module/Chapter 2/Dictionaries.w"
	E->vacant = FALSE;
	if (D->textual) E->value = Str__new(); else E->value = NULL;
	E->key = Str__duplicate(K);
	D->no_entries++;

}
#line 172 "inweb/foundation-module/Chapter 2/Dictionaries.w"
;
		last_E->next_in_entry = E;
		return E;
	}
	return NULL;

}
#line 127 "inweb/foundation-module/Chapter 2/Dictionaries.w"
;
}

#line 201 "inweb/foundation-module/Chapter 2/Dictionaries.w"
void *Dictionaries__value_for_entry(dict_entry *de) {
	if (de) return de->value;
	return NULL;
}

#line 206 "inweb/foundation-module/Chapter 2/Dictionaries.w"
void *Dictionaries__read_value(dictionary *D, text_stream *key) {
	if (D == NULL) return NULL;
	if (D->textual) internal_error("textual dictionary accessed as pointy");
	dict_entry *E = Dictionaries__find(D, key);
	if (E == NULL) internal_error("read null dictionary entry");
	if (E->vacant) internal_error("read vacant dictionary entry");
	return E->value;
}
void *Dictionaries__read_value_literal(dictionary *D, inchar32_t *key) {
	if (D == NULL) return NULL;
	if (D->textual) internal_error("textual dictionary accessed as pointy");
	dict_entry *E = Dictionaries__find_literal(D, key);
	if (E == NULL) internal_error("read null dictionary entry");
	if (E->vacant) internal_error("read vacant dictionary entry");
	return E->value;
}

#line 223 "inweb/foundation-module/Chapter 2/Dictionaries.w"
void Dictionaries__write_value(dictionary *D, text_stream *key, void *val) {
	if (D == NULL) internal_error("wrote to null dictionary");
	if (D->textual) internal_error("textual dictionary accessed as pointy");
	dict_entry *E = Dictionaries__find(D, key);
	if (E == NULL) internal_error("wrote null dictionary entry");
	if (E->vacant) internal_error("wrote vacant dictionary entry");
	E->value = val;
}
void Dictionaries__write_value_literal(dictionary *D, inchar32_t *key, void *val) {
	if (D == NULL) internal_error("wrote to null dictionary");
	if (D->textual) internal_error("textual dictionary accessed as pointy");
	dict_entry *E = Dictionaries__find_literal(D, key);
	if (E == NULL) internal_error("wrote null dictionary entry");
	if (E->vacant) internal_error("wrote vacant dictionary entry");
	E->value = val;
}

#line 244 "inweb/foundation-module/Chapter 2/Dictionaries.w"
text_stream *Dictionaries__create_text(dictionary *D, text_stream *key) {
	if (D == NULL) internal_error("wrote to null dictionary");
	if (D->textual == FALSE) internal_error("pointy dictionary accessed as textual");
	dict_entry *E = Dictionaries__create(D, key);
	return (text_stream *) E->value;
}
text_stream *Dictionaries__create_text_literal(dictionary *D, inchar32_t *lit) {
	if (D == NULL) internal_error("wrote to null dictionary");
	if (D->textual == FALSE) internal_error("pointy dictionary accessed as textual");
	dict_entry *E = Dictionaries__create_literal(D, lit);
	return (text_stream *) E->value;
}

#line 261 "inweb/foundation-module/Chapter 2/Dictionaries.w"
text_stream *Dictionaries__get_text(dictionary *D, text_stream *key) {
	if (D == NULL) return NULL;
	if (D->textual == FALSE) internal_error("pointy dictionary accessed as textual");
	dict_entry *E = Dictionaries__find(D, key);
	if (E == NULL) return NULL;
	return (text_stream *) E->value;
}

#line 269 "inweb/foundation-module/Chapter 2/Dictionaries.w"
text_stream *Dictionaries__get_text_literal(dictionary *D, inchar32_t *lit) {
	if (D == NULL) return NULL;
	if (D->textual == FALSE) internal_error("pointy dictionary accessed as textual");
	dict_entry *E = Dictionaries__find_literal(D, lit);
	if (E == NULL) return NULL;
	return (text_stream *) E->value;
}

#line 282 "inweb/foundation-module/Chapter 2/Dictionaries.w"
void Dictionaries__dispose_of(dictionary *D) {
	if (D->textual)
		for (int i=0; i<D->hash_table_size; i++)
			for (dict_entry *E = &(D->hash_table[i]); E; E = E->next_in_entry)
				if (E->vacant == FALSE)
					Str__dispose_of(E->value);
	Memory__I7_free(D->hash_table, DICTIONARY_MREASON,
		D->hash_table_size*((int) sizeof(dict_entry)));
	D->hash_table = NULL;
}

#line 17 "inweb/foundation-module/Chapter 2/Trees.w"
heterogeneous_tree *Trees__new(tree_type *type) {
	heterogeneous_tree *T = CREATE(heterogeneous_tree);
	T->type = type;
	T->root = NULL;
	return T;
}

#line 38 "inweb/foundation-module/Chapter 2/Trees.w"
tree_node *Trees__new_node(heterogeneous_tree *T, tree_node_type *type, general_pointer wrapping) {
	if (T == NULL) internal_error("no tree");
	if (wrapping.run_time_type_code == -1)
		internal_error("no reference given");
	if (type->required_CLASS >= 0)
		if (wrapping.run_time_type_code != type->required_CLASS)
			internal_error("wrong reference type");

	tree_node *N = CREATE(tree_node);
	N->content = wrapping;
	N->owner = T;
	N->type = type;
	N->parent = NULL;
	N->child = NULL;
	N->next = NULL;
	return N;
}

#line 59 "inweb/foundation-module/Chapter 2/Trees.w"
tree_node *Trees__new_child(tree_node *of, tree_node_type *type, general_pointer wrapping) {
	tree_node *N = Trees__new_node(of->owner, type, wrapping);
	Trees__make_child(N, of);
	return N;
}

#line 78 "inweb/foundation-module/Chapter 2/Trees.w"
tree_type *Trees__new_type(text_stream *name, int (*verifier)(tree_node *)) {
	tree_type *T = CREATE(tree_type);
	T->name = Str__duplicate(name);
	T->verify_root = verifier;
	return T;
}

#line 96 "inweb/foundation-module/Chapter 2/Trees.w"
tree_node_type *Trees__new_node_type(text_stream *name, int req,
	int (*verifier)(tree_node *)) {
	tree_node_type *NT = CREATE(tree_node_type);
	NT->node_type_name = Str__duplicate(name);
	NT->required_CLASS = req;
	NT->verify_children = verifier;
	return NT;
}

#line 110 "inweb/foundation-module/Chapter 2/Trees.w"
void Trees__make_root(heterogeneous_tree *T, tree_node *N) {
	if (T == NULL) internal_error("no tree");
	if (N == NULL) internal_error("no node");
	N->owner = T;
	T->root = N;
	N->parent = NULL;
	N->next = NULL;
	if (T->type->verify_root)
		if ((*(T->type->verify_root))(N) == FALSE)
			internal_error("disallowed node as root");
}

#line 122 "inweb/foundation-module/Chapter 2/Trees.w"
void Trees__remove_root(heterogeneous_tree *T) {
	if (T == NULL) internal_error("no tree");
	T->root = NULL;
}

#line 130 "inweb/foundation-module/Chapter 2/Trees.w"
void Trees__make_child(tree_node *N, tree_node *of) {
	if (N == NULL) internal_error("no node");
	if (of == NULL) internal_error("no node");
	if (N == N->owner->root) Trees__remove_root(N->owner);
	N->owner = of->owner;
	N->parent = of;
	N->next = NULL;
	if (of->child == NULL)
		of->child = N;
	else
		for (tree_node *S = of->child; S; S = S->next)
			if (S->next == NULL) {
				S->next = N; break;
			}
	Trees__verify_children(of);
}

#line 147 "inweb/foundation-module/Chapter 2/Trees.w"
void Trees__make_eldest_child(tree_node *N, tree_node *of) {
	if (N == NULL) internal_error("no node");
	if (of == NULL) internal_error("no node");
	if (N == N->owner->root) Trees__remove_root(N->owner);
	N->owner = of->owner;
	N->parent = of;
	N->next = of->child;
	of->child = N;
	Trees__verify_children(of);
}

#line 158 "inweb/foundation-module/Chapter 2/Trees.w"
void Trees__make_sibling(tree_node *N, tree_node *of) {
	if (N == NULL) internal_error("no node");
	if (of == NULL) internal_error("no node");
	if (N == N->owner->root) Trees__remove_root(N->owner);
	if (of == of->owner->root)
		internal_error("nodes cannot be siblings of the root");
	N->owner = of->owner;
	N->parent = of->parent;
	N->next = of->next;
	of->next = N;
	if (of->parent)	Trees__verify_children(of->parent);
}

#line 175 "inweb/foundation-module/Chapter 2/Trees.w"
void Trees__remove(tree_node *N) {
	if (N == NULL) internal_error("no node");
	if (N == N->owner->root) { Trees__remove_root(N->owner); return; }
	tree_node *p = N->parent;
	if (N->parent->child == N)
		N->parent->child = N->next;
	else
		for (tree_node *S = N->parent->child; S; S = S->next)
			if (S->next == N)
				S->next = N->next;
	N->parent = NULL;
	N->next = NULL;
	if (p) Trees__verify_children(p);
}

#line 190 "inweb/foundation-module/Chapter 2/Trees.w"
int Trees__verify_children(tree_node *N) {
	if (N == NULL) internal_error("no node");
	if (N->type->verify_children)
		return (*(N->type->verify_children))(N);
	return TRUE;
}

#line 206 "inweb/foundation-module/Chapter 2/Trees.w"
void Trees__traverse_tree(heterogeneous_tree *T,
	int (*visitor)(tree_node *, void *, int L), void *state) {
	if (T == NULL) internal_error("no tree");
	Trees__traverse_from(T->root, visitor, state, 0);
}

#line 212 "inweb/foundation-module/Chapter 2/Trees.w"
void Trees__traverse_from(tree_node *N,
	int (*visitor)(tree_node *, void *, int L), void *state, int L) {
	if (N)
		if ((*visitor)(N, state, L))
			Trees__traverse(N->child, visitor, state, L+1);
}

#line 219 "inweb/foundation-module/Chapter 2/Trees.w"
void Trees__traverse(tree_node *N,
	int (*visitor)(tree_node *, void *, int L), void *state, int L) {
	for (tree_node *M = N; M; M = M->next)
		if ((*visitor)(M, state, L))
			Trees__traverse(M->child, visitor, state, L+1);
}

#line 229 "inweb/foundation-module/Chapter 2/Trees.w"
void Trees__prune_tree(heterogeneous_tree *T,
	int (*visitor)(tree_node *, void *), void *state) {
	if (T == NULL) internal_error("no tree");
	Trees__prune_from(T->root, visitor, state);
}

#line 235 "inweb/foundation-module/Chapter 2/Trees.w"
void Trees__prune_from(tree_node *N,
	int (*visitor)(tree_node *, void *), void *state) {
	if (N) {
		if ((*visitor)(N, state))
			Trees__remove(N);
		else
			Trees__prune(N->child, visitor, state);
	}
}

#line 245 "inweb/foundation-module/Chapter 2/Trees.w"
void Trees__prune(tree_node *N,
	int (*visitor)(tree_node *, void *), void *state) {
	for (tree_node *M = N, *next_M = N?(N->next):NULL; M; M = next_M, next_M = M?(M->next):NULL)
		if ((*visitor)(M, state))
			Trees__remove(M);
		else
			Trees__prune(M->child, visitor, state);
}

#line 10 "inweb/foundation-module/Chapter 3/Error Messages.w"
int (*errors_handler)(text_stream *, int) = NULL;
void (*internal_errors_handler)(void *, char *, char *, int) = NULL;

#line 13 "inweb/foundation-module/Chapter 3/Error Messages.w"
void Errors__set_handler(int (*f)(text_stream *, int)) {
	errors_handler = f;
}
void Errors__set_internal_handler(void (*f)(void *, char *, char *, int)) {
	internal_errors_handler = f;
}

#line 20 "inweb/foundation-module/Chapter 3/Error Messages.w"
int problem_count = 0;
int Errors__have_occurred(void) {
	if (problem_count > 0) return TRUE;
	return FALSE;
}

#line 26 "inweb/foundation-module/Chapter 3/Error Messages.w"
void Errors__issue(text_stream *message, int fatality) {
	STREAM_FLUSH(STDOUT);
	int rv = TRUE;
	if (errors_handler) rv = (*errors_handler)(message, fatality);
	if (rv) WRITE_TO(STDERR, "%S", message);
	STREAM_FLUSH(STDERR);
	if (fatality) Errors__die(); else problem_count++;
}

#line 43 "inweb/foundation-module/Chapter 3/Error Messages.w"
void Errors__fatal(char *message) {
	TEMPORARY_TEXT(ERM)
	WRITE_TO(ERM, "%s: fatal error: %s\n", PROGRAM_NAME, message);
	Errors__issue(ERM, TRUE);
	DISCARD_TEXT(ERM)
}

#line 50 "inweb/foundation-module/Chapter 3/Error Messages.w"
void Errors__fatal_with_C_string(char *message, char *parameter) {
	TEMPORARY_TEXT(ERM)
	WRITE_TO(ERM, "%s: fatal error: ", PROGRAM_NAME);
	WRITE_TO(ERM, message, parameter);
	WRITE_TO(ERM, "\n");
	Errors__issue(ERM, TRUE);
	DISCARD_TEXT(ERM)
}

#line 59 "inweb/foundation-module/Chapter 3/Error Messages.w"
void Errors__fatal_with_text(char *message, text_stream *parameter) {
	TEMPORARY_TEXT(ERM)
	WRITE_TO(ERM, "%s: fatal error: ", PROGRAM_NAME);
	WRITE_TO(ERM, message, parameter);
	WRITE_TO(ERM, "\n");
	Errors__issue(ERM, TRUE);
	DISCARD_TEXT(ERM)
}

#line 68 "inweb/foundation-module/Chapter 3/Error Messages.w"
void Errors__fatal_with_file(char *message, filename *F) {
	TEMPORARY_TEXT(ERM)
	WRITE_TO(ERM, "%s: fatal error: %s: %f\n", PROGRAM_NAME, message, F);
	Errors__issue(ERM, TRUE);
	DISCARD_TEXT(ERM)
}

#line 75 "inweb/foundation-module/Chapter 3/Error Messages.w"
void Errors__fatal_with_path(char *message, pathname *P) {
	TEMPORARY_TEXT(ERM)
	WRITE_TO(ERM, "%s: fatal error: %s: %p\n", PROGRAM_NAME, message, P);
	Errors__issue(ERM, TRUE);
	DISCARD_TEXT(ERM)
}

#line 90 "inweb/foundation-module/Chapter 3/Error Messages.w"
_Noreturn
void Errors__internal_error_handler(void *p, char *message, char *f, int lc) {
	if (internal_errors_handler)
		(*internal_errors_handler)(p, message, f, lc);
	else
		Errors__fatal_with_C_string("internal error (%s)", message);
	exit(1); 
}

#line 105 "inweb/foundation-module/Chapter 3/Error Messages.w"
int debugger_mode = FALSE;
void Errors__enter_debugger_mode(void) {
	debugger_mode = TRUE;
	printf("(Debugger mode enabled: will crash on fatal errors)\n");
}

#line 111 "inweb/foundation-module/Chapter 3/Error Messages.w"
void Errors__die(void) { 
	if (DL) STREAM_FLUSH(DL);
	if (debugger_mode) {
		WRITE_TO(STDERR, "(crashing intentionally to allow backtrace)\n");
		__builtin_trap(); 
	}
	
	exit(2);
}

#line 126 "inweb/foundation-module/Chapter 3/Error Messages.w"
void Errors__nowhere(char *message) {
	Errors__in_text_file(message, NULL);
}

#line 130 "inweb/foundation-module/Chapter 3/Error Messages.w"
void Errors__in_text_file(char *message, text_file_position *here) {
	if (here)
		Errors__at_position(message, here->text_file_filename, here->line_count);
	else
		Errors__at_position(message, NULL, 0);
}

#line 137 "inweb/foundation-module/Chapter 3/Error Messages.w"
void Errors__in_text_file_S(text_stream *message, text_file_position *here) {
	if (here)
		Errors__at_position_S(message, here->text_file_filename, here->line_count);
	else
		Errors__at_position_S(message, NULL, 0);
}

#line 147 "inweb/foundation-module/Chapter 3/Error Messages.w"
void Errors__at_position(char *message, filename *file, int line) {
	TEMPORARY_TEXT(ERM)
	WRITE_TO(ERM, "%s: ", PROGRAM_NAME);
	if (file) WRITE_TO(ERM, "%f, line %d: ", file, line);
	WRITE_TO(ERM, "%s\n", message);
	Errors__issue(ERM, FALSE);
	DISCARD_TEXT(ERM)
}

#line 156 "inweb/foundation-module/Chapter 3/Error Messages.w"
void Errors__at_position_S(text_stream *message, filename *file, int line) {
	TEMPORARY_TEXT(ERM)
	WRITE_TO(ERM, "%s: ", PROGRAM_NAME);
	if (file) WRITE_TO(ERM, "%f, line %d: ", file, line);
	WRITE_TO(ERM, "%S\n", message);
	Errors__issue(ERM, FALSE);
	DISCARD_TEXT(ERM)
}

#line 168 "inweb/foundation-module/Chapter 3/Error Messages.w"
void Errors__with_file(char *message, filename *F) {
	TEMPORARY_TEXT(ERM)
	WRITE_TO(ERM, "%s: %f: %s\n", PROGRAM_NAME, F, message);
	Errors__issue(ERM, FALSE);
	DISCARD_TEXT(ERM)
}

#line 175 "inweb/foundation-module/Chapter 3/Error Messages.w"
void Errors__with_text(char *message, text_stream *T) {
	TEMPORARY_TEXT(ERM)
	WRITE_TO(ERM, "%s: ", PROGRAM_NAME);
	WRITE_TO(ERM, message, T);
	WRITE_TO(ERM, "\n");
	Errors__issue(ERM, FALSE);
	DISCARD_TEXT(ERM)
}

#line 36 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
command_line_subcommand *current_subcommand = NULL, *empty_subcommand = NULL;

#line 38 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
command_line_subcommand *CommandLine__new_subcommand(int id, inchar32_t *name) {
	command_line_subcommand *sub = CREATE(command_line_subcommand);
	sub->subcommand_id = id;
	sub->command_name = Str__new_from_wide_string(name);
	sub->heading = NULL;
	sub->cls_dictionary = Dictionaries__new(32, FALSE);
	sub->cls_list = NEW_LINKED_LIST(command_line_switch);
	return sub;
}

#line 48 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
command_line_subcommand *CommandLine__get_empty_subcommand(void) {
	if (empty_subcommand == NULL)
		empty_subcommand = CommandLine__new_subcommand(NO_COMMAND_CLSUB, NULL);
	return empty_subcommand;
}

#line 54 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void CommandLine__begin_subcommand(int id, inchar32_t *name) {
	if ((current_subcommand) &&
		(current_subcommand != CommandLine__get_empty_subcommand()))
		internal_error("must finish declaring one subcommand before starting another");
	current_subcommand = CommandLine__new_subcommand(id, name);
}

#line 61 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
command_line_subcommand *CommandLine__current_subcommand(void) {
	if (current_subcommand == NULL)
		current_subcommand = CommandLine__get_empty_subcommand();
	return current_subcommand;
}

#line 67 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void CommandLine__declare_heading(inchar32_t *heading_text_literal) {
	command_line_subcommand *cls = CommandLine__current_subcommand();
	cls->heading = Str__new_from_wide_string(heading_text_literal);
}

#line 72 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void CommandLine__add_to_current_subcommand(command_line_switch *cls) {
	command_line_subcommand *sub = CommandLine__current_subcommand();
	Dictionaries__create(sub->cls_dictionary, cls->switch_name);
	Dictionaries__write_value(sub->cls_dictionary, cls->switch_name, cls);
	ADD_TO_LINKED_LIST(cls, command_line_subcommand, sub->cls_list);
}

#line 79 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
command_line_switch *CommandLine__find_cls(command_line_subcommand *context,
	text_stream *opt) {
	if (context == NULL) context = CommandLine__get_empty_subcommand();
	if (Dictionaries__find(context->cls_dictionary, opt) == NULL) return NULL;
	return Dictionaries__read_value(context->cls_dictionary, opt);
}

#line 86 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void CommandLine__end_subcommand(void) {
	CommandLine__end_group();
	current_subcommand = CommandLine__get_empty_subcommand();
}

#line 126 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
int current_switch_group = -1;
text_stream *switch_group_names[NO_DEFINED_CLSG_VALUES+1];
void CommandLine__begin_group(int id, text_stream *name) {
	if (current_switch_group == -1)
		for (int i=0; i<=NO_DEFINED_CLSG_VALUES; i++) switch_group_names[i] = NULL;
	current_switch_group = id;
	switch_group_names[id] = name;
}
void CommandLine__resume_group(int id) {
	if (current_switch_group == -1)
		for (int i=0; i<=NO_DEFINED_CLSG_VALUES; i++) switch_group_names[i] = NULL;
	current_switch_group = id;
}
void CommandLine__end_group(void) {
	if (current_switch_group == -1)
		for (int i=0; i<=NO_DEFINED_CLSG_VALUES; i++) switch_group_names[i] = NULL;
	current_switch_group = NO_CLSG;
}
command_line_switch *CommandLine__declare_switch(int id,
	inchar32_t *name_literal, int val, inchar32_t *help_literal) {
	return CommandLine__declare_switch_p(id,
		Str__new_from_wide_string(name_literal), val,
		Str__new_from_wide_string(help_literal));
}
command_line_switch *CommandLine__declare_switch_p(int id,
	text_stream *name, int val, text_stream *help_literal) {
	if (current_switch_group == -1) {
		current_switch_group = NO_CLSG;
		for (int i=0; i<=NO_DEFINED_CLSG_VALUES; i++) switch_group_names[i] = NULL;
	}
	command_line_switch *cls = CREATE(command_line_switch);
	cls->switch_name = name;
	
{
#line 175 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
	cls->switch_sort_name = Str__duplicate(name);
	if (Str__begins_with_wide_string(name, U"no-")) {
		Str__delete_n_characters(cls->switch_sort_name, 3);
		WRITE_TO(cls->switch_sort_name, "_");
	}

}
#line 158 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
;
	cls->switch_id = id;
	cls->valency = val;
	cls->help_text = help_literal;
	cls->form = ACTION_CLSF;
	cls->active_by_default = FALSE;
	cls->negates = NULL;
	cls->switch_group = current_switch_group;
	CommandLine__add_to_current_subcommand(cls);
	return cls;
}

#line 185 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
command_line_switch *CommandLine__declare_boolean_switch(int id,
	inchar32_t *name_literal, int val, inchar32_t *help_literal, int active) {
	command_line_switch *cls =
		CommandLine__declare_switch(id, name_literal, val, help_literal);
	text_stream *neg = Str__new();
	WRITE_TO(neg, "no-%w", name_literal);
	text_stream *neg_help = Str__new();
	WRITE_TO(neg_help, "don't %w", help_literal);
	command_line_switch *negated =
		CommandLine__declare_switch_p(id, neg, val, neg_help);

	cls->form = BOOLEAN_ON_CLSF;
	negated->form = BOOLEAN_OFF_CLSF;
	negated->negates = cls;

	if (active) cls->active_by_default = TRUE; else negated->active_by_default = TRUE;
	return cls;
}

#line 204 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void CommandLine__declare_numerical_switch(int id,
	inchar32_t *name_literal, int val, inchar32_t *help_literal) {
	command_line_switch *cls =
		CommandLine__declare_switch(id, name_literal, val, help_literal);
	cls->form = NUMERICAL_CLSF;
}

#line 211 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void CommandLine__declare_textual_switch(int id,
	inchar32_t *name_literal, int val, inchar32_t *help_literal) {
	command_line_switch *cls =
		CommandLine__declare_switch(id, name_literal, val, help_literal);
	cls->form = TEXTUAL_CLSF;
}

#line 251 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
int CommandLine__read(int argc, char **argv, void *state,
	void (*f)(int, int, text_stream *, void *), void (*g)(int, text_stream *, void *)) {
	clf_reader_state crs;
	crs.state = state; crs.subcommand_selected = CommandLine__get_empty_subcommand();
	crs.f = f; crs.g = g;
	crs.subs = FALSE; crs.nrt = 0; crs.counter = 0;
	CommandLine__read_array(&crs, argc, argv);
	CommandLine__read_file(&crs);
	if ((crs.subcommand_selected) &&
		(crs.subcommand_selected != CommandLine__get_empty_subcommand()))
		return crs.subcommand_selected->subcommand_id;
	if (crs.subs == FALSE) return NO_CLSUB;
	return NO_COMMAND_CLSUB;
}

#line 266 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void CommandLine__set_locale(int argc, char **argv) {
	for (int i=1; i<argc; i++) {
		char *p = argv[i];
		if ((strcmp(p, "-locale") == 0) && (i<argc-1))
			if (Locales__set_locales(argv[i+1]) == FALSE)
				Errors__fatal("unrecognised locale");
	}
}

#line 275 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void CommandLine__read_array(clf_reader_state *crs, int argc, char **argv) {
	for (int i=1; i<argc; i++) {
		int switched = FALSE;
		char *p = argv[i];
		while (p[0] == '-') { p++; switched = TRUE; } 
		TEMPORARY_TEXT(opt)
		Streams__write_locale_string(opt, p);
		TEMPORARY_TEXT(arg)
		if (i+1 < argc) Streams__write_locale_string(arg, argv[i+1]);
		if (switched) {
			int N = CommandLine__read_pair(crs, opt, arg);
			if (N == 0)
				Errors__fatal_with_text("unknown command line switch: -%S", opt);
			i += N - 1;
		} else {
			command_line_subcommand *found = NULL;
			if (crs->counter == 0) {
				command_line_subcommand *sub;
				LOOP_OVER(sub, command_line_subcommand)
					if ((Str__len(sub->command_name) > 0) && (Str__eq(opt, sub->command_name)))
						found = sub;
			}
			if (found) crs->subcommand_selected = found;
			else if (Str__eq(opt, TL_IS_0)) {
				command_line_subcommand *sub;
				LOOP_OVER(sub, command_line_subcommand)
					if (Str__eq(arg, sub->command_name))
						found = sub;
				if (found == NULL) WRITE_TO(STDOUT, "No such command as '%S'. General help:\n\n", arg);
				else i++;
				CommandLine__write_help(STDOUT, found);
			} else CommandLine__read_one(crs, opt);
		}
		DISCARD_TEXT(opt)
		DISCARD_TEXT(arg)
		crs->counter++;
	}
}

#line 318 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
filename *command_line_file = NULL;
void CommandLine__also_read_file(filename *F) {
	command_line_file = F;
}

#line 329 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
linked_list *command_line_logs = NULL;
void CommandLine__record_log(text_stream *line) {
	if (command_line_logs == NULL)
		command_line_logs = NEW_LINKED_LIST(text_stream);
	ADD_TO_LINKED_LIST(line, text_stream, command_line_logs);
}

#line 336 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void CommandLine__play_back_log(void) {
	if (command_line_logs) {
		text_stream *line;
		LOOP_OVER_LINKED_LIST(line, text_stream, command_line_logs)
			LOG("%S\n", line);
	}
}

#line 353 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void CommandLine__read_file(clf_reader_state *crs) {
	text_stream *logline = Str__new();
	WRITE_TO(logline, "Reading further switches from file: %f", command_line_file);
	CommandLine__record_log(logline);
	if (command_line_file)
		TextFiles__read(command_line_file, FALSE,
			NULL, FALSE, CommandLine__read_file_helper, NULL, (void *) crs);
	command_line_file = NULL;
	text_stream *lastline = Str__new();
	WRITE_TO(lastline, "Completed expert settings file");
	CommandLine__record_log(lastline);
}
void CommandLine__read_file_helper(text_stream *text, text_file_position *tfp, void *state) {
	clf_reader_state *crs = (clf_reader_state *) state;
	match_results mr = Regexp__create_mr();
	if ((Str__is_whitespace(text)) || (Regexp__match(&mr, text, U" *#%c*"))) {
		;
	} else {
		text_stream *logline = Str__new();
		WRITE_TO(logline, "line %d: %S", tfp->line_count, text);
		CommandLine__record_log(logline);
		if (Regexp__match(&mr, text, U" *-*(%C+) (%c+?) *")) {
			int N = CommandLine__read_pair(crs, mr.exp[0], mr.exp[1]);
			if (N == 0)
				Errors__fatal_with_text("unknown command line switch: -%S", mr.exp[0]);
			if (N == 1)
				Errors__fatal_with_text("command line switch does not take value: -%S", mr.exp[0]);
			crs->counter += 2;
		} else if (Regexp__match(&mr, text, U" *-*(%C+) *")) {
			int N = CommandLine__read_pair(crs, mr.exp[0], NULL);
			if (N == 0)
				Errors__fatal_with_text("unknown command line switch: -%S", mr.exp[0]);
			if (N == 2)
				Errors__fatal_with_text("command line switch requires value: -%S", mr.exp[0]);
		} else {
			Errors__in_text_file("illegible line in expert settings file", tfp);
			WRITE_TO(STDERR, "'%S'\n", text);
			crs->counter += 1;
		}
	}
	Regexp__dispose_of(&mr);
}

#line 396 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void CommandLine__read_one(clf_reader_state *crs, text_stream *opt) {
	(*(crs->g))(crs->nrt++, opt, crs->state);
	crs->subs = TRUE;
}

#line 404 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
int CommandLine__read_pair(clf_reader_state *crs, text_stream *opt, text_stream *arg) {
	TEMPORARY_TEXT(opt_p)
	TEMPORARY_TEXT(opt_val)
	Str__copy(opt_p, opt);
	int N = BOGUS_CLSN;
	match_results mr = Regexp__create_mr();
	if ((Regexp__match(&mr, opt, U"(%c+)=(%d+)")) ||
		(Regexp__match(&mr, opt, U"(%c+)=(-%d+)"))) {
		N = Str__atoi(mr.exp[1], 0);
		Str__copy(opt_p, mr.exp[0]);
		Str__copy(opt_val, mr.exp[1]);
	} else if (Regexp__match(&mr, opt, U"(%c+)=(%c*)")) {
		Str__copy(opt_p, mr.exp[0]);
		Str__copy(opt_val, mr.exp[1]);
	}
	int rv = CommandLine__read_pair_p(crs->subcommand_selected, opt_p, opt_val, N, arg, crs->state, crs->f, &(crs->subs));
	DISCARD_TEXT(opt_p)
	DISCARD_TEXT(opt_val)
	return rv;
}

#line 428 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
int CommandLine__read_pair_p(command_line_subcommand *sub, text_stream *opt, text_stream *opt_val, int N,
	text_stream *arg, void *state,
	void (*f)(int, int, text_stream *, void *), int *substantive) {
	command_line_switch *cls = CommandLine__find_cls(sub, opt);
	if (cls == NULL) {
		if (sub) cls = CommandLine__find_cls(NULL, opt);
		if ((cls == NULL) || (cls->switch_group != FOUNDATION_CLSG)) return 0;
	}
	if ((N == BOGUS_CLSN) && (cls->form == NUMERICAL_CLSF)) {
		Errors__fatal_with_text("no value N given for -%S=N", opt);
		return cls->valency;
	}
	if ((N != BOGUS_CLSN) && (cls->form != NUMERICAL_CLSF)) {
		Errors__fatal_with_text("this is not a numerical setting: -%S", opt);
		return cls->valency;
	}
	if (cls->valency > 1) {
		if (Str__len(arg) == 0) {
			Errors__fatal_with_text("no argument X for -%S X", opt);
			return cls->valency;
		}
	}
	int innocuous = FALSE;
	
{
#line 460 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
	switch (cls->switch_id) {
		case CRASH_CLSW:
			if (cls->form == BOOLEAN_ON_CLSF) {
				Errors__enter_debugger_mode(); innocuous = TRUE;
			}
			break;
		case LOG_CLSW: 
{
#line 500 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
	if (Log__get_debug_log_filename() == NULL) {
		TEMPORARY_TEXT(itn)
		WRITE_TO(itn, "%s", PROGRAM_NAME);
		filename *F = Filenames__in(Pathnames__from_text(itn), TL_IS_1);
		DISCARD_TEXT(itn)
		Log__set_debug_log_filename(F);
	}
	Log__open();
	Log__set_aspect_from_command_line(arg, TRUE);

}
#line 466 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
; innocuous = TRUE; break;
		case VERSION_CLSW: {
			PRINT("inform7");
			char *svn = "10.2.0-beta+6Y13";
			if (svn[0]) PRINT(" version %s", svn);
			char *vname = "Krypton";
			if (vname[0]) PRINT(" '%s'", vname);
			char *d = "24 June 2026";
			if (d[0]) PRINT(" (%s)", d);
			PRINT("\n");
			innocuous = TRUE; break;
		}
		case HELP_CLSW: CommandLine__write_help(STDOUT, NULL); innocuous = TRUE; break;
		case FIXTIME_CLSW:
			if (cls->form == BOOLEAN_ON_CLSF) Time__fix();
			break;
		case AT_CLSW: Pathnames__set_installation_path(Pathnames__from_text(arg)); break;
		case LOCALE_CLSW: break; 
		default:
			if (f) {
				int par = -1;
				switch (cls->form) {
					case BOOLEAN_ON_CLSF: par = TRUE; break;
					case BOOLEAN_OFF_CLSF: par = FALSE; break;
					case NUMERICAL_CLSF: par = N; break;
					case TEXTUAL_CLSF: arg = opt_val; break;
				}
				if (cls->valency == 1) (*f)(cls->switch_id, par, arg, state);
				else (*f)(cls->switch_id, par, arg, state);
			}
			break;
	}

}
#line 451 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
;
	if ((innocuous == FALSE) && (substantive)) *substantive = TRUE;
	return cls->valency;
}

#line 520 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void CommandLine__write_help(OUTPUT_STREAM, command_line_subcommand *help_on) {
	if (help_on == NULL) help_on = CommandLine__get_empty_subcommand();
	if (help_on != CommandLine__get_empty_subcommand())
		WRITE("%s %S\n\n", PROGRAM_NAME, help_on->command_name);
	if (Str__len(help_on->heading) > 0)
		WRITE("%S\n\n", help_on->heading);
	if (help_on == CommandLine__get_empty_subcommand())
		
{
#line 532 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
	int NS = 0;
	command_line_subcommand *sub;
	LOOP_OVER(sub, command_line_subcommand)
		if (sub != CommandLine__get_empty_subcommand()) {
			NS++;
			if (NS == 1) {
				WRITE("The following subcommands are available:\n\n");
				INDENT;
			}
			WRITE("%s %S\n", PROGRAM_NAME, sub->command_name);
		}
	if (NS > 0) {
		OUTDENT;
		WRITE("\n");
		WRITE("Use '%s help COMMAND' for more on each command.\n\n", PROGRAM_NAME);
		WRITE("The following options are always available:\n\n");
	}

}
#line 527 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

	
{
#line 551 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
	command_line_switch *cls;
	int max = 0, N = 0;
	LOOP_OVER_LINKED_LIST(cls, command_line_switch, help_on->cls_list) {
		int L = Str__len(cls->switch_name);
		if (L > max) max = L;
		N++;
	}
	if (help_on != CommandLine__get_empty_subcommand())
		LOOP_OVER_LINKED_LIST(cls, command_line_switch, CommandLine__get_empty_subcommand()->cls_list)
			if (cls->switch_group == FOUNDATION_CLSG) {
				int L = Str__len(cls->switch_name);
				if (L > max) max = L;
				N++;
			}
	if (N > 0) {
		command_line_switch **sorted_table =
			Memory__calloc(N, (int) sizeof(command_line_switch *), ARRAY_SORTING_MREASON);
		int i=0;
		LOOP_OVER_LINKED_LIST(cls, command_line_switch, help_on->cls_list)
			sorted_table[i++] = cls;
		if (help_on != CommandLine__get_empty_subcommand())
			LOOP_OVER_LINKED_LIST(cls, command_line_switch, CommandLine__get_empty_subcommand()->cls_list)
				if (cls->switch_group == FOUNDATION_CLSG)
					sorted_table[i++] = cls;
		qsort(sorted_table, (size_t) N, sizeof(command_line_switch *), CommandLine__compare_names);

		int filter = NO_CLSG, new_para_needed = FALSE;
		
{
#line 589 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
	if (new_para_needed) {
		WRITE("\n");
		new_para_needed = FALSE;
	}
	for (int i=0; i<N; i++) {
		command_line_switch *cls = sorted_table[i];
		if (cls->switch_group != filter) continue;
		if ((cls->form == BOOLEAN_OFF_CLSF) || (cls->form == BOOLEAN_ON_CLSF)) {
			if (cls->active_by_default) continue;
		}
		text_stream *label = switch_group_names[filter];
		if (new_para_needed == FALSE) {
			if (Str__len(label) > 0) WRITE("%S:\n", label);
			new_para_needed = TRUE;
		}
		TEMPORARY_TEXT(line)
		if (Str__len(label) > 0) WRITE_TO(line, "  ");
		WRITE_TO(line, "-%S", cls->switch_name);
		if (cls->form == NUMERICAL_CLSF) WRITE_TO(line, "=N");
		if (cls->form == TEXTUAL_CLSF) WRITE_TO(line, "=X");
		if (cls->valency > 1) WRITE_TO(line, " X");
		while (Str__len(line) < max+7) WRITE_TO(line, " ");
		WRITE_TO(line, "%S", cls->help_text);
		if (cls->form == BOOLEAN_ON_CLSF)
			WRITE_TO(line, " (default is -no-%S)", cls->switch_name);
		if (cls->form == BOOLEAN_OFF_CLSF)
			WRITE_TO(line, " (default is -%S)", cls->negates->switch_name);
		WRITE("%S\n", line);
		DISCARD_TEXT(line)
	}

}
#line 578 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
;
		for (filter = NO_CLSG; filter<NO_DEFINED_CLSG_VALUES; filter++)
			if ((filter != NO_CLSG) && (filter != FOUNDATION_CLSG))
				
{
#line 589 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
	if (new_para_needed) {
		WRITE("\n");
		new_para_needed = FALSE;
	}
	for (int i=0; i<N; i++) {
		command_line_switch *cls = sorted_table[i];
		if (cls->switch_group != filter) continue;
		if ((cls->form == BOOLEAN_OFF_CLSF) || (cls->form == BOOLEAN_ON_CLSF)) {
			if (cls->active_by_default) continue;
		}
		text_stream *label = switch_group_names[filter];
		if (new_para_needed == FALSE) {
			if (Str__len(label) > 0) WRITE("%S:\n", label);
			new_para_needed = TRUE;
		}
		TEMPORARY_TEXT(line)
		if (Str__len(label) > 0) WRITE_TO(line, "  ");
		WRITE_TO(line, "-%S", cls->switch_name);
		if (cls->form == NUMERICAL_CLSF) WRITE_TO(line, "=N");
		if (cls->form == TEXTUAL_CLSF) WRITE_TO(line, "=X");
		if (cls->valency > 1) WRITE_TO(line, " X");
		while (Str__len(line) < max+7) WRITE_TO(line, " ");
		WRITE_TO(line, "%S", cls->help_text);
		if (cls->form == BOOLEAN_ON_CLSF)
			WRITE_TO(line, " (default is -no-%S)", cls->switch_name);
		if (cls->form == BOOLEAN_OFF_CLSF)
			WRITE_TO(line, " (default is -%S)", cls->negates->switch_name);
		WRITE("%S\n", line);
		DISCARD_TEXT(line)
	}

}
#line 581 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
;
		filter = FOUNDATION_CLSG;
		
{
#line 589 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
	if (new_para_needed) {
		WRITE("\n");
		new_para_needed = FALSE;
	}
	for (int i=0; i<N; i++) {
		command_line_switch *cls = sorted_table[i];
		if (cls->switch_group != filter) continue;
		if ((cls->form == BOOLEAN_OFF_CLSF) || (cls->form == BOOLEAN_ON_CLSF)) {
			if (cls->active_by_default) continue;
		}
		text_stream *label = switch_group_names[filter];
		if (new_para_needed == FALSE) {
			if (Str__len(label) > 0) WRITE("%S:\n", label);
			new_para_needed = TRUE;
		}
		TEMPORARY_TEXT(line)
		if (Str__len(label) > 0) WRITE_TO(line, "  ");
		WRITE_TO(line, "-%S", cls->switch_name);
		if (cls->form == NUMERICAL_CLSF) WRITE_TO(line, "=N");
		if (cls->form == TEXTUAL_CLSF) WRITE_TO(line, "=X");
		if (cls->valency > 1) WRITE_TO(line, " X");
		while (Str__len(line) < max+7) WRITE_TO(line, " ");
		WRITE_TO(line, "%S", cls->help_text);
		if (cls->form == BOOLEAN_ON_CLSF)
			WRITE_TO(line, " (default is -no-%S)", cls->switch_name);
		if (cls->form == BOOLEAN_OFF_CLSF)
			WRITE_TO(line, " (default is -%S)", cls->negates->switch_name);
		WRITE("%S\n", line);
		DISCARD_TEXT(line)
	}

}
#line 583 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
;

		Memory__I7_free(sorted_table, ARRAY_SORTING_MREASON, N*((int) sizeof(command_line_switch *)));
	}

}
#line 528 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
;
}

#line 621 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
int CommandLine__compare_names(const void *ent1, const void *ent2) {
	text_stream *tx1 = (*((const command_line_switch **) ent1))->switch_sort_name;
	text_stream *tx2 = (*((const command_line_switch **) ent2))->switch_sort_name;
	return Str__cmp_insensitive(tx1, tx2);
}

#line 55 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname *home_path = NULL;
void Pathnames__start(void) {
	char *home = (char *) (Platform__getenv("HOME"));
	if (home) {
		text_stream *H = Str__new_from_locale_string(home);
		home_path = Pathnames__from_text(H);
		home_path->known_to_exist = TRUE;
	}
}

#line 68 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname *installation_path = NULL;
void Pathnames__set_installation_path(pathname *P) {
	installation_path = P;
}
pathname *Pathnames__installation_path(const char *V, text_stream *def) {
	if (installation_path) return installation_path;
	inchar32_t where[4*MAX_FILENAME_LENGTH];
	where[0] = 0;
	Platform__where_am_i(where, 4*MAX_FILENAME_LENGTH);
	if (where[0]) {
		text_stream *v = Str__new_from_wide_string(where);
		filename *F = Filenames__from_text(v);
		pathname *P = Filenames__up(F);
		if ((P) && (Str__eq(P->intermediate, TL_IS_2)))
			P = P->pathname_of_parent;
		installation_path = P;
		return P;
	}
	installation_path = Pathnames__installation_path_of(V, def);
	return installation_path;
}

#line 90 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname *Pathnames__installation_path_of(const char *V, text_stream *def) {
	if (V) {
		char *val = Platform__getenv(V);
		if ((val) && (val[0])) {
			text_stream *v = Str__new_from_locale_string(val);
			return Pathnames__from_text(v);
		}
	}
	if (def) return Pathnames__from_text(def);
	return NULL;
}

#line 102 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname *path_to_LP_resources = NULL;
int path_to_LP_resources_set = FALSE;

#line 105 "inweb/foundation-module/Chapter 3/Pathnames.w"
void Pathnames__set_path_to_LP_resources(pathname *P) {
	path_to_LP_resources = P;
	path_to_LP_resources_set = TRUE;
}

#line 110 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname *Pathnames__path_to_LP_resources(void) {
	char *val = Platform__getenv("LITERATE_PROGRAMMING_RESOURCES_PATH");
	if ((val) && (val[0])) {
		text_stream *v = Str__new_from_locale_string(val);
		return Pathnames__from_text(v);
	}
	if (path_to_LP_resources_set) return path_to_LP_resources;
	if (installation_path) return installation_path;
	internal_error("unable to locate literate programming resources");
}

#line 121 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname *Pathnames__path_to_inweb(void) {
	#ifdef THIS_IS_INWEB
	return path_to_inweb;
	#endif
	#ifndef THIS_IS_INWEB
	pathname *P = Pathnames__installation_path_of("INWEB_PATH", NULL);
	if (P) return P;
	P = Pathnames__down(installation_path, TL_IS_3);
	P = Pathnames__down(P, TL_IS_4);
	P = Pathnames__down(P, TL_IS_5);
	return P;
	#endif
}

#line 135 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname *Pathnames__path_to_inweb_patterns(void) {
	pathname *path_to_inweb = Pathnames__path_to_inweb();
	return Pathnames__down(path_to_inweb, TL_IS_6);
}

#line 140 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname *Pathnames__path_to_inweb_materials(void) {
	pathname *path_to_inweb = Pathnames__path_to_inweb();
	return Pathnames__down(path_to_inweb, TL_IS_7);
}

#line 150 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname *Pathnames__down(pathname *P, text_stream *dir_name) {
	return Pathnames__primitive(dir_name, 0, Str__len(dir_name), P);
}

#line 154 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname *Pathnames__primitive(text_stream *str, int from, int to, pathname *par) {
	pathname *P = CREATE(pathname);
	P->pathname_of_parent = par;
	P->known_to_exist = FALSE;
	if (to-from <= 0) internal_error("empty intermediate pathname");
	P->intermediate = Str__new_with_capacity(to-from+1);
	if (str)
		for (int i = from; i < to; i++)
			PUT_TO(P->intermediate, Str__get(Str__at(str, i)));
	return P;
}

#line 174 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname *Pathnames__from_text(text_stream *path) {
	return Pathnames__from_text_relative(NULL, path);
}

#line 178 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname *Pathnames__from_text_relative(pathname *P, text_stream *path) {
	pathname *at = P;
	int i = 0, pos = 0;
	if ((Str__get(Str__start(path))) && (P == NULL)) i++;
	for (; i < Str__len(path); i++)
		if (Platform__is_folder_separator(Str__get(Str__at(path, i)))) {
			if (i > pos) at = Pathnames__primitive(path, pos, i, at);
			pos = i+1;
		}
	if (i > pos) at = Pathnames__primitive(path, pos, i, at);
	return at;
}

#line 195 "inweb/foundation-module/Chapter 3/Pathnames.w"
void Pathnames__writer(OUTPUT_STREAM, char *format_string, void *vP) {
	pathname *P = (pathname *) vP;
	inchar32_t divider = FOLDER_SEPARATOR;
	if (format_string[0] == '/') divider = '/';
	if (P) Pathnames__writer_r(OUT, P, divider); else WRITE(".");
}

#line 202 "inweb/foundation-module/Chapter 3/Pathnames.w"
void Pathnames__writer_r(OUTPUT_STREAM, pathname *P, inchar32_t divider) {
	if (P->pathname_of_parent) {
		Pathnames__writer_r(OUT, P->pathname_of_parent, divider);
		PUT(divider);
	}
	WRITE("%S", P->intermediate);
}

#line 238 "inweb/foundation-module/Chapter 3/Pathnames.w"
void Pathnames__to_text_relative(OUTPUT_STREAM, pathname *P, pathname *R) {
	TEMPORARY_TEXT(rt)
	TEMPORARY_TEXT(pt)
	WRITE_TO(rt, "%p", R);
	WRITE_TO(pt, "%p", P);
	int n = Str__len(pt);
	if ((Str__prefix_eq(rt, pt, n)) && (Platform__is_folder_separator(Str__get_at(rt, n)))) {
		Str__delete_n_characters(rt, n+1);
		WRITE("%S", rt);
	} else if (Str__eq(rt, pt) == FALSE)
		internal_error("pathname not relative to pathname");
	DISCARD_TEXT(rt)
	DISCARD_TEXT(pt)
}

#line 253 "inweb/foundation-module/Chapter 3/Pathnames.w"
void Pathnames__to_text_relative_forward_slashed(OUTPUT_STREAM, pathname *P, pathname *R) {
	TEMPORARY_TEXT(rt)
	TEMPORARY_TEXT(pt)
	WRITE_TO(rt, "%/p", R);
	WRITE_TO(pt, "%/p", P);
	int n = Str__len(pt);
	if ((Str__prefix_eq(rt, pt, n)) && (Str__get_at(rt, n) == '/')) {
		Str__delete_n_characters(rt, n+1);
		WRITE("%S", rt);
	} else if (Str__eq(rt, pt) == FALSE)
		internal_error("pathname not relative to pathname");
	DISCARD_TEXT(rt)
	DISCARD_TEXT(pt)
}

#line 268 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname *Pathnames__up(pathname *P) {
	if (P == NULL) internal_error("can't go up from root directory");
	return P->pathname_of_parent;
}

#line 273 "inweb/foundation-module/Chapter 3/Pathnames.w"
text_stream *Pathnames__directory_name(pathname *P) {
	if (P == NULL) return NULL;
	return P->intermediate;
}

#line 281 "inweb/foundation-module/Chapter 3/Pathnames.w"
int Pathnames__resemble(pathname *P1, pathname *P2) {
	TEMPORARY_TEXT(t1)
	TEMPORARY_TEXT(t2)
	WRITE_TO(t1, "%p", P1);
	WRITE_TO(t2, "%p", P2);
	int rv = Str__eq(t1, t2);
	DISCARD_TEXT(t1)
	DISCARD_TEXT(t2)
	return rv;
}

#line 298 "inweb/foundation-module/Chapter 3/Pathnames.w"
void Pathnames__relative_URL(OUTPUT_STREAM, pathname *from, pathname *to) {
	TEMPORARY_TEXT(url)
	int found = FALSE;
	for (pathname *P = to; P && (found == FALSE); P = Pathnames__up(P)) {
		TEMPORARY_TEXT(PT)
		WRITE_TO(PT, "%p", P);
		int q_up_count = 0;
		for (pathname *Q = from; Q && (found == FALSE); Q = Pathnames__up(Q)) {
			TEMPORARY_TEXT(QT)
			WRITE_TO(QT, "%p", Q);
			if (Str__eq(PT, QT)) {
				for (int i=0; i<q_up_count; i++) WRITE_TO(url, "../");
				TEMPORARY_TEXT(FPT)
				WRITE_TO(FPT, "%p", to);
				Str__substr(url, Str__at(FPT, Str__len(PT) + 1), Str__end(FPT));
				found = TRUE;
			}
			DISCARD_TEXT(QT)
			q_up_count++;
		}
		DISCARD_TEXT(PT)
	}
	if (found == FALSE) {
		for (pathname *Q = from; Q; Q = Pathnames__up(Q)) WRITE_TO(url, "../");
		WRITE_TO(url, "%p", to);
	}
	WRITE("%S", url);
	if ((Str__len(url) > 0) && (Str__get_last_char(url) != '/')) WRITE("/");
	DISCARD_TEXT(url)
}

#line 334 "inweb/foundation-module/Chapter 3/Pathnames.w"
int Pathnames__create_in_file_system(pathname *P) {
	if (P == NULL) return TRUE; 
	if (P->known_to_exist) return TRUE;
	char transcoded_pathname[4*MAX_FILENAME_LENGTH];
	TEMPORARY_TEXT(pn)
	WRITE_TO(pn, "%p", P);
	Str__copy_to_locale_string(transcoded_pathname, pn, 4*MAX_FILENAME_LENGTH);
	DISCARD_TEXT(pn)
	P->known_to_exist = Platform__mkdir(transcoded_pathname);
	return P->known_to_exist;
}

#line 346 "inweb/foundation-module/Chapter 3/Pathnames.w"
int Pathnames__create_in_file_system_recursively(pathname *P) {
	if ((P) && (P->pathname_of_parent))
		if (Pathnames__create_in_file_system_recursively(P->pathname_of_parent) == FALSE)
			return FALSE;
	return Pathnames__create_in_file_system(P);
}

#line 359 "inweb/foundation-module/Chapter 3/Pathnames.w"
int Pathnames__rsync(pathname *source, pathname *dest) {
	char transcoded_source[4*MAX_FILENAME_LENGTH];
	TEMPORARY_TEXT(pn)
	WRITE_TO(pn, "%p", source);
	Str__copy_to_locale_string(transcoded_source, pn, 4*MAX_FILENAME_LENGTH);
	DISCARD_TEXT(pn)
	char transcoded_dest[4*MAX_FILENAME_LENGTH];
	TEMPORARY_TEXT(pn2)
	WRITE_TO(pn2, "%p", dest);
	Str__copy_to_locale_string(transcoded_dest, pn2, 4*MAX_FILENAME_LENGTH);
	DISCARD_TEXT(pn2)
	return Platform__rsync(transcoded_source, transcoded_dest);
}

#line 376 "inweb/foundation-module/Chapter 3/Pathnames.w"
int Pathnames__move_directory(pathname *from, pathname *to) {
	TEMPORARY_TEXT(from_path)
	TEMPORARY_TEXT(to_path)
	WRITE_TO(from_path, "%p", from);
	WRITE_TO(to_path, "%p", to);
	char from_name_written_out[4*MAX_FILENAME_LENGTH];
	Str__copy_to_locale_string(from_name_written_out, from_path, 4*MAX_FILENAME_LENGTH);
	char to_name_written_out[4*MAX_FILENAME_LENGTH];
	Str__copy_to_locale_string(to_name_written_out, to_path, 4*MAX_FILENAME_LENGTH);
	int rv = Platform__rename_directory(from_name_written_out, to_name_written_out);
	DISCARD_TEXT(from_path)
	DISCARD_TEXT(to_path)
	return rv;
}

#line 25 "inweb/foundation-module/Chapter 3/Filenames.w"
filename *Filenames__in(pathname *P, text_stream *file_name) {
	return Filenames__primitive(file_name, 0, Str__len(file_name), P);
}

#line 29 "inweb/foundation-module/Chapter 3/Filenames.w"
filename *Filenames__primitive(text_stream *S, int from, int to, pathname *P) {
	filename *F = CREATE(filename);
	F->pathname_of_location = P;
	if (to-from <= 0) {
		F->leafname = Str__duplicate(TL_IS_8);
	} else {
		F->leafname = Str__new_with_capacity(to-from+1);
		string_position pos = Str__at(S, from);
		for (int i = from; i < to; i++, pos = Str__forward(pos))
			PUT_TO(F->leafname, Str__get(pos));
	}
	return F;
}

#line 47 "inweb/foundation-module/Chapter 3/Filenames.w"
filename *Filenames__from_text(text_stream *path) {
	int i = 0, pos = -1;
	LOOP_THROUGH_TEXT(at, path) {
		if (Platform__is_folder_separator(Str__get(at))) pos = i;
		i++;
	}
	pathname *P = NULL;
	if (pos >= 0) {
		TEMPORARY_TEXT(PT)
		Str__substr(PT, Str__at(path, 0), Str__at(path, pos));
		P = Pathnames__from_text(PT);
		DISCARD_TEXT(PT)
	}
	return Filenames__primitive(path, pos+1, Str__len(path), P);
}

#line 63 "inweb/foundation-module/Chapter 3/Filenames.w"
filename *Filenames__from_text_relative(pathname *from, text_stream *path) {
	filename *F = Filenames__from_text(path);
	if (from) {
		if (F->pathname_of_location == NULL) F->pathname_of_location = from;
		else {
			pathname *P = F->pathname_of_location;
			while ((P) && (P->pathname_of_parent)) P = P->pathname_of_parent;
			P->pathname_of_parent = from;
		}
	}
	return F;
}

#line 80 "inweb/foundation-module/Chapter 3/Filenames.w"
void Filenames__writer(OUTPUT_STREAM, char *format_string, void *vF) {
	filename *F = (filename *) vF;
	if (F == NULL) WRITE("<no file>");
	else {
		if (F->pathname_of_location) {
			Pathnames__writer(OUT, format_string, (void *) F->pathname_of_location);
			if (format_string[0] == '/') PUT('/');
			else PUT(FOLDER_SEPARATOR);
		}
		WRITE("%S", F->leafname);
	}
}

#line 96 "inweb/foundation-module/Chapter 3/Filenames.w"
void Filenames__to_text_relative(OUTPUT_STREAM, filename *F, pathname *P) {
	TEMPORARY_TEXT(ft)
	TEMPORARY_TEXT(pt)
	WRITE_TO(ft, "%f", F);
	WRITE_TO(pt, "%p", P);
	int n = Str__len(pt);
	if ((Str__prefix_eq(ft, pt, n)) && (Platform__is_folder_separator(Str__get_at(ft, n)))) {
		Str__delete_n_characters(ft, n+1);
		WRITE("%S", ft);
	} else {
		if (P == NULL) {
			WRITE("%S", ft);
		} else {
			WRITE("..%c", FOLDER_SEPARATOR);
			Filenames__to_text_relative(OUT, F, Pathnames__up(P));
		}
	}
	DISCARD_TEXT(ft)
	DISCARD_TEXT(pt)
}

#line 120 "inweb/foundation-module/Chapter 3/Filenames.w"
pathname *Filenames__up(filename *F) {
	if (F == NULL) return NULL;
	return F->pathname_of_location;
}

#line 128 "inweb/foundation-module/Chapter 3/Filenames.w"
filename *Filenames__without_path(filename *F) {
	return Filenames__in(NULL, F->leafname);
}

#line 132 "inweb/foundation-module/Chapter 3/Filenames.w"
text_stream *Filenames__get_leafname(filename *F) {
	if (F == NULL) return NULL;
	return F->leafname;
}

#line 145 "inweb/foundation-module/Chapter 3/Filenames.w"
void Filenames__write_unextended_leafname(OUTPUT_STREAM, filename *F) {
	LOOP_THROUGH_TEXT(pos, F->leafname) {
		inchar32_t c = Str__get(pos);
		if (c == '.') return;
		PUT(c);
	}
}

#line 153 "inweb/foundation-module/Chapter 3/Filenames.w"
void Filenames__write_extension(OUTPUT_STREAM, filename *F) {
	TEMPORARY_TEXT(EXT)
	int on = FALSE;
	LOOP_THROUGH_TEXT(pos, F->leafname) {
		inchar32_t c = Str__get(pos);
		if (c == '.') on = TRUE;
		if (on) PUT_TO(EXT, c);
	}
	while ((Characters__is_Unicode_whitespace(Str__get_last_char(EXT))) ||
		(Str__get_last_char(EXT) == '.'))
		Str__delete_last_character(EXT);
	WRITE("%S", EXT);
	DISCARD_TEXT(EXT)
}

#line 168 "inweb/foundation-module/Chapter 3/Filenames.w"
filename *Filenames__set_extension(filename *F, text_stream *extension) {
	TEMPORARY_TEXT(NEWLEAF)
	Filenames__write_unextended_leafname(NEWLEAF, F);
	if (Str__len(extension) > 0) {
		if (Str__get_first_char(extension) != '.') WRITE_TO(NEWLEAF, ".");
		WRITE_TO(NEWLEAF, "%S", extension);
	}
	filename *N = Filenames__in(F->pathname_of_location, NEWLEAF);
	DISCARD_TEXT(NEWLEAF)
	return N;
}

#line 183 "inweb/foundation-module/Chapter 3/Filenames.w"
void Filenames__write_final_extension(OUTPUT_STREAM, filename *F) {
	TEMPORARY_TEXT(EXT)
	Filenames__write_extension(EXT, F);
	int penultimate_dot = -1, last_dot = -1;
	for (int i=0; i<Str__len(EXT); i++) {
		inchar32_t c = Str__get_at(EXT, i);
		if (c == '.') { penultimate_dot = last_dot; last_dot = i; }
	}
	if (last_dot >= 0)
		for (int i=last_dot; i<Str__len(EXT); i++)
			PUT(Str__get_at(EXT, i));
	DISCARD_TEXT(EXT)
}

#line 197 "inweb/foundation-module/Chapter 3/Filenames.w"
void Filenames__write_penultimate_extension(OUTPUT_STREAM, filename *F) {
	TEMPORARY_TEXT(EXT)
	Filenames__write_extension(EXT, F);
	int penultimate_dot = -1, last_dot = -1;
	for (int i=0; i<Str__len(EXT); i++) {
		inchar32_t c = Str__get_at(EXT, i);
		if (c == '.') { penultimate_dot = last_dot; last_dot = i; }
	}
	if (penultimate_dot >= 0)
		for (int i=penultimate_dot; i<last_dot; i++)
			PUT(Str__get_at(EXT, i));
	DISCARD_TEXT(EXT)
}

#line 229 "inweb/foundation-module/Chapter 3/Filenames.w"
int Filenames__guess_format(filename *F) {
	TEMPORARY_TEXT(EXT)
	Filenames__write_extension(EXT, F);
	TEMPORARY_TEXT(NORMALISED)
	LOOP_THROUGH_TEXT(pos, EXT) {
		inchar32_t c = Str__get(pos);
		if (c != ' ') PUT_TO(NORMALISED, Characters__tolower(c));
	}
	DISCARD_TEXT(EXT)

	int verdict = FORMAT_UNRECOGNISED;
	if (Str__eq_wide_string(NORMALISED, U".html")) verdict = FORMAT_PERHAPS_HTML;
	else if (Str__eq_wide_string(NORMALISED, U".htm")) verdict = FORMAT_PERHAPS_HTML;
	else if (Str__eq_wide_string(NORMALISED, U".jpg")) verdict = FORMAT_PERHAPS_JPEG;
	else if (Str__eq_wide_string(NORMALISED, U".jpeg")) verdict = FORMAT_PERHAPS_JPEG;
	else if (Str__eq_wide_string(NORMALISED, U".png")) verdict = FORMAT_PERHAPS_PNG;
	else if (Str__eq_wide_string(NORMALISED, U".ogg")) verdict = FORMAT_PERHAPS_OGG;
	else if (Str__eq_wide_string(NORMALISED, U".aiff")) verdict = FORMAT_PERHAPS_AIFF;
	else if (Str__eq_wide_string(NORMALISED, U".aif")) verdict = FORMAT_PERHAPS_AIFF;
	else if (Str__eq_wide_string(NORMALISED, U".midi")) verdict = FORMAT_PERHAPS_MIDI;
	else if (Str__eq_wide_string(NORMALISED, U".mid")) verdict = FORMAT_PERHAPS_MIDI;
	else if (Str__eq_wide_string(NORMALISED, U".mod")) verdict = FORMAT_PERHAPS_MOD;
	else if (Str__eq_wide_string(NORMALISED, U".svg")) verdict = FORMAT_PERHAPS_SVG;
	else if (Str__eq_wide_string(NORMALISED, U".gif")) verdict = FORMAT_PERHAPS_GIF;
	else if (Str__eq_wide_string(NORMALISED, U".mp3")) verdict = FORMAT_PERHAPS_MP3;
	else if (Str__len(NORMALISED) > 0) {
		if ((Str__get(Str__at(NORMALISED, 0)) == '.') &&
			(Str__get(Str__at(NORMALISED, 1)) == 'z') &&
			(Characters__isdigit(Str__get(Str__at(NORMALISED, 2)))) &&
			(Str__len(NORMALISED) == 3))
			verdict = FORMAT_PERHAPS_ZCODE;
		else if (Str__get(Str__back(Str__end(NORMALISED))) == 'x')
			verdict = FORMAT_PERHAPS_GLULX;
	}
	DISCARD_TEXT(NORMALISED)
	return verdict;
}

#line 274 "inweb/foundation-module/Chapter 3/Filenames.w"
FILE *Filenames__fopen(filename *F, char *usage) {
	char transcoded_pathname[4*MAX_FILENAME_LENGTH];
	TEMPORARY_TEXT(FN)
	WRITE_TO(FN, "%f", F);
	Str__copy_to_locale_string(transcoded_pathname, FN, 4*MAX_FILENAME_LENGTH);
	DISCARD_TEXT(FN)
	return fopen(transcoded_pathname, usage);
}

#line 283 "inweb/foundation-module/Chapter 3/Filenames.w"
FILE *Filenames__fopen_caseless(filename *F, char *usage) {
	char transcoded_pathname[4*MAX_FILENAME_LENGTH];
	TEMPORARY_TEXT(FN)
	WRITE_TO(FN, "%f", F);
	Str__copy_to_locale_string(transcoded_pathname, FN, 4*MAX_FILENAME_LENGTH);
	DISCARD_TEXT(FN)
	return CIFilingSystem__fopen(transcoded_pathname, usage);
}

#line 298 "inweb/foundation-module/Chapter 3/Filenames.w"
int Filenames__eq(filename *F1, filename *F2) {
	if (F1 == F2) return TRUE;
	TEMPORARY_TEXT(T1)
	TEMPORARY_TEXT(T2)
	WRITE_TO(T1, "%f", F1);
	WRITE_TO(T2, "%f", F2);
	int rv = Str__eq(T1, T2);
	DISCARD_TEXT(T1)
	DISCARD_TEXT(T2)
	return rv;
}

#line 310 "inweb/foundation-module/Chapter 3/Filenames.w"
int Filenames__eq_insensitive(filename *F1, filename *F2) {
	if (F1 == F2) return TRUE;
	TEMPORARY_TEXT(T1)
	TEMPORARY_TEXT(T2)
	WRITE_TO(T1, "%f", F1);
	WRITE_TO(T2, "%f", F2);
	int rv = Str__eq_insensitive(T1, T2);
	DISCARD_TEXT(T1)
	DISCARD_TEXT(T2)
	return rv;
}

#line 325 "inweb/foundation-module/Chapter 3/Filenames.w"
time_t Filenames__timestamp(filename *F) {
	char transcoded_pathname[4*MAX_FILENAME_LENGTH];
	TEMPORARY_TEXT(FN)
	WRITE_TO(FN, "%f", F);
	Str__copy_to_locale_string(transcoded_pathname, FN, 4*MAX_FILENAME_LENGTH);
	time_t t = Platform__timestamp(transcoded_pathname);
	DISCARD_TEXT(FN)
	return t;
}

#line 335 "inweb/foundation-module/Chapter 3/Filenames.w"
int Filenames__size(filename *F) {
	char transcoded_pathname[4*MAX_FILENAME_LENGTH];
	TEMPORARY_TEXT(FN)
	WRITE_TO(FN, "%f", F);
	Str__copy_to_locale_string(transcoded_pathname, FN, 4*MAX_FILENAME_LENGTH);
	int t = (int) Platform__size(transcoded_pathname);
	DISCARD_TEXT(FN)
	return t;
}

#line 350 "inweb/foundation-module/Chapter 3/Filenames.w"
int Filenames__rename(filename *F, text_stream *new_name) {
	text_stream *old_name = Filenames__get_leafname(F);
	if (Str__eq(old_name, new_name)) return TRUE;
	filename *G = Filenames__in(Filenames__up(F), new_name);
	TEMPORARY_TEXT(old_path)
	TEMPORARY_TEXT(new_path)
	WRITE_TO(old_path, "%f", F);
	WRITE_TO(new_path, "%f", G);
	char old_name_written_out[4*MAX_FILENAME_LENGTH];
	Str__copy_to_locale_string(old_name_written_out, old_path, 4*MAX_FILENAME_LENGTH);
	char new_name_written_out[4*MAX_FILENAME_LENGTH];
	Str__copy_to_locale_string(new_name_written_out, new_path, 4*MAX_FILENAME_LENGTH);
	int rv = Platform__rename_file(old_name_written_out, new_name_written_out);
	if (rv) {
		Str__clear(F->leafname);
		Str__copy(F->leafname, new_name);
	}
	DISCARD_TEXT(old_path)
	DISCARD_TEXT(new_path)
	return rv;
}

#line 375 "inweb/foundation-module/Chapter 3/Filenames.w"
void Filenames__copy_file(filename *from, filename *to) {
	TEMPORARY_TEXT(from_path)
	TEMPORARY_TEXT(to_path)
	WRITE_TO(from_path, "%f", from);
	WRITE_TO(to_path, "%f", to);
	char from_name_written_out[4*MAX_FILENAME_LENGTH];
	Str__copy_to_locale_string(from_name_written_out, from_path, 4*MAX_FILENAME_LENGTH);
	char to_name_written_out[4*MAX_FILENAME_LENGTH];
	Str__copy_to_locale_string(to_name_written_out, to_path, 4*MAX_FILENAME_LENGTH);
	Platform__copy_file(from_name_written_out, to_name_written_out);
	DISCARD_TEXT(from_path)
	DISCARD_TEXT(to_path)
}

#line 392 "inweb/foundation-module/Chapter 3/Filenames.w"
int Filenames__move_file(filename *from, filename *to) {
	TEMPORARY_TEXT(from_path)
	TEMPORARY_TEXT(to_path)
	WRITE_TO(from_path, "%f", from);
	WRITE_TO(to_path, "%f", to);
	char from_name_written_out[4*MAX_FILENAME_LENGTH];
	Str__copy_to_locale_string(from_name_written_out, from_path, 4*MAX_FILENAME_LENGTH);
	char to_name_written_out[4*MAX_FILENAME_LENGTH];
	Str__copy_to_locale_string(to_name_written_out, to_path, 4*MAX_FILENAME_LENGTH);
	int rv = Platform__rename_file(from_name_written_out, to_name_written_out);
	DISCARD_TEXT(from_path)
	DISCARD_TEXT(to_path)
	return rv;
}

#if defined(PLATFORM_POSIX)
#line 51 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
FILE *CIFilingSystem__fopen(const char *path, const char *mode) {
	char *topdirpath = NULL, *ciextdirpath = NULL, *cistring = NULL, *ciextname = NULL;
	char *workstring = NULL, *workstring2 = NULL;
	DIR *topdir = NULL, *extdir = NULL; FILE *handle;
	size_t length;

	
	handle = fopen(path, mode); if (handle) 
{
#line 138 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	
{
#line 148 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	if (workstring) free(workstring);
	if (workstring2) free(workstring2);
	if (topdirpath) free(topdirpath);
	if (ciextdirpath) free(ciextdirpath);
	if (cistring) free(cistring);
	if (ciextname) free(ciextname);
	if (topdir) closedir(topdir);
	if (extdir) closedir(extdir);

}
#line 138 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
	return handle;

}
#line 58 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;

	
{
#line 160 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	length = 0;
	if (path) length = (size_t) strlen(path);
	if (length < 1) { errno = ENOENT; return NULL; }

}
#line 60 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
	
{
#line 122 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	workstring = calloc(length+1, sizeof(char));
	if (workstring == NULL) { errno = ENOMEM; 
{
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	
{
#line 148 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	if (workstring) free(workstring);
	if (workstring2) free(workstring2);
	if (topdirpath) free(topdirpath);
	if (ciextdirpath) free(ciextdirpath);
	if (cistring) free(cistring);
	if (ciextname) free(ciextname);
	if (topdir) closedir(topdir);
	if (extdir) closedir(extdir);

}
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
	return NULL;

}
#line 123 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
; }
	workstring2 = calloc(length+1, sizeof(char));
	if (workstring2 == NULL) { errno = ENOMEM; 
{
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	
{
#line 148 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	if (workstring) free(workstring);
	if (workstring2) free(workstring2);
	if (topdirpath) free(topdirpath);
	if (ciextdirpath) free(ciextdirpath);
	if (cistring) free(cistring);
	if (ciextname) free(ciextname);
	if (topdir) closedir(topdir);
	if (extdir) closedir(extdir);

}
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
	return NULL;

}
#line 125 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
; }
	topdirpath = calloc(length+1, sizeof(char));
	if (topdirpath == NULL) { errno = ENOMEM; 
{
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	
{
#line 148 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	if (workstring) free(workstring);
	if (workstring2) free(workstring2);
	if (topdirpath) free(topdirpath);
	if (ciextdirpath) free(ciextdirpath);
	if (cistring) free(cistring);
	if (ciextname) free(ciextname);
	if (topdir) closedir(topdir);
	if (extdir) closedir(extdir);

}
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
	return NULL;

}
#line 127 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
; }
	ciextdirpath = calloc(length+1, sizeof(char));
	if (ciextdirpath == NULL) { errno = ENOMEM; 
{
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	
{
#line 148 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	if (workstring) free(workstring);
	if (workstring2) free(workstring2);
	if (topdirpath) free(topdirpath);
	if (ciextdirpath) free(ciextdirpath);
	if (cistring) free(cistring);
	if (ciextname) free(ciextname);
	if (topdir) closedir(topdir);
	if (extdir) closedir(extdir);

}
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
	return NULL;

}
#line 129 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
; }
	cistring = calloc(length+1, sizeof(char));
	if (cistring == NULL) { errno = ENOMEM; 
{
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	
{
#line 148 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	if (workstring) free(workstring);
	if (workstring2) free(workstring2);
	if (topdirpath) free(topdirpath);
	if (ciextdirpath) free(ciextdirpath);
	if (cistring) free(cistring);
	if (ciextname) free(ciextname);
	if (topdir) closedir(topdir);
	if (extdir) closedir(extdir);

}
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
	return NULL;

}
#line 131 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
; }
	ciextname = calloc(length+1, sizeof(char));
	if (ciextname == NULL) { errno = ENOMEM; 
{
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	
{
#line 148 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	if (workstring) free(workstring);
	if (workstring2) free(workstring2);
	if (topdirpath) free(topdirpath);
	if (ciextdirpath) free(ciextdirpath);
	if (cistring) free(cistring);
	if (ciextname) free(ciextname);
	if (topdir) closedir(topdir);
	if (extdir) closedir(extdir);

}
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
	return NULL;

}
#line 133 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
; }

}
#line 61 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
	
{
#line 179 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	char *p;
	size_t extdirindex = 0, extindex = 0, namelen = 0, dirlen = 0;

	p = CIFilingSystem__strrchr(path);
	if (p) {
		extindex = (size_t) (p - path);
		namelen = length - extindex - 1;
		strncpy(ciextname, path + extindex + 1, namelen);
	}
	ciextname[namelen] = 0;

	if (extindex > 0) strncpy(workstring, path, extindex);
	workstring[extindex] = 0;
	p = CIFilingSystem__strrchr(workstring);
	if (p) {
		extdirindex = (size_t) (p - workstring);
		strncpy(topdirpath, path, extdirindex);
	}
	topdirpath[extdirindex] = 0;

	dirlen = extindex - extdirindex;
	if (dirlen > 0) dirlen -= 1;
	strncpy(ciextdirpath, path + extdirindex + 1, dirlen);
	ciextdirpath[dirlen] = 0;

}
#line 62 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;

	topdir = opendir(topdirpath); 
	if (topdir == NULL) 
{
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	
{
#line 148 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	if (workstring) free(workstring);
	if (workstring2) free(workstring2);
	if (topdirpath) free(topdirpath);
	if (ciextdirpath) free(ciextdirpath);
	if (cistring) free(cistring);
	if (ciextname) free(ciextname);
	if (topdir) closedir(topdir);
	if (extdir) closedir(extdir);

}
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
	return NULL;

}
#line 65 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
; 

	sprintf(workstring, "%s%c%s", topdirpath, FOLDER_SEPARATOR, ciextdirpath);
	extdir = opendir(workstring); 
	if (extdir == NULL) 
{
#line 84 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	int rc = CIFilingSystem__match_in_directory(topdir, ciextdirpath, workstring);
	switch (rc) {
		case 0:
			errno = ENOENT; 
{
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	
{
#line 148 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	if (workstring) free(workstring);
	if (workstring2) free(workstring2);
	if (topdirpath) free(topdirpath);
	if (ciextdirpath) free(ciextdirpath);
	if (cistring) free(cistring);
	if (ciextname) free(ciextname);
	if (topdir) closedir(topdir);
	if (extdir) closedir(extdir);

}
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
	return NULL;

}
#line 87 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
		case 1:
			sprintf(cistring, "%s%c%s", topdirpath, FOLDER_SEPARATOR, workstring);
			extdir = opendir(cistring);
			if (extdir == NULL) {
				errno = ENOENT; 
{
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	
{
#line 148 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	if (workstring) free(workstring);
	if (workstring2) free(workstring2);
	if (topdirpath) free(topdirpath);
	if (ciextdirpath) free(ciextdirpath);
	if (cistring) free(cistring);
	if (ciextname) free(ciextname);
	if (topdir) closedir(topdir);
	if (extdir) closedir(extdir);

}
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
	return NULL;

}
#line 92 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
			}
			break;
		default:
			errno = EBADF; 
{
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	
{
#line 148 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	if (workstring) free(workstring);
	if (workstring2) free(workstring2);
	if (topdirpath) free(topdirpath);
	if (ciextdirpath) free(ciextdirpath);
	if (cistring) free(cistring);
	if (ciextname) free(ciextname);
	if (topdir) closedir(topdir);
	if (extdir) closedir(extdir);

}
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
	return NULL;

}
#line 96 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
	}

}
#line 69 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"

	else strcpy(cistring, workstring);

	sprintf(workstring, "%s%c%s", cistring, FOLDER_SEPARATOR, ciextname);
	handle = fopen(workstring, mode); 
	if (handle) 
{
#line 138 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	
{
#line 148 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	if (workstring) free(workstring);
	if (workstring2) free(workstring2);
	if (topdirpath) free(topdirpath);
	if (ciextdirpath) free(ciextdirpath);
	if (cistring) free(cistring);
	if (ciextname) free(ciextname);
	if (topdir) closedir(topdir);
	if (extdir) closedir(extdir);

}
#line 138 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
	return handle;

}
#line 74 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;

	
{
#line 103 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	int rc = CIFilingSystem__match_in_directory(extdir, ciextname, workstring);

	switch (rc) {
		case 0:
			errno = ENOENT; 
{
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	
{
#line 148 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	if (workstring) free(workstring);
	if (workstring2) free(workstring2);
	if (topdirpath) free(topdirpath);
	if (ciextdirpath) free(ciextdirpath);
	if (cistring) free(cistring);
	if (ciextname) free(ciextname);
	if (topdir) closedir(topdir);
	if (extdir) closedir(extdir);

}
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
	return NULL;

}
#line 107 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
		case 1:
			sprintf(workstring2, "%s%c%s", cistring, FOLDER_SEPARATOR, workstring);
			workstring2[length] = 0;
			handle = fopen(workstring2, mode);
			if (handle) 
{
#line 138 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	
{
#line 148 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	if (workstring) free(workstring);
	if (workstring2) free(workstring2);
	if (topdirpath) free(topdirpath);
	if (ciextdirpath) free(ciextdirpath);
	if (cistring) free(cistring);
	if (ciextname) free(ciextname);
	if (topdir) closedir(topdir);
	if (extdir) closedir(extdir);

}
#line 138 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
	return handle;

}
#line 112 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
			errno = ENOENT; 
{
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	
{
#line 148 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	if (workstring) free(workstring);
	if (workstring2) free(workstring2);
	if (topdirpath) free(topdirpath);
	if (ciextdirpath) free(ciextdirpath);
	if (cistring) free(cistring);
	if (ciextname) free(ciextname);
	if (topdir) closedir(topdir);
	if (extdir) closedir(extdir);

}
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
	return NULL;

}
#line 113 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
		default:
			errno = EBADF; 
{
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	
{
#line 148 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
	if (workstring) free(workstring);
	if (workstring2) free(workstring2);
	if (topdirpath) free(topdirpath);
	if (ciextdirpath) free(ciextdirpath);
	if (cistring) free(cistring);
	if (ciextname) free(ciextname);
	if (topdir) closedir(topdir);
	if (extdir) closedir(extdir);

}
#line 144 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
	return NULL;

}
#line 115 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
	}

}
#line 76 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
;
}
#endif

#line 209 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
char *CIFilingSystem__strrchr(const char *p) {
	const char *q = NULL;
	while (*p) {
		if (Platform__is_folder_separator((inchar32_t) (*p))) q = p;
		p++;
	}
	return (char *) q;
}

#line 229 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
int CIFilingSystem__match_in_directory(void *vd,
	char *name, char *last_match) {
	DIR *d = (DIR *) vd;
	struct dirent *dirp;
	int rc = 0;

	last_match[0] = 0;
	while ((dirp = readdir(d)) != NULL) {
		if (strcasecmp(name, dirp->d_name) == 0) {
			rc++;
			strcpy(last_match, dirp->d_name);
		}
	}
	return rc;
}

#if !defined(PLATFORM_POSIX)
#line 249 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
FILE *CIFilingSystem__fopen(const char *path, const char *mode) {
	return fopen(path, mode);
}
#endif

#line 14 "inweb/foundation-module/Chapter 3/Shell.w"
void Shell__quote_path(OUTPUT_STREAM, pathname *P) {
	TEMPORARY_TEXT(FN)
	WRITE_TO(FN, "%p", P);
	Shell__quote_text(OUT, FN);
	DISCARD_TEXT(FN)
}

#line 21 "inweb/foundation-module/Chapter 3/Shell.w"
void Shell__quote_file(OUTPUT_STREAM, filename *F) {
	TEMPORARY_TEXT(FN)
	WRITE_TO(FN, "%f", F);
	Shell__quote_text(OUT, FN);
	DISCARD_TEXT(FN)
}

#line 28 "inweb/foundation-module/Chapter 3/Shell.w"
void Shell__plain(OUTPUT_STREAM, char *raw) {
	WRITE("%s", raw);
}

#line 32 "inweb/foundation-module/Chapter 3/Shell.w"
void Shell__plain_text(OUTPUT_STREAM, text_stream *raw) {
	WRITE("%S", raw);
}

#line 36 "inweb/foundation-module/Chapter 3/Shell.w"
void Shell__quote_text(OUTPUT_STREAM, text_stream *raw) {
	PUT(SHELL_QUOTE_CHARACTER);
	LOOP_THROUGH_TEXT(pos, raw) {
		inchar32_t c = Str__get(pos);
		if (c == SHELL_QUOTE_CHARACTER) PUT('\\');
		PUT(c);
	}
	PUT(SHELL_QUOTE_CHARACTER);
	PUT(' ');
}

#line 50 "inweb/foundation-module/Chapter 3/Shell.w"
void Shell__apply(char *command, filename *F) {
	TEMPORARY_TEXT(COMMAND)
	Shell__plain(COMMAND, command);
	Shell__plain(COMMAND, " ");
	Shell__quote_file(COMMAND, F);
	Shell__run(COMMAND);
	DISCARD_TEXT(COMMAND)
}
void Shell__apply_S(text_stream *command, filename *F) {
	TEMPORARY_TEXT(COMMAND)
	Shell__plain_text(COMMAND, command);
	Shell__plain(COMMAND, " ");
	Shell__quote_file(COMMAND, F);
	Shell__run(COMMAND);
	DISCARD_TEXT(COMMAND)
}

#line 70 "inweb/foundation-module/Chapter 3/Shell.w"
void Shell__rm(filename *F) {
	Shell__apply("rm", F);
}

#line 74 "inweb/foundation-module/Chapter 3/Shell.w"
void Shell__copy(filename *F, pathname *T, char *options) {
	TEMPORARY_TEXT(COMMAND)
	Shell__plain(COMMAND, "cp ");
	Shell__plain(COMMAND, options);
	Shell__plain(COMMAND, " ");
	Shell__quote_file(COMMAND, F);
	Shell__quote_path(COMMAND, T);
	Shell__run(COMMAND);
	DISCARD_TEXT(COMMAND)
}

#line 89 "inweb/foundation-module/Chapter 3/Shell.w"
void Shell__redirect(OUTPUT_STREAM, filename *F) {
	Shell__plain(OUT, ">");
	Shell__quote_file(OUT, F);
	Shell__plain(OUT, "2>&1");
}

#line 105 "inweb/foundation-module/Chapter 3/Shell.w"
int shell_verbosity = FALSE;
void Shell__verbose(void) {
	shell_verbosity = TRUE;
}

#line 110 "inweb/foundation-module/Chapter 3/Shell.w"
int Shell__run(OUTPUT_STREAM) {
	if (shell_verbosity) PRINT("shell: %S\n", OUT);
	LOGIF(SHELL_USAGE, "shell: %S\n", OUT);
	char spool[SPOOL_LENGTH];
	Streams__write_as_locale_string(spool, OUT, SPOOL_LENGTH);
	if (debugger_mode) {
		WRITE_TO(STDOUT, "debugger mode suppressing shell command: %S\n", OUT);
		return 0;
	}
	int rv = Platform__system(spool);
	if (rv == -1) {
		WRITE_TO(STDERR, "shell: %S\n", OUT);
		internal_error("OS shell error");
	}
	if (rv == 127) {
		WRITE_TO(STDERR, "shell: %S\n", OUT);
		internal_error("Execution of the shell failed");
	}
	return rv;
}

#line 18 "inweb/foundation-module/Chapter 3/Directories.w"
scan_directory *Directories__open_from(text_stream *name) {
	scan_directory *D = CREATE(scan_directory);
	Str__copy_to_locale_string(D->directory_name_written_out, name, 4*MAX_FILENAME_LENGTH);
	D->directory_handle = Platform__opendir(D->directory_name_written_out);
	if (D->directory_handle == NULL) return NULL;
	return D;
}

#line 26 "inweb/foundation-module/Chapter 3/Directories.w"
scan_directory *Directories__open(pathname *P) {
	TEMPORARY_TEXT(pn)
	WRITE_TO(pn, "%p", P);
	scan_directory *D = Directories__open_from(pn);
	DISCARD_TEXT(pn)
	return D;
}

#line 34 "inweb/foundation-module/Chapter 3/Directories.w"
int Directories__next(scan_directory *D, text_stream *leafname) {
	char leafname_Cs[MAX_FILENAME_LENGTH];
	int rv = TRUE;
	while (rv) {
		rv = Platform__readdir(D->directory_handle, D->directory_name_written_out, leafname_Cs);
		if (leafname_Cs[0] != '.') break;
	}
	Str__clear(leafname);
	if (rv) Streams__write_locale_string(leafname, leafname_Cs);
	return rv;
}

#line 46 "inweb/foundation-module/Chapter 3/Directories.w"
void Directories__close(scan_directory *D) {
	Platform__closedir(D->directory_handle);
}

#line 54 "inweb/foundation-module/Chapter 3/Directories.w"
int Directories__exists(pathname *P) {
	scan_directory *TRY = Directories__open(P);
	if (TRY == NULL) return FALSE;
	Directories__close(TRY);
	return TRUE;
}

#line 73 "inweb/foundation-module/Chapter 3/Directories.w"
linked_list *Directories__listing(pathname *P) {
	int capacity = 4, used = 0;
	text_stream **listing_array = (text_stream **)
		(Memory__calloc(capacity, sizeof(text_stream *), ARRAY_SORTING_MREASON));
	scan_directory *D = Directories__open(P);
	if (D) {
		text_stream *entry = Str__new();
		while (Directories__next(D, entry)) {
			if (used == capacity) {
				int new_capacity = 4*capacity;
				text_stream **new_listing_array = (text_stream **)
					(Memory__calloc(new_capacity, sizeof(text_stream *), ARRAY_SORTING_MREASON));
				for (int i=0; i<used; i++) new_listing_array[i] = listing_array[i];
				listing_array = new_listing_array;
				capacity = new_capacity;
			}
			listing_array[used++] = entry;
			entry = Str__new();
		}
		Directories__close(D);
	}
	qsort(listing_array, (size_t) used, sizeof(text_stream *), Directories__compare_names);
	linked_list *L = NEW_LINKED_LIST(text_stream);
	for (int i=0; i<used; i++) ADD_TO_LINKED_LIST(listing_array[i], text_stream, L);
	Memory__I7_free(listing_array, ARRAY_SORTING_MREASON, capacity*((int) sizeof(text_stream *)));
	return L;
}

#line 101 "inweb/foundation-module/Chapter 3/Directories.w"
int Directories__compare_names(const void *ent1, const void *ent2) {
	text_stream *tx1 = *((text_stream **) ent1);
	text_stream *tx2 = *((text_stream **) ent2);
	return Str__cmp_insensitive(tx1, tx2);
}

#line 113 "inweb/foundation-module/Chapter 3/Directories.w"
int Directories__rename(pathname *P, text_stream *new_name) {
	text_stream *old_name = Pathnames__directory_name(P);
	if (Str__eq(old_name, new_name)) return TRUE;
	pathname *Q = Pathnames__down(Pathnames__up(P), new_name);
	TEMPORARY_TEXT(old_path)
	TEMPORARY_TEXT(new_path)
	WRITE_TO(old_path, "%p", P);
	WRITE_TO(new_path, "%p", Q);
	char old_name_written_out[4*MAX_FILENAME_LENGTH];
	Str__copy_to_locale_string(old_name_written_out, old_path, 4*MAX_FILENAME_LENGTH);
	char new_name_written_out[4*MAX_FILENAME_LENGTH];
	Str__copy_to_locale_string(new_name_written_out, new_path, 4*MAX_FILENAME_LENGTH);
	int rv = Platform__rename_directory(old_name_written_out, new_name_written_out);
	if (rv) {
		Str__clear(P->intermediate);
		Str__copy(P->intermediate, new_name);
	}
	DISCARD_TEXT(old_path)
	DISCARD_TEXT(new_path)
	return rv;
}

#line 142 "inweb/foundation-module/Chapter 3/Directories.w"
int Directories__delete_contents(pathname *P, text_stream *extension) {
	return Directories__delete_contents_inner(P, extension, FALSE);
}

#line 146 "inweb/foundation-module/Chapter 3/Directories.w"
int Directories__delete_contents_recursively(pathname *P, text_stream *extension) {
	return Directories__delete_contents_inner(P, extension, TRUE);
}

#line 150 "inweb/foundation-module/Chapter 3/Directories.w"
int Directories__delete_contents_inner(pathname *P, text_stream *extension, int recurse) {
	linked_list *L = Directories__listing(P);
	text_stream *entry;
	LOOP_OVER_LINKED_LIST(entry, text_stream, L) {
		if (Platform__is_folder_separator(Str__get_last_char(entry))) {
			if (recurse) {
				Str__delete_last_character(entry);
				Directories__delete_contents_inner(Pathnames__down(P, entry), extension, recurse);
			}
		} else {
			filename *F = Filenames__in(P, entry);
			TEMPORARY_TEXT(ext)
			Filenames__write_extension(ext, F);
			if (((Str__len(extension) == 0) && (Str__len(ext) > 0)) ||
				(Str__eq(extension, ext)))
				BinaryFiles__delete(F);
			DISCARD_TEXT(ext)
		}
	}
	return 0;
}

#line 9 "inweb/foundation-module/Chapter 3/Time.w"
time_t right_now;
struct tm *the_present = NULL;
int fix_time_mode = FALSE;

#line 13 "inweb/foundation-module/Chapter 3/Time.w"
void Time__begin(void) {
	time_t right_now = time(NULL);
	the_present = localtime(&right_now);
	fix_time_mode = FALSE;
}

#line 26 "inweb/foundation-module/Chapter 3/Time.w"
void Time__fix(void) {
	struct tm start;
	start.tm_sec = 0; start.tm_min = 0; start.tm_hour = 11;
	start.tm_mday = 28; start.tm_mon = 3; start.tm_year = 116; start.tm_isdst = -1;
	time_t pretend_time = mktime(&start);
	the_present = localtime(&pretend_time);
	fix_time_mode = TRUE;
}

#line 35 "inweb/foundation-module/Chapter 3/Time.w"
int Time__fixed(void) {
	return fix_time_mode;
}

#line 79 "inweb/foundation-module/Chapter 3/Time.w"
void Time__easter(int year, int *d, int *m) {
	int c, y, k, i, n, j, l;
	y = year;
	c = y/100;
	n = y-19*(y/19);
	k = (c-17)/25;
	i = c-c/4-(c-k)/3+19*n+15;
	i = i-30*(i/30);
	i = i-(i/28)*(1-(i/28)*(29/(i+1))*((21-n)/11));
	j = y+y/4+i+2-c+c/4;
	j = j-7*(j/7);
	l = i-j;
	*m = 3+(l+40)/44;
	*d = l+28-31*(*m/4);
}

#line 102 "inweb/foundation-module/Chapter 3/Time.w"
int Time__feast(void) {
	int this_month = the_present->tm_mon + 1;
	int this_day = the_present->tm_mday;
	int this_year = the_present->tm_year + 1900;

	int m, d;
	Time__easter(this_year, &m, &d);

	if ((this_month == m) && (this_day >= d-2) && (this_day <= d+1))
		return EASTER_FEAST; 
	if ((this_year == 2018) && (this_month == 3) && (this_day >= 30))
		return EASTER_FEAST; 

	if ((this_month == 12) && (this_day >= 25))
		return CHRISTMAS_FEAST; 

	return NON_FEAST;
}

#line 144 "inweb/foundation-module/Chapter 3/Time.w"
stopwatch_timer *Time__start_stopwatch(stopwatch_timer *within, text_stream *name) {
	stopwatch_timer *st = CREATE(stopwatch_timer);
	st->event = Str__duplicate(name);
	st->start_time = clock();
	st->end_time = st->start_time;
	st->time_taken = 0;
	st->stages_chronological = NEW_LINKED_LIST(stopwatch_timer);
	st->stages_sorted = NULL;
	st->running = TRUE;
	if (within) {
		if (within->running == FALSE)
			internal_error("stopwatch started in event not under way");
		ADD_TO_LINKED_LIST(st, stopwatch_timer, within->stages_chronological);
	}
	return st;
}

#line 165 "inweb/foundation-module/Chapter 3/Time.w"
int Time__stop_stopwatch(stopwatch_timer *st) {
	if (st->running == FALSE) internal_error("already stopped");
	st->running = FALSE;
	st->end_time = clock();
	st->time_taken +=
		(((int) (st->end_time)) - ((int) (st->start_time))) / ((int) (CLOCKS_PER_SEC/100));
	int N = LinkedLists__len(st->stages_chronological);
	if (N > 0) 
{
#line 177 "inweb/foundation-module/Chapter 3/Time.w"
	st->stages_sorted = NEW_LINKED_LIST(stopwatch_timer);
	stopwatch_timer **as_array = (stopwatch_timer **)
		(Memory__calloc(N, sizeof(stopwatch_timer *), ARRAY_SORTING_MREASON));
	stopwatch_timer *sst; int i = 0;
	LOOP_OVER_LINKED_LIST(sst, stopwatch_timer, st->stages_chronological)
		as_array[i++] = sst;
	qsort(as_array, (size_t) N, sizeof(stopwatch_timer *), Time__compare_watches);
	for (i=0; i<N; i++)
		ADD_TO_LINKED_LIST(as_array[i], stopwatch_timer, st->stages_sorted);
	Memory__I7_array_free(as_array,
		ARRAY_SORTING_MREASON, N, sizeof(stopwatch_timer *));

}
#line 172 "inweb/foundation-module/Chapter 3/Time.w"
;
	return st->time_taken;
}

#line 192 "inweb/foundation-module/Chapter 3/Time.w"
int Time__compare_watches(const void *w1, const void *w2) {
	const stopwatch_timer **st1 = (const stopwatch_timer **) w1;
	const stopwatch_timer **st2 = (const stopwatch_timer **) w2;
	if ((*st1 == NULL) || (*st2 == NULL))
		internal_error("Disaster while sorting stopwatch timings");
	int t1 = (*st1)->time_taken, t2 = (*st2)->time_taken;
	if (t1 > t2) return -1;
	if (t1 < t2) return 1;
	return Str__cmp((*st1)->event, (*st2)->event);
}

#line 207 "inweb/foundation-module/Chapter 3/Time.w"
void Time__resume_stopwatch(stopwatch_timer *st) {
	if (st->running) internal_error("already running");
	st->running = TRUE;
	st->start_time = clock();
	st->end_time = st->start_time;
}

#line 219 "inweb/foundation-module/Chapter 3/Time.w"
void Time__log_timing(stopwatch_timer *st, int total) {
	if (st) {
		int N = 1000*st->time_taken/total;
		if (N > 0) {
			LOG("%3d.%d%% in %S\n", N/10, N%10, st->event);
			LOG_INDENT;
			int T = 0, no_details = 0;
			if (st->stages_sorted) {
				stopwatch_timer *sst;
				LOOP_OVER_LINKED_LIST(sst, stopwatch_timer, st->stages_sorted) {
					no_details++;
					T += sst->time_taken;
					Time__log_timing(sst, total);
				}
			}
			if (no_details > 0) {
				int M = N - 1000*T/total;
				if (M > 0) LOG("%3d.%d%% not specifically accounted for\n", M/10, M%10);
			}
			LOG_OUTDENT;
		}
	}
}

#line 8 "inweb/foundation-module/Chapter 4/Characters.w"
inchar32_t Characters__tolower(inchar32_t c) {
	return (inchar32_t) tolower((int) c);
}
inchar32_t Characters__toupper(inchar32_t c) {
	return (inchar32_t) toupper((int) c);
}
int Characters__isalpha(inchar32_t c) {
	return isalpha((int) c);
}
int Characters__isdigit(inchar32_t c) {
	return isdigit((int) c);
}
int Characters__isupper(inchar32_t c) {
	return isupper((int) c);
}
int Characters__islower(inchar32_t c) {
	return islower((int) c);
}
int Characters__isalnum(inchar32_t c) {
	return isalnum((int) c);
}
int Characters__iscntrl(inchar32_t c) {
	return (c < 32);
}
int Characters__vowel(inchar32_t c) {
	if ((c == 'a') || (c == 'e') || (c == 'i') || (c == 'o') || (c == 'u')) return TRUE;
	return FALSE;
}

#line 40 "inweb/foundation-module/Chapter 4/Characters.w"
int Characters__is_space_or_tab(inchar32_t c) {
	if ((c == ' ') || (c == '\t')) return TRUE;
	return FALSE;
}
int Characters__is_whitespace(inchar32_t c) {
	if ((c == ' ') || (c == '\t') || (c == '\n')) return TRUE;
	return FALSE;
}

#line 54 "inweb/foundation-module/Chapter 4/Characters.w"
int Characters__is_babel_whitespace(inchar32_t c) {
	if ((c == ' ') || (c == '\t') || (c == '\x0a')
		|| (c == '\x0d') || (c == NEWLINE_IN_STRING)) return TRUE;
	return FALSE;
}

#line 64 "inweb/foundation-module/Chapter 4/Characters.w"
int Characters__is_Unicode_whitespace(inchar32_t c) {
	if (c == 0x0009) return TRUE;
	if (c == 0x000A) return TRUE;
	if (c == 0x000C) return TRUE;
	if (c == 0x000D) return TRUE;
	if (c == 0x0020) return TRUE;
	if (c == 0x00A0) return TRUE; 
	if (c == 0x1680) return TRUE; 
	if (c == 0x2000) return TRUE; 
	if (c == 0x2001) return TRUE; 
	if (c == 0x2002) return TRUE; 
	if (c == 0x2003) return TRUE; 
	if (c == 0x2004) return TRUE; 
	if (c == 0x2005) return TRUE; 
	if (c == 0x2006) return TRUE; 
	if (c == 0x2007) return TRUE; 
	if (c == 0x2008) return TRUE; 
	if (c == 0x2009) return TRUE; 
	if (c == 0x200A) return TRUE; 
	if (c == 0x202F) return TRUE; 
	if (c == 0x205F) return TRUE; 
	if (c == 0x3000) return TRUE; 
	return FALSE;
}

#line 93 "inweb/foundation-module/Chapter 4/Characters.w"
int Characters__is_ASCII_punctuation(inchar32_t c) {
	if ((c >= 0x0021) && (c <= 0x002F)) return TRUE;
	if ((c >= 0x003A) && (c <= 0x0040)) return TRUE;
	if ((c >= 0x005B) && (c <= 0x0060)) return TRUE;
	if ((c >= 0x007B) && (c <= 0x007E)) return TRUE;
	return FALSE;
}

#line 106 "inweb/foundation-module/Chapter 4/Characters.w"
int Characters__is_Unicode_punctuation(inchar32_t c) {
	if (c < 0x80) return Characters__is_ASCII_punctuation(c);
	if (c == 0x00A1) return TRUE; 
	if (c == 0x00A7) return TRUE; 
	if (c == 0x00AB) return TRUE; 
	if (c == 0x00B6) return TRUE; 
	if (c == 0x00B7) return TRUE; 
	if (c == 0x00BB) return TRUE; 
	if (c == 0x00BF) return TRUE; 
	if (c < 0x0100) return FALSE;
	if (c == 0x037E) return TRUE; 
	if (c == 0x0387) return TRUE; 
	if (c == 0x055A) return TRUE; 
	if (c == 0x055B) return TRUE; 
	if (c == 0x055C) return TRUE; 
	if (c == 0x055D) return TRUE; 
	if (c == 0x055E) return TRUE; 
	if (c == 0x055F) return TRUE; 
	if (c == 0x0589) return TRUE; 
	if (c == 0x058A) return TRUE; 
	if (c == 0x05BE) return TRUE; 
	if (c == 0x05C0) return TRUE; 
	if (c == 0x05C3) return TRUE; 
	if (c == 0x05C6) return TRUE; 
	if (c == 0x05F3) return TRUE; 
	if (c == 0x05F4) return TRUE; 
	if (c == 0x0609) return TRUE; 
	if (c == 0x060A) return TRUE; 
	if (c == 0x060C) return TRUE; 
	if (c == 0x060D) return TRUE; 
	if (c == 0x061B) return TRUE; 
	if (c == 0x061D) return TRUE; 
	if (c == 0x061E) return TRUE; 
	if (c == 0x061F) return TRUE; 
	if (c == 0x066A) return TRUE; 
	if (c == 0x066B) return TRUE; 
	if (c == 0x066C) return TRUE; 
	if (c == 0x066D) return TRUE; 
	if (c == 0x06D4) return TRUE; 
	if (c == 0x0700) return TRUE; 
	if (c == 0x0701) return TRUE; 
	if (c == 0x0702) return TRUE; 
	if (c == 0x0703) return TRUE; 
	if (c == 0x0704) return TRUE; 
	if (c == 0x0705) return TRUE; 
	if (c == 0x0706) return TRUE; 
	if (c == 0x0707) return TRUE; 
	if (c == 0x0708) return TRUE; 
	if (c == 0x0709) return TRUE; 
	if (c == 0x070A) return TRUE; 
	if (c == 0x070B) return TRUE; 
	if (c == 0x070C) return TRUE; 
	if (c == 0x070D) return TRUE; 
	if (c == 0x07F7) return TRUE; 
	if (c == 0x07F8) return TRUE; 
	if (c == 0x07F9) return TRUE; 
	if (c == 0x0830) return TRUE; 
	if (c == 0x0831) return TRUE; 
	if (c == 0x0832) return TRUE; 
	if (c == 0x0833) return TRUE; 
	if (c == 0x0834) return TRUE; 
	if (c == 0x0835) return TRUE; 
	if (c == 0x0836) return TRUE; 
	if (c == 0x0837) return TRUE; 
	if (c == 0x0838) return TRUE; 
	if (c == 0x0839) return TRUE; 
	if (c == 0x083A) return TRUE; 
	if (c == 0x083B) return TRUE; 
	if (c == 0x083C) return TRUE; 
	if (c == 0x083D) return TRUE; 
	if (c == 0x083E) return TRUE; 
	if (c == 0x085E) return TRUE; 
	if (c == 0x0964) return TRUE; 
	if (c == 0x0965) return TRUE; 
	if (c == 0x0970) return TRUE; 
	if (c == 0x09FD) return TRUE; 
	if (c == 0x0A76) return TRUE; 
	if (c == 0x0AF0) return TRUE; 
	if (c == 0x0C77) return TRUE; 
	if (c == 0x0C84) return TRUE; 
	if (c == 0x0DF4) return TRUE; 
	if (c == 0x0E4F) return TRUE; 
	if (c == 0x0E5A) return TRUE; 
	if (c == 0x0E5B) return TRUE; 
	if (c == 0x0F04) return TRUE; 
	if (c == 0x0F05) return TRUE; 
	if (c == 0x0F06) return TRUE; 
	if (c == 0x0F07) return TRUE; 
	if (c == 0x0F08) return TRUE; 
	if (c == 0x0F09) return TRUE; 
	if (c == 0x0F0A) return TRUE; 
	if (c == 0x0F0B) return TRUE; 
	if (c == 0x0F0C) return TRUE; 
	if (c == 0x0F0D) return TRUE; 
	if (c == 0x0F0E) return TRUE; 
	if (c == 0x0F0F) return TRUE; 
	if (c == 0x0F10) return TRUE; 
	if (c == 0x0F11) return TRUE; 
	if (c == 0x0F12) return TRUE; 
	if (c == 0x0F14) return TRUE; 
	if (c == 0x0F3A) return TRUE; 
	if (c == 0x0F3B) return TRUE; 
	if (c == 0x0F3C) return TRUE; 
	if (c == 0x0F3D) return TRUE; 
	if (c == 0x0F85) return TRUE; 
	if (c == 0x0FD0) return TRUE; 
	if (c == 0x0FD1) return TRUE; 
	if (c == 0x0FD2) return TRUE; 
	if (c == 0x0FD3) return TRUE; 
	if (c == 0x0FD4) return TRUE; 
	if (c == 0x0FD9) return TRUE; 
	if (c == 0x0FDA) return TRUE; 
	if (c < 0x01000) return FALSE;
	if (c == 0x104A) return TRUE; 
	if (c == 0x104B) return TRUE; 
	if (c == 0x104C) return TRUE; 
	if (c == 0x104D) return TRUE; 
	if (c == 0x104E) return TRUE; 
	if (c == 0x104F) return TRUE; 
	if (c == 0x10FB) return TRUE; 
	if (c == 0x1360) return TRUE; 
	if (c == 0x1361) return TRUE; 
	if (c == 0x1362) return TRUE; 
	if (c == 0x1363) return TRUE; 
	if (c == 0x1364) return TRUE; 
	if (c == 0x1365) return TRUE; 
	if (c == 0x1366) return TRUE; 
	if (c == 0x1367) return TRUE; 
	if (c == 0x1368) return TRUE; 
	if (c == 0x1400) return TRUE; 
	if (c == 0x166E) return TRUE; 
	if (c == 0x169B) return TRUE; 
	if (c == 0x169C) return TRUE; 
	if (c == 0x16EB) return TRUE; 
	if (c == 0x16EC) return TRUE; 
	if (c == 0x16ED) return TRUE; 
	if (c == 0x1735) return TRUE; 
	if (c == 0x1736) return TRUE; 
	if (c == 0x17D4) return TRUE; 
	if (c == 0x17D5) return TRUE; 
	if (c == 0x17D6) return TRUE; 
	if (c == 0x17D8) return TRUE; 
	if (c == 0x17D9) return TRUE; 
	if (c == 0x17DA) return TRUE; 
	if (c == 0x1800) return TRUE; 
	if (c == 0x1801) return TRUE; 
	if (c == 0x1802) return TRUE; 
	if (c == 0x1803) return TRUE; 
	if (c == 0x1804) return TRUE; 
	if (c == 0x1805) return TRUE; 
	if (c == 0x1806) return TRUE; 
	if (c == 0x1807) return TRUE; 
	if (c == 0x1808) return TRUE; 
	if (c == 0x1809) return TRUE; 
	if (c == 0x180A) return TRUE; 
	if (c == 0x1944) return TRUE; 
	if (c == 0x1945) return TRUE; 
	if (c == 0x1A1E) return TRUE; 
	if (c == 0x1A1F) return TRUE; 
	if (c == 0x1AA0) return TRUE; 
	if (c == 0x1AA1) return TRUE; 
	if (c == 0x1AA2) return TRUE; 
	if (c == 0x1AA3) return TRUE; 
	if (c == 0x1AA4) return TRUE; 
	if (c == 0x1AA5) return TRUE; 
	if (c == 0x1AA6) return TRUE; 
	if (c == 0x1AA8) return TRUE; 
	if (c == 0x1AA9) return TRUE; 
	if (c == 0x1AAA) return TRUE; 
	if (c == 0x1AAB) return TRUE; 
	if (c == 0x1AAC) return TRUE; 
	if (c == 0x1AAD) return TRUE; 
	if (c == 0x1B5A) return TRUE; 
	if (c == 0x1B5B) return TRUE; 
	if (c == 0x1B5C) return TRUE; 
	if (c == 0x1B5D) return TRUE; 
	if (c == 0x1B5E) return TRUE; 
	if (c == 0x1B5F) return TRUE; 
	if (c == 0x1B60) return TRUE; 
	if (c == 0x1B7D) return TRUE; 
	if (c == 0x1B7E) return TRUE; 
	if (c == 0x1BFC) return TRUE; 
	if (c == 0x1BFD) return TRUE; 
	if (c == 0x1BFE) return TRUE; 
	if (c == 0x1BFF) return TRUE; 
	if (c == 0x1C3B) return TRUE; 
	if (c == 0x1C3C) return TRUE; 
	if (c == 0x1C3D) return TRUE; 
	if (c == 0x1C3E) return TRUE; 
	if (c == 0x1C3F) return TRUE; 
	if (c == 0x1C7E) return TRUE; 
	if (c == 0x1C7F) return TRUE; 
	if (c == 0x1CC0) return TRUE; 
	if (c == 0x1CC1) return TRUE; 
	if (c == 0x1CC2) return TRUE; 
	if (c == 0x1CC3) return TRUE; 
	if (c == 0x1CC4) return TRUE; 
	if (c == 0x1CC5) return TRUE; 
	if (c == 0x1CC6) return TRUE; 
	if (c == 0x1CC7) return TRUE; 
	if (c == 0x1CD3) return TRUE; 
	if (c == 0x2010) return TRUE; 
	if (c == 0x2011) return TRUE; 
	if (c == 0x2012) return TRUE; 
	if (c == 0x2013) return TRUE; 
	if (c == 0x2014) return TRUE; 
	if (c == 0x2015) return TRUE; 
	if (c == 0x2016) return TRUE; 
	if (c == 0x2017) return TRUE; 
	if (c == 0x2018) return TRUE; 
	if (c == 0x2019) return TRUE; 
	if (c == 0x201A) return TRUE; 
	if (c == 0x201B) return TRUE; 
	if (c == 0x201C) return TRUE; 
	if (c == 0x201D) return TRUE; 
	if (c == 0x201E) return TRUE; 
	if (c == 0x201F) return TRUE; 
	if (c == 0x2020) return TRUE; 
	if (c == 0x2021) return TRUE; 
	if (c == 0x2022) return TRUE; 
	if (c == 0x2023) return TRUE; 
	if (c == 0x2024) return TRUE; 
	if (c == 0x2025) return TRUE; 
	if (c == 0x2026) return TRUE; 
	if (c == 0x2027) return TRUE; 
	if (c == 0x2030) return TRUE; 
	if (c == 0x2031) return TRUE; 
	if (c == 0x2032) return TRUE; 
	if (c == 0x2033) return TRUE; 
	if (c == 0x2034) return TRUE; 
	if (c == 0x2035) return TRUE; 
	if (c == 0x2036) return TRUE; 
	if (c == 0x2037) return TRUE; 
	if (c == 0x2038) return TRUE; 
	if (c == 0x2039) return TRUE; 
	if (c == 0x203A) return TRUE; 
	if (c == 0x203B) return TRUE; 
	if (c == 0x203C) return TRUE; 
	if (c == 0x203D) return TRUE; 
	if (c == 0x203E) return TRUE; 
	if (c == 0x203F) return TRUE; 
	if (c == 0x2040) return TRUE; 
	if (c == 0x2041) return TRUE; 
	if (c == 0x2042) return TRUE; 
	if (c == 0x2043) return TRUE; 
	if (c == 0x2045) return TRUE; 
	if (c == 0x2046) return TRUE; 
	if (c == 0x2047) return TRUE; 
	if (c == 0x2048) return TRUE; 
	if (c == 0x2049) return TRUE; 
	if (c == 0x204A) return TRUE; 
	if (c == 0x204B) return TRUE; 
	if (c == 0x204C) return TRUE; 
	if (c == 0x204D) return TRUE; 
	if (c == 0x204E) return TRUE; 
	if (c == 0x204F) return TRUE; 
	if (c == 0x2050) return TRUE; 
	if (c == 0x2051) return TRUE; 
	if (c == 0x2053) return TRUE; 
	if (c == 0x2054) return TRUE; 
	if (c == 0x2055) return TRUE; 
	if (c == 0x2056) return TRUE; 
	if (c == 0x2057) return TRUE; 
	if (c == 0x2058) return TRUE; 
	if (c == 0x2059) return TRUE; 
	if (c == 0x205A) return TRUE; 
	if (c == 0x205B) return TRUE; 
	if (c == 0x205C) return TRUE; 
	if (c == 0x205D) return TRUE; 
	if (c == 0x205E) return TRUE; 
	if (c == 0x207D) return TRUE; 
	if (c == 0x207E) return TRUE; 
	if (c == 0x208D) return TRUE; 
	if (c == 0x208E) return TRUE; 
	if (c == 0x2308) return TRUE; 
	if (c == 0x2309) return TRUE; 
	if (c == 0x230A) return TRUE; 
	if (c == 0x230B) return TRUE; 
	if (c == 0x2329) return TRUE; 
	if (c == 0x232A) return TRUE; 
	if (c == 0x2768) return TRUE; 
	if (c == 0x2769) return TRUE; 
	if (c == 0x276A) return TRUE; 
	if (c == 0x276B) return TRUE; 
	if (c == 0x276C) return TRUE; 
	if (c == 0x276D) return TRUE; 
	if (c == 0x276E) return TRUE; 
	if (c == 0x276F) return TRUE; 
	if (c == 0x2770) return TRUE; 
	if (c == 0x2771) return TRUE; 
	if (c == 0x2772) return TRUE; 
	if (c == 0x2773) return TRUE; 
	if (c == 0x2774) return TRUE; 
	if (c == 0x2775) return TRUE; 
	if (c == 0x27C5) return TRUE; 
	if (c == 0x27C6) return TRUE; 
	if (c == 0x27E6) return TRUE; 
	if (c == 0x27E7) return TRUE; 
	if (c == 0x27E8) return TRUE; 
	if (c == 0x27E9) return TRUE; 
	if (c == 0x27EA) return TRUE; 
	if (c == 0x27EB) return TRUE; 
	if (c == 0x27EC) return TRUE; 
	if (c == 0x27ED) return TRUE; 
	if (c == 0x27EE) return TRUE; 
	if (c == 0x27EF) return TRUE; 
	if (c == 0x2983) return TRUE; 
	if (c == 0x2984) return TRUE; 
	if (c == 0x2985) return TRUE; 
	if (c == 0x2986) return TRUE; 
	if (c == 0x2987) return TRUE; 
	if (c == 0x2988) return TRUE; 
	if (c == 0x2989) return TRUE; 
	if (c == 0x298A) return TRUE; 
	if (c == 0x298B) return TRUE; 
	if (c == 0x298C) return TRUE; 
	if (c == 0x298D) return TRUE; 
	if (c == 0x298E) return TRUE; 
	if (c == 0x298F) return TRUE; 
	if (c == 0x2990) return TRUE; 
	if (c == 0x2991) return TRUE; 
	if (c == 0x2992) return TRUE; 
	if (c == 0x2993) return TRUE; 
	if (c == 0x2994) return TRUE; 
	if (c == 0x2995) return TRUE; 
	if (c == 0x2996) return TRUE; 
	if (c == 0x2997) return TRUE; 
	if (c == 0x2998) return TRUE; 
	if (c == 0x29D8) return TRUE; 
	if (c == 0x29D9) return TRUE; 
	if (c == 0x29DA) return TRUE; 
	if (c == 0x29DB) return TRUE; 
	if (c == 0x29FC) return TRUE; 
	if (c == 0x29FD) return TRUE; 
	if (c == 0x2CF9) return TRUE; 
	if (c == 0x2CFA) return TRUE; 
	if (c == 0x2CFB) return TRUE; 
	if (c == 0x2CFC) return TRUE; 
	if (c == 0x2CFE) return TRUE; 
	if (c == 0x2CFF) return TRUE; 
	if (c == 0x2D70) return TRUE; 
	if (c == 0x2E00) return TRUE; 
	if (c == 0x2E01) return TRUE; 
	if (c == 0x2E02) return TRUE; 
	if (c == 0x2E03) return TRUE; 
	if (c == 0x2E04) return TRUE; 
	if (c == 0x2E05) return TRUE; 
	if (c == 0x2E06) return TRUE; 
	if (c == 0x2E07) return TRUE; 
	if (c == 0x2E08) return TRUE; 
	if (c == 0x2E09) return TRUE; 
	if (c == 0x2E0A) return TRUE; 
	if (c == 0x2E0B) return TRUE; 
	if (c == 0x2E0C) return TRUE; 
	if (c == 0x2E0D) return TRUE; 
	if (c == 0x2E0E) return TRUE; 
	if (c == 0x2E0F) return TRUE; 
	if (c == 0x2E10) return TRUE; 
	if (c == 0x2E11) return TRUE; 
	if (c == 0x2E12) return TRUE; 
	if (c == 0x2E13) return TRUE; 
	if (c == 0x2E14) return TRUE; 
	if (c == 0x2E15) return TRUE; 
	if (c == 0x2E16) return TRUE; 
	if (c == 0x2E17) return TRUE; 
	if (c == 0x2E18) return TRUE; 
	if (c == 0x2E19) return TRUE; 
	if (c == 0x2E1A) return TRUE; 
	if (c == 0x2E1B) return TRUE; 
	if (c == 0x2E1C) return TRUE; 
	if (c == 0x2E1D) return TRUE; 
	if (c == 0x2E1E) return TRUE; 
	if (c == 0x2E1F) return TRUE; 
	if (c == 0x2E20) return TRUE; 
	if (c == 0x2E21) return TRUE; 
	if (c == 0x2E22) return TRUE; 
	if (c == 0x2E23) return TRUE; 
	if (c == 0x2E24) return TRUE; 
	if (c == 0x2E25) return TRUE; 
	if (c == 0x2E26) return TRUE; 
	if (c == 0x2E27) return TRUE; 
	if (c == 0x2E28) return TRUE; 
	if (c == 0x2E29) return TRUE; 
	if (c == 0x2E2A) return TRUE; 
	if (c == 0x2E2B) return TRUE; 
	if (c == 0x2E2C) return TRUE; 
	if (c == 0x2E2D) return TRUE; 
	if (c == 0x2E2E) return TRUE; 
	if (c == 0x2E30) return TRUE; 
	if (c == 0x2E31) return TRUE; 
	if (c == 0x2E32) return TRUE; 
	if (c == 0x2E33) return TRUE; 
	if (c == 0x2E34) return TRUE; 
	if (c == 0x2E35) return TRUE; 
	if (c == 0x2E36) return TRUE; 
	if (c == 0x2E37) return TRUE; 
	if (c == 0x2E38) return TRUE; 
	if (c == 0x2E39) return TRUE; 
	if (c == 0x2E3A) return TRUE; 
	if (c == 0x2E3B) return TRUE; 
	if (c == 0x2E3C) return TRUE; 
	if (c == 0x2E3D) return TRUE; 
	if (c == 0x2E3E) return TRUE; 
	if (c == 0x2E3F) return TRUE; 
	if (c == 0x2E40) return TRUE; 
	if (c == 0x2E41) return TRUE; 
	if (c == 0x2E42) return TRUE; 
	if (c == 0x2E43) return TRUE; 
	if (c == 0x2E44) return TRUE; 
	if (c == 0x2E45) return TRUE; 
	if (c == 0x2E46) return TRUE; 
	if (c == 0x2E47) return TRUE; 
	if (c == 0x2E48) return TRUE; 
	if (c == 0x2E49) return TRUE; 
	if (c == 0x2E4A) return TRUE; 
	if (c == 0x2E4B) return TRUE; 
	if (c == 0x2E4C) return TRUE; 
	if (c == 0x2E4D) return TRUE; 
	if (c == 0x2E4E) return TRUE; 
	if (c == 0x2E4F) return TRUE; 
	if (c == 0x2E52) return TRUE; 
	if (c == 0x2E53) return TRUE; 
	if (c == 0x2E54) return TRUE; 
	if (c == 0x2E55) return TRUE; 
	if (c == 0x2E56) return TRUE; 
	if (c == 0x2E57) return TRUE; 
	if (c == 0x2E58) return TRUE; 
	if (c == 0x2E59) return TRUE; 
	if (c == 0x2E5A) return TRUE; 
	if (c == 0x2E5B) return TRUE; 
	if (c == 0x2E5C) return TRUE; 
	if (c == 0x2E5D) return TRUE; 
	if (c == 0x3001) return TRUE; 
	if (c == 0x3002) return TRUE; 
	if (c == 0x3003) return TRUE; 
	if (c == 0x3008) return TRUE; 
	if (c == 0x3009) return TRUE; 
	if (c == 0x300A) return TRUE; 
	if (c == 0x300B) return TRUE; 
	if (c == 0x300C) return TRUE; 
	if (c == 0x300D) return TRUE; 
	if (c == 0x300E) return TRUE; 
	if (c == 0x300F) return TRUE; 
	if (c == 0x3010) return TRUE; 
	if (c == 0x3011) return TRUE; 
	if (c == 0x3014) return TRUE; 
	if (c == 0x3015) return TRUE; 
	if (c == 0x3016) return TRUE; 
	if (c == 0x3017) return TRUE; 
	if (c == 0x3018) return TRUE; 
	if (c == 0x3019) return TRUE; 
	if (c == 0x301A) return TRUE; 
	if (c == 0x301B) return TRUE; 
	if (c == 0x301C) return TRUE; 
	if (c == 0x301D) return TRUE; 
	if (c == 0x301E) return TRUE; 
	if (c == 0x301F) return TRUE; 
	if (c == 0x3030) return TRUE; 
	if (c == 0x303D) return TRUE; 
	if (c == 0x30A0) return TRUE; 
	if (c == 0x30FB) return TRUE; 
	if (c == 0xA4FE) return TRUE; 
	if (c == 0xA4FF) return TRUE; 
	if (c == 0xA60D) return TRUE; 
	if (c == 0xA60E) return TRUE; 
	if (c == 0xA60F) return TRUE; 
	if (c == 0xA673) return TRUE; 
	if (c == 0xA67E) return TRUE; 
	if (c == 0xA6F2) return TRUE; 
	if (c == 0xA6F3) return TRUE; 
	if (c == 0xA6F4) return TRUE; 
	if (c == 0xA6F5) return TRUE; 
	if (c == 0xA6F6) return TRUE; 
	if (c == 0xA6F7) return TRUE; 
	if (c == 0xA874) return TRUE; 
	if (c == 0xA875) return TRUE; 
	if (c == 0xA876) return TRUE; 
	if (c == 0xA877) return TRUE; 
	if (c == 0xA8CE) return TRUE; 
	if (c == 0xA8CF) return TRUE; 
	if (c == 0xA8F8) return TRUE; 
	if (c == 0xA8F9) return TRUE; 
	if (c == 0xA8FA) return TRUE; 
	if (c == 0xA8FC) return TRUE; 
	if (c == 0xA92E) return TRUE; 
	if (c == 0xA92F) return TRUE; 
	if (c == 0xA95F) return TRUE; 
	if (c == 0xA9C1) return TRUE; 
	if (c == 0xA9C2) return TRUE; 
	if (c == 0xA9C3) return TRUE; 
	if (c == 0xA9C4) return TRUE; 
	if (c == 0xA9C5) return TRUE; 
	if (c == 0xA9C6) return TRUE; 
	if (c == 0xA9C7) return TRUE; 
	if (c == 0xA9C8) return TRUE; 
	if (c == 0xA9C9) return TRUE; 
	if (c == 0xA9CA) return TRUE; 
	if (c == 0xA9CB) return TRUE; 
	if (c == 0xA9CC) return TRUE; 
	if (c == 0xA9CD) return TRUE; 
	if (c == 0xA9DE) return TRUE; 
	if (c == 0xA9DF) return TRUE; 
	if (c == 0xAA5C) return TRUE; 
	if (c == 0xAA5D) return TRUE; 
	if (c == 0xAA5E) return TRUE; 
	if (c == 0xAA5F) return TRUE; 
	if (c == 0xAADE) return TRUE; 
	if (c == 0xAADF) return TRUE; 
	if (c == 0xAAF0) return TRUE; 
	if (c == 0xAAF1) return TRUE; 
	if (c == 0xABEB) return TRUE; 
	if (c == 0xFD3E) return TRUE; 
	if (c == 0xFD3F) return TRUE; 
	if (c == 0xFE10) return TRUE; 
	if (c == 0xFE11) return TRUE; 
	if (c == 0xFE12) return TRUE; 
	if (c == 0xFE13) return TRUE; 
	if (c == 0xFE14) return TRUE; 
	if (c == 0xFE15) return TRUE; 
	if (c == 0xFE16) return TRUE; 
	if (c == 0xFE17) return TRUE; 
	if (c == 0xFE18) return TRUE; 
	if (c == 0xFE19) return TRUE; 
	if (c == 0xFE30) return TRUE; 
	if (c == 0xFE31) return TRUE; 
	if (c == 0xFE32) return TRUE; 
	if (c == 0xFE33) return TRUE; 
	if (c == 0xFE34) return TRUE; 
	if (c == 0xFE35) return TRUE; 
	if (c == 0xFE36) return TRUE; 
	if (c == 0xFE37) return TRUE; 
	if (c == 0xFE38) return TRUE; 
	if (c == 0xFE39) return TRUE; 
	if (c == 0xFE3A) return TRUE; 
	if (c == 0xFE3B) return TRUE; 
	if (c == 0xFE3C) return TRUE; 
	if (c == 0xFE3D) return TRUE; 
	if (c == 0xFE3E) return TRUE; 
	if (c == 0xFE3F) return TRUE; 
	if (c == 0xFE40) return TRUE; 
	if (c == 0xFE41) return TRUE; 
	if (c == 0xFE42) return TRUE; 
	if (c == 0xFE43) return TRUE; 
	if (c == 0xFE44) return TRUE; 
	if (c == 0xFE45) return TRUE; 
	if (c == 0xFE46) return TRUE; 
	if (c == 0xFE47) return TRUE; 
	if (c == 0xFE48) return TRUE; 
	if (c == 0xFE49) return TRUE; 
	if (c == 0xFE4A) return TRUE; 
	if (c == 0xFE4B) return TRUE; 
	if (c == 0xFE4C) return TRUE; 
	if (c == 0xFE4D) return TRUE; 
	if (c == 0xFE4E) return TRUE; 
	if (c == 0xFE4F) return TRUE; 
	if (c == 0xFE50) return TRUE; 
	if (c == 0xFE51) return TRUE; 
	if (c == 0xFE52) return TRUE; 
	if (c == 0xFE54) return TRUE; 
	if (c == 0xFE55) return TRUE; 
	if (c == 0xFE56) return TRUE; 
	if (c == 0xFE57) return TRUE; 
	if (c == 0xFE58) return TRUE; 
	if (c == 0xFE59) return TRUE; 
	if (c == 0xFE5A) return TRUE; 
	if (c == 0xFE5B) return TRUE; 
	if (c == 0xFE5C) return TRUE; 
	if (c == 0xFE5D) return TRUE; 
	if (c == 0xFE5E) return TRUE; 
	if (c == 0xFE5F) return TRUE; 
	if (c == 0xFE60) return TRUE; 
	if (c == 0xFE61) return TRUE; 
	if (c == 0xFE63) return TRUE; 
	if (c == 0xFE68) return TRUE; 
	if (c == 0xFE6A) return TRUE; 
	if (c == 0xFE6B) return TRUE; 
	if (c == 0xFF01) return TRUE; 
	if (c == 0xFF02) return TRUE; 
	if (c == 0xFF03) return TRUE; 
	if (c == 0xFF05) return TRUE; 
	if (c == 0xFF06) return TRUE; 
	if (c == 0xFF07) return TRUE; 
	if (c == 0xFF08) return TRUE; 
	if (c == 0xFF09) return TRUE; 
	if (c == 0xFF0A) return TRUE; 
	if (c == 0xFF0C) return TRUE; 
	if (c == 0xFF0D) return TRUE; 
	if (c == 0xFF0E) return TRUE; 
	if (c == 0xFF0F) return TRUE; 
	if (c == 0xFF1A) return TRUE; 
	if (c == 0xFF1B) return TRUE; 
	if (c == 0xFF1F) return TRUE; 
	if (c == 0xFF20) return TRUE; 
	if (c == 0xFF3B) return TRUE; 
	if (c == 0xFF3C) return TRUE; 
	if (c == 0xFF3D) return TRUE; 
	if (c == 0xFF3F) return TRUE; 
	if (c == 0xFF5B) return TRUE; 
	if (c == 0xFF5D) return TRUE; 
	if (c == 0xFF5F) return TRUE; 
	if (c == 0xFF60) return TRUE; 
	if (c == 0xFF61) return TRUE; 
	if (c == 0xFF62) return TRUE; 
	if (c == 0xFF63) return TRUE; 
	if (c == 0xFF64) return TRUE; 
	if (c == 0xFF65) return TRUE; 
	if (c == 0x10100) return TRUE; 
	if (c == 0x10101) return TRUE; 
	if (c == 0x10102) return TRUE; 
	if (c == 0x1039F) return TRUE; 
	if (c == 0x103D0) return TRUE; 
	if (c == 0x1056F) return TRUE; 
	if (c == 0x10857) return TRUE; 
	if (c == 0x1091F) return TRUE; 
	if (c == 0x1093F) return TRUE; 
	if (c == 0x10A50) return TRUE; 
	if (c == 0x10A51) return TRUE; 
	if (c == 0x10A52) return TRUE; 
	if (c == 0x10A53) return TRUE; 
	if (c == 0x10A54) return TRUE; 
	if (c == 0x10A55) return TRUE; 
	if (c == 0x10A56) return TRUE; 
	if (c == 0x10A57) return TRUE; 
	if (c == 0x10A58) return TRUE; 
	if (c == 0x10A7F) return TRUE; 
	if (c == 0x10AF0) return TRUE; 
	if (c == 0x10AF1) return TRUE; 
	if (c == 0x10AF2) return TRUE; 
	if (c == 0x10AF3) return TRUE; 
	if (c == 0x10AF4) return TRUE; 
	if (c == 0x10AF5) return TRUE; 
	if (c == 0x10AF6) return TRUE; 
	if (c == 0x10B39) return TRUE; 
	if (c == 0x10B3A) return TRUE; 
	if (c == 0x10B3B) return TRUE; 
	if (c == 0x10B3C) return TRUE; 
	if (c == 0x10B3D) return TRUE; 
	if (c == 0x10B3E) return TRUE; 
	if (c == 0x10B3F) return TRUE; 
	if (c == 0x10B99) return TRUE; 
	if (c == 0x10B9A) return TRUE; 
	if (c == 0x10B9B) return TRUE; 
	if (c == 0x10B9C) return TRUE; 
	if (c == 0x10EAD) return TRUE; 
	if (c == 0x10F55) return TRUE; 
	if (c == 0x10F56) return TRUE; 
	if (c == 0x10F57) return TRUE; 
	if (c == 0x10F58) return TRUE; 
	if (c == 0x10F59) return TRUE; 
	if (c == 0x10F86) return TRUE; 
	if (c == 0x10F87) return TRUE; 
	if (c == 0x10F88) return TRUE; 
	if (c == 0x10F89) return TRUE; 
	if (c == 0x11047) return TRUE; 
	if (c == 0x11048) return TRUE; 
	if (c == 0x11049) return TRUE; 
	if (c == 0x1104A) return TRUE; 
	if (c == 0x1104B) return TRUE; 
	if (c == 0x1104C) return TRUE; 
	if (c == 0x1104D) return TRUE; 
	if (c == 0x110BB) return TRUE; 
	if (c == 0x110BC) return TRUE; 
	if (c == 0x110BE) return TRUE; 
	if (c == 0x110BF) return TRUE; 
	if (c == 0x110C0) return TRUE; 
	if (c == 0x110C1) return TRUE; 
	if (c == 0x11140) return TRUE; 
	if (c == 0x11141) return TRUE; 
	if (c == 0x11142) return TRUE; 
	if (c == 0x11143) return TRUE; 
	if (c == 0x11174) return TRUE; 
	if (c == 0x11175) return TRUE; 
	if (c == 0x111C5) return TRUE; 
	if (c == 0x111C6) return TRUE; 
	if (c == 0x111C7) return TRUE; 
	if (c == 0x111C8) return TRUE; 
	if (c == 0x111CD) return TRUE; 
	if (c == 0x111DB) return TRUE; 
	if (c == 0x111DD) return TRUE; 
	if (c == 0x111DE) return TRUE; 
	if (c == 0x111DF) return TRUE; 
	if (c == 0x11238) return TRUE; 
	if (c == 0x11239) return TRUE; 
	if (c == 0x1123A) return TRUE; 
	if (c == 0x1123B) return TRUE; 
	if (c == 0x1123C) return TRUE; 
	if (c == 0x1123D) return TRUE; 
	if (c == 0x112A9) return TRUE; 
	if (c == 0x1144B) return TRUE; 
	if (c == 0x1144C) return TRUE; 
	if (c == 0x1144D) return TRUE; 
	if (c == 0x1144E) return TRUE; 
	if (c == 0x1144F) return TRUE; 
	if (c == 0x1145A) return TRUE; 
	if (c == 0x1145B) return TRUE; 
	if (c == 0x1145D) return TRUE; 
	if (c == 0x114C6) return TRUE; 
	if (c == 0x115C1) return TRUE; 
	if (c == 0x115C2) return TRUE; 
	if (c == 0x115C3) return TRUE; 
	if (c == 0x115C4) return TRUE; 
	if (c == 0x115C5) return TRUE; 
	if (c == 0x115C6) return TRUE; 
	if (c == 0x115C7) return TRUE; 
	if (c == 0x115C8) return TRUE; 
	if (c == 0x115C9) return TRUE; 
	if (c == 0x115CA) return TRUE; 
	if (c == 0x115CB) return TRUE; 
	if (c == 0x115CC) return TRUE; 
	if (c == 0x115CD) return TRUE; 
	if (c == 0x115CE) return TRUE; 
	if (c == 0x115CF) return TRUE; 
	if (c == 0x115D0) return TRUE; 
	if (c == 0x115D1) return TRUE; 
	if (c == 0x115D2) return TRUE; 
	if (c == 0x115D3) return TRUE; 
	if (c == 0x115D4) return TRUE; 
	if (c == 0x115D5) return TRUE; 
	if (c == 0x115D6) return TRUE; 
	if (c == 0x115D7) return TRUE; 
	if (c == 0x11641) return TRUE; 
	if (c == 0x11642) return TRUE; 
	if (c == 0x11643) return TRUE; 
	if (c == 0x11660) return TRUE; 
	if (c == 0x11661) return TRUE; 
	if (c == 0x11662) return TRUE; 
	if (c == 0x11663) return TRUE; 
	if (c == 0x11664) return TRUE; 
	if (c == 0x11665) return TRUE; 
	if (c == 0x11666) return TRUE; 
	if (c == 0x11667) return TRUE; 
	if (c == 0x11668) return TRUE; 
	if (c == 0x11669) return TRUE; 
	if (c == 0x1166A) return TRUE; 
	if (c == 0x1166B) return TRUE; 
	if (c == 0x1166C) return TRUE; 
	if (c == 0x116B9) return TRUE; 
	if (c == 0x1173C) return TRUE; 
	if (c == 0x1173D) return TRUE; 
	if (c == 0x1173E) return TRUE; 
	if (c == 0x1183B) return TRUE; 
	if (c == 0x11944) return TRUE; 
	if (c == 0x11945) return TRUE; 
	if (c == 0x11946) return TRUE; 
	if (c == 0x119E2) return TRUE; 
	if (c == 0x11A3F) return TRUE; 
	if (c == 0x11A40) return TRUE; 
	if (c == 0x11A41) return TRUE; 
	if (c == 0x11A42) return TRUE; 
	if (c == 0x11A43) return TRUE; 
	if (c == 0x11A44) return TRUE; 
	if (c == 0x11A45) return TRUE; 
	if (c == 0x11A46) return TRUE; 
	if (c == 0x11A9A) return TRUE; 
	if (c == 0x11A9B) return TRUE; 
	if (c == 0x11A9C) return TRUE; 
	if (c == 0x11A9E) return TRUE; 
	if (c == 0x11A9F) return TRUE; 
	if (c == 0x11AA0) return TRUE; 
	if (c == 0x11AA1) return TRUE; 
	if (c == 0x11AA2) return TRUE; 
	if (c == 0x11B00) return TRUE; 
	if (c == 0x11B01) return TRUE; 
	if (c == 0x11B02) return TRUE; 
	if (c == 0x11B03) return TRUE; 
	if (c == 0x11B04) return TRUE; 
	if (c == 0x11B05) return TRUE; 
	if (c == 0x11B06) return TRUE; 
	if (c == 0x11B07) return TRUE; 
	if (c == 0x11B08) return TRUE; 
	if (c == 0x11B09) return TRUE; 
	if (c == 0x11C41) return TRUE; 
	if (c == 0x11C42) return TRUE; 
	if (c == 0x11C43) return TRUE; 
	if (c == 0x11C44) return TRUE; 
	if (c == 0x11C45) return TRUE; 
	if (c == 0x11C70) return TRUE; 
	if (c == 0x11C71) return TRUE; 
	if (c == 0x11EF7) return TRUE; 
	if (c == 0x11EF8) return TRUE; 
	if (c == 0x11F43) return TRUE; 
	if (c == 0x11F44) return TRUE; 
	if (c == 0x11F45) return TRUE; 
	if (c == 0x11F46) return TRUE; 
	if (c == 0x11F47) return TRUE; 
	if (c == 0x11F48) return TRUE; 
	if (c == 0x11F49) return TRUE; 
	if (c == 0x11F4A) return TRUE; 
	if (c == 0x11F4B) return TRUE; 
	if (c == 0x11F4C) return TRUE; 
	if (c == 0x11F4D) return TRUE; 
	if (c == 0x11F4E) return TRUE; 
	if (c == 0x11F4F) return TRUE; 
	if (c == 0x11FFF) return TRUE; 
	if (c == 0x12470) return TRUE; 
	if (c == 0x12471) return TRUE; 
	if (c == 0x12472) return TRUE; 
	if (c == 0x12473) return TRUE; 
	if (c == 0x12474) return TRUE; 
	if (c == 0x12FF1) return TRUE; 
	if (c == 0x12FF2) return TRUE; 
	if (c == 0x16A6E) return TRUE; 
	if (c == 0x16A6F) return TRUE; 
	if (c == 0x16AF5) return TRUE; 
	if (c == 0x16B37) return TRUE; 
	if (c == 0x16B38) return TRUE; 
	if (c == 0x16B39) return TRUE; 
	if (c == 0x16B3A) return TRUE; 
	if (c == 0x16B3B) return TRUE; 
	if (c == 0x16B44) return TRUE; 
	if (c == 0x16E97) return TRUE; 
	if (c == 0x16E98) return TRUE; 
	if (c == 0x16E99) return TRUE; 
	if (c == 0x16E9A) return TRUE; 
	if (c == 0x16FE2) return TRUE; 
	if (c == 0x1BC9F) return TRUE; 
	if (c == 0x1DA87) return TRUE; 
	if (c == 0x1DA88) return TRUE; 
	if (c == 0x1DA89) return TRUE; 
	if (c == 0x1DA8A) return TRUE; 
	if (c == 0x1DA8B) return TRUE; 
	if (c == 0x1E95E) return TRUE; 
	if (c == 0x1E95F) return TRUE; 
	return FALSE;
}

#line 937 "inweb/foundation-module/Chapter 4/Characters.w"
void Characters__full_Unicode_fold(inchar32_t c, inchar32_t *F) {
	F[1] = 0; F[2] = 0; F[3] = 0;
	if (c < 0x0100) {
		if ((c >= 0x0041) && (c <= 0x005A)) { F[0] = 0x0061 + (c - 0x0041); return; } 
		if (c == 0x00B5) { F[0] = 0x03BC; return; } 
		if ((c >= 0x00C0) && (c <= 0x00D6)) { F[0] = 0x00E0 + (c - 0x00C0); return; } 
		if ((c >= 0x00D8) && (c <= 0x00DE)) { F[0] = 0x00F8 + (c - 0x00D8); return; } 
		if (c == 0x00DF) { F[0] = 0x0073; F[1] = 0x0073; return; } 
	} else if ((c >= 0x0100) && (c < 0x0200)) {
		if (c == 0x0100) { F[0] = 0x0101; return; } 
		if (c == 0x0102) { F[0] = 0x0103; return; } 
		if (c == 0x0104) { F[0] = 0x0105; return; } 
		if (c == 0x0106) { F[0] = 0x0107; return; } 
		if (c == 0x0108) { F[0] = 0x0109; return; } 
		if (c == 0x010A) { F[0] = 0x010B; return; } 
		if (c == 0x010C) { F[0] = 0x010D; return; } 
		if (c == 0x010E) { F[0] = 0x010F; return; } 
		if (c == 0x0110) { F[0] = 0x0111; return; } 
		if (c == 0x0112) { F[0] = 0x0113; return; } 
		if (c == 0x0114) { F[0] = 0x0115; return; } 
		if (c == 0x0116) { F[0] = 0x0117; return; } 
		if (c == 0x0118) { F[0] = 0x0119; return; } 
		if (c == 0x011A) { F[0] = 0x011B; return; } 
		if (c == 0x011C) { F[0] = 0x011D; return; } 
		if (c == 0x011E) { F[0] = 0x011F; return; } 
		if (c == 0x0120) { F[0] = 0x0121; return; } 
		if (c == 0x0122) { F[0] = 0x0123; return; } 
		if (c == 0x0124) { F[0] = 0x0125; return; } 
		if (c == 0x0126) { F[0] = 0x0127; return; } 
		if (c == 0x0128) { F[0] = 0x0129; return; } 
		if (c == 0x012A) { F[0] = 0x012B; return; } 
		if (c == 0x012C) { F[0] = 0x012D; return; } 
		if (c == 0x012E) { F[0] = 0x012F; return; } 
		if (c == 0x0130) { F[0] = 0x0069; F[1] = 0x0307; return; } 
		if (c == 0x0132) { F[0] = 0x0133; return; } 
		if (c == 0x0134) { F[0] = 0x0135; return; } 
		if (c == 0x0136) { F[0] = 0x0137; return; } 
		if (c == 0x0139) { F[0] = 0x013A; return; } 
		if (c == 0x013B) { F[0] = 0x013C; return; } 
		if (c == 0x013D) { F[0] = 0x013E; return; } 
		if (c == 0x013F) { F[0] = 0x0140; return; } 
		if (c == 0x0141) { F[0] = 0x0142; return; } 
		if (c == 0x0143) { F[0] = 0x0144; return; } 
		if (c == 0x0145) { F[0] = 0x0146; return; } 
		if (c == 0x0147) { F[0] = 0x0148; return; } 
		if (c == 0x0149) { F[0] = 0x02BC; F[1] = 0x006E; return; } 
		if (c == 0x014A) { F[0] = 0x014B; return; } 
		if (c == 0x014C) { F[0] = 0x014D; return; } 
		if (c == 0x014E) { F[0] = 0x014F; return; } 
		if (c == 0x0150) { F[0] = 0x0151; return; } 
		if (c == 0x0152) { F[0] = 0x0153; return; } 
		if (c == 0x0154) { F[0] = 0x0155; return; } 
		if (c == 0x0156) { F[0] = 0x0157; return; } 
		if (c == 0x0158) { F[0] = 0x0159; return; } 
		if (c == 0x015A) { F[0] = 0x015B; return; } 
		if (c == 0x015C) { F[0] = 0x015D; return; } 
		if (c == 0x015E) { F[0] = 0x015F; return; } 
		if (c == 0x0160) { F[0] = 0x0161; return; } 
		if (c == 0x0162) { F[0] = 0x0163; return; } 
		if (c == 0x0164) { F[0] = 0x0165; return; } 
		if (c == 0x0166) { F[0] = 0x0167; return; } 
		if (c == 0x0168) { F[0] = 0x0169; return; } 
		if (c == 0x016A) { F[0] = 0x016B; return; } 
		if (c == 0x016C) { F[0] = 0x016D; return; } 
		if (c == 0x016E) { F[0] = 0x016F; return; } 
		if (c == 0x0170) { F[0] = 0x0171; return; } 
		if (c == 0x0172) { F[0] = 0x0173; return; } 
		if (c == 0x0174) { F[0] = 0x0175; return; } 
		if (c == 0x0176) { F[0] = 0x0177; return; } 
		if (c == 0x0178) { F[0] = 0x00FF; return; } 
		if (c == 0x0179) { F[0] = 0x017A; return; } 
		if (c == 0x017B) { F[0] = 0x017C; return; } 
		if (c == 0x017D) { F[0] = 0x017E; return; } 
		if (c == 0x017F) { F[0] = 0x0073; return; } 
		if (c == 0x0181) { F[0] = 0x0253; return; } 
		if (c == 0x0182) { F[0] = 0x0183; return; } 
		if (c == 0x0184) { F[0] = 0x0185; return; } 
		if (c == 0x0186) { F[0] = 0x0254; return; } 
		if (c == 0x0187) { F[0] = 0x0188; return; } 
		if (c == 0x0189) { F[0] = 0x0256; return; } 
		if (c == 0x018A) { F[0] = 0x0257; return; } 
		if (c == 0x018B) { F[0] = 0x018C; return; } 
		if (c == 0x018E) { F[0] = 0x01DD; return; } 
		if (c == 0x018F) { F[0] = 0x0259; return; } 
		if (c == 0x0190) { F[0] = 0x025B; return; } 
		if (c == 0x0191) { F[0] = 0x0192; return; } 
		if (c == 0x0193) { F[0] = 0x0260; return; } 
		if (c == 0x0194) { F[0] = 0x0263; return; } 
		if (c == 0x0196) { F[0] = 0x0269; return; } 
		if (c == 0x0197) { F[0] = 0x0268; return; } 
		if (c == 0x0198) { F[0] = 0x0199; return; } 
		if (c == 0x019C) { F[0] = 0x026F; return; } 
		if (c == 0x019D) { F[0] = 0x0272; return; } 
		if (c == 0x019F) { F[0] = 0x0275; return; } 
		if (c == 0x01A0) { F[0] = 0x01A1; return; } 
		if (c == 0x01A2) { F[0] = 0x01A3; return; } 
		if (c == 0x01A4) { F[0] = 0x01A5; return; } 
		if (c == 0x01A6) { F[0] = 0x0280; return; } 
		if (c == 0x01A7) { F[0] = 0x01A8; return; } 
		if (c == 0x01A9) { F[0] = 0x0283; return; } 
		if (c == 0x01AC) { F[0] = 0x01AD; return; } 
		if (c == 0x01AE) { F[0] = 0x0288; return; } 
		if (c == 0x01AF) { F[0] = 0x01B0; return; } 
		if (c == 0x01B1) { F[0] = 0x028A; return; } 
		if (c == 0x01B2) { F[0] = 0x028B; return; } 
		if (c == 0x01B3) { F[0] = 0x01B4; return; } 
		if (c == 0x01B5) { F[0] = 0x01B6; return; } 
		if (c == 0x01B7) { F[0] = 0x0292; return; } 
		if (c == 0x01B8) { F[0] = 0x01B9; return; } 
		if (c == 0x01BC) { F[0] = 0x01BD; return; } 
		if (c == 0x01C4) { F[0] = 0x01C6; return; } 
		if (c == 0x01C5) { F[0] = 0x01C6; return; } 
		if (c == 0x01C7) { F[0] = 0x01C9; return; } 
		if (c == 0x01C8) { F[0] = 0x01C9; return; } 
		if (c == 0x01CA) { F[0] = 0x01CC; return; } 
		if (c == 0x01CB) { F[0] = 0x01CC; return; } 
		if (c == 0x01CD) { F[0] = 0x01CE; return; } 
		if (c == 0x01CF) { F[0] = 0x01D0; return; } 
		if (c == 0x01D1) { F[0] = 0x01D2; return; } 
		if (c == 0x01D3) { F[0] = 0x01D4; return; } 
		if (c == 0x01D5) { F[0] = 0x01D6; return; } 
		if (c == 0x01D7) { F[0] = 0x01D8; return; } 
		if (c == 0x01D9) { F[0] = 0x01DA; return; } 
		if (c == 0x01DB) { F[0] = 0x01DC; return; } 
		if (c == 0x01DE) { F[0] = 0x01DF; return; } 
		if (c == 0x01E0) { F[0] = 0x01E1; return; } 
		if (c == 0x01E2) { F[0] = 0x01E3; return; } 
		if (c == 0x01E4) { F[0] = 0x01E5; return; } 
		if (c == 0x01E6) { F[0] = 0x01E7; return; } 
		if (c == 0x01E8) { F[0] = 0x01E9; return; } 
		if (c == 0x01EA) { F[0] = 0x01EB; return; } 
		if (c == 0x01EC) { F[0] = 0x01ED; return; } 
		if (c == 0x01EE) { F[0] = 0x01EF; return; } 
		if (c == 0x01F0) { F[0] = 0x006A; F[1] = 0x030C; return; } 
		if (c == 0x01F1) { F[0] = 0x01F3; return; } 
		if (c == 0x01F2) { F[0] = 0x01F3; return; } 
		if (c == 0x01F4) { F[0] = 0x01F5; return; } 
		if (c == 0x01F6) { F[0] = 0x0195; return; } 
		if (c == 0x01F7) { F[0] = 0x01BF; return; } 
		if (c == 0x01F8) { F[0] = 0x01F9; return; } 
		if (c == 0x01FA) { F[0] = 0x01FB; return; } 
		if (c == 0x01FC) { F[0] = 0x01FD; return; } 
		if (c == 0x01FE) { F[0] = 0x01FF; return; } 
	} else if ((c >= 0x0200) && (c < 0x0300)) {
		if (c == 0x0200) { F[0] = 0x0201; return; } 
		if (c == 0x0202) { F[0] = 0x0203; return; } 
		if (c == 0x0204) { F[0] = 0x0205; return; } 
		if (c == 0x0206) { F[0] = 0x0207; return; } 
		if (c == 0x0208) { F[0] = 0x0209; return; } 
		if (c == 0x020A) { F[0] = 0x020B; return; } 
		if (c == 0x020C) { F[0] = 0x020D; return; } 
		if (c == 0x020E) { F[0] = 0x020F; return; } 
		if (c == 0x0210) { F[0] = 0x0211; return; } 
		if (c == 0x0212) { F[0] = 0x0213; return; } 
		if (c == 0x0214) { F[0] = 0x0215; return; } 
		if (c == 0x0216) { F[0] = 0x0217; return; } 
		if (c == 0x0218) { F[0] = 0x0219; return; } 
		if (c == 0x021A) { F[0] = 0x021B; return; } 
		if (c == 0x021C) { F[0] = 0x021D; return; } 
		if (c == 0x021E) { F[0] = 0x021F; return; } 
		if (c == 0x0220) { F[0] = 0x019E; return; } 
		if (c == 0x0222) { F[0] = 0x0223; return; } 
		if (c == 0x0224) { F[0] = 0x0225; return; } 
		if (c == 0x0226) { F[0] = 0x0227; return; } 
		if (c == 0x0228) { F[0] = 0x0229; return; } 
		if (c == 0x022A) { F[0] = 0x022B; return; } 
		if (c == 0x022C) { F[0] = 0x022D; return; } 
		if (c == 0x022E) { F[0] = 0x022F; return; } 
		if (c == 0x0230) { F[0] = 0x0231; return; } 
		if (c == 0x0232) { F[0] = 0x0233; return; } 
		if (c == 0x023A) { F[0] = 0x2C65; return; } 
		if (c == 0x023B) { F[0] = 0x023C; return; } 
		if (c == 0x023D) { F[0] = 0x019A; return; } 
		if (c == 0x023E) { F[0] = 0x2C66; return; } 
		if (c == 0x0241) { F[0] = 0x0242; return; } 
		if (c == 0x0243) { F[0] = 0x0180; return; } 
		if (c == 0x0244) { F[0] = 0x0289; return; } 
		if (c == 0x0245) { F[0] = 0x028C; return; } 
		if (c == 0x0246) { F[0] = 0x0247; return; } 
		if (c == 0x0248) { F[0] = 0x0249; return; } 
		if (c == 0x024A) { F[0] = 0x024B; return; } 
		if (c == 0x024C) { F[0] = 0x024D; return; } 
		if (c == 0x024E) { F[0] = 0x024F; return; } 
	} else if ((c >= 0x0300) && (c < 0x0400)) {
		if (c == 0x0345) { F[0] = 0x03B9; return; } 
		if (c == 0x0370) { F[0] = 0x0371; return; } 
		if (c == 0x0372) { F[0] = 0x0373; return; } 
		if (c == 0x0376) { F[0] = 0x0377; return; } 
		if (c == 0x037F) { F[0] = 0x03F3; return; } 
		if (c == 0x0386) { F[0] = 0x03AC; return; } 
		if ((c >= 0x0388) && (c <= 0x038A)) { F[0] = 0x03AD + (c - 0x0388); return; } 
		if (c == 0x038C) { F[0] = 0x03CC; return; } 
		if (c == 0x038E) { F[0] = 0x03CD; return; } 
		if (c == 0x038F) { F[0] = 0x03CE; return; } 
		if (c == 0x0390) { F[0] = 0x03B9; F[1] = 0x0308; F[2] = 0x0301; return; } 
		if ((c >= 0x0391) && (c <= 0x03A1)) { F[0] = 0x03B1 + (c - 0x0391); return; } 
		if ((c >= 0x03A3) && (c <= 0x03AB)) { F[0] = 0x03C3 + (c - 0x03A3); return; } 
		if (c == 0x03B0) { F[0] = 0x03C5; F[1] = 0x0308; F[2] = 0x0301; return; } 
		if (c == 0x03C2) { F[0] = 0x03C3; return; } 
		if (c == 0x03CF) { F[0] = 0x03D7; return; } 
		if (c == 0x03D0) { F[0] = 0x03B2; return; } 
		if (c == 0x03D1) { F[0] = 0x03B8; return; } 
		if (c == 0x03D5) { F[0] = 0x03C6; return; } 
		if (c == 0x03D6) { F[0] = 0x03C0; return; } 
		if (c == 0x03D8) { F[0] = 0x03D9; return; } 
		if (c == 0x03DA) { F[0] = 0x03DB; return; } 
		if (c == 0x03DC) { F[0] = 0x03DD; return; } 
		if (c == 0x03DE) { F[0] = 0x03DF; return; } 
		if (c == 0x03E0) { F[0] = 0x03E1; return; } 
		if (c == 0x03E2) { F[0] = 0x03E3; return; } 
		if (c == 0x03E4) { F[0] = 0x03E5; return; } 
		if (c == 0x03E6) { F[0] = 0x03E7; return; } 
		if (c == 0x03E8) { F[0] = 0x03E9; return; } 
		if (c == 0x03EA) { F[0] = 0x03EB; return; } 
		if (c == 0x03EC) { F[0] = 0x03ED; return; } 
		if (c == 0x03EE) { F[0] = 0x03EF; return; } 
		if (c == 0x03F0) { F[0] = 0x03BA; return; } 
		if (c == 0x03F1) { F[0] = 0x03C1; return; } 
		if (c == 0x03F4) { F[0] = 0x03B8; return; } 
		if (c == 0x03F5) { F[0] = 0x03B5; return; } 
		if (c == 0x03F7) { F[0] = 0x03F8; return; } 
		if (c == 0x03F9) { F[0] = 0x03F2; return; } 
		if (c == 0x03FA) { F[0] = 0x03FB; return; } 
		if ((c >= 0x03FD) && (c <= 0x03FF)) { F[0] = 0x037B + (c - 0x03FD); return; } 
	} else if ((c >= 0x0400) && (c < 0x0500)) {
		if ((c >= 0x0400) && (c <= 0x040F)) { F[0] = 0x0450 + (c - 0x0400); return; } 
		if ((c >= 0x0410) && (c <= 0x042F)) { F[0] = 0x0430 + (c - 0x0410); return; } 
		if (c == 0x0460) { F[0] = 0x0461; return; } 
		if (c == 0x0462) { F[0] = 0x0463; return; } 
		if (c == 0x0464) { F[0] = 0x0465; return; } 
		if (c == 0x0466) { F[0] = 0x0467; return; } 
		if (c == 0x0468) { F[0] = 0x0469; return; } 
		if (c == 0x046A) { F[0] = 0x046B; return; } 
		if (c == 0x046C) { F[0] = 0x046D; return; } 
		if (c == 0x046E) { F[0] = 0x046F; return; } 
		if (c == 0x0470) { F[0] = 0x0471; return; } 
		if (c == 0x0472) { F[0] = 0x0473; return; } 
		if (c == 0x0474) { F[0] = 0x0475; return; } 
		if (c == 0x0476) { F[0] = 0x0477; return; } 
		if (c == 0x0478) { F[0] = 0x0479; return; } 
		if (c == 0x047A) { F[0] = 0x047B; return; } 
		if (c == 0x047C) { F[0] = 0x047D; return; } 
		if (c == 0x047E) { F[0] = 0x047F; return; } 
		if (c == 0x0480) { F[0] = 0x0481; return; } 
		if (c == 0x048A) { F[0] = 0x048B; return; } 
		if (c == 0x048C) { F[0] = 0x048D; return; } 
		if (c == 0x048E) { F[0] = 0x048F; return; } 
		if (c == 0x0490) { F[0] = 0x0491; return; } 
		if (c == 0x0492) { F[0] = 0x0493; return; } 
		if (c == 0x0494) { F[0] = 0x0495; return; } 
		if (c == 0x0496) { F[0] = 0x0497; return; } 
		if (c == 0x0498) { F[0] = 0x0499; return; } 
		if (c == 0x049A) { F[0] = 0x049B; return; } 
		if (c == 0x049C) { F[0] = 0x049D; return; } 
		if (c == 0x049E) { F[0] = 0x049F; return; } 
		if (c == 0x04A0) { F[0] = 0x04A1; return; } 
		if (c == 0x04A2) { F[0] = 0x04A3; return; } 
		if (c == 0x04A4) { F[0] = 0x04A5; return; } 
		if (c == 0x04A6) { F[0] = 0x04A7; return; } 
		if (c == 0x04A8) { F[0] = 0x04A9; return; } 
		if (c == 0x04AA) { F[0] = 0x04AB; return; } 
		if (c == 0x04AC) { F[0] = 0x04AD; return; } 
		if (c == 0x04AE) { F[0] = 0x04AF; return; } 
		if (c == 0x04B0) { F[0] = 0x04B1; return; } 
		if (c == 0x04B2) { F[0] = 0x04B3; return; } 
		if (c == 0x04B4) { F[0] = 0x04B5; return; } 
		if (c == 0x04B6) { F[0] = 0x04B7; return; } 
		if (c == 0x04B8) { F[0] = 0x04B9; return; } 
		if (c == 0x04BA) { F[0] = 0x04BB; return; } 
		if (c == 0x04BC) { F[0] = 0x04BD; return; } 
		if (c == 0x04BE) { F[0] = 0x04BF; return; } 
		if (c == 0x04C0) { F[0] = 0x04CF; return; } 
		if (c == 0x04C1) { F[0] = 0x04C2; return; } 
		if (c == 0x04C3) { F[0] = 0x04C4; return; } 
		if (c == 0x04C5) { F[0] = 0x04C6; return; } 
		if (c == 0x04C7) { F[0] = 0x04C8; return; } 
		if (c == 0x04C9) { F[0] = 0x04CA; return; } 
		if (c == 0x04CB) { F[0] = 0x04CC; return; } 
		if (c == 0x04CD) { F[0] = 0x04CE; return; } 
		if (c == 0x04D0) { F[0] = 0x04D1; return; } 
		if (c == 0x04D2) { F[0] = 0x04D3; return; } 
		if (c == 0x04D4) { F[0] = 0x04D5; return; } 
		if (c == 0x04D6) { F[0] = 0x04D7; return; } 
		if (c == 0x04D8) { F[0] = 0x04D9; return; } 
		if (c == 0x04DA) { F[0] = 0x04DB; return; } 
		if (c == 0x04DC) { F[0] = 0x04DD; return; } 
		if (c == 0x04DE) { F[0] = 0x04DF; return; } 
		if (c == 0x04E0) { F[0] = 0x04E1; return; } 
		if (c == 0x04E2) { F[0] = 0x04E3; return; } 
		if (c == 0x04E4) { F[0] = 0x04E5; return; } 
		if (c == 0x04E6) { F[0] = 0x04E7; return; } 
		if (c == 0x04E8) { F[0] = 0x04E9; return; } 
		if (c == 0x04EA) { F[0] = 0x04EB; return; } 
		if (c == 0x04EC) { F[0] = 0x04ED; return; } 
		if (c == 0x04EE) { F[0] = 0x04EF; return; } 
		if (c == 0x04F0) { F[0] = 0x04F1; return; } 
		if (c == 0x04F2) { F[0] = 0x04F3; return; } 
		if (c == 0x04F4) { F[0] = 0x04F5; return; } 
		if (c == 0x04F6) { F[0] = 0x04F7; return; } 
		if (c == 0x04F8) { F[0] = 0x04F9; return; } 
		if (c == 0x04FA) { F[0] = 0x04FB; return; } 
		if (c == 0x04FC) { F[0] = 0x04FD; return; } 
		if (c == 0x04FE) { F[0] = 0x04FF; return; } 
	} else if ((c >= 0x0500) && (c < 0x0600)) {
		if (c == 0x0500) { F[0] = 0x0501; return; } 
		if (c == 0x0502) { F[0] = 0x0503; return; } 
		if (c == 0x0504) { F[0] = 0x0505; return; } 
		if (c == 0x0506) { F[0] = 0x0507; return; } 
		if (c == 0x0508) { F[0] = 0x0509; return; } 
		if (c == 0x050A) { F[0] = 0x050B; return; } 
		if (c == 0x050C) { F[0] = 0x050D; return; } 
		if (c == 0x050E) { F[0] = 0x050F; return; } 
		if (c == 0x0510) { F[0] = 0x0511; return; } 
		if (c == 0x0512) { F[0] = 0x0513; return; } 
		if (c == 0x0514) { F[0] = 0x0515; return; } 
		if (c == 0x0516) { F[0] = 0x0517; return; } 
		if (c == 0x0518) { F[0] = 0x0519; return; } 
		if (c == 0x051A) { F[0] = 0x051B; return; } 
		if (c == 0x051C) { F[0] = 0x051D; return; } 
		if (c == 0x051E) { F[0] = 0x051F; return; } 
		if (c == 0x0520) { F[0] = 0x0521; return; } 
		if (c == 0x0522) { F[0] = 0x0523; return; } 
		if (c == 0x0524) { F[0] = 0x0525; return; } 
		if (c == 0x0526) { F[0] = 0x0527; return; } 
		if (c == 0x0528) { F[0] = 0x0529; return; } 
		if (c == 0x052A) { F[0] = 0x052B; return; } 
		if (c == 0x052C) { F[0] = 0x052D; return; } 
		if (c == 0x052E) { F[0] = 0x052F; return; } 
		if ((c >= 0x0531) && (c <= 0x0556)) { F[0] = 0x0561 + (c - 0x0531); return; } 
		if (c == 0x0587) { F[0] = 0x0565; F[1] = 0x0582; return; } 
	} else if ((c >= 0x1000) && (c < 0x2000)) {
		if ((c >= 0x10A0) && (c <= 0x10C5)) { F[0] = 0x2D00 + (c - 0x10A0); return; } 
		if (c == 0x10C7) { F[0] = 0x2D27; return; } 
		if (c == 0x10CD) { F[0] = 0x2D2D; return; } 
		if ((c >= 0x13F8) && (c <= 0x13FD)) { F[0] = 0x13F0 + (c - 0x13F8); return; } 
		if (c == 0x1C80) { F[0] = 0x0432; return; } 
		if (c == 0x1C81) { F[0] = 0x0434; return; } 
		if (c == 0x1C82) { F[0] = 0x043E; return; } 
		if (c == 0x1C83) { F[0] = 0x0441; return; } 
		if (c == 0x1C84) { F[0] = 0x0442; return; } 
		if (c == 0x1C85) { F[0] = 0x0442; return; } 
		if (c == 0x1C86) { F[0] = 0x044A; return; } 
		if (c == 0x1C87) { F[0] = 0x0463; return; } 
		if (c == 0x1C88) { F[0] = 0xA64B; return; } 
		if ((c >= 0x1C90) && (c <= 0x1CBA)) { F[0] = 0x10D0 + (c - 0x1C90); return; } 
		if ((c >= 0x1CBD) && (c <= 0x1CBF)) { F[0] = 0x10FD + (c - 0x1CBD); return; } 
		if (c == 0x1E00) { F[0] = 0x1E01; return; } 
		if (c == 0x1E02) { F[0] = 0x1E03; return; } 
		if (c == 0x1E04) { F[0] = 0x1E05; return; } 
		if (c == 0x1E06) { F[0] = 0x1E07; return; } 
		if (c == 0x1E08) { F[0] = 0x1E09; return; } 
		if (c == 0x1E0A) { F[0] = 0x1E0B; return; } 
		if (c == 0x1E0C) { F[0] = 0x1E0D; return; } 
		if (c == 0x1E0E) { F[0] = 0x1E0F; return; } 
		if (c == 0x1E10) { F[0] = 0x1E11; return; } 
		if (c == 0x1E12) { F[0] = 0x1E13; return; } 
		if (c == 0x1E14) { F[0] = 0x1E15; return; } 
		if (c == 0x1E16) { F[0] = 0x1E17; return; } 
		if (c == 0x1E18) { F[0] = 0x1E19; return; } 
		if (c == 0x1E1A) { F[0] = 0x1E1B; return; } 
		if (c == 0x1E1C) { F[0] = 0x1E1D; return; } 
		if (c == 0x1E1E) { F[0] = 0x1E1F; return; } 
		if (c == 0x1E20) { F[0] = 0x1E21; return; } 
		if (c == 0x1E22) { F[0] = 0x1E23; return; } 
		if (c == 0x1E24) { F[0] = 0x1E25; return; } 
		if (c == 0x1E26) { F[0] = 0x1E27; return; } 
		if (c == 0x1E28) { F[0] = 0x1E29; return; } 
		if (c == 0x1E2A) { F[0] = 0x1E2B; return; } 
		if (c == 0x1E2C) { F[0] = 0x1E2D; return; } 
		if (c == 0x1E2E) { F[0] = 0x1E2F; return; } 
		if (c == 0x1E30) { F[0] = 0x1E31; return; } 
		if (c == 0x1E32) { F[0] = 0x1E33; return; } 
		if (c == 0x1E34) { F[0] = 0x1E35; return; } 
		if (c == 0x1E36) { F[0] = 0x1E37; return; } 
		if (c == 0x1E38) { F[0] = 0x1E39; return; } 
		if (c == 0x1E3A) { F[0] = 0x1E3B; return; } 
		if (c == 0x1E3C) { F[0] = 0x1E3D; return; } 
		if (c == 0x1E3E) { F[0] = 0x1E3F; return; } 
		if (c == 0x1E40) { F[0] = 0x1E41; return; } 
		if (c == 0x1E42) { F[0] = 0x1E43; return; } 
		if (c == 0x1E44) { F[0] = 0x1E45; return; } 
		if (c == 0x1E46) { F[0] = 0x1E47; return; } 
		if (c == 0x1E48) { F[0] = 0x1E49; return; } 
		if (c == 0x1E4A) { F[0] = 0x1E4B; return; } 
		if (c == 0x1E4C) { F[0] = 0x1E4D; return; } 
		if (c == 0x1E4E) { F[0] = 0x1E4F; return; } 
		if (c == 0x1E50) { F[0] = 0x1E51; return; } 
		if (c == 0x1E52) { F[0] = 0x1E53; return; } 
		if (c == 0x1E54) { F[0] = 0x1E55; return; } 
		if (c == 0x1E56) { F[0] = 0x1E57; return; } 
		if (c == 0x1E58) { F[0] = 0x1E59; return; } 
		if (c == 0x1E5A) { F[0] = 0x1E5B; return; } 
		if (c == 0x1E5C) { F[0] = 0x1E5D; return; } 
		if (c == 0x1E5E) { F[0] = 0x1E5F; return; } 
		if (c == 0x1E60) { F[0] = 0x1E61; return; } 
		if (c == 0x1E62) { F[0] = 0x1E63; return; } 
		if (c == 0x1E64) { F[0] = 0x1E65; return; } 
		if (c == 0x1E66) { F[0] = 0x1E67; return; } 
		if (c == 0x1E68) { F[0] = 0x1E69; return; } 
		if (c == 0x1E6A) { F[0] = 0x1E6B; return; } 
		if (c == 0x1E6C) { F[0] = 0x1E6D; return; } 
		if (c == 0x1E6E) { F[0] = 0x1E6F; return; } 
		if (c == 0x1E70) { F[0] = 0x1E71; return; } 
		if (c == 0x1E72) { F[0] = 0x1E73; return; } 
		if (c == 0x1E74) { F[0] = 0x1E75; return; } 
		if (c == 0x1E76) { F[0] = 0x1E77; return; } 
		if (c == 0x1E78) { F[0] = 0x1E79; return; } 
		if (c == 0x1E7A) { F[0] = 0x1E7B; return; } 
		if (c == 0x1E7C) { F[0] = 0x1E7D; return; } 
		if (c == 0x1E7E) { F[0] = 0x1E7F; return; } 
		if (c == 0x1E80) { F[0] = 0x1E81; return; } 
		if (c == 0x1E82) { F[0] = 0x1E83; return; } 
		if (c == 0x1E84) { F[0] = 0x1E85; return; } 
		if (c == 0x1E86) { F[0] = 0x1E87; return; } 
		if (c == 0x1E88) { F[0] = 0x1E89; return; } 
		if (c == 0x1E8A) { F[0] = 0x1E8B; return; } 
		if (c == 0x1E8C) { F[0] = 0x1E8D; return; } 
		if (c == 0x1E8E) { F[0] = 0x1E8F; return; } 
		if (c == 0x1E90) { F[0] = 0x1E91; return; } 
		if (c == 0x1E92) { F[0] = 0x1E93; return; } 
		if (c == 0x1E94) { F[0] = 0x1E95; return; } 
		if (c == 0x1E96) { F[0] = 0x0068; F[1] = 0x0331; return; } 
		if (c == 0x1E97) { F[0] = 0x0074; F[1] = 0x0308; return; } 
		if (c == 0x1E98) { F[0] = 0x0077; F[1] = 0x030A; return; } 
		if (c == 0x1E99) { F[0] = 0x0079; F[1] = 0x030A; return; } 
		if (c == 0x1E9A) { F[0] = 0x0061; F[1] = 0x02BE; return; } 
		if (c == 0x1E9B) { F[0] = 0x1E61; return; } 
		if (c == 0x1E9E) { F[0] = 0x0073; F[1] = 0x0073; return; } 
		if (c == 0x1EA0) { F[0] = 0x1EA1; return; } 
		if (c == 0x1EA2) { F[0] = 0x1EA3; return; } 
		if (c == 0x1EA4) { F[0] = 0x1EA5; return; } 
		if (c == 0x1EA6) { F[0] = 0x1EA7; return; } 
		if (c == 0x1EA8) { F[0] = 0x1EA9; return; } 
		if (c == 0x1EAA) { F[0] = 0x1EAB; return; } 
		if (c == 0x1EAC) { F[0] = 0x1EAD; return; } 
		if (c == 0x1EAE) { F[0] = 0x1EAF; return; } 
		if (c == 0x1EB0) { F[0] = 0x1EB1; return; } 
		if (c == 0x1EB2) { F[0] = 0x1EB3; return; } 
		if (c == 0x1EB4) { F[0] = 0x1EB5; return; } 
		if (c == 0x1EB6) { F[0] = 0x1EB7; return; } 
		if (c == 0x1EB8) { F[0] = 0x1EB9; return; } 
		if (c == 0x1EBA) { F[0] = 0x1EBB; return; } 
		if (c == 0x1EBC) { F[0] = 0x1EBD; return; } 
		if (c == 0x1EBE) { F[0] = 0x1EBF; return; } 
		if (c == 0x1EC0) { F[0] = 0x1EC1; return; } 
		if (c == 0x1EC2) { F[0] = 0x1EC3; return; } 
		if (c == 0x1EC4) { F[0] = 0x1EC5; return; } 
		if (c == 0x1EC6) { F[0] = 0x1EC7; return; } 
		if (c == 0x1EC8) { F[0] = 0x1EC9; return; } 
		if (c == 0x1ECA) { F[0] = 0x1ECB; return; } 
		if (c == 0x1ECC) { F[0] = 0x1ECD; return; } 
		if (c == 0x1ECE) { F[0] = 0x1ECF; return; } 
		if (c == 0x1ED0) { F[0] = 0x1ED1; return; } 
		if (c == 0x1ED2) { F[0] = 0x1ED3; return; } 
		if (c == 0x1ED4) { F[0] = 0x1ED5; return; } 
		if (c == 0x1ED6) { F[0] = 0x1ED7; return; } 
		if (c == 0x1ED8) { F[0] = 0x1ED9; return; } 
		if (c == 0x1EDA) { F[0] = 0x1EDB; return; } 
		if (c == 0x1EDC) { F[0] = 0x1EDD; return; } 
		if (c == 0x1EDE) { F[0] = 0x1EDF; return; } 
		if (c == 0x1EE0) { F[0] = 0x1EE1; return; } 
		if (c == 0x1EE2) { F[0] = 0x1EE3; return; } 
		if (c == 0x1EE4) { F[0] = 0x1EE5; return; } 
		if (c == 0x1EE6) { F[0] = 0x1EE7; return; } 
		if (c == 0x1EE8) { F[0] = 0x1EE9; return; } 
		if (c == 0x1EEA) { F[0] = 0x1EEB; return; } 
		if (c == 0x1EEC) { F[0] = 0x1EED; return; } 
		if (c == 0x1EEE) { F[0] = 0x1EEF; return; } 
		if (c == 0x1EF0) { F[0] = 0x1EF1; return; } 
		if (c == 0x1EF2) { F[0] = 0x1EF3; return; } 
		if (c == 0x1EF4) { F[0] = 0x1EF5; return; } 
		if (c == 0x1EF6) { F[0] = 0x1EF7; return; } 
		if (c == 0x1EF8) { F[0] = 0x1EF9; return; } 
		if (c == 0x1EFA) { F[0] = 0x1EFB; return; } 
		if (c == 0x1EFC) { F[0] = 0x1EFD; return; } 
		if (c == 0x1EFE) { F[0] = 0x1EFF; return; } 
		if ((c >= 0x1F08) && (c <= 0x1F0F)) { F[0] = 0x1F00 + (c - 0x1F08); return; } 
		if ((c >= 0x1F18) && (c <= 0x1F1D)) { F[0] = 0x1F10 + (c - 0x1F18); return; } 
		if ((c >= 0x1F28) && (c <= 0x1F2F)) { F[0] = 0x1F20 + (c - 0x1F28); return; } 
		if ((c >= 0x1F38) && (c <= 0x1F3F)) { F[0] = 0x1F30 + (c - 0x1F38); return; } 
		if ((c >= 0x1F48) && (c <= 0x1F4D)) { F[0] = 0x1F40 + (c - 0x1F48); return; } 
		if (c == 0x1F50) { F[0] = 0x03C5; F[1] = 0x0313; return; } 
		if (c == 0x1F52) { F[0] = 0x03C5; F[1] = 0x0313; F[2] = 0x0300; return; } 
		if (c == 0x1F54) { F[0] = 0x03C5; F[1] = 0x0313; F[2] = 0x0301; return; } 
		if (c == 0x1F56) { F[0] = 0x03C5; F[1] = 0x0313; F[2] = 0x0342; return; } 
		if (c == 0x1F59) { F[0] = 0x1F51; return; } 
		if (c == 0x1F5B) { F[0] = 0x1F53; return; } 
		if (c == 0x1F5D) { F[0] = 0x1F55; return; } 
		if (c == 0x1F5F) { F[0] = 0x1F57; return; } 
		if ((c >= 0x1F68) && (c <= 0x1F6F)) { F[0] = 0x1F60 + (c - 0x1F68); return; } 
		if (c == 0x1F80) { F[0] = 0x1F00; F[1] = 0x03B9; return; } 
		if (c == 0x1F81) { F[0] = 0x1F01; F[1] = 0x03B9; return; } 
		if (c == 0x1F82) { F[0] = 0x1F02; F[1] = 0x03B9; return; } 
		if (c == 0x1F83) { F[0] = 0x1F03; F[1] = 0x03B9; return; } 
		if (c == 0x1F84) { F[0] = 0x1F04; F[1] = 0x03B9; return; } 
		if (c == 0x1F85) { F[0] = 0x1F05; F[1] = 0x03B9; return; } 
		if (c == 0x1F86) { F[0] = 0x1F06; F[1] = 0x03B9; return; } 
		if (c == 0x1F87) { F[0] = 0x1F07; F[1] = 0x03B9; return; } 
		if (c == 0x1F88) { F[0] = 0x1F00; F[1] = 0x03B9; return; } 
		if (c == 0x1F89) { F[0] = 0x1F01; F[1] = 0x03B9; return; } 
		if (c == 0x1F8A) { F[0] = 0x1F02; F[1] = 0x03B9; return; } 
		if (c == 0x1F8B) { F[0] = 0x1F03; F[1] = 0x03B9; return; } 
		if (c == 0x1F8C) { F[0] = 0x1F04; F[1] = 0x03B9; return; } 
		if (c == 0x1F8D) { F[0] = 0x1F05; F[1] = 0x03B9; return; } 
		if (c == 0x1F8E) { F[0] = 0x1F06; F[1] = 0x03B9; return; } 
		if (c == 0x1F8F) { F[0] = 0x1F07; F[1] = 0x03B9; return; } 
		if (c == 0x1F90) { F[0] = 0x1F20; F[1] = 0x03B9; return; } 
		if (c == 0x1F91) { F[0] = 0x1F21; F[1] = 0x03B9; return; } 
		if (c == 0x1F92) { F[0] = 0x1F22; F[1] = 0x03B9; return; } 
		if (c == 0x1F93) { F[0] = 0x1F23; F[1] = 0x03B9; return; } 
		if (c == 0x1F94) { F[0] = 0x1F24; F[1] = 0x03B9; return; } 
		if (c == 0x1F95) { F[0] = 0x1F25; F[1] = 0x03B9; return; } 
		if (c == 0x1F96) { F[0] = 0x1F26; F[1] = 0x03B9; return; } 
		if (c == 0x1F97) { F[0] = 0x1F27; F[1] = 0x03B9; return; } 
		if (c == 0x1F98) { F[0] = 0x1F20; F[1] = 0x03B9; return; } 
		if (c == 0x1F99) { F[0] = 0x1F21; F[1] = 0x03B9; return; } 
		if (c == 0x1F9A) { F[0] = 0x1F22; F[1] = 0x03B9; return; } 
		if (c == 0x1F9B) { F[0] = 0x1F23; F[1] = 0x03B9; return; } 
		if (c == 0x1F9C) { F[0] = 0x1F24; F[1] = 0x03B9; return; } 
		if (c == 0x1F9D) { F[0] = 0x1F25; F[1] = 0x03B9; return; } 
		if (c == 0x1F9E) { F[0] = 0x1F26; F[1] = 0x03B9; return; } 
		if (c == 0x1F9F) { F[0] = 0x1F27; F[1] = 0x03B9; return; } 
		if (c == 0x1FA0) { F[0] = 0x1F60; F[1] = 0x03B9; return; } 
		if (c == 0x1FA1) { F[0] = 0x1F61; F[1] = 0x03B9; return; } 
		if (c == 0x1FA2) { F[0] = 0x1F62; F[1] = 0x03B9; return; } 
		if (c == 0x1FA3) { F[0] = 0x1F63; F[1] = 0x03B9; return; } 
		if (c == 0x1FA4) { F[0] = 0x1F64; F[1] = 0x03B9; return; } 
		if (c == 0x1FA5) { F[0] = 0x1F65; F[1] = 0x03B9; return; } 
		if (c == 0x1FA6) { F[0] = 0x1F66; F[1] = 0x03B9; return; } 
		if (c == 0x1FA7) { F[0] = 0x1F67; F[1] = 0x03B9; return; } 
		if (c == 0x1FA8) { F[0] = 0x1F60; F[1] = 0x03B9; return; } 
		if (c == 0x1FA9) { F[0] = 0x1F61; F[1] = 0x03B9; return; } 
		if (c == 0x1FAA) { F[0] = 0x1F62; F[1] = 0x03B9; return; } 
		if (c == 0x1FAB) { F[0] = 0x1F63; F[1] = 0x03B9; return; } 
		if (c == 0x1FAC) { F[0] = 0x1F64; F[1] = 0x03B9; return; } 
		if (c == 0x1FAD) { F[0] = 0x1F65; F[1] = 0x03B9; return; } 
		if (c == 0x1FAE) { F[0] = 0x1F66; F[1] = 0x03B9; return; } 
		if (c == 0x1FAF) { F[0] = 0x1F67; F[1] = 0x03B9; return; } 
		if (c == 0x1FB2) { F[0] = 0x1F70; F[1] = 0x03B9; return; } 
		if (c == 0x1FB3) { F[0] = 0x03B1; F[1] = 0x03B9; return; } 
		if (c == 0x1FB4) { F[0] = 0x03AC; F[1] = 0x03B9; return; } 
		if (c == 0x1FB6) { F[0] = 0x03B1; F[1] = 0x0342; return; } 
		if (c == 0x1FB7) { F[0] = 0x03B1; F[1] = 0x0342; F[2] = 0x03B9; return; } 
		if (c == 0x1FB8) { F[0] = 0x1FB0; return; } 
		if (c == 0x1FB9) { F[0] = 0x1FB1; return; } 
		if (c == 0x1FBA) { F[0] = 0x1F70; return; } 
		if (c == 0x1FBB) { F[0] = 0x1F71; return; } 
		if (c == 0x1FBC) { F[0] = 0x03B1; F[1] = 0x03B9; return; } 
		if (c == 0x1FBE) { F[0] = 0x03B9; return; } 
		if (c == 0x1FC2) { F[0] = 0x1F74; F[1] = 0x03B9; return; } 
		if (c == 0x1FC3) { F[0] = 0x03B7; F[1] = 0x03B9; return; } 
		if (c == 0x1FC4) { F[0] = 0x03AE; F[1] = 0x03B9; return; } 
		if (c == 0x1FC6) { F[0] = 0x03B7; F[1] = 0x0342; return; } 
		if (c == 0x1FC7) { F[0] = 0x03B7; F[1] = 0x0342; F[2] = 0x03B9; return; } 
		if ((c >= 0x1FC8) && (c <= 0x1FCB)) { F[0] = 0x1F72 + (c - 0x1FC8); return; } 
		if (c == 0x1FCC) { F[0] = 0x03B7; F[1] = 0x03B9; return; } 
		if (c == 0x1FD2) { F[0] = 0x03B9; F[1] = 0x0308; F[2] = 0x0300; return; } 
		if (c == 0x1FD3) { F[0] = 0x03B9; F[1] = 0x0308; F[2] = 0x0301; return; } 
		if (c == 0x1FD6) { F[0] = 0x03B9; F[1] = 0x0342; return; } 
		if (c == 0x1FD7) { F[0] = 0x03B9; F[1] = 0x0308; F[2] = 0x0342; return; } 
		if (c == 0x1FD8) { F[0] = 0x1FD0; return; } 
		if (c == 0x1FD9) { F[0] = 0x1FD1; return; } 
		if (c == 0x1FDA) { F[0] = 0x1F76; return; } 
		if (c == 0x1FDB) { F[0] = 0x1F77; return; } 
		if (c == 0x1FE2) { F[0] = 0x03C5; F[1] = 0x0308; F[2] = 0x0300; return; } 
		if (c == 0x1FE3) { F[0] = 0x03C5; F[1] = 0x0308; F[2] = 0x0301; return; } 
		if (c == 0x1FE4) { F[0] = 0x03C1; F[1] = 0x0313; return; } 
		if (c == 0x1FE6) { F[0] = 0x03C5; F[1] = 0x0342; return; } 
		if (c == 0x1FE7) { F[0] = 0x03C5; F[1] = 0x0308; F[2] = 0x0342; return; } 
		if (c == 0x1FE8) { F[0] = 0x1FE0; return; } 
		if (c == 0x1FE9) { F[0] = 0x1FE1; return; } 
		if (c == 0x1FEA) { F[0] = 0x1F7A; return; } 
		if (c == 0x1FEB) { F[0] = 0x1F7B; return; } 
		if (c == 0x1FEC) { F[0] = 0x1FE5; return; } 
		if (c == 0x1FF2) { F[0] = 0x1F7C; F[1] = 0x03B9; return; } 
		if (c == 0x1FF3) { F[0] = 0x03C9; F[1] = 0x03B9; return; } 
		if (c == 0x1FF4) { F[0] = 0x03CE; F[1] = 0x03B9; return; } 
		if (c == 0x1FF6) { F[0] = 0x03C9; F[1] = 0x0342; return; } 
		if (c == 0x1FF7) { F[0] = 0x03C9; F[1] = 0x0342; F[2] = 0x03B9; return; } 
		if (c == 0x1FF8) { F[0] = 0x1F78; return; } 
		if (c == 0x1FF9) { F[0] = 0x1F79; return; } 
		if (c == 0x1FFA) { F[0] = 0x1F7C; return; } 
		if (c == 0x1FFB) { F[0] = 0x1F7D; return; } 
		if (c == 0x1FFC) { F[0] = 0x03C9; F[1] = 0x03B9; return; } 
	} else if ((c >= 0x2000) && (c < 0x3000)) {
		if (c == 0x2126) { F[0] = 0x03C9; return; } 
		if (c == 0x212A) { F[0] = 0x006B; return; } 
		if (c == 0x212B) { F[0] = 0x00E5; return; } 
		if (c == 0x2132) { F[0] = 0x214E; return; } 
		if ((c >= 0x2160) && (c <= 0x216F)) { F[0] = 0x2170 + (c - 0x2160); return; } 
		if (c == 0x2183) { F[0] = 0x2184; return; } 
		if ((c >= 0x24B6) && (c <= 0x24CF)) { F[0] = 0x24D0 + (c - 0x24B6); return; } 
		if ((c >= 0x2C00) && (c <= 0x2C2F)) { F[0] = 0x2C30 + (c - 0x2C00); return; } 
		if (c == 0x2C60) { F[0] = 0x2C61; return; } 
		if (c == 0x2C62) { F[0] = 0x026B; return; } 
		if (c == 0x2C63) { F[0] = 0x1D7D; return; } 
		if (c == 0x2C64) { F[0] = 0x027D; return; } 
		if (c == 0x2C67) { F[0] = 0x2C68; return; } 
		if (c == 0x2C69) { F[0] = 0x2C6A; return; } 
		if (c == 0x2C6B) { F[0] = 0x2C6C; return; } 
		if (c == 0x2C6D) { F[0] = 0x0251; return; } 
		if (c == 0x2C6E) { F[0] = 0x0271; return; } 
		if (c == 0x2C6F) { F[0] = 0x0250; return; } 
		if (c == 0x2C70) { F[0] = 0x0252; return; } 
		if (c == 0x2C72) { F[0] = 0x2C73; return; } 
		if (c == 0x2C75) { F[0] = 0x2C76; return; } 
		if (c == 0x2C7E) { F[0] = 0x023F; return; } 
		if (c == 0x2C7F) { F[0] = 0x0240; return; } 
		if (c == 0x2C80) { F[0] = 0x2C81; return; } 
		if (c == 0x2C82) { F[0] = 0x2C83; return; } 
		if (c == 0x2C84) { F[0] = 0x2C85; return; } 
		if (c == 0x2C86) { F[0] = 0x2C87; return; } 
		if (c == 0x2C88) { F[0] = 0x2C89; return; } 
		if (c == 0x2C8A) { F[0] = 0x2C8B; return; } 
		if (c == 0x2C8C) { F[0] = 0x2C8D; return; } 
		if (c == 0x2C8E) { F[0] = 0x2C8F; return; } 
		if (c == 0x2C90) { F[0] = 0x2C91; return; } 
		if (c == 0x2C92) { F[0] = 0x2C93; return; } 
		if (c == 0x2C94) { F[0] = 0x2C95; return; } 
		if (c == 0x2C96) { F[0] = 0x2C97; return; } 
		if (c == 0x2C98) { F[0] = 0x2C99; return; } 
		if (c == 0x2C9A) { F[0] = 0x2C9B; return; } 
		if (c == 0x2C9C) { F[0] = 0x2C9D; return; } 
		if (c == 0x2C9E) { F[0] = 0x2C9F; return; } 
		if (c == 0x2CA0) { F[0] = 0x2CA1; return; } 
		if (c == 0x2CA2) { F[0] = 0x2CA3; return; } 
		if (c == 0x2CA4) { F[0] = 0x2CA5; return; } 
		if (c == 0x2CA6) { F[0] = 0x2CA7; return; } 
		if (c == 0x2CA8) { F[0] = 0x2CA9; return; } 
		if (c == 0x2CAA) { F[0] = 0x2CAB; return; } 
		if (c == 0x2CAC) { F[0] = 0x2CAD; return; } 
		if (c == 0x2CAE) { F[0] = 0x2CAF; return; } 
		if (c == 0x2CB0) { F[0] = 0x2CB1; return; } 
		if (c == 0x2CB2) { F[0] = 0x2CB3; return; } 
		if (c == 0x2CB4) { F[0] = 0x2CB5; return; } 
		if (c == 0x2CB6) { F[0] = 0x2CB7; return; } 
		if (c == 0x2CB8) { F[0] = 0x2CB9; return; } 
		if (c == 0x2CBA) { F[0] = 0x2CBB; return; } 
		if (c == 0x2CBC) { F[0] = 0x2CBD; return; } 
		if (c == 0x2CBE) { F[0] = 0x2CBF; return; } 
		if (c == 0x2CC0) { F[0] = 0x2CC1; return; } 
		if (c == 0x2CC2) { F[0] = 0x2CC3; return; } 
		if (c == 0x2CC4) { F[0] = 0x2CC5; return; } 
		if (c == 0x2CC6) { F[0] = 0x2CC7; return; } 
		if (c == 0x2CC8) { F[0] = 0x2CC9; return; } 
		if (c == 0x2CCA) { F[0] = 0x2CCB; return; } 
		if (c == 0x2CCC) { F[0] = 0x2CCD; return; } 
		if (c == 0x2CCE) { F[0] = 0x2CCF; return; } 
		if (c == 0x2CD0) { F[0] = 0x2CD1; return; } 
		if (c == 0x2CD2) { F[0] = 0x2CD3; return; } 
		if (c == 0x2CD4) { F[0] = 0x2CD5; return; } 
		if (c == 0x2CD6) { F[0] = 0x2CD7; return; } 
		if (c == 0x2CD8) { F[0] = 0x2CD9; return; } 
		if (c == 0x2CDA) { F[0] = 0x2CDB; return; } 
		if (c == 0x2CDC) { F[0] = 0x2CDD; return; } 
		if (c == 0x2CDE) { F[0] = 0x2CDF; return; } 
		if (c == 0x2CE0) { F[0] = 0x2CE1; return; } 
		if (c == 0x2CE2) { F[0] = 0x2CE3; return; } 
		if (c == 0x2CEB) { F[0] = 0x2CEC; return; } 
		if (c == 0x2CED) { F[0] = 0x2CEE; return; } 
		if (c == 0x2CF2) { F[0] = 0x2CF3; return; } 
	} else if (c >= 0x3000) {
		if (c == 0xA640) { F[0] = 0xA641; return; } 
		if (c == 0xA642) { F[0] = 0xA643; return; } 
		if (c == 0xA644) { F[0] = 0xA645; return; } 
		if (c == 0xA646) { F[0] = 0xA647; return; } 
		if (c == 0xA648) { F[0] = 0xA649; return; } 
		if (c == 0xA64A) { F[0] = 0xA64B; return; } 
		if (c == 0xA64C) { F[0] = 0xA64D; return; } 
		if (c == 0xA64E) { F[0] = 0xA64F; return; } 
		if (c == 0xA650) { F[0] = 0xA651; return; } 
		if (c == 0xA652) { F[0] = 0xA653; return; } 
		if (c == 0xA654) { F[0] = 0xA655; return; } 
		if (c == 0xA656) { F[0] = 0xA657; return; } 
		if (c == 0xA658) { F[0] = 0xA659; return; } 
		if (c == 0xA65A) { F[0] = 0xA65B; return; } 
		if (c == 0xA65C) { F[0] = 0xA65D; return; } 
		if (c == 0xA65E) { F[0] = 0xA65F; return; } 
		if (c == 0xA660) { F[0] = 0xA661; return; } 
		if (c == 0xA662) { F[0] = 0xA663; return; } 
		if (c == 0xA664) { F[0] = 0xA665; return; } 
		if (c == 0xA666) { F[0] = 0xA667; return; } 
		if (c == 0xA668) { F[0] = 0xA669; return; } 
		if (c == 0xA66A) { F[0] = 0xA66B; return; } 
		if (c == 0xA66C) { F[0] = 0xA66D; return; } 
		if (c == 0xA680) { F[0] = 0xA681; return; } 
		if (c == 0xA682) { F[0] = 0xA683; return; } 
		if (c == 0xA684) { F[0] = 0xA685; return; } 
		if (c == 0xA686) { F[0] = 0xA687; return; } 
		if (c == 0xA688) { F[0] = 0xA689; return; } 
		if (c == 0xA68A) { F[0] = 0xA68B; return; } 
		if (c == 0xA68C) { F[0] = 0xA68D; return; } 
		if (c == 0xA68E) { F[0] = 0xA68F; return; } 
		if (c == 0xA690) { F[0] = 0xA691; return; } 
		if (c == 0xA692) { F[0] = 0xA693; return; } 
		if (c == 0xA694) { F[0] = 0xA695; return; } 
		if (c == 0xA696) { F[0] = 0xA697; return; } 
		if (c == 0xA698) { F[0] = 0xA699; return; } 
		if (c == 0xA69A) { F[0] = 0xA69B; return; } 
		if (c == 0xA722) { F[0] = 0xA723; return; } 
		if (c == 0xA724) { F[0] = 0xA725; return; } 
		if (c == 0xA726) { F[0] = 0xA727; return; } 
		if (c == 0xA728) { F[0] = 0xA729; return; } 
		if (c == 0xA72A) { F[0] = 0xA72B; return; } 
		if (c == 0xA72C) { F[0] = 0xA72D; return; } 
		if (c == 0xA72E) { F[0] = 0xA72F; return; } 
		if (c == 0xA732) { F[0] = 0xA733; return; } 
		if (c == 0xA734) { F[0] = 0xA735; return; } 
		if (c == 0xA736) { F[0] = 0xA737; return; } 
		if (c == 0xA738) { F[0] = 0xA739; return; } 
		if (c == 0xA73A) { F[0] = 0xA73B; return; } 
		if (c == 0xA73C) { F[0] = 0xA73D; return; } 
		if (c == 0xA73E) { F[0] = 0xA73F; return; } 
		if (c == 0xA740) { F[0] = 0xA741; return; } 
		if (c == 0xA742) { F[0] = 0xA743; return; } 
		if (c == 0xA744) { F[0] = 0xA745; return; } 
		if (c == 0xA746) { F[0] = 0xA747; return; } 
		if (c == 0xA748) { F[0] = 0xA749; return; } 
		if (c == 0xA74A) { F[0] = 0xA74B; return; } 
		if (c == 0xA74C) { F[0] = 0xA74D; return; } 
		if (c == 0xA74E) { F[0] = 0xA74F; return; } 
		if (c == 0xA750) { F[0] = 0xA751; return; } 
		if (c == 0xA752) { F[0] = 0xA753; return; } 
		if (c == 0xA754) { F[0] = 0xA755; return; } 
		if (c == 0xA756) { F[0] = 0xA757; return; } 
		if (c == 0xA758) { F[0] = 0xA759; return; } 
		if (c == 0xA75A) { F[0] = 0xA75B; return; } 
		if (c == 0xA75C) { F[0] = 0xA75D; return; } 
		if (c == 0xA75E) { F[0] = 0xA75F; return; } 
		if (c == 0xA760) { F[0] = 0xA761; return; } 
		if (c == 0xA762) { F[0] = 0xA763; return; } 
		if (c == 0xA764) { F[0] = 0xA765; return; } 
		if (c == 0xA766) { F[0] = 0xA767; return; } 
		if (c == 0xA768) { F[0] = 0xA769; return; } 
		if (c == 0xA76A) { F[0] = 0xA76B; return; } 
		if (c == 0xA76C) { F[0] = 0xA76D; return; } 
		if (c == 0xA76E) { F[0] = 0xA76F; return; } 
		if (c == 0xA779) { F[0] = 0xA77A; return; } 
		if (c == 0xA77B) { F[0] = 0xA77C; return; } 
		if (c == 0xA77D) { F[0] = 0x1D79; return; } 
		if (c == 0xA77E) { F[0] = 0xA77F; return; } 
		if (c == 0xA780) { F[0] = 0xA781; return; } 
		if (c == 0xA782) { F[0] = 0xA783; return; } 
		if (c == 0xA784) { F[0] = 0xA785; return; } 
		if (c == 0xA786) { F[0] = 0xA787; return; } 
		if (c == 0xA78B) { F[0] = 0xA78C; return; } 
		if (c == 0xA78D) { F[0] = 0x0265; return; } 
		if (c == 0xA790) { F[0] = 0xA791; return; } 
		if (c == 0xA792) { F[0] = 0xA793; return; } 
		if (c == 0xA796) { F[0] = 0xA797; return; } 
		if (c == 0xA798) { F[0] = 0xA799; return; } 
		if (c == 0xA79A) { F[0] = 0xA79B; return; } 
		if (c == 0xA79C) { F[0] = 0xA79D; return; } 
		if (c == 0xA79E) { F[0] = 0xA79F; return; } 
		if (c == 0xA7A0) { F[0] = 0xA7A1; return; } 
		if (c == 0xA7A2) { F[0] = 0xA7A3; return; } 
		if (c == 0xA7A4) { F[0] = 0xA7A5; return; } 
		if (c == 0xA7A6) { F[0] = 0xA7A7; return; } 
		if (c == 0xA7A8) { F[0] = 0xA7A9; return; } 
		if (c == 0xA7AA) { F[0] = 0x0266; return; } 
		if (c == 0xA7AB) { F[0] = 0x025C; return; } 
		if (c == 0xA7AC) { F[0] = 0x0261; return; } 
		if (c == 0xA7AD) { F[0] = 0x026C; return; } 
		if (c == 0xA7AE) { F[0] = 0x026A; return; } 
		if (c == 0xA7B0) { F[0] = 0x029E; return; } 
		if (c == 0xA7B1) { F[0] = 0x0287; return; } 
		if (c == 0xA7B2) { F[0] = 0x029D; return; } 
		if (c == 0xA7B3) { F[0] = 0xAB53; return; } 
		if (c == 0xA7B4) { F[0] = 0xA7B5; return; } 
		if (c == 0xA7B6) { F[0] = 0xA7B7; return; } 
		if (c == 0xA7B8) { F[0] = 0xA7B9; return; } 
		if (c == 0xA7BA) { F[0] = 0xA7BB; return; } 
		if (c == 0xA7BC) { F[0] = 0xA7BD; return; } 
		if (c == 0xA7BE) { F[0] = 0xA7BF; return; } 
		if (c == 0xA7C0) { F[0] = 0xA7C1; return; } 
		if (c == 0xA7C2) { F[0] = 0xA7C3; return; } 
		if (c == 0xA7C4) { F[0] = 0xA794; return; } 
		if (c == 0xA7C5) { F[0] = 0x0282; return; } 
		if (c == 0xA7C6) { F[0] = 0x1D8E; return; } 
		if (c == 0xA7C7) { F[0] = 0xA7C8; return; } 
		if (c == 0xA7C9) { F[0] = 0xA7CA; return; } 
		if (c == 0xA7D0) { F[0] = 0xA7D1; return; } 
		if (c == 0xA7D6) { F[0] = 0xA7D7; return; } 
		if (c == 0xA7D8) { F[0] = 0xA7D9; return; } 
		if (c == 0xA7F5) { F[0] = 0xA7F6; return; } 
		if ((c >= 0xAB70) && (c <= 0xABBF)) { F[0] = 0x13A0 + (c - 0xAB70); return; } 
		if (c == 0xFB00) { F[0] = 0x0066; F[1] = 0x0066; return; } 
		if (c == 0xFB01) { F[0] = 0x0066; F[1] = 0x0069; return; } 
		if (c == 0xFB02) { F[0] = 0x0066; F[1] = 0x006C; return; } 
		if (c == 0xFB03) { F[0] = 0x0066; F[1] = 0x0066; F[2] = 0x0069; return; } 
		if (c == 0xFB04) { F[0] = 0x0066; F[1] = 0x0066; F[2] = 0x006C; return; } 
		if (c == 0xFB05) { F[0] = 0x0073; F[1] = 0x0074; return; } 
		if (c == 0xFB06) { F[0] = 0x0073; F[1] = 0x0074; return; } 
		if (c == 0xFB13) { F[0] = 0x0574; F[1] = 0x0576; return; } 
		if (c == 0xFB14) { F[0] = 0x0574; F[1] = 0x0565; return; } 
		if (c == 0xFB15) { F[0] = 0x0574; F[1] = 0x056B; return; } 
		if (c == 0xFB16) { F[0] = 0x057E; F[1] = 0x0576; return; } 
		if (c == 0xFB17) { F[0] = 0x0574; F[1] = 0x056D; return; } 
		if ((c >= 0xFF21) && (c <= 0xFF3A)) { F[0] = 0xFF41 + (c - 0xFF21); return; } 
		if ((c >= 0x10400) && (c <= 0x10427)) { F[0] = 0x10428 + (c - 0x10400); return; } 
		if ((c >= 0x104B0) && (c <= 0x104D3)) { F[0] = 0x104D8 + (c - 0x104B0); return; } 
		if ((c >= 0x10570) && (c <= 0x1057A)) { F[0] = 0x10597 + (c - 0x10570); return; } 
		if ((c >= 0x1057C) && (c <= 0x1058A)) { F[0] = 0x105A3 + (c - 0x1057C); return; } 
		if ((c >= 0x1058C) && (c <= 0x10592)) { F[0] = 0x105B3 + (c - 0x1058C); return; } 
		if (c == 0x10594) { F[0] = 0x105BB; return; } 
		if (c == 0x10595) { F[0] = 0x105BC; return; } 
		if ((c >= 0x10C80) && (c <= 0x10CB2)) { F[0] = 0x10CC0 + (c - 0x10C80); return; } 
		if ((c >= 0x118A0) && (c <= 0x118BF)) { F[0] = 0x118C0 + (c - 0x118A0); return; } 
		if ((c >= 0x16E40) && (c <= 0x16E5F)) { F[0] = 0x16E60 + (c - 0x16E40); return; } 
		if ((c >= 0x1E900) && (c <= 0x1E921)) { F[0] = 0x1E922 + (c - 0x1E900); return; } 
	}
	F[0] = c; return;
}

#line 1754 "inweb/foundation-module/Chapter 4/Characters.w"
int Characters__is_ASCII_letter(inchar32_t c) {
	if ((c >= 'a') && (c <= 'z')) return TRUE;
	if ((c >= 'A') && (c <= 'Z')) return TRUE;
	return FALSE;
}

#line 1760 "inweb/foundation-module/Chapter 4/Characters.w"
int Characters__is_ASCII_digit(inchar32_t c) {
	if ((c >= '0') && (c <= '9')) return TRUE;
	return FALSE;
}

#line 1765 "inweb/foundation-module/Chapter 4/Characters.w"
int Characters__is_control_character(inchar32_t c) {
	if ((c >= 0x0001) && (c <= 0x001f)) return TRUE;
	if (c == 0x007f) return TRUE;
	return FALSE;
}

#line 1778 "inweb/foundation-module/Chapter 4/Characters.w"
inchar32_t Characters__combine_accent(inchar32_t accent, inchar32_t letter) {
	switch(accent) {
		case 0x0300: 
			switch(letter) {
				case 'a': return 0xE0; case 'e': return 0xE8; case 'i': return 0xEC;
				case 'o': return 0xF2; case 'u': return 0xF9;
				case 'A': return 0xC0; case 'E': return 0xC8; case 'I': return 0xCC;
				case 'O': return 0xD2; case 'U': return 0xD9;
			}
			break;
		case 0x0301: 
			switch(letter) {
				case 'a': return 0xE1; case 'e': return 0xE9; case 'i': return 0xED;
				case 'o': return 0xF3; case 'u': return 0xFA; case 'y': return 0xFF;
				case 'A': return 0xC1; case 'E': return 0xC9; case 'I': return 0xCD;
				case 'O': return 0xD3; case 'U': return 0xDA;
			}
			break;
		case 0x0302: 
			switch(letter) {
				case 'a': return 0xE2; case 'e': return 0xEA; case 'i': return 0xEE;
				case 'o': return 0xF4; case 'u': return 0xFB;
				case 'A': return 0xC2; case 'E': return 0xCA; case 'I': return 0xCE;
				case 'O': return 0xD4; case 'U': return 0xDB;
			}
			break;
		case 0x0303: 
			switch(letter) {
				case 'a': return 0xE3; case 'n': return 0xF1; case 'o': return 0xF5;
				case 'A': return 0xC3; case 'N': return 0xD1; case 'O': return 0xD5;
			}
			break;
		case 0x0308: 
			switch(letter) {
				case 'a': return 0xE4; case 'e': return 0xEB; case 'u': return 0xFC;
				case 'o': return 0xF6; case 'i': return 0xEF;
				case 'A': return 0xC4; case 'E': return 0xCB; case 'U': return 0xDC;
				case 'O': return 0xD6; case 'I': return 0xCF;
			}
			break;
		case 0x0327: 
			switch(letter) {
				case 'c': return 0xE7; case 'C': return 0xC7;
			}
			break;
	}
	return 0;
}

#line 1832 "inweb/foundation-module/Chapter 4/Characters.w"
inchar32_t Characters__make_filename_safe(inchar32_t charcode) {
	charcode = Characters__remove_accent(charcode);
	if (charcode >= 128) charcode = '-';
	return charcode;
}

#line 1841 "inweb/foundation-module/Chapter 4/Characters.w"
inchar32_t Characters__remove_accent(inchar32_t charcode) {
	switch (charcode) {
		case 0xC0: case 0xC1: case 0xC2: case 0xC3:
		case 0xC4: case 0xC5: charcode = 'A'; break;
		case 0xE0: case 0xE1: case 0xE2: case 0xE3:
		case 0xE4: case 0xE5: charcode = 'a'; break;
		case 0xC8: case 0xC9: case 0xCA: case 0xCB: charcode = 'E'; break;
		case 0xE8: case 0xE9: case 0xEA: case 0xEB: charcode = 'e'; break;
		case 0xCC: case 0xCD: case 0xCE: case 0xCF: charcode = 'I'; break;
		case 0xEC: case 0xED: case 0xEE: case 0xEF: charcode = 'i'; break;
		case 0xD2: case 0xD3: case 0xD4: case 0xD5:
		case 0xD6: case 0xD8: charcode = 'O'; break;
		case 0xF2: case 0xF3: case 0xF4: case 0xF5:
		case 0xF6: case 0xF8: charcode = 'o'; break;
		case 0xD9: case 0xDA: case 0xDB: case 0xDC: charcode = 'U'; break;
		case 0xF9: case 0xFA: case 0xFB: case 0xFC: charcode = 'u'; break;
		case 0xDD: charcode = 'Y'; break;
		case 0xFD: charcode = 'y'; break;
		case 0xD1: charcode = 'N'; break;
		case 0xF1: charcode = 'n'; break;
		case 0xC7: charcode = 'C'; break;
		case 0xE7: charcode = 'c'; break;
		case 0xDF: charcode = 's'; break;
	}
	return charcode;
}

#line 1871 "inweb/foundation-module/Chapter 4/Characters.w"
int Characters__isalphabetic(inchar32_t letter) {
	return Characters__isalpha(Characters__remove_accent(letter));
}

#line 25 "inweb/foundation-module/Chapter 4/C Strings.w"
int CStrings__strlen_unbounded(const char *p) {
	return (int) strlen(p);
}

#line 35 "inweb/foundation-module/Chapter 4/C Strings.w"
int CStrings__check_len(int n) {
	if ((n > MAX_STRING_LENGTH) || (n < 0)) Errors__fatal("String overflow\n");
	return n;
}

#line 44 "inweb/foundation-module/Chapter 4/C Strings.w"
int CStrings__len(char *str) {
	for (int i=0; i<=MAX_STRING_LENGTH; i++)
		if (str[i] == 0) return i;
	str[MAX_STRING_LENGTH] = 0;
	return MAX_STRING_LENGTH;
}

#line 55 "inweb/foundation-module/Chapter 4/C Strings.w"
void CStrings__copy(char *to, char *from) {
	CStrings__check_len(CStrings__len(from));
	int i;
	for (i=0; ((from[i]) && (i < MAX_STRING_LENGTH)); i++) to[i] = from[i];
	to[i] = 0;
}

#line 65 "inweb/foundation-module/Chapter 4/C Strings.w"
int CStrings__eq(char *A, char *B) {
	return (CStrings__cmp(A, B) == 0)?TRUE:FALSE;
}

#line 69 "inweb/foundation-module/Chapter 4/C Strings.w"
int CStrings__ne(char *A, char *B) {
	return (CStrings__cmp(A, B) == 0)?FALSE:TRUE;
}

#line 76 "inweb/foundation-module/Chapter 4/C Strings.w"
int CStrings__cmp(char *A, char *B) {
	if ((A == NULL) || (A[0] == 0)) {
		if ((B == NULL) || (B[0] == 0)) return 0;
		return -1;
	}
	if ((B == NULL) || (B[0] == 0)) return 1;
	return strcmp(A, B);
}

#line 89 "inweb/foundation-module/Chapter 4/C Strings.w"
void CStrings__transcode_ISO_string_to_UTF8(char *p, char *dest) {
	int i, j;
	for (i=0, j=0; p[i]; i++) {
		int charcode = (int) (((unsigned char *)p)[i]);
		if (charcode >= 128) {
			dest[j++] = (char) (0xC0 + (charcode >> 6));
			dest[j++] = (char) (0x80 + (charcode & 0x3f));
		} else {
			dest[j++] = p[i];
		}
	}
	dest[j] = 0;
}

#line 110 "inweb/foundation-module/Chapter 4/C Strings.w"
void CStrings__truncated_strcpy(char *to, char *from, int max) {
	int i;
	for (i=0; ((from[i]) && (i<max-1)); i++) to[i] = from[i];
	to[i] = 0;
}

#line 128 "inweb/foundation-module/Chapter 4/C Strings.w"
char *CStrings__park_string(char *from) {
	string_storage_area *ssa = CREATE(string_storage_area);
	ssa->capacity = (int) CStrings__strlen_unbounded(from) + 1;
	ssa->storage_at = Memory__malloc(ssa->capacity, STRING_STORAGE_MREASON);
	strcpy(ssa->storage_at, from);
	return ssa->storage_at;
}

#line 139 "inweb/foundation-module/Chapter 4/C Strings.w"
void CStrings__free_ssas(void) {
	string_storage_area *ssa;
	LOOP_OVER(ssa, string_storage_area)
		Memory__I7_free(ssa->storage_at, STRING_STORAGE_MREASON, ssa->capacity);
}

#line 11 "inweb/foundation-module/Chapter 4/Wide Strings.w"
int Wide__len(const inchar32_t *p) {
	int l = 0;
	while (p[l] != 0) l++;
	return l;
}

#line 20 "inweb/foundation-module/Chapter 4/Wide Strings.w"
int Wide__cmp(inchar32_t *A, inchar32_t *B) {
	int i = 0;
	while (1)
	{
		inchar32_t a = A[i];
		inchar32_t b = B[i];
		if (a == b)
		{
			if (a == 0) return 0;
		}
		else
		{
			return (a > b) ? 1 : -1;
		}
		i++;
	}
	return 0;
}

#line 40 "inweb/foundation-module/Chapter 4/Wide Strings.w"
int Wide__atoi(inchar32_t *p) {
	int val = 0, sign = 1;
	while (Characters__is_whitespace(*p)) p++;
	if (*p == '-')
	{
		sign = -1;
		p++;
	}
	while (Characters__isdigit(*p))
	{
		val = (val * 10) + (int) (*p - '0');
		p++;
	}
	return val * sign;
}

#line 57 "inweb/foundation-module/Chapter 4/Wide Strings.w"
void Wide__copy(inchar32_t *to, inchar32_t *from) {
	int i = 0;
	while (1)
	{
		to[i] = from[i];
		if (to[i] == 0) return;
		i++;
	}
}

#line 38 "inweb/foundation-module/Chapter 4/String Manipulation.w"
text_stream *Str__new(void) {
	return Str__new_with_capacity(32);
}

#line 42 "inweb/foundation-module/Chapter 4/String Manipulation.w"
text_stream *Str__new_with_capacity(int c) {
	text_stream *S = CREATE(text_stream);
	if (Streams__open_to_memory(S, c)) return S;
	return NULL;
}

#line 48 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__dispose_of(text_stream *text) {
	if (text) STREAM_CLOSE(text);
}

#line 57 "inweb/foundation-module/Chapter 4/String Manipulation.w"
text_stream *Str__duplicate(text_stream *E) {
	if (E == NULL) return Str__new();
	text_stream *S = CREATE(text_stream);
	if (Streams__open_to_memory(S, Str__len(E)+4)) {
		Streams__copy(S, E);
		return S;
	}
	return NULL;
}

#line 73 "inweb/foundation-module/Chapter 4/String Manipulation.w"
text_stream *Str__new_from_wide_string(const inchar32_t *C_string) {
	text_stream *S = CREATE(text_stream);
	int C_len = (C_string)?Wide__len(C_string):0;
	if (Streams__open_from_wide_string(S, C_string, C_len)) return S;
	return NULL;
}

#line 80 "inweb/foundation-module/Chapter 4/String Manipulation.w"
text_stream *Str__new_from_ISO_string(const char *C_string) {
	text_stream *S = CREATE(text_stream);
	if (Streams__open_from_ISO_string(S, C_string)) return S;
	return NULL;
}

#line 86 "inweb/foundation-module/Chapter 4/String Manipulation.w"
text_stream *Str__new_from_UTF8_string(const char *C_string) {
	text_stream *S = CREATE(text_stream);
	if (Streams__open_from_UTF8_string(S, C_string)) return S;
	return NULL;
}

#line 92 "inweb/foundation-module/Chapter 4/String Manipulation.w"
text_stream *Str__new_from_locale_string(const char *C_string) {
	text_stream *S = CREATE(text_stream);
	if (Streams__open_from_locale_string(S, C_string)) return S;
	return NULL;
}

#line 101 "inweb/foundation-module/Chapter 4/String Manipulation.w"
text_stream *Str__from_wide_string(text_stream *S, inchar32_t *c_string) {
	int c_len = (c_string)?Wide__len(c_string):0;
	if (Streams__open_from_wide_string(S, c_string, c_len) == FALSE) return NULL;
	return S;
}

#line 107 "inweb/foundation-module/Chapter 4/String Manipulation.w"
text_stream *Str__from_locale_string(text_stream *S, char *c_string) {
	if (Streams__open_from_locale_string(S, c_string) == FALSE) return NULL;
	return S;
}

#line 115 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__copy_to_ISO_string(char *C_string, text_stream *S, int buffer_size) {
	Streams__write_as_ISO_string(C_string, S, buffer_size);
}

#line 119 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__copy_to_UTF8_string(char *C_string, text_stream *S, int buffer_size) {
	Streams__write_as_UTF8_string(C_string, S, buffer_size);
}

#line 123 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__copy_to_wide_string(inchar32_t *C_string, text_stream *S, int buffer_size) {
	Streams__write_as_wide_string(C_string, S, buffer_size);
}

#line 127 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__copy_to_locale_string(char *C_string, text_stream *S, int buffer_size) {
	Streams__write_as_locale_string(C_string, S, buffer_size);
}

#line 134 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__atoi(text_stream *S, int index) {
	char buffer[32];
	int i = 0;
	for (string_position P = Str__at(S, index);
		((i < 31) && (P.index < Str__len(S))); P = Str__forward(P))
		buffer[i++] = (char) Str__get(P);
	buffer[i] = 0;
	return atoi(buffer);
}

#line 148 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__len(text_stream *S) {
	return Streams__get_position(S);
}

#line 169 "inweb/foundation-module/Chapter 4/String Manipulation.w"
string_position Str__start(text_stream *S) {
	string_position P; P.S = S; P.index = 0; return P;
}

#line 173 "inweb/foundation-module/Chapter 4/String Manipulation.w"
string_position Str__at(text_stream *S, int i) {
	if (i < 0) i = 0;
	if (i > Str__len(S)) i = Str__len(S);
	string_position P; P.S = S; P.index = i; return P;
}

#line 179 "inweb/foundation-module/Chapter 4/String Manipulation.w"
string_position Str__end(text_stream *S) {
	string_position P; P.S = S; P.index = Str__len(S); return P;
}

#line 186 "inweb/foundation-module/Chapter 4/String Manipulation.w"
string_position Str__back(string_position P) {
	if (P.index > 0) P.index--; return P;
}

#line 190 "inweb/foundation-module/Chapter 4/String Manipulation.w"
string_position Str__forward(string_position P) {
	P.index++; return P;
}

#line 194 "inweb/foundation-module/Chapter 4/String Manipulation.w"
string_position Str__plus(string_position P, int increment) {
	P.index += increment; return P;
}

#line 198 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__width_between(string_position P1, string_position P2) {
	if (P1.S != P2.S) internal_error("positions are in different strings");
	return P2.index - P1.index;
}

#line 203 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__in_range(string_position P) {
	if (P.index < Str__len(P.S)) return TRUE;
	return FALSE;
}

#line 208 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__index(string_position P) {
	return P.index;
}

#line 224 "inweb/foundation-module/Chapter 4/String Manipulation.w"
inchar32_t Str__get(string_position P) {
	if ((P.S == NULL) || (P.index < 0)) return 0;
	return Streams__get_char_at_index(P.S, P.index);
}

#line 229 "inweb/foundation-module/Chapter 4/String Manipulation.w"
inchar32_t Str__get_at(text_stream *S, int index) {
	if ((S == NULL) || (index < 0)) return 0;
	return Streams__get_char_at_index(S, index);
}

#line 234 "inweb/foundation-module/Chapter 4/String Manipulation.w"
inchar32_t Str__get_first_char(text_stream *S) {
	return Str__get(Str__at(S, 0));
}

#line 238 "inweb/foundation-module/Chapter 4/String Manipulation.w"
inchar32_t Str__get_last_char(text_stream *S) {
	int L = Str__len(S);
	if (L == 0) return 0;
	return Str__get(Str__at(S, L-1));
}

#line 245 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__put(string_position P, inchar32_t C) {
	if (P.index < 0) internal_error("wrote before start of string");
	if (P.S == NULL) internal_error("wrote to null stream");
	int ext = Str__len(P.S);
	if (P.index > ext) internal_error("wrote beyond end of string");
	if (P.index == ext) {
		if (C) PUT_TO(P.S, C);
		return;
	}
	Streams__put_char_at_index(P.S, P.index, C);
}

#line 257 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__put_at(text_stream *S, int index, inchar32_t C) {
	Str__put(Str__at(S, index), C);
}

#line 264 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__clear(text_stream *S) {
	Str__truncate(S, 0);
}

#line 268 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__truncate(text_stream *S, int len) {
	if (len < 0) len = 0;
	if (len < Str__len(S)) Str__put(Str__at(S, len), 0);
}

#line 276 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__remove_indentation(text_stream *S, int spaces_per_tab) {
	int spaces_in = 0, tab_stops_of_indentation = 0;
	while (Characters__is_space_or_tab(Str__get_first_char(S))) {
		if (Str__get_first_char(S) == '\t') {
			spaces_in = 0;
			tab_stops_of_indentation++;
		} else {
			spaces_in++;
			if (spaces_in == spaces_per_tab) {
				tab_stops_of_indentation++;
				spaces_in = 0;
			}
		}
		Str__delete_first_character(S);
	}
	if (spaces_in > 0) {
		TEMPORARY_TEXT(respaced)
		while (spaces_in > 0) { PUT_TO(respaced, ' '); spaces_in--; }
		WRITE_TO(respaced, "%S", S);
		Str__clear(S);
		Str__copy(S, respaced);
		DISCARD_TEXT(respaced)
	}
	return tab_stops_of_indentation;
}

#line 302 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__rectify_indentation(text_stream *S, int spaces_per_tab) {
	TEMPORARY_TEXT(tail)
	WRITE_TO(tail, "%S", S);
	int N = Str__remove_indentation(tail, spaces_per_tab);
	Str__clear(S);
	for (int i=0; i<N; i++) for (int j=0; j<spaces_per_tab; j++) PUT_TO(S, ' ');
	WRITE_TO(S, "%S", tail);
	DISCARD_TEXT(tail)
}

#line 315 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__concatenate(text_stream *S1, text_stream *S2) {
	Streams__copy(S1, S2);
}

#line 319 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__copy(text_stream *S1, text_stream *S2) {
	if (S1 == S2) return;
	Str__clear(S1);
	Streams__copy(S1, S2);
}

#line 325 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__copy_tail(text_stream *S1, text_stream *S2, int from) {
	Str__clear(S1);
	int L = Str__len(S2);
	if (from < L)
		for (string_position P = Str__at(S2, from); P.index < L; P = Str__forward(P))
			PUT_TO(S1, Str__get(P));
}

#line 336 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__copy_ISO_string(text_stream *S, char *C_string) {
	Str__clear(S);
	Streams__write_ISO_string(S, C_string);
}

#line 341 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__copy_UTF8_string(text_stream *S, char *C_string) {
	Str__clear(S);
	Streams__write_UTF8_string(S, C_string);
}

#line 346 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__copy_wide_string(text_stream *S, inchar32_t *C_string) {
	Str__clear(S);
	Streams__write_wide_string(S, C_string);
}

#line 355 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__eq(text_stream *S1, text_stream *S2) {
	if (Str__cmp(S1, S2) == 0) return TRUE;
	return FALSE;
}

#line 360 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__eq_insensitive(text_stream *S1, text_stream *S2) {
	if ((Str__len(S1) == Str__len(S2)) && (Str__cmp_insensitive(S1, S2) == 0)) return TRUE;
	return FALSE;
}

#line 365 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__ne(text_stream *S1, text_stream *S2) {
	if (Str__cmp(S1, S2) != 0) return TRUE;
	return FALSE;
}

#line 370 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__ne_insensitive(text_stream *S1, text_stream *S2) {
	if ((Str__len(S1) != Str__len(S2)) || (Str__cmp_insensitive(S1, S2) != 0)) return TRUE;
	return FALSE;
}

#line 394 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__cmp(text_stream *S1, text_stream *S2) {
	int L1 = Str__len(S1), L2 = Str__len(S2), M = L1;
	if (L2 < M) M = L2;
	for (int i=0; i<M; i++) {
		int d = (int) Str__get_at(S1, i) - (int) Str__get_at(S2, i);
		if (d != 0) return d;
	}
	return L1 - L2;
}

#line 404 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__cmp_insensitive(text_stream *S1, text_stream *S2) {
	for (string_position P = Str__start(S1), Q = Str__start(S2);
		(P.index < Str__len(S1)) && (Q.index < Str__len(S2));
		P = Str__forward(P), Q = Str__forward(Q)) {
		int d = tolower((int) Str__get(P)) - tolower((int) Str__get(Q));
		if (d != 0) return d;
	}
	return Str__len(S1) - Str__len(S2);
}

#line 425 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__prefix_eq(text_stream *S1, text_stream *S2, int N) {
	int L1 = Str__len(S1), L2 = Str__len(S2);
	if ((N > L1) || (N > L2)) return FALSE;
	for (int i=0; i<N; i++)
		if (Str__get_at(S1, i) != Str__get_at(S2, i))
			return FALSE;
	return TRUE;
}

#line 434 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__suffix_eq(text_stream *S1, text_stream *S2, int N) {
	int L1 = Str__len(S1), L2 = Str__len(S2);
	if ((N > L1) || (N > L2)) return FALSE;
	for (int i=1; i<=N; i++)
		if (Str__get_at(S1, L1-i) != Str__get_at(S2, L2-i))
			return FALSE;
	return TRUE;
}

#line 443 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__begins_with(text_stream *S1, text_stream *S2) {
	return Str__prefix_eq(S1, S2, Str__len(S2));
}

#line 447 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__ends_with(text_stream *S1, text_stream *S2) {
	return Str__suffix_eq(S1, S2, Str__len(S2));
}

#line 454 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__prefix_eq_insensitive(text_stream *S1, text_stream *S2, int N) {
	int L1 = Str__len(S1), L2 = Str__len(S2);
	if ((N > L1) || (N > L2)) return FALSE;
	for (int i=0; i<N; i++)
		if (tolower((int) Str__get_at(S1, i)) != tolower((int) (Str__get_at(S2, i))))
			return FALSE;
	return TRUE;
}

#line 463 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__suffix_eq_insensitive(text_stream *S1, text_stream *S2, int N) {
	int L1 = Str__len(S1), L2 = Str__len(S2);
	if ((N > L1) || (N > L2)) return FALSE;
	for (int i=1; i<=N; i++)
		if (tolower((int) Str__get_at(S1, L1-i)) != tolower((int) Str__get_at(S2, L2-i)))
			return FALSE;
	return TRUE;
}

#line 472 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__begins_with_insensitive(text_stream *S1, text_stream *S2) {
	return Str__prefix_eq_insensitive(S1, S2, Str__len(S2));
}

#line 476 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__ends_with_insensitive(text_stream *S1, text_stream *S2) {
	return Str__suffix_eq_insensitive(S1, S2, Str__len(S2));
}

#line 483 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__begins_with_wide_string(text_stream *S, inchar32_t *prefix) {
	if ((prefix == NULL) || (*prefix == 0)) return TRUE;
	if (S == NULL) return FALSE;
	for (int i = 0; prefix[i]; i++)
		if (Str__get_at(S, i) != prefix[i])
			return FALSE;
	return TRUE;
}

#line 492 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__ends_with_wide_string(text_stream *S, inchar32_t *suffix) {
	if ((suffix == NULL) || (*suffix == 0)) return TRUE;
	if (S == NULL) return FALSE;
	for (int i = 0, at = Str__len(S) - Wide__len(suffix); suffix[i]; i++)
		if (Str__get_at(S, at+i) != suffix[i])
			return FALSE;
	return TRUE;
}

#line 502 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__eq_wide_string(text_stream *S1, inchar32_t *S2) {
	if (S2 == NULL) return (Str__len(S1) == 0)?TRUE:FALSE;
	if (Str__len(S1) == Wide__len(S2)) {
		int i=0;
		LOOP_THROUGH_TEXT(P, S1)
			if (Str__get(P) != S2[i++])
				return FALSE;
		return TRUE;
	}
	return FALSE;
}
int Str__eq_narrow_string(text_stream *S1, char *S2) {
	if (S2 == NULL) return (Str__len(S1) == 0)?TRUE:FALSE;
	if (Str__len(S1) == (int) strlen(S2)) {
		int i=0;
		LOOP_THROUGH_TEXT(P, S1)
			if (Str__get(P) != (inchar32_t) S2[i++])
				return FALSE;
		return TRUE;
	}
	return FALSE;
}
int Str__ne_wide_string(text_stream *S1, inchar32_t *S2) {
	return (Str__eq_wide_string(S1, S2)?FALSE:TRUE);
}

#line 531 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__is_whitespace(text_stream *S) {
	LOOP_THROUGH_TEXT(pos, S)
		if (Characters__is_space_or_tab(Str__get(pos)) == FALSE)
			return FALSE;
	return TRUE;
}

#line 541 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__trim_white_space(text_stream *S) {
	int len = Str__len(S), i = 0, j = 0;
	string_position F = Str__start(S);
	LOOP_THROUGH_TEXT(P, S) {
		if (!(Characters__is_space_or_tab(Str__get(P)))) { F = P; break; }
		i++;
	}
	LOOP_BACKWARDS_THROUGH_TEXT(Q, S) {
		if (!(Characters__is_space_or_tab(Str__get(Q)))) break;
		j++;
	}
	if (i+j > Str__len(S)) Str__truncate(S, 0);
	else {
		len = len - j;
		Str__truncate(S, len);
		if (i > 0) {
			string_position P = Str__start(S);
			inchar32_t c = 0;
			do {
				c = Str__get(F);
				Str__put(P, c);
				P = Str__forward(P); F = Str__forward(F);
			} while (c != 0);
			len = len - i;
			Str__truncate(S, len);
		}
	}
}

#line 570 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__trim_white_space_at_end(text_stream *S) {
	int shortened = FALSE;
	for (int j = Str__len(S)-1; j >= 0; j--) {
		if (Characters__is_space_or_tab(Str__get_at(S, j))) {
			Str__truncate(S, j);
			shortened = TRUE;
		} else break;
	}
	return shortened;
}

#line 581 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__trim_all_white_space_at_end(text_stream *S) {
	int shortened = FALSE;
	for (int j = Str__len(S)-1; j >= 0; j--) {
		if (Characters__is_babel_whitespace(Str__get_at(S, j))) {
			Str__truncate(S, j);
			shortened = TRUE;
		} else break;
	}
	return shortened;
}

#line 595 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__delete_first_character(text_stream *S) {
	Str__delete_nth_character(S, 0);
}

#line 599 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__delete_last_character(text_stream *S) {
	if (Str__len(S) > 0)
		Str__truncate(S, Str__len(S) - 1);
}

#line 604 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__delete_nth_character(text_stream *S, int n) {
	for (string_position P = Str__at(S, n); P.index < Str__len(P.S); P = Str__forward(P))
		Str__put(P, Str__get(Str__forward(P)));
}

#line 609 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__delete_n_characters(text_stream *S, int n) {
	int L = Str__len(S) - n;
	if (L <= 0) Str__clear(S);
	else {
		for (int i=0; i<L; i++)
			Str__put(Str__at(S, i), Str__get(Str__at(S, i+n)));
		Str__truncate(S, L);
	}
}

#line 622 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void Str__substr(OUTPUT_STREAM, string_position from, string_position to) {
	if (from.S != to.S) internal_error("substr on two different strings");
	for (int i = from.index; i < to.index; i++)
		PUT(Str__get_at(from.S, i));
}

#line 628 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__includes_character(text_stream *S, inchar32_t c) {
	if (S)
		LOOP_THROUGH_TEXT(pos, S)
			if (Str__get(pos) == c)
				return TRUE;
	return FALSE;
}

#line 636 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__includes_wide_string_at(text_stream *S, inchar32_t *prefix, int j) {
	if ((prefix == NULL) || (*prefix == 0)) return TRUE;
	if (S == NULL) return FALSE;
	for (int i = 0; prefix[i]; i++)
		if (Str__get_at(S, i+j) != prefix[i])
			return FALSE;
	return TRUE;
}

#line 645 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__includes_wide_string_at_insensitive(text_stream *S, inchar32_t *prefix, int j) {
	if ((prefix == NULL) || (*prefix == 0)) return TRUE;
	if (S == NULL) return FALSE;
	for (int i = 0; prefix[i]; i++)
		if (Characters__tolower(Str__get_at(S, i+j)) != Characters__tolower(prefix[i]))
			return FALSE;
	return TRUE;
}

#line 654 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__includes(text_stream *S, text_stream *T) {
	int LS = Str__len(S);
	int LT = Str__len(T);
	for (int i=0; i<=LS-LT; i++) {
		int failed = FALSE;
		for (int j=0; j<LT; j++)
			if (Str__get_at(S, i+j) != Str__get_at(T, j)) {
				failed = TRUE;
				break;
			}
		if (failed == FALSE) return TRUE;
	}
	return FALSE;
}

#line 669 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__includes_insensitive(text_stream *S, text_stream *T) {
	int LS = Str__len(S);
	int LT = Str__len(T);
	for (int i=0; i<=LS-LT; i++) {
		int failed = FALSE;
		for (int j=0; j<LT; j++)
			if (Characters__tolower(Str__get_at(S, i+j)) !=
				Characters__tolower(Str__get_at(T, j))) {
				failed = TRUE;
				break;
			}
		if (failed == FALSE) return TRUE;
	}
	return FALSE;
}

#line 685 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int Str__includes_at(text_stream *line, int i, text_stream *pattern) {
	if (Str__len(pattern) == 0) return FALSE;
	if (i < 0) return FALSE;
	if (i + Str__len(pattern) > Str__len(line)) return FALSE;
	LOOP_THROUGH_TEXT(pos, pattern)
		if (Str__get(pos) != Str__get_at(line, i++))
			return FALSE;
	return TRUE;
}

#line 706 "inweb/foundation-module/Chapter 4/String Manipulation.w"
dictionary *string_literals_dictionary = NULL;

#line 708 "inweb/foundation-module/Chapter 4/String Manipulation.w"
text_stream *Str__literal(inchar32_t *wide_C_string) {
	text_stream *answer = NULL;
	CREATE_MUTEX(mutex);
	LOCK_MUTEX(mutex);
	
{
#line 718 "inweb/foundation-module/Chapter 4/String Manipulation.w"
	if (string_literals_dictionary == NULL)
		string_literals_dictionary = Dictionaries__new(100, TRUE);
	answer = Dictionaries__get_text_literal(string_literals_dictionary, wide_C_string);
	if (answer == NULL) {
		Dictionaries__create_literal(string_literals_dictionary, wide_C_string);
		answer = Dictionaries__get_text_literal(string_literals_dictionary, wide_C_string);
		WRITE_TO(answer, "%w", wide_C_string);
		Streams__mark_as_read_only(answer);
	}

}
#line 712 "inweb/foundation-module/Chapter 4/String Manipulation.w"
;
	UNLOCK_MUTEX(mutex);
	return answer;
}

#line 24 "inweb/foundation-module/Chapter 4/Tab Stops.w"
tabbed_string_iterator TabbedStr__new(text_stream *line, int tab_spacing) {
	tabbed_string_iterator mdw;
	mdw.line = line;
	mdw.read_index = 0;
	mdw.line_position = 0;
	mdw.tab_spacing = tab_spacing;
	return mdw;
}

#line 37 "inweb/foundation-module/Chapter 4/Tab Stops.w"
int TabbedStr__get_index(tabbed_string_iterator *mdw) {
	return mdw->read_index;
}

#line 41 "inweb/foundation-module/Chapter 4/Tab Stops.w"
int TabbedStr__get_position(tabbed_string_iterator *mdw) {
	return mdw->line_position;
}

#line 50 "inweb/foundation-module/Chapter 4/Tab Stops.w"
inchar32_t TabbedStr__get_character(tabbed_string_iterator *mdw) {
	inchar32_t c = Str__get_at(mdw->line, mdw->read_index);
	if (c == '\t') return ' ';
	return c;
}

#line 60 "inweb/foundation-module/Chapter 4/Tab Stops.w"
int TabbedStr__at_whole_character(tabbed_string_iterator *mdw) {
	inchar32_t c = Str__get_at(mdw->line, mdw->read_index);
	if (c != '\t') return TRUE;
	if (mdw->line_position % mdw->tab_spacing == 0) return TRUE;
	return FALSE;
}

#line 70 "inweb/foundation-module/Chapter 4/Tab Stops.w"
void TabbedStr__advance(tabbed_string_iterator *mdw) {
	mdw->line_position++;
	if (TabbedStr__at_whole_character(mdw)) mdw->read_index++;
}

#line 75 "inweb/foundation-module/Chapter 4/Tab Stops.w"
void TabbedStr__advance_by(tabbed_string_iterator *mdw, int N) {
	if (N < 0) internal_error("There's no going back");
	for (int i=0; i<N; i++) TabbedStr__advance(mdw);
}

#line 84 "inweb/foundation-module/Chapter 4/Tab Stops.w"
int TabbedStr__seek(tabbed_string_iterator *mdw, int pos) {
	mdw->read_index = 0;
	mdw->line_position = 0;
	while (mdw->read_index < Str__len(mdw->line)) {
		if (mdw->line_position == pos) return TRUE;
		TabbedStr__advance(mdw);
	}
	return FALSE;
}

#line 97 "inweb/foundation-module/Chapter 4/Tab Stops.w"
int TabbedStr__eat_space(tabbed_string_iterator *mdw) {
	if (mdw == NULL) internal_error("no mdw");
	if (TabbedStr__get_character(mdw) == ' ') {
		TabbedStr__advance(mdw);
		return TRUE;
	}
	return FALSE;
}

#line 106 "inweb/foundation-module/Chapter 4/Tab Stops.w"
int TabbedStr__eat_spaces(int N, tabbed_string_iterator *mdw) {
	tabbed_string_iterator copy = *mdw;
	for (int i=1; i<=N; i++)
		if (TabbedStr__eat_space(mdw) == FALSE) {
			*mdw = copy;
			return FALSE;
		}
	return TRUE;
}

#line 120 "inweb/foundation-module/Chapter 4/Tab Stops.w"
int TabbedStr__spaces_available(tabbed_string_iterator *mdw) {
	tabbed_string_iterator copy = *mdw;
	int total = 0;
	while (TabbedStr__eat_space(&copy)) total++;
	return total;
}

#line 130 "inweb/foundation-module/Chapter 4/Tab Stops.w"
int TabbedStr__blank_from_here(tabbed_string_iterator *mdw) {
	for (int i=mdw->read_index; i<Str__len(mdw->line); i++) {
		inchar32_t c = Str__get_at(mdw->line, i);
		if ((c != ' ') && (c != '\t')) return FALSE;
	}
	return TRUE;
}

#line 27 "inweb/foundation-module/Chapter 4/Textual Tables.w"
textual_table *TextualTables__new_table(void) {
	textual_table *T = CREATE(textual_table);
	T->rows = NEW_LINKED_LIST(textual_table_row);
	textual_table_row *R = TextualTables__begin_row(T);
	R->positioning = -1;
	return T;
}

#line 39 "inweb/foundation-module/Chapter 4/Textual Tables.w"
text_stream *TextualTables__next_cell(textual_table *T) {
	textual_table_row *R = LAST_IN_LINKED_LIST(textual_table_row, T->rows);
	text_stream *C = Str__new();
	ADD_TO_LINKED_LIST(C, text_stream, R->columns);
	return C;
}

#line 50 "inweb/foundation-module/Chapter 4/Textual Tables.w"
textual_table_row *TextualTables__begin_row(textual_table *T) {
	textual_table_row *R = CREATE(textual_table_row);
	R->positioning = 0;
	R->columns = NEW_LINKED_LIST(text_stream);
	R->index = LinkedLists__len(T->rows);
	ADD_TO_LINKED_LIST(R, textual_table_row, T->rows);
	return R;
}

#line 62 "inweb/foundation-module/Chapter 4/Textual Tables.w"
textual_table_row *TextualTables__begin_footer_row(textual_table *T) {
	textual_table_row *R = TextualTables__begin_row(T);
	R->positioning = 1;
	return R;
}

#line 73 "inweb/foundation-module/Chapter 4/Textual Tables.w"
void TextualTables__tabulate(OUTPUT_STREAM, textual_table *T) {
	TextualTables__tabulate_sorted(OUT, T, -1);
}

#line 80 "inweb/foundation-module/Chapter 4/Textual Tables.w"
void TextualTables__tabulate_sorted(OUTPUT_STREAM, textual_table *T, int on) {
	textual_table_row **rows;
	int width[MAX_TEXTUAL_TABLE_COL_WIDTHS], max_c = 0, N = 0, footer = -1;
	
{
#line 102 "inweb/foundation-module/Chapter 4/Textual Tables.w"
	for (int c=0; c<MAX_TEXTUAL_TABLE_COL_WIDTHS; c++) width[c] = 0;
	textual_table_row *R;
	LOOP_OVER_LINKED_LIST(R, textual_table_row, T->rows) {
		text_stream *C;
		int c = 0;
		LOOP_OVER_LINKED_LIST(C, text_stream, R->columns) {
			if ((c<MAX_TEXTUAL_TABLE_COL_WIDTHS) && (Str__len(C) > width[c]))
				width[c] = Str__len(C);
			c++;
			if (c > max_c) max_c = c;
		}
		N++;
		if (R->positioning == 1) footer = N;
	}

}
#line 83 "inweb/foundation-module/Chapter 4/Textual Tables.w"
;
	
{
#line 118 "inweb/foundation-module/Chapter 4/Textual Tables.w"
	rows = Memory__calloc(N, (int) sizeof(textual_table_row *), ARRAY_SORTING_MREASON);
	int r=0;
	textual_table_row *R;
	LOOP_OVER_LINKED_LIST(R, textual_table_row, T->rows) {
		rows[r++] = R;
		R->sort_column = on;
	}

}
#line 84 "inweb/foundation-module/Chapter 4/Textual Tables.w"
;
	
{
#line 127 "inweb/foundation-module/Chapter 4/Textual Tables.w"
	if ((on >= 0) && (on < max_c) && (N > 1))
		qsort(rows, (size_t) N, sizeof(textual_table_row *), TextualTables__compare_rows);

}
#line 85 "inweb/foundation-module/Chapter 4/Textual Tables.w"
;
	
{
#line 158 "inweb/foundation-module/Chapter 4/Textual Tables.w"
	for (int r=0; r<N; r++) {
		textual_table_row *R = rows[r];
		text_stream *C;
		int c = 0;
		LOOP_OVER_LINKED_LIST(C, text_stream, R->columns) {
			WRITE("%S", C);
			if (c<MAX_TEXTUAL_TABLE_COL_WIDTHS)
				for (int j=Str__len(C); j<width[c]; j++) WRITE(" ");
			c++;
			if (c < max_c) WRITE(" | ");
		}
		WRITE("\n");
		if ((r == 0) || ((footer>0) && (r == N-2))) 
{
#line 176 "inweb/foundation-module/Chapter 4/Textual Tables.w"
	for (int c=0; c<max_c; c++) {
		if (c<MAX_TEXTUAL_TABLE_COL_WIDTHS) {
			for (int j=0; j<width[c]; j++) WRITE("-");
		} else {
			WRITE("-");
		}
		if (c < max_c-1) WRITE(" | ");
	}
	WRITE("\n");

}
#line 170 "inweb/foundation-module/Chapter 4/Textual Tables.w"
;
	}

}
#line 86 "inweb/foundation-module/Chapter 4/Textual Tables.w"
;
	
{
#line 155 "inweb/foundation-module/Chapter 4/Textual Tables.w"
	Memory__I7_free(rows, ARRAY_SORTING_MREASON, N*((int) sizeof(textual_table_row *)));

}
#line 87 "inweb/foundation-module/Chapter 4/Textual Tables.w"
;
}

#line 135 "inweb/foundation-module/Chapter 4/Textual Tables.w"
int TextualTables__compare_rows(const void *ent1, const void *ent2) {
	const textual_table_row *R1 = *((const textual_table_row **) ent1);
	const textual_table_row *R2 = *((const textual_table_row **) ent2);
	int delta = R1->positioning - R2->positioning;
	if (delta != 0) return delta;
	int c = 0;
	text_stream *C, *C1 = NULL, *C2 = NULL;
	LOOP_OVER_LINKED_LIST(C, text_stream, R1->columns)
		if (c++ == R1->sort_column)
			C1 = C;
	c = 0;
	LOOP_OVER_LINKED_LIST(C, text_stream, R2->columns)
		if (c++ == R2->sort_column)
			C2 = C;
	delta = Str__cmp_insensitive(C1, C2);
	if (delta != 0) return delta;
	return R1->index - R2->index;
}

#line 20 "inweb/foundation-module/Chapter 4/Text Files.w"
int TextFiles__exists(filename *F) {
	TEMPORARY_TEXT(pn)
	WRITE_TO(pn, "%f", F);
	scan_directory *D = Directories__open_from(pn);
	DISCARD_TEXT(pn)
	if (D) {
		Directories__close(D);
		return FALSE;
	}
	FILE *HANDLE = Filenames__fopen(F, "rb");
	if (HANDLE == NULL) return FALSE;
	fclose(HANDLE);
	return TRUE;
}

#line 52 "inweb/foundation-module/Chapter 4/Text Files.w"
int TextFiles__get_line_count(text_file_position *tfp) {
	if (tfp == NULL) return 0;
	return tfp->line_count;
}

#line 57 "inweb/foundation-module/Chapter 4/Text Files.w"
filename *TextFiles__get_filename(text_file_position *tfp) {
	if (tfp == NULL) return 0;
	return tfp->text_file_filename;
}

#line 65 "inweb/foundation-module/Chapter 4/Text Files.w"
text_file_position TextFiles__nowhere(void) {
	text_file_position tfp;
	tfp.text_file_filename = NULL;
	tfp.line_count = 0;
	tfp.line_position = 0;
	tfp.skip_terminator = FALSE;
	tfp.actively_scanning = FALSE;
	return tfp;
}

#line 75 "inweb/foundation-module/Chapter 4/Text Files.w"
text_file_position TextFiles__at(filename *F, int line) {
	text_file_position tfp = TextFiles__nowhere();
	tfp.text_file_filename = F;
	tfp.line_count = line;
	return tfp;
}

#line 89 "inweb/foundation-module/Chapter 4/Text Files.w"
int TextFiles__read(filename *F, int escape_oddities, char *message, int serious,
	void (iterator)(text_stream *, text_file_position *, void *),
	text_file_position *start_at, void *state) {
	text_file_position tfp;
	if (escape_oddities) tfp.ufb = TextFiles__create_filtered_ufb(UNICODE_UFBHM);
	else tfp.ufb = TextFiles__create_ufb();
	
{
#line 103 "inweb/foundation-module/Chapter 4/Text Files.w"
	tfp.handle_when_open = Filenames__fopen(F, "rb");
	if (tfp.handle_when_open == NULL) {
		if (message == NULL) return 0;
		if (serious) Errors__fatal_with_file(message, F);
		else { Errors__with_file(message, F); return 0; }
	}

}
#line 95 "inweb/foundation-module/Chapter 4/Text Files.w"
;
	
{
#line 116 "inweb/foundation-module/Chapter 4/Text Files.w"
	if (start_at == NULL) {
		tfp.line_count = 1;
		tfp.line_position = 0;
		tfp.skip_terminator = 'X';
	} else {
		tfp = *start_at;
		if (fseek(tfp.handle_when_open, (long int) (tfp.line_position), SEEK_SET)) {
			if (serious) Errors__fatal_with_file("unable to seek position in file", F);
			Errors__with_file("unable to seek position in file", F);
			return 0;
		}
	}
	tfp.actively_scanning = TRUE;
	tfp.text_file_filename = F;

}
#line 96 "inweb/foundation-module/Chapter 4/Text Files.w"
;
	
{
#line 137 "inweb/foundation-module/Chapter 4/Text Files.w"
	TEMPORARY_TEXT(line)
	int i = 0;
	inchar32_t c = ' ';
	while ((c != CH32EOF) && (tfp.actively_scanning)) {
		c = TextFiles__utf8_fgetc(tfp.handle_when_open, NULL, &tfp.ufb);
		if ((c == CH32EOF) || (c == '\x0a') || (c == '\x0d')) {
			Str__put_at(line, i, 0);
			if ((i > 0) || (c != tfp.skip_terminator)) {
				
{
#line 162 "inweb/foundation-module/Chapter 4/Text Files.w"
	iterator(line, &tfp, state);
	tfp.line_count++;

}
#line 145 "inweb/foundation-module/Chapter 4/Text Files.w"
;
				if (c == '\x0a') tfp.skip_terminator = '\x0d';
				if (c == '\x0d') tfp.skip_terminator = '\x0a';
			} else tfp.skip_terminator = 'X';
			
{
#line 176 "inweb/foundation-module/Chapter 4/Text Files.w"
	tfp.line_position = (int) (ftell(tfp.handle_when_open));
	if (tfp.line_position == -1) {
		if (serious)
			Errors__fatal_with_file("unable to determine position in file", F);
		else
			Errors__with_file("unable to determine position in file", F);
	}

}
#line 149 "inweb/foundation-module/Chapter 4/Text Files.w"
;
			i = 0;
		} else {
			Str__put_at(line, i++, c);
		}
	}
	if ((i > 0) && (tfp.actively_scanning))
		
{
#line 162 "inweb/foundation-module/Chapter 4/Text Files.w"
	iterator(line, &tfp, state);
	tfp.line_count++;

}
#line 156 "inweb/foundation-module/Chapter 4/Text Files.w"
;
	DISCARD_TEXT(line)

}
#line 97 "inweb/foundation-module/Chapter 4/Text Files.w"
;
	fclose(tfp.handle_when_open);
	return tfp.line_count;
}

#line 185 "inweb/foundation-module/Chapter 4/Text Files.w"
void TextFiles__read_line(OUTPUT_STREAM, int escape_oddities, text_file_position *tfp) {
	Str__clear(OUT);
	int i = 0;
	inchar32_t c = ' ';
	while ((c != CH32EOF) && (tfp->actively_scanning)) {
		c = TextFiles__utf8_fgetc(tfp->handle_when_open, NULL, &tfp->ufb);
		if ((c == CH32EOF) || (c == '\x0a') || (c == '\x0d')) {
			Str__put_at(OUT, i, 0);
			if ((i > 0) || (c != tfp->skip_terminator)) {
				if (c == '\x0a') tfp->skip_terminator = '\x0d';
				if (c == '\x0d') tfp->skip_terminator = '\x0a';
			} else tfp->skip_terminator = 'X';
			tfp->line_position = (int) (ftell(tfp->handle_when_open));
			i = 0;
			tfp->line_count++; return;
		}
		Str__put_at(OUT, i++, c);
	}
	if ((i > 0) && (tfp->actively_scanning)) tfp->line_count++;
}

#line 210 "inweb/foundation-module/Chapter 4/Text Files.w"
void TextFiles__lose_interest(text_file_position *tfp) {
	tfp->actively_scanning = FALSE;
}

#line 248 "inweb/foundation-module/Chapter 4/Text Files.w"
unicode_file_buffer TextFiles__create_ufb(void) {
	unicode_file_buffer ufb;
	ufb.ufb_counter = -1;
	ufb.handling_mode = NONE_UFBHM;
	return ufb;
}

#line 255 "inweb/foundation-module/Chapter 4/Text Files.w"
unicode_file_buffer TextFiles__create_filtered_ufb(int mode) {
	unicode_file_buffer ufb = TextFiles__create_ufb();
	ufb.handling_mode = mode;
	return ufb;
}

#line 261 "inweb/foundation-module/Chapter 4/Text Files.w"
inchar32_t TextFiles__utf8_fgetc(FILE *from, const char **or_from, unicode_file_buffer *ufb) {
	int c = EOF, conts, mode = (ufb)?ufb->handling_mode:NONE_UFBHM;
	if ((ufb) && (ufb->ufb_counter >= 0)) {
		if (ufb->unicode_feed_buffer[ufb->ufb_counter] == 0) ufb->ufb_counter = -1;
		else return (inchar32_t) ufb->unicode_feed_buffer[ufb->ufb_counter++];
	}
	if (from) c = fgetc(from); else if (or_from) c = ((unsigned char) *((*or_from)++));
	if (c == EOF) return CH32EOF; 
	if (c<0x80) return (inchar32_t) c; 

	
{
#line 295 "inweb/foundation-module/Chapter 4/Text Files.w"
    if (c<0xC0) return '?'; 
	if (c<0xE0) { c = c & 0x1f; conts = 1; }
	else if (c<0xF0) { c = c & 0xf; conts = 2; }
	else if (c<0xF8) { c = c & 0x7; conts = 3; }
	else if (c<0xFC) { c = c & 0x3; conts = 4; }
	else { c = c & 0x1; conts = 5; }
	while (conts > 0) {
		int d = EOF;
		if (from) d = fgetc(from); else if (or_from) d = ((unsigned char) *((*or_from)++));
		if (d == EOF) return '?'; 
		c = c << 6;
		c = c + (d & 0x3F);
		conts--;
	}

}
#line 271 "inweb/foundation-module/Chapter 4/Text Files.w"
;
	if (c == 0xFEFF) return (inchar32_t) c; 

    if (mode != NONE_UFBHM) 
{
#line 338 "inweb/foundation-module/Chapter 4/Text Files.w"
	if (c == 0x85) return '\x0d'; 
	if (c == 0xa0) return ' '; 
	if (c == 0xd7) return 'x'; 
	if ((c >= 0x2000) && (c <= 0x200a)) return ' '; 
	if ((c >= 0x2010) && (c <= 0x2014)) return '-'; 
	if ((c >= 0x2018) && (c <= 0x2019)) return '\''; 
	if ((c >= 0x201c) && (c <= 0x201d)) return '"'; 
	if ((c >= 0x2028) && (c <= 0x2029)) return '\x0d'; 

}
#line 274 "inweb/foundation-module/Chapter 4/Text Files.w"
;

	if (mode == ZSCII_UFBHM) {
	    
{
#line 320 "inweb/foundation-module/Chapter 4/Text Files.w"
	if ((c == 0xa1) || (c == 0xa3) || (c == 0xbf)) return (inchar32_t) c; 
	if ((c >= 0xc0) && (c <= 0xff)) { 
		if ((c != 0xd0) && (c != 0xf0) && 
		    (c != 0xde) && (c != 0xfe) && 
			(c != 0xf7)) 
			return (inchar32_t) c;
	}

}
#line 277 "inweb/foundation-module/Chapter 4/Text Files.w"
;
		if (ufb) {
			sprintf(ufb->unicode_feed_buffer, "[unicode %d]", c);
			ufb->ufb_counter = 1;
			return '[';
		}
		return '?';
	}
	return (inchar32_t) c;
}

#line 353 "inweb/foundation-module/Chapter 4/Text Files.w"
int TextFiles__write_file_contents(OUTPUT_STREAM, filename *F) {
	return TextFiles__read(F, FALSE, NULL, FALSE,
		&TextFiles__write_file_contents_helper, NULL, OUT);
}

#line 358 "inweb/foundation-module/Chapter 4/Text Files.w"
void TextFiles__write_file_contents_helper(text_stream *text, text_file_position *tfp,
	void *state) {
	text_stream *OUT = (text_stream *) state;
	WRITE("%S\n", text);
}

#line 30 "inweb/foundation-module/Chapter 4/Preprocessor.w"
linked_list *Preprocessor__preprocess(filename *prototype, filename *F, text_stream *header,
	linked_list *special_macros, general_pointer specifics, inchar32_t comment_char,
	int encoding) {
	struct text_stream processed_file;
	struct text_stream *OUT = &processed_file;
	if (F == NULL) OUT = STDOUT;
	else if (STREAM_OPEN_TO_FILE(&processed_file, F, encoding) == FALSE)
		Errors__fatal_with_file("unable to write tangled file", F);
	WRITE("%S", header);

	preprocessor_state PPS;
	
{
#line 84 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	PPS.dest = Str__new();
	PPS.suppress_newline = FALSE;
	PPS.last_line_was_blank = TRUE;
	PPS.defining = NULL;
	PPS.repeat_sp = 0;
	PPS.shadow_sp = 0;
	PPS.global_variables = Preprocessor__new_variable_set(NULL);
	PPS.stack_frame = PPS.global_variables;
	PPS.known_macros = Preprocessor__list_of_reserved_macros(special_macros);
	PPS.specifics = specifics;
	PPS.errors = NEW_LINKED_LIST(preprocessor_error);
	PPS.comment_character = comment_char;

}
#line 41 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;
	TextFiles__read(prototype, FALSE, "can't open prototype file",
		TRUE, Preprocessor__scan_line, NULL, &PPS);
	for (int i=0; i<Str__len(PPS.dest); i++) {
		inchar32_t c = Str__get_at(PPS.dest, i);
		if (c == PROTECTED_OPEN_BRACE_PPCHAR) PUT('{');
		else if (c == PROTECTED_CLOSE_BRACE_PPCHAR) PUT('}');
		else if (c != PROTECTED_BLANK_PPCHAR) PUT(c);
	}
	if (F) STREAM_CLOSE(OUT);
	return PPS.errors;
}

#line 101 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void Preprocessor__set_loop_var_name(preprocessor_loop *loop, text_stream *name) {
	loop->loop_var_name = Str__duplicate(name);
}
void Preprocessor__add_loop_iteration(preprocessor_loop *loop, text_stream *value) {
	ADD_TO_LINKED_LIST(Str__duplicate(value), text_stream, loop->iterations);
}

#line 116 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void Preprocessor__scan_line(text_stream *line, text_file_position *tfp, void *X) {
	preprocessor_state *PPS = (preprocessor_state *) X;
	
{
#line 129 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	LOOP_THROUGH_TEXT(pos, line) {
		inchar32_t c = Str__get(pos);
		if (c == PPS->comment_character) return;
		if (Characters__is_whitespace(c) == FALSE) break;
	}

}
#line 118 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;
	
{
#line 136 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	for (int i = 0; i < Str__len(line); i++) {
		inchar32_t c = Str__get_at(line, i);
		if (c == '\\') {
			inchar32_t d = Str__get_at(line, i+1);
			switch (d) {
				case '{':
					Str__put_at(line, i, PROTECTED_OPEN_BRACE_PPCHAR);
					Str__put_at(line, i+1, PROTECTED_BLANK_PPCHAR);
					break;
				case '}':
					Str__put_at(line, i, PROTECTED_CLOSE_BRACE_PPCHAR);
					Str__put_at(line, i+1, PROTECTED_BLANK_PPCHAR);
					break;
				case '\\':
					Str__put_at(line, i+1, PROTECTED_BLANK_PPCHAR);
					break;
				case 'n':
					Str__put_at(line, i, '\n');
					Str__put_at(line, i+1, PROTECTED_BLANK_PPCHAR);
					break;
				case 't':
					Str__put_at(line, i, '\t');
					Str__put_at(line, i+1, PROTECTED_BLANK_PPCHAR);
					break;
				case ' ': case '\t': case '\n': case '\r': case 0: break;
				default:
					Preprocessor__error(PPS, tfp,
						TL_IS_9);
					break;
			}
		}
	}

}
#line 119 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;
	
{
#line 170 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, line, U" *{define: *(%C+) *} *")) 
{
#line 178 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	if (PPS->defining)
		Preprocessor__error(PPS, tfp, TL_IS_10);
	text_stream *name = mr.exp[0];
	text_stream *parameter_specification = Str__new();
	PPS->defining = Preprocessor__new_internal_macro(PPS, PPS->known_macros, name,
		parameter_specification, Preprocessor__default_expander, tfp);
	Regexp__dispose_of(&mr);
	return;

}
#line 171 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;
	if (Regexp__match(&mr, line, U" *{define: *(%C+) (%c*)} *")) 
{
#line 188 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	if (PPS->defining)
		Preprocessor__error(PPS, tfp, TL_IS_11);
	text_stream *name = mr.exp[0];
	text_stream *parameter_specification = mr.exp[1];
	PPS->defining = Preprocessor__new_internal_macro(PPS, PPS->known_macros, name,
		parameter_specification, Preprocessor__default_expander, tfp);
	Regexp__dispose_of(&mr);
	return;

}
#line 172 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;
	if (Regexp__match(&mr, line, U" *{end-define} *")) 
{
#line 203 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	if (PPS->defining == NULL)
		Preprocessor__error(PPS, tfp, TL_IS_12);
	PPS->defining = NULL;
	Regexp__dispose_of(&mr);
	return;

}
#line 173 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;
	if (PPS->defining) 
{
#line 198 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	Preprocessor__add_line_to_macro(PPS, PPS->defining, line, tfp);
	Regexp__dispose_of(&mr);
	return;

}
#line 174 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;
	Regexp__dispose_of(&mr);

}
#line 120 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;
	Preprocessor__expand(line, tfp, PPS);
	
{
#line 210 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	if (PPS->suppress_newline == FALSE) {
		text_stream *OUT = PPS->dest;
		if (Str__len(line) == 0) {
			if (PPS->last_line_was_blank == FALSE) WRITE("\n");
			PPS->last_line_was_blank = TRUE;
		} else {
			PPS->last_line_was_blank = FALSE;
			WRITE("\n");
		}
	}
	PPS->suppress_newline = FALSE;

}
#line 122 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;
}

#line 232 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void Preprocessor__expand(text_stream *text, text_file_position *tfp, preprocessor_state *PPS) {
	TEMPORARY_TEXT(before_matter)
	TEMPORARY_TEXT(braced_matter)
	TEMPORARY_TEXT(after_matter)
	int bl = 0, after_times = FALSE;
	for (int i = 0; i < Str__len(text); i++) {
		inchar32_t c = Str__get_at(text, i);
		if (after_times) PUT_TO(after_matter, c);
		else if (c == '{') {
			bl++;
			if (bl > 1) PUT_TO(braced_matter, c);
		} else if (c == '}') {
			bl--;
			if (bl == 0) after_times = TRUE;
			else PUT_TO(braced_matter, c);
		} else {
			if (bl < 0) Preprocessor__error(PPS, tfp, TL_IS_13);
			if (bl == 0) PUT_TO(before_matter, c);
			else PUT_TO(braced_matter, c);
		}
	}
	if (bl > 0) Preprocessor__error(PPS, tfp, TL_IS_14);
	if (after_times) {
		
{
#line 269 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	if (Preprocessor__acceptable_variable_name(braced_matter)) {
		
{
#line 333 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	Preprocessor__expand(before_matter, tfp, PPS);
	if (PPS->repeat_sp > 0) {
		WRITE_TO(PPS->dest, "{%S}", braced_matter);
	} else {
		
{
#line 378 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	preprocessor_variable *var =
		Preprocessor__find_variable(braced_matter, PPS->stack_frame);
	if (var) {
		WRITE_TO(PPS->dest, "%S", Preprocessor__read_variable(var));
	} else {
		TEMPORARY_TEXT(erm)
		WRITE_TO(erm, "unknown variable '%S'", braced_matter);
		Preprocessor__error(PPS, tfp, erm);
		DISCARD_TEXT(erm)
	}

}
#line 337 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;
	}
	Preprocessor__expand(after_matter, tfp, PPS);

}
#line 270 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;
	} else {
		text_stream *identifier = braced_matter;
		text_stream *parameter_settings = NULL;
		match_results mr = Regexp__create_mr();
		if (Regexp__match(&mr, identifier, U"(%C+)(: %c*)")) {
			identifier = mr.exp[0];
			parameter_settings = mr.exp[1];
		} else if (Regexp__match(&mr, identifier, U"(%C+) (%c*)")) {
			identifier = mr.exp[0];
			parameter_settings = mr.exp[1];
		}
		
{
#line 300 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	preprocessor_macro *loop_mm;
	LOOP_OVER_LINKED_LIST(loop_mm, preprocessor_macro, PPS->known_macros)
		if (Str__len(loop_mm->loop_name) > 0) {
			if (Str__eq(identifier, loop_mm->loop_name)) {
				if (Str__is_whitespace(after_matter)) {
					if ((loop_mm->span == FALSE) && (loop_mm->begins_loop))
						identifier = loop_mm->identifier;
				} else {
					if ((loop_mm->span) && (loop_mm->begins_loop))
						identifier = loop_mm->identifier;
				}
			}
			TEMPORARY_TEXT(end_name)
			WRITE_TO(end_name, "end-%S", loop_mm->loop_name);
			if (Str__eq(identifier, end_name)) {
				if ((PPS->repeat_sp > 0) &&
					(PPS->repeat_data[PPS->repeat_sp-1].repeat_is_block)) {
					if ((loop_mm->span == FALSE) && (loop_mm->ends_loop))
						identifier = loop_mm->identifier;
				} else {
					if ((loop_mm->span) && (loop_mm->ends_loop))
						identifier = loop_mm->identifier;
				}
			}
			DISCARD_TEXT(end_name)
		}

}
#line 282 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;

		preprocessor_macro *mm = Preprocessor__find_macro(PPS->known_macros, identifier);
		if (mm == NULL) {
			TEMPORARY_TEXT(erm)
			WRITE_TO(erm, "unknown macro '%S'", identifier);
			Preprocessor__error(PPS, tfp, erm);
			DISCARD_TEXT(erm)
		} else {
			
{
#line 349 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	if (mm->suppress_whitespace_when_expanding) {
		while (Characters__is_whitespace(Str__get_last_char(before_matter)))
			Str__delete_last_character(before_matter);
		while (Characters__is_whitespace(Str__get_first_char(after_matter)))
			Str__delete_first_character(after_matter);
	}
	Preprocessor__expand(before_matter, tfp, PPS);
	int divert_if_repeating = TRUE;
	if ((mm) && (mm->begins_loop)) {
		PPS->shadow_sp++;
	}
	if ((mm) && (mm->ends_loop)) {
		PPS->shadow_sp--;
		if (PPS->shadow_sp == 0) divert_if_repeating = FALSE;
	}

	if ((divert_if_repeating) && (PPS->repeat_sp > 0)) {
		WRITE_TO(PPS->dest, "{%S}", braced_matter);
	} else {
		
{
#line 393 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	text_stream *parameter_values[MAX_PP_MACRO_PARAMETERS];
	for (int i=0; i<MAX_PP_MACRO_PARAMETERS; i++) parameter_values[i] = NULL;
	
{
#line 408 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	match_results mr = Regexp__create_mr();
	while (Regexp__match(&mr, parameter_settings, U" *(%C*): *(%c*)")) {
		text_stream *setting = mr.exp[0];
		text_stream *value = mr.exp[1];
		text_stream *remainder = NULL;
		match_results mr3 = Regexp__create_mr();
		if (Regexp__match(&mr3, value, U"(%c+?) *(%C+:[^/]%c*)")) {
			value = mr3.exp[0];
			remainder = mr3.exp[1];
		}
		int found = FALSE;
		for (int i=0; i<mm->no_parameters; i++)
			if (Str__eq(setting, mm->parameters[i]->name)) {
				found = TRUE;
				parameter_values[i] = Str__new();
				text_stream *saved = PPS->dest;
				PPS->dest = parameter_values[i];
				Preprocessor__expand(value, tfp, PPS);
				PPS->dest = saved;
			}
		if (found == FALSE) {
			TEMPORARY_TEXT(erm)
			WRITE_TO(erm, "unknown parameter '%S:' of '%S'", setting, mm->identifier);
			Preprocessor__error(PPS, tfp, erm);
			DISCARD_TEXT(erm)
		}
		Str__clear(parameter_settings);
		Str__copy(parameter_settings, remainder);
		Regexp__dispose_of(&mr3);
	}
	Regexp__dispose_of(&mr);
	if (Str__is_whitespace(parameter_settings) == FALSE)
		Preprocessor__error(PPS, tfp, TL_IS_15);

}
#line 395 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;
	
{
#line 443 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	for (int i=0; i<mm->no_parameters; i++)
		if (parameter_values[i] == NULL)
			if (mm->parameters[i]->optional == FALSE) {
				TEMPORARY_TEXT(erm)
				WRITE_TO(erm, "compulsory parameter '%S:' of '%S' not given",
					mm->parameters[i]->name, mm->identifier);
				Preprocessor__error(PPS, tfp, erm);
				DISCARD_TEXT(erm)
			}

}
#line 396 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;

	preprocessor_loop *loop = NULL;
	if (mm->begins_loop) 
{
#line 458 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	if (PPS->repeat_sp >= MAX_PREPROCESSOR_LOOP_DEPTH) {
		Preprocessor__error(PPS, tfp, TL_IS_16);
	} else {
		loop = &(PPS->repeat_data[PPS->repeat_sp++]);
		PPS->shadow_sp = 1;
		Preprocessor__set_loop_var_name(loop, TL_IS_17);
		loop->iterations = NEW_LINKED_LIST(text_stream);
		loop->repeat_is_block = TRUE;
		if (mm->span) loop->repeat_is_block = FALSE;
		loop->repeat_saved_dest = PPS->dest;
		PPS->dest = Str__new();
	}

}
#line 399 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;

	(*(mm->expander))(mm, PPS, parameter_values, loop, tfp);

}
#line 368 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;
		if (mm->suppress_newline_after_expanding) PPS->suppress_newline = TRUE;
	}
	Preprocessor__expand(after_matter, tfp, PPS);

}
#line 291 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;
		}
		Regexp__dispose_of(&mr);
	}

}
#line 255 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;
	} else {
		WRITE_TO(PPS->dest, "%S", text);
	}
	DISCARD_TEXT(before_matter)
	DISCARD_TEXT(braced_matter)
	DISCARD_TEXT(after_matter)
}

#line 479 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void Preprocessor__error(preprocessor_state *PPS, text_file_position *tfp, text_stream *text) {
	if (PPS) {
		preprocessor_error *err = CREATE(preprocessor_error);
		err->message = Str__duplicate(text);
		err->at = *tfp;
		ADD_TO_LINKED_LIST(err, preprocessor_error, PPS->errors);
	} else {
		Errors__in_text_file_S(text, tfp);
	}
}

#line 494 "inweb/foundation-module/Chapter 4/Preprocessor.w"
int Preprocessor__acceptable_variable_name(text_stream *name) {
	LOOP_THROUGH_TEXT(pos, name) {
		inchar32_t c = Str__get(pos);
		if ((c >= '0') && (c <= '9')) continue;
		if ((c >= 'A') && (c <= 'Z')) continue;
		if (c == '_') continue;
		return FALSE;
	}
	return TRUE;
}

#line 513 "inweb/foundation-module/Chapter 4/Preprocessor.w"
text_stream *Preprocessor__read_variable(preprocessor_variable *var) {
	if (var == NULL) internal_error("no such pp variable");
	return var->value;
}
void Preprocessor__write_variable(preprocessor_variable *var, text_stream *val) {
	if (var == NULL) internal_error("no such pp variable");
	var->value = Str__duplicate(val);
}

#line 532 "inweb/foundation-module/Chapter 4/Preprocessor.w"
preprocessor_variable_set *Preprocessor__new_variable_set(preprocessor_variable_set *outer) {
	preprocessor_variable_set *set = CREATE(preprocessor_variable_set);
	set->variables = NEW_LINKED_LIST(preprocessor_variable);
	set->outer = outer;
	return set;
}

#line 539 "inweb/foundation-module/Chapter 4/Preprocessor.w"
preprocessor_variable *Preprocessor__find_variable_in_one(text_stream *name,
	preprocessor_variable_set *set) {
	if (set == NULL) return NULL;
	preprocessor_variable *var;
	LOOP_OVER_LINKED_LIST(var, preprocessor_variable, set->variables)
		if (Str__eq(name, var->name))
			return var;
	return NULL;
}

#line 549 "inweb/foundation-module/Chapter 4/Preprocessor.w"
preprocessor_variable *Preprocessor__find_variable(text_stream *name,
	preprocessor_variable_set *set) {
	while (set) {
		preprocessor_variable *var = Preprocessor__find_variable_in_one(name, set);
		if (var) return var;
		set = set->outer;
	}
	return NULL;
}

#line 563 "inweb/foundation-module/Chapter 4/Preprocessor.w"
preprocessor_variable *Preprocessor__ensure_variable(text_stream *name,
	preprocessor_variable_set *in_set) {
	if (in_set == NULL) internal_error("variable without set");
	preprocessor_variable *var = Preprocessor__find_variable_in_one(name, in_set);
	if (var == NULL) {
		var = CREATE(preprocessor_variable);
		var->name = Str__duplicate(name);
		Preprocessor__write_variable(var, TL_IS_18);
		ADD_TO_LINKED_LIST(var, preprocessor_variable, in_set->variables);
	}
	return var;
}

#line 638 "inweb/foundation-module/Chapter 4/Preprocessor.w"
preprocessor_macro *Preprocessor__new_macro(linked_list *L, text_stream *name,
	text_stream *parameter_specification,
	void (*expander)(preprocessor_macro *, preprocessor_state *, text_stream **, preprocessor_loop *, text_file_position *),
	text_file_position *tfp) {
	return Preprocessor__new_internal_macro(NULL, L, name, parameter_specification,
		expander, tfp);
}

#line 646 "inweb/foundation-module/Chapter 4/Preprocessor.w"
preprocessor_macro *Preprocessor__new_internal_macro(preprocessor_state *PPS,
	linked_list *L, text_stream *name, text_stream *parameter_specification,
	void (*expander)(preprocessor_macro *, preprocessor_state *, text_stream **, preprocessor_loop *, text_file_position *),
	text_file_position *tfp) {
	if (Preprocessor__find_macro(L, name))
		Preprocessor__error(PPS, tfp, TL_IS_19);
	preprocessor_macro *new_macro = CREATE(preprocessor_macro);
	
{
#line 660 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	new_macro->identifier = Str__duplicate(name);
	new_macro->no_parameters = 0;

	new_macro->no_lines = 0;
	new_macro->expander = expander;
	new_macro->begins_loop = FALSE;
	new_macro->ends_loop = FALSE;
	new_macro->loop_name = NULL;
	new_macro->span = FALSE;

	new_macro->suppress_newline_after_expanding = TRUE;
	new_macro->suppress_whitespace_when_expanding = TRUE;

}
#line 653 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;
	
{
#line 674 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	text_stream *spec = Str__duplicate(parameter_specification);
	match_results mr = Regexp__create_mr();
	while (Regexp__match(&mr, spec, U" *(%C*): *(%C+) *(%c*)")) {
		text_stream *par_name = mr.exp[0];
		text_stream *token_name = mr.exp[1];
		Str__clear(spec);
		Str__copy(spec, mr.exp[2]);
		if (new_macro->no_parameters >= MAX_PP_MACRO_PARAMETERS) {
			Preprocessor__error(PPS, tfp, TL_IS_20);
		} else {
			
{
#line 692 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	preprocessor_macro_parameter *new_parameter = CREATE(preprocessor_macro_parameter);
	new_parameter->name = Str__duplicate(par_name);
	new_parameter->definition_token = Str__duplicate(token_name);
	new_parameter->optional = FALSE;
	if (Str__get_first_char(new_parameter->name) == '?') {
		new_parameter->optional = TRUE;
		Str__delete_first_character(new_parameter->name);
	}
	new_macro->parameters[new_macro->no_parameters++] = new_parameter;

}
#line 684 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;
		}
	}
	Regexp__dispose_of(&mr);
	if (Str__is_whitespace(spec) == FALSE)
		Preprocessor__error(PPS, tfp, TL_IS_21);

}
#line 654 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;
	ADD_TO_LINKED_LIST(new_macro, preprocessor_macro, L);
	return new_macro;
}

#line 706 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void Preprocessor__add_line_to_macro(preprocessor_state *PPS, preprocessor_macro *mm,
	text_stream *line, text_file_position *tfp) {
	if (mm->no_lines >= MAX_PP_MACRO_LINES) {
		Preprocessor__error(PPS, tfp, TL_IS_22);
	} else {
		mm->lines[mm->no_lines++] = Str__duplicate(line);
	}
}

#line 724 "inweb/foundation-module/Chapter 4/Preprocessor.w"
linked_list *Preprocessor__list_of_reserved_macros(linked_list *special_macros) {
	linked_list *L = NEW_LINKED_LIST(preprocessor_macro);
	Preprocessor__new_loop_macro(L, TL_IS_23, TL_IS_24,
		Preprocessor__repeat_expander, NULL);
	Preprocessor__new_macro(L, TL_IS_25, TL_IS_26,
		Preprocessor__set_expander, NULL);

	preprocessor_macro *mm;
	LOOP_OVER_LINKED_LIST(mm, preprocessor_macro, special_macros)
		ADD_TO_LINKED_LIST(mm, preprocessor_macro, L);
	return L;
}

#line 737 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void Preprocessor__do_not_suppress_whitespace(preprocessor_macro *mm) {
	mm->suppress_newline_after_expanding = FALSE;
	mm->suppress_whitespace_when_expanding = FALSE;
}

#line 742 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void Preprocessor__new_loop_macro(linked_list *L, text_stream *name,
	text_stream *parameter_specification,
	void (*expander)(preprocessor_macro *, preprocessor_state *, text_stream **, preprocessor_loop *, text_file_position *),
	text_file_position *tfp) {
	TEMPORARY_TEXT(subname)

	WRITE_TO(subname, "%S-block", name);
	preprocessor_macro *mm = Preprocessor__new_macro(L, subname, parameter_specification, expander, tfp);
	mm->begins_loop = TRUE;
	mm->loop_name = Str__duplicate(name);

	Str__clear(subname);
	WRITE_TO(subname, "end-%S-block", name);
	mm = Preprocessor__new_macro(L, subname, NULL, Preprocessor__end_loop_expander, tfp);
	mm->ends_loop = TRUE;
	mm->loop_name = Str__duplicate(name);

	Str__clear(subname);
	WRITE_TO(subname, "%S-span", name);
	mm = Preprocessor__new_macro(L, subname, parameter_specification, expander, tfp);
	mm->begins_loop = TRUE;
	mm->loop_name = Str__duplicate(name);
	mm->span = TRUE;
	Preprocessor__do_not_suppress_whitespace(mm);

	Str__clear(subname);
	WRITE_TO(subname, "end-%S-span", name);
	mm = Preprocessor__new_macro(L, subname, NULL, Preprocessor__end_loop_expander, tfp);
	mm->ends_loop = TRUE;
	mm->loop_name = Str__duplicate(name);
	mm->span = TRUE;
	Preprocessor__do_not_suppress_whitespace(mm);

	DISCARD_TEXT(subname)
}

#line 781 "inweb/foundation-module/Chapter 4/Preprocessor.w"
preprocessor_macro *Preprocessor__find_macro(linked_list *L, text_stream *name) {
	preprocessor_macro *mm;
	LOOP_OVER_LINKED_LIST(mm, preprocessor_macro, L)
		if (Str__eq(mm->identifier, name))
			return mm;
	return NULL;
}

#line 796 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void Preprocessor__default_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	PPS->stack_frame = Preprocessor__new_variable_set(PPS->stack_frame);
	for (int i=0; i<mm->no_parameters; i++) {
		preprocessor_variable *var =
			Preprocessor__ensure_variable(mm->parameters[i]->definition_token, PPS->stack_frame);
		Preprocessor__write_variable(var, parameter_values[i]);
	}
	for (int i=0; i<mm->no_lines; i++)
		Preprocessor__scan_line(mm->lines[i], tfp, (void *) PPS);
	PPS->stack_frame = PPS->stack_frame->outer;
}

#line 813 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void Preprocessor__set_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	text_stream *name = parameter_values[0];
	text_stream *value = parameter_values[1];

	if (Preprocessor__acceptable_variable_name(name) == FALSE)
		Preprocessor__error(PPS, tfp, TL_IS_27);

	preprocessor_variable *var = Preprocessor__ensure_variable(name, PPS->stack_frame);
	Preprocessor__write_variable(var, value);
}

#line 828 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void Preprocessor__repeat_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	text_stream *with = parameter_values[0];
	text_stream *in = parameter_values[1];
	Preprocessor__set_loop_var_name(loop, with);
	match_results mr = Regexp__create_mr();
	while (Regexp__match(&mr, in, U"(%c*?),(%c*)")) {
		text_stream *value = mr.exp[0];
		Str__trim_white_space(value);
		Preprocessor__add_loop_iteration(loop, value);
		Str__clear(in);
		Str__copy(in, mr.exp[1]);
	}
	Regexp__dispose_of(&mr);
	text_stream *value = in;
	Str__trim_white_space(value);
	Preprocessor__add_loop_iteration(loop, value);
}

#line 857 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void Preprocessor__end_loop_expander(preprocessor_macro *mm, preprocessor_state *PPS,
	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) {
	PPS->shadow_sp = 0;
	if (PPS->repeat_sp == 0) Preprocessor__error(PPS, tfp, TL_IS_28);
	else {
		preprocessor_loop *loop = &(PPS->repeat_data[--(PPS->repeat_sp)]);
		text_stream *matter = PPS->dest;
		PPS->dest = loop->repeat_saved_dest;
		PPS->stack_frame = Preprocessor__new_variable_set(PPS->stack_frame);
		preprocessor_variable *loop_var =
			Preprocessor__ensure_variable(loop->loop_var_name, PPS->stack_frame);
		text_stream *value;
		LOOP_OVER_LINKED_LIST(value, text_stream, loop->iterations)
			
{
#line 876 "inweb/foundation-module/Chapter 4/Preprocessor.w"
	Preprocessor__write_variable(loop_var, value);
	if (mm->span) {
		Preprocessor__expand(matter, tfp, PPS);
	} else {
		TEMPORARY_TEXT(line)
		LOOP_THROUGH_TEXT(pos, matter) {
			if (Str__get(pos) == '\n') {
				Preprocessor__scan_line(line, tfp, (void *) PPS);
				Str__clear(line);
			} else {
				PUT_TO(line, Str__get(pos));
			}
		}
		DISCARD_TEXT(line)
	}

}
#line 870 "inweb/foundation-module/Chapter 4/Preprocessor.w"
;
		PPS->stack_frame = PPS->stack_frame->outer;
	}
}

#line 77 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
inchar32_t *Tries__search(match_trie *T, text_stream *p, inchar32_t *add_outcome) {
	if (T == NULL) internal_error("no trie to search");

	int start, endpoint, delta;
	
{
#line 140 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
	start = 0; endpoint = Str__len(p); delta = 1;
	if (T->match_character == TRIE_END) { start = Str__len(p)-1; endpoint = -1; delta = -1; }

}
#line 81 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
;

	match_trie *prev = NULL, *pos = T;
	
{
#line 217 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
	if (pos == NULL) internal_error("trie invariant broken");
	prev = pos; pos = prev->on_success;

}
#line 84 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
;

	int rewind_sp = 0;
	int rewind_points[MAX_TRIE_REWIND];
	match_trie *rewind_positions[MAX_TRIE_REWIND];
	match_trie *rewind_prev_positions[MAX_TRIE_REWIND];

	for (int i = start; i != endpoint+delta; i += delta) {
		inchar32_t group[MAX_TRIE_GROUP_SIZE+1];
		int g = 0; 
		inchar32_t c = (i<0)?0:(Str__get_at(p, i)); 
		if ((c >= 0x20) && (c <= 0x7f)) c = Characters__tolower(c); 
		if (c == 0x20) { c = 0; i = endpoint - delta; } 
		if (add_outcome) {
			inchar32_t pairc = 0;
			if (c == '<') pairc = '>';
			if (c == '>') pairc = '<';
			if (pairc) {
				int j;
				for (j = i+delta; j != endpoint; j += delta) {
					inchar32_t ch = (j<0)?0:(Str__get_at(p, j));
					if (ch == pairc) break;
					if (g > MAX_TRIE_GROUP_SIZE) { g = 0; break; }
					group[g++] = ch;
				}
				group[g] = 0;
				if (g > 0) i = j;
			}
		}
		if (c == '*') endpoint -= delta;

		RewindHere:
		
{
#line 153 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
	int ambig = 0, unambig = 0;
	match_trie *point;
	for (point = pos; point; point = point->next)
		if (Tries__is_ambiguous(point)) ambig++;
		else unambig++;

	FauxWhileLoop:
	if (pos) {
		if ((add_outcome == NULL) || (Tries__is_ambiguous(pos) == FALSE))
			if (Tries__matches(pos, c)) {
				if (pos->match_character == TRIE_ANYTHING) break;
				if ((add_outcome == NULL) && (ambig > 0) && (ambig+unambig > 1)
					&& (rewind_sp < MAX_TRIE_REWIND)) {
					rewind_points[rewind_sp] = i;
					rewind_positions[rewind_sp] = pos->next;
					rewind_prev_positions[rewind_sp] = prev;
					rewind_sp++;
				}
				
{
#line 217 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
	if (pos == NULL) internal_error("trie invariant broken");
	prev = pos; pos = prev->on_success;

}
#line 171 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
;
				continue;
			}
		pos = pos->next;
		goto FauxWhileLoop;
	}

}
#line 116 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
;
		if (add_outcome == NULL) {
			if (rewind_sp > 0) {
				i = rewind_points[rewind_sp-1];
				pos = rewind_positions[rewind_sp-1];
				prev = rewind_prev_positions[rewind_sp-1];
				rewind_sp--;
				goto RewindHere;
			}
			return NULL; 
		}
		
{
#line 179 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
	match_trie *new_pos = NULL;
	if (g > 0) {
		int nt = TRIE_ANY_GROUP;
		inchar32_t *from = group;
		if (group[0] == '!') { from++; nt = TRIE_NOT_GROUP; }
		if (group[(int) Wide__len(group)-1] == '!') {
			group[(int) Wide__len(group)-1] = 0; nt = TRIE_NOT_GROUP;
		}
		new_pos = Tries__new(nt);
		Wide__copy(new_pos->group_characters, from);
	} else if (c == '*') new_pos = Tries__new(TRIE_ANYTHING);
	else new_pos = Tries__new((int)c);

	if (prev->on_success == NULL) prev->on_success = new_pos;
	else {
		match_trie *ppoint = NULL, *point;
		for (point = prev->on_success; point; ppoint = point, point = point->next) {
			if (new_pos->match_character < point->match_character) {
				if (ppoint == NULL) {
					new_pos->next = prev->on_success;
					prev->on_success = new_pos;
				} else {
					ppoint->next = new_pos;
					new_pos->next = point;
				}
				break;
			}
			if (point->next == NULL) {
				point->next = new_pos;
				break;
			}
		}
	}

	pos = new_pos;
	
{
#line 217 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
	if (pos == NULL) internal_error("trie invariant broken");
	prev = pos; pos = prev->on_success;

}
#line 214 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
; continue;

}
#line 127 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
;
	}
	if ((pos) && (pos->match_character == TRIE_ANYTHING)) 
{
#line 217 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
	if (pos == NULL) internal_error("trie invariant broken");
	prev = pos; pos = prev->on_success;

}
#line 129 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
;
	if ((pos) && (pos->match_outcome)) return pos->match_outcome; 
	if (add_outcome == NULL) return NULL; 

	if (pos == NULL)
		
{
#line 225 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
	prev->on_success = Tries__new(TRIE_STOP);
	prev->on_success->match_outcome = add_outcome;
	return add_outcome;

}
#line 134 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"

	else
		
{
#line 230 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
	prev->on_success = Tries__new(TRIE_STOP);
	prev->on_success->match_outcome = add_outcome;
	return add_outcome;

}
#line 136 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
;
}

#line 237 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
int Tries__matches(match_trie *pos, inchar32_t c) {
	if (pos->match_character == TRIE_ANYTHING) return TRUE;
	if (pos->match_character == TRIE_ANY_GROUP) {
		int k;
		for (k = 0; pos->group_characters[k]; k++)
			if (c == pos->group_characters[k])
				return TRUE;
		return FALSE;
	}
	if (pos->match_character == TRIE_NOT_GROUP) {
		int k;
		for (k = 0; pos->group_characters[k]; k++)
			if (c == pos->group_characters[k])
				return FALSE;
		return TRUE;
	}
	if (pos->match_character == (int)c) return TRUE;
	return FALSE;
}

#line 257 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
int Tries__is_ambiguous(match_trie *pos) {
	if (pos->match_character == TRIE_ANYTHING) return TRUE;
	if (pos->match_character == TRIE_ANY_GROUP) return TRUE;
	if (pos->match_character == TRIE_NOT_GROUP) return TRUE;
	return FALSE;
}

#line 267 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
match_trie *Tries__new(int mc) {
	match_trie *T = CREATE(match_trie);
	T->match_character = mc;
	T->match_outcome = NULL;
	T->on_success = NULL;
	T->next = NULL;
	return T;
}

#line 293 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
match_avinue *Tries__new_avinue(int from_start) {
	match_avinue *A = CREATE(match_avinue);
	A->next = NULL;
	A->the_trie = Tries__new(from_start);
	return A;
}

#line 300 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
void Tries__add_to_avinue(match_avinue *mt, text_stream *from, inchar32_t *to) {
	if ((mt == NULL) || (mt->the_trie == NULL)) internal_error("null trie");
	Tries__search(mt->the_trie, from, to);
}

#line 309 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
match_avinue *Tries__duplicate_avinue(match_avinue *A) {
	match_avinue *F = NULL, *FL = NULL;
	while (A) {
		match_avinue *FN = CREATE(match_avinue);
		FN->next = NULL;
		FN->the_trie = A->the_trie;
		A = A->next;
		if (FL) FL->next = FN;
		if (F == NULL) F = FN;
		FL = FN;
	}
	return F;
}

#line 327 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
inchar32_t *Tries__search_avinue(match_avinue *T, text_stream *p) {
	inchar32_t *result = NULL;
	while ((T) && (result == NULL)) {
		result = Tries__search(T->the_trie, p, NULL);
		T = T->next;
	}
	return result;
}

#line 339 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
void Tries__log_avinue(OUTPUT_STREAM, void *vA) {
	match_avinue *A = (match_avinue *) vA;
	WRITE("Avinue:\n"); INDENT;
	int n = 1;
	while (A) {
		WRITE("Trie %d:\n", n++); INDENT;
		Tries__log(OUT, A->the_trie);
		OUTDENT;
		A = A->next;
	}
	OUTDENT;
}

#line 352 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
void Tries__log(OUTPUT_STREAM, match_trie *T) {
	for (; T; T = T->next) {
		switch (T->match_character) {
			case TRIE_START: WRITE("Start"); break;
			case TRIE_END: WRITE("End"); break;
			case TRIE_ANYTHING: WRITE("Anything"); break;
			case TRIE_ANY_GROUP: WRITE("Group <%w>", T->group_characters); break;
			case TRIE_NOT_GROUP: WRITE("Negated group <%w>", T->group_characters); break;
			case TRIE_STOP: WRITE("Stop"); break;
			case 0: WRITE("00"); break;
			default: WRITE("%c", T->match_character); break;
		}
		if (T->match_outcome) WRITE(" --> %s", T->match_outcome);
		WRITE("\n");
		if (T->on_success) {
			INDENT; Tries__log(OUT, T->on_success); OUTDENT;
		}
	}
}

#line 28 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
finite_state_machine *FSM__new_machine(fsm_state *start) {
	if (start == NULL) internal_error("no state for fsm");
	finite_state_machine *fsm = CREATE(finite_state_machine);
	fsm->start_at = start;
	fsm->current_state = start;
	fsm->cycles_at_current_state = 0;
	fsm->states = NEW_LINKED_LIST(fsm_state);
	fsm->last_parameter = NULL_GENERAL_POINTER;
	FSM__attach(start, fsm);
	return fsm;
}

#line 71 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
fsm_state *FSM__new_state(text_stream *memo) {
	fsm_state *state = CREATE(fsm_state);
	state->mnemonic = Str__duplicate(memo);
	state->owner = NULL;
	state->formed_from = NULL;
	state->exits = FSM__new_transitions(state);
	state->entries = FSM__new_transitions(state);
	state->no_states_formed_from_this = 0;
	return state;
}

#line 82 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
fsm_state *FSM__new_state_from(fsm_state *existing) {
	if (existing == NULL) internal_error("no existing state");
	fsm_state *state = FSM__new_state(NULL);
	state->formed_from = existing;
	state->mnemonic = Str__new();
	WRITE_TO(state->mnemonic, "%S-x%d",
		existing->mnemonic, ++(existing->no_states_formed_from_this));
	return state;
}

#line 96 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
fsm_state *FSM__last_nonintermediate_state(finite_state_machine *fsm) {
	fsm_state *state = fsm->current_state;
	while (state->formed_from) state = state->formed_from;
	return state;
}

#line 108 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void FSM__attach(fsm_state *state, finite_state_machine *fsm) {
	if (state->owner == NULL) {
		state->owner = fsm;
		ADD_TO_LINKED_LIST(state, fsm_state, fsm->states);
	} else if (state->owner != fsm) {
		internal_error("state in multiple machines");
	}
}

#line 132 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
fsm_transitions FSM__new_transitions(fsm_state *state) {
	fsm_transitions bank;
	bank.count = 0;
	bank.first_trans = NULL;
	return bank;
}

#line 162 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void FSM__add_primitive(fsm_state *from, fsm_transitions *bank, inchar32_t c,
	fsm_state *to, int event, int first_cycle_only, general_pointer parameter, int len) {
	
{
#line 184 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
	if (to == NULL) internal_error("no state for transition");
	if (from == NULL) internal_error("no state for transition");
	if (from->owner) FSM__attach(to, from->owner);
	else if (to->owner) FSM__attach(from, to->owner);
	else internal_error("transition from loose state");

}
#line 164 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
;
	
{
#line 191 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
	for (fsm_transition *trans = bank->first_trans; trans; trans = trans->next_trans) {
		if ((trans->on == c) && (trans->first == first_cycle_only)) {
			trans->event = event;
			trans->to = to;
			trans->parameter = parameter;
			return;
		}
	}

}
#line 165 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
;

	fsm_transition *nt = CREATE(fsm_transition);
	nt->on = c;
	nt->to = to;
	nt->event = event;
	nt->length = len;
	nt->first = first_cycle_only;
	nt->parameter = parameter;
	nt->next_trans = NULL;

	
{
#line 206 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
	fsm_transition *prev_trans = NULL;
		for (fsm_transition *trans = bank->first_trans; trans; prev_trans = trans, trans = trans->next_trans)
			if ((trans->on == 0) && (trans->first <= first_cycle_only)) {
				nt->next_trans = trans;
				break;
			}
	if (prev_trans == NULL) bank->first_trans = nt;
	else prev_trans->next_trans = nt;

}
#line 176 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
;
	bank->count++;
}

#line 219 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
fsm_state *FSM__find_next(fsm_state *from, inchar32_t c, int first_cycle_only) {
	fsm_transitions *bank = &(from->exits);
	for (fsm_transition *trans = bank->first_trans; trans; trans = trans->next_trans) {
		if (first_cycle_only == trans->first) {
			inchar32_t test_c = trans->on;
			if (test_c == c) return trans->to;
			if (test_c == 0) return NULL;
		}
	}
	return NULL;
}

#line 236 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void FSM__add_transition(fsm_state *from, inchar32_t c, fsm_state *to) {
	FSM__add_primitive(from, &(from->exits), c, to, NO_FSMEVENT, FALSE, NULL_GENERAL_POINTER, 0);
}

#line 240 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void FSM__add_entry_transition(fsm_state *from, inchar32_t c, fsm_state *to) {
	FSM__add_primitive(from, &(from->entries), c, to, NO_FSMEVENT, FALSE, NULL_GENERAL_POINTER, 0);
}

#line 244 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void FSM__add_entry_transition_with_event(fsm_state *from, inchar32_t c, fsm_state *to, int event) {
	FSM__add_primitive(from, &(from->entries), c, to, event, FALSE, NULL_GENERAL_POINTER, 0);
}

#line 248 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void FSM__add_transition_with_event(fsm_state *from, inchar32_t c, fsm_state *to, int event) {
	FSM__add_primitive(from, &(from->exits), c, to, event, FALSE, NULL_GENERAL_POINTER, 0);
}

#line 252 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void FSM__add_general_transition(fsm_state *from, inchar32_t c, fsm_state *to,
	int event, int first_cycle_only, general_pointer par, int len) {
	FSM__add_primitive(from, &(from->exits), c, to, event, first_cycle_only, par, len);
}

#line 263 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void FSM__add_transition_spelling_out(fsm_state *from, text_stream *text, fsm_state *to) {
	FSM__add_transition_spelling_out_with_events(from, text, to, NO_FSMEVENT, NO_FSMEVENT);
}

#line 267 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void FSM__add_transition_spelling_out_with_events(fsm_state *from, text_stream *text,
	fsm_state *to, int fallback_event, int event) {
	FSM__add_transition_spelling_out_with_events_and_parameter(from, text, to, fallback_event, event, NULL_GENERAL_POINTER);
}

#line 272 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void FSM__add_transition_spelling_out_with_events_and_parameter(fsm_state *from, text_stream *text,
	fsm_state *to, int fallback_event, int event, general_pointer parameter) {
	fsm_state *at = from;
	for (int i=0; i<Str__len(text); i++) {
		int first_cycle_only = (i==0)?FALSE:TRUE;
		fsm_state *next = to;
		if (i+1 < Str__len(text)) {
			next = FSM__find_next(at, Str__get_at(text, i), first_cycle_only);
			if (next == NULL) {
				next = FSM__new_state_from(from);
				FSM__add_general_transition(next, 0, from, fallback_event,
					first_cycle_only, NULL_GENERAL_POINTER, 0);
			}
			FSM__add_general_transition(at, Str__get_at(text, i), next, NO_FSMEVENT,
				first_cycle_only, NULL_GENERAL_POINTER, 0);
		} else {
			FSM__add_general_transition(at, Str__get_at(text, i), next, event,
				first_cycle_only, parameter, Str__len(text));
		}
		at = next;
	}
}

#line 300 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void FSM__reset_machine(finite_state_machine *fsm) {
	fsm->current_state = fsm->start_at;
	fsm->cycles_at_current_state = 0;
}

#line 308 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
int FSM__cycle_machine(finite_state_machine *fsm, inchar32_t c, int *len) {
	Repeat: ;
	
	fsm_transitions *bank = &(fsm->current_state->exits);
	for (fsm_transition *trans = bank->first_trans; trans; trans = trans->next_trans) {
		inchar32_t test_c = trans->on;
		if ((test_c == 0) || (test_c == c))
			if ((fsm->cycles_at_current_state == 0) || (trans->first == FALSE))
				
{
#line 323 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
	int event = trans->event;
	int length = trans->length;
	fsm_state *new_state = trans->to;
	if (new_state == fsm->current_state) {
		fsm->cycles_at_current_state++;
	} else {
		fsm->current_state = new_state;
		fsm->cycles_at_current_state = 0;

		
{
#line 351 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
	bank = &(new_state->entries);
	for (fsm_transition *trans = bank->first_trans; trans; trans = trans->next_trans) {
		inchar32_t test_c = trans->on;
		if ((test_c == 0) || (test_c == c)) {
			fsm_state *new_state = trans->to;
			if (new_state != fsm->current_state) {
				fsm->current_state = new_state;
				fsm->cycles_at_current_state = 0;
			}
			int latest_event = trans->event;
			if (latest_event != NO_FSMEVENT) event = latest_event;
			break;
		}
	}

}
#line 332 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
;
	}
	if (event == AGAIN_FSMEVENT) goto Repeat;
	fsm->last_parameter = trans->parameter;
	if (len) *len = length;
	return event;

}
#line 316 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
;
	}
	fsm->cycles_at_current_state++;
	return NO_FSMEVENT;
}

#line 369 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
general_pointer FSM__get_last_parameter(finite_state_machine *fsm) {
	if (fsm == NULL) return NULL_GENERAL_POINTER;
	return fsm->last_parameter;
}

#line 378 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void FSM__write_fsm(OUTPUT_STREAM, finite_state_machine *fsm) {
	fsm_state *state;
	LOOP_OVER_LINKED_LIST(state, fsm_state, fsm->states) {
		FSM__write_state(OUT, state); WRITE("\n");
		INDENT;
		fsm_transitions *bank = &(state->entries);
		if (bank->count > 0) {
			WRITE("on entry:\n");
			INDENT;
			
{
#line 399 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
	fsm_transition *last_trans = NULL;
	for (fsm_transition *trans = bank->first_trans; trans; trans = trans->next_trans) {
		if (trans->first) WRITE("first time only: ");
		switch (trans->on) {
			case 0: if (last_trans == NULL) WRITE("always"); else WRITE("else"); break;
			case ' ': WRITE("on space"); break;
			case '\t': WRITE("on tab"); break;
			case '\n': WRITE("on newline"); break;
			default: WRITE("on '%c'", trans->on); break;
		}
		if (trans->to != state) {
			WRITE(" -> "); FSM__write_state(OUT, trans->to);
		} else {
			WRITE(" stay");
		}
		if (trans->event != NO_FSMEVENT) {
			if (trans->event == AGAIN_FSMEVENT) WRITE(" and cycle");
			else WRITE(" and event %d", trans->event);
		}
		WRITE("\n");
		last_trans = trans;
	}
	if (last_trans == NULL) WRITE("always stay\n");
	else if ((last_trans->on != 0) || (last_trans->first)) WRITE("else stay\n");

}
#line 387 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
;
			OUTDENT;
		}
		bank = &(state->exits);
		if (bank->count > 0) {
			
{
#line 399 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
	fsm_transition *last_trans = NULL;
	for (fsm_transition *trans = bank->first_trans; trans; trans = trans->next_trans) {
		if (trans->first) WRITE("first time only: ");
		switch (trans->on) {
			case 0: if (last_trans == NULL) WRITE("always"); else WRITE("else"); break;
			case ' ': WRITE("on space"); break;
			case '\t': WRITE("on tab"); break;
			case '\n': WRITE("on newline"); break;
			default: WRITE("on '%c'", trans->on); break;
		}
		if (trans->to != state) {
			WRITE(" -> "); FSM__write_state(OUT, trans->to);
		} else {
			WRITE(" stay");
		}
		if (trans->event != NO_FSMEVENT) {
			if (trans->event == AGAIN_FSMEVENT) WRITE(" and cycle");
			else WRITE(" and event %d", trans->event);
		}
		WRITE("\n");
		last_trans = trans;
	}
	if (last_trans == NULL) WRITE("always stay\n");
	else if ((last_trans->on != 0) || (last_trans->first)) WRITE("else stay\n");

}
#line 392 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
;
		}
		OUTDENT;
	}
}

#line 425 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void FSM__write_state(OUTPUT_STREAM, fsm_state *state) {
	if (Str__len(state->mnemonic) > 0) WRITE("[%S]", state->mnemonic);
	else WRITE("[S%d]", state->allocation_id);
}

#line 10 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int Regexp__white_space(inchar32_t c) {
	if ((c == ' ') || (c == '\t')) return TRUE;
	return FALSE;
}

#line 20 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int Regexp__identifier_char(inchar32_t c) {
	if ((c == '_') || (c == ':') ||
		((c >= 'A') && (c <= 'Z')) ||
		((c >= 'a') && (c <= 'z')) ||
		((c >= '0') && (c <= '9'))) return TRUE;
	return FALSE;
}

#line 35 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int Regexp__find_expansion(text_stream *text, inchar32_t on1, inchar32_t on2,
	inchar32_t off1, inchar32_t off2, int *len) {
	for (int i = 0; i < Str__len(text); i++)
		if ((Str__get_at(text, i) == on1) && (Str__get_at(text, i+1) == on2)) {
			for (int j=i+2; j < Str__len(text); j++)
				if ((Str__get_at(text, j) == off1) && (Str__get_at(text, j+1) == off2)) {
					*len = j+2-i;
					return i;
				}
		}
	return -1;
}

#line 51 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int Regexp__find_open_brace(text_stream *text) {
	for (int i=0; i < Str__len(text); i++)
		if (Str__get_at(text, i) == '{')
			return i;
	return -1;
}

#line 62 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int Regexp__string_is_white_space(text_stream *text) {
	LOOP_THROUGH_TEXT(P, text)
		if (Regexp__white_space(Str__get(P)) == FALSE)
			return FALSE;
	return TRUE;
}

#line 144 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
match_results Regexp__create_mr(void) {
	match_results mr;
	mr.no_matched_texts = 0;
	for (int i=0; i<MAX_BRACKETED_SUBEXPRESSIONS; i++) {
		mr.exp[i] = NULL;
		mr.exp_at[i] = -1;
	}
	return mr;
}

#line 154 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
void Regexp__dispose_of(match_results *mr) {
	if (mr) {
		for (int i=0; i<MAX_BRACKETED_SUBEXPRESSIONS; i++)
			if (mr->exp[i]) {
				STREAM_CLOSE(mr->exp[i]);
				mr->exp[i] = NULL;
			}
		mr->no_matched_texts = 0;
	}
}

#line 168 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int Regexp__match(match_results *mr, text_stream *text, inchar32_t *pattern) {
	if (mr) Regexp__prepare(mr);
	int rv = (Regexp__match_r(mr, text, pattern, NULL, FALSE) >= 0)?TRUE:FALSE;
	if ((mr) && (rv == FALSE)) Regexp__dispose_of(mr);
	return rv;
}

#line 175 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int Regexp__match_from(match_results *mr, text_stream *text, inchar32_t *pattern,
	int x, int allow_partial) {
	int match_to = x;
	if (x < Str__len(text)) {
		if (mr) Regexp__prepare(mr);
		match_position at;
		at.tpos = x; at.ppos = 0; at.bc = 0; at.bl = 0;
		match_to = Regexp__match_r(mr, text, pattern, &at, allow_partial);
		if (match_to == -1) {
			match_to = x;
			if (mr) Regexp__dispose_of(mr);
		}
	}
	return match_to - x;
}

#line 191 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
void Regexp__prepare(match_results *mr) {
	if (mr) {
		mr->no_matched_texts = 0;
		for (int i=0; i<MAX_BRACKETED_SUBEXPRESSIONS; i++) {
			mr->exp_at[i] = -1;
			if (mr->exp[i]) STREAM_CLOSE(mr->exp[i]);
			mr->exp_storage[i].match_text_struct =
				Streams__new_buffer(
					MATCH_TEXT_INITIAL_ALLOCATION, mr->exp_storage[i].match_text_storage);
			mr->exp_storage[i].match_text_struct.stream_flags |= FOR_RE_STRF;
			mr->exp[i] = &(mr->exp_storage[i].match_text_struct);
		}
	}
}

#line 207 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int Regexp__match_r(match_results *mr, text_stream *text, inchar32_t *pattern,
	match_position *scan_from, int allow_partial) {
	match_position at;
	if (scan_from) at = *scan_from;
	else { at.tpos = 0; at.ppos = 0; at.bc = 0; at.bl = 0; }
	while ((Str__get_at(text, at.tpos)) || (pattern[at.ppos])) {
		if ((allow_partial) && (pattern[at.ppos] == 0)) break;
		
{
#line 252 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
	if (pattern[at.ppos] == '(') {
		if (at.bl < MAX_BRACKETED_SUBEXPRESSIONS) at.bracket_nesting[at.bl] = -1;
		if (at.bc < MAX_BRACKETED_SUBEXPRESSIONS) {
			at.bracket_nesting[at.bl] = at.bc;
			at.brackets_start[at.bc] = at.tpos; at.brackets_end[at.bc] = -1;
		}
		at.bl++; at.bc++; at.ppos++;
		continue;
	}
	if (pattern[at.ppos] == ')') {
		at.bl--;
		if ((at.bl >= 0) && (at.bl < MAX_BRACKETED_SUBEXPRESSIONS) && (at.bracket_nesting[at.bl] >= 0))
			at.brackets_end[at.bracket_nesting[at.bl]] = at.tpos-1;
		at.ppos++;
		continue;
	}

}
#line 214 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
;

		int chcl, 
			range_from, range_to, 
			reverse = FALSE; 
		
{
#line 270 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
	if (pattern[at.ppos] == 0) return -1;
	int len = 0;
	chcl = Regexp__get_cclass(pattern, at.ppos, &len, &range_from, &range_to, &reverse);
	if (at.ppos+len > Wide__len(pattern)) internal_error("Yikes");
	else at.ppos += len;

}
#line 219 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
;

		if (chcl == BEGIN_CONTENT_CHARCLASS) {
			if (at.tpos == 0) continue;
			if (Str__get_at(text, at.tpos-1) == '\n') continue;
			return -1;
		}
		if (chcl == END_CONTENT_CHARCLASS) {
			if (Str__get_at(text, at.tpos) == 0) continue;
			if (Str__get_at(text, at.tpos) == '\n') continue;
			return -1;
		}

		int rep_from = 1, rep_to = 1; 
		int greedy = TRUE; 
		
{
#line 280 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
	if (chcl == WHITESPACE_CHARCLASS) {
		rep_from = 1; rep_to = Str__len(text)-at.tpos;
	}
	if (pattern[at.ppos] == '+') {
		rep_from = 1; rep_to = Str__len(text)-at.tpos; at.ppos++;
	} else if (pattern[at.ppos] == '*') {
		rep_from = 0; rep_to = Str__len(text)-at.tpos; at.ppos++;
	}
	if (pattern[at.ppos] == '?') { greedy = FALSE; at.ppos++; }

}
#line 234 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
;

		int reps = 0;
		
{
#line 291 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
	for (reps = 0; ((Str__get_at(text, at.tpos+reps)) && (reps < rep_to)); reps++)
		if (Regexp__test_cclass(Str__get_at(text, at.tpos+reps), chcl,
			range_from, range_to, pattern, reverse) == FALSE)
			break;

}
#line 237 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
;
		if (reps < rep_from) return -1;

		
		if (rep_from == reps) { at.tpos += reps; continue; }
		
{
#line 297 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
	int from = rep_from, to = reps, dj = 1, from_tpos = at.tpos;
	if (greedy) { from = reps; to = rep_from; dj = -1; }
	for (int j = from; j != to+dj; j += dj) {
		at.tpos = from_tpos + j;
		int try = Regexp__match_r(mr, text, pattern, &at, allow_partial);
		if (try >= 0) return try;
	}

}
#line 242 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
;

		
		return -1;
	}
	
{
#line 306 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
	if (mr) {
		for (int i=0; i<at.bc; i++) {
			Str__clear(mr->exp[i]);
			for (int j = at.brackets_start[i]; j <= at.brackets_end[i]; j++)
				PUT_TO(mr->exp[i], Str__get_at(text, j));
			mr->exp_at[i] = at.brackets_start[i];
		}
		mr->no_matched_texts = at.bc;
	}

}
#line 247 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
;
	return at.tpos;
}

#line 352 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int Regexp__get_cclass(inchar32_t *pattern, int ppos, int *len, int *from, int *to, int *reverse) {
	if (pattern[ppos] == '^') { ppos++; *reverse = TRUE; } else { *reverse = FALSE; }
	switch (pattern[ppos]) {
		case '%':
			ppos++;
			*len = 2;
			switch (pattern[ppos]) {
				case 'd': return DIGIT_CHARCLASS;
				case 'c': return ANY_CHARCLASS;
				case 'C': return NONWHITESPACE_CHARCLASS;
				case 'i': return IDENTIFIER_CHARCLASS;
				case 'p': return PREFORM_CHARCLASS;
				case 'P': return PREFORMC_CHARCLASS;
				case 'q': return QUOTE_CHARCLASS;
				case 't': return TAB_CHARCLASS;
				case 'r': return NEWLINE_CHARCLASS;
				case 'a': return BEGIN_CONTENT_CHARCLASS;
				case 'z': return END_CONTENT_CHARCLASS;
			}
			*from = ppos; *to = ppos; return LITERAL_CHARCLASS;
		case '[':
			*from = ppos+1;
			ppos += 2;
			while ((pattern[ppos]) && (pattern[ppos] != ']')) ppos++;
			*to = ppos - 1; *len = ppos - *from + 2;
			return LITERAL_CHARCLASS;
		case ' ':
			*len = 1; return WHITESPACE_CHARCLASS;
	}
	*len = 1; *from = ppos; *to = ppos; return LITERAL_CHARCLASS;
}

#line 385 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int Regexp__test_cclass(inchar32_t c, int chcl, int range_from, int range_to, inchar32_t *drawn_from, int reverse) {
	int match = FALSE;
	switch (chcl) {
		case ANY_CHARCLASS: if (c) match = TRUE; break;
		case DIGIT_CHARCLASS: if (Characters__isdigit(c)) match = TRUE; break;
		case WHITESPACE_CHARCLASS: if (Characters__is_whitespace(c)) match = TRUE; break;
		case NEWLINE_CHARCLASS: if (c == '\n') match = TRUE; break;
		case TAB_CHARCLASS: if (c == '\t') match = TRUE; break;
		case NONWHITESPACE_CHARCLASS: if (!(Characters__is_whitespace(c))) match = TRUE; break;
		case QUOTE_CHARCLASS: if (c != '\"') match = TRUE; break;
		case IDENTIFIER_CHARCLASS: if (Regexp__identifier_char(c)) match = TRUE; break;
		case PREFORM_CHARCLASS: if ((c == '-') || (c == '_') ||
			((c >= 'a') && (c <= 'z')) ||
			((c >= '0') && (c <= '9')))
				match = TRUE;
			break;
		case PREFORMC_CHARCLASS: if ((c == '-') || (c == '_') || (c == ':') ||
			((c >= 'a') && (c <= 'z')) ||
			((c >= '0') && (c <= '9')))
				match = TRUE;
			break;
		case LITERAL_CHARCLASS:
			if ((range_to > range_from) && (drawn_from[range_from] == '^')) {
				range_from++; reverse = reverse?FALSE:TRUE;
			}
			for (int j = range_from; j <= range_to; j++) {
				inchar32_t c1 = drawn_from[j], c2 = c1;
				if ((j+1 < range_to) && (drawn_from[j+1] == '-')) { c2 = drawn_from[j+2]; j += 2; }
				if ((c >= c1) && (c <= c2)) {
					match = TRUE; break;
				}
			}
			break;
	}
	if (reverse) match = (match)?FALSE:TRUE;
	return match;
}

#line 437 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int Regexp__replace(text_stream *text, inchar32_t *pattern, inchar32_t *replacement, int options) {
	TEMPORARY_TEXT(altered)
	match_results mr = Regexp__create_mr();
	int changes = 0;
	for (int i=0, L=Str__len(text); i<L; i++) {
		match_position mp; mp.tpos = i; mp.ppos = 0; mp.bc = 0; mp.bl = 0;
		Regexp__prepare(&mr);
		int try = Regexp__match_r(&mr, text, pattern, &mp, TRUE);
		if (try >= 0) {
			if (replacement)
				for (int j=0; replacement[j]; j++) {
					inchar32_t c = replacement[j];
					if (c == '%') {
						j++;
						inchar32_t ind = replacement[j] - '0';
						if (ind < MAX_BRACKETED_SUBEXPRESSIONS)
							WRITE_TO(altered, "%S", mr.exp[ind]);
						else
							PUT_TO(altered, replacement[j]);
					} else {
						PUT_TO(altered, replacement[j]);
					}
				}
			int left = L - try;
			changes++;
			Regexp__dispose_of(&mr);
			L = Str__len(text); i = L-left-1;
			if ((options & REP_REPEATING) == 0) { 
{
#line 476 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
	for (i++; i<L; i++)
		PUT_TO(altered, Str__get_at(text, i));

}
#line 464 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
; break; }
			continue;
		} else PUT_TO(altered, Str__get_at(text, i));
		if (options & REP_ATSTART) { 
{
#line 476 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
	for (i++; i<L; i++)
		PUT_TO(altered, Str__get_at(text, i));

}
#line 467 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
; break; }
	}
	Regexp__dispose_of(&mr);
	if (changes > 0) Str__copy(text, altered);
	DISCARD_TEXT(altered)
	return changes;
}

#line 47 "inweb/foundation-module/Chapter 4/JSON.w"
void JSON__write_type(OUTPUT_STREAM, int t) {
	switch (t) {
		case NUMBER_JSONTYPE:  WRITE("number"); break;
		case DOUBLE_JSONTYPE:  WRITE("double"); break;
		case STRING_JSONTYPE:  WRITE("string"); break;
		case BOOLEAN_JSONTYPE: WRITE("boolean"); break;
		case ARRAY_JSONTYPE:   WRITE("array"); break;
		case OBJECT_JSONTYPE:  WRITE("object"); break;
		case NULL_JSONTYPE:    WRITE("null"); break;
		case ERROR_JSONTYPE:   WRITE("<error>"); break;
		default:               WRITE("<invalid %d>", t); break;
	}
}

#line 79 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__new_null(void) {
	JSON_value *value = CREATE(JSON_value);
	value->JSON_type = NULL_JSONTYPE;
	value->if_integer = 0;
	value->if_double = 0;
	value->if_string = NULL;
	value->if_boolean = NOT_APPLICABLE;
	value->if_list = NULL;
	value->dictionary_if_object = NULL;
	value->list_if_object = NULL;
	value->if_error = NULL;
	return value;
}

#line 93 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__new_boolean(int b) {
	JSON_value *value = JSON__new_null();
	value->JSON_type = BOOLEAN_JSONTYPE;
	value->if_boolean = b;
	if ((b != TRUE) && (b != FALSE)) internal_error("improper JSON boolean");
	return value;
}

#line 101 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__new_number(int b) {
	JSON_value *value = JSON__new_null();
	value->JSON_type = NUMBER_JSONTYPE;
	value->if_integer = b;
	return value;
}

#line 108 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__new_double(double d) {
	JSON_value *value = JSON__new_null();
	value->JSON_type = DOUBLE_JSONTYPE;
	value->if_double = d;
	return value;
}

#line 115 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__new_string(text_stream *S) {
	JSON_value *value = JSON__new_null();
	value->JSON_type = STRING_JSONTYPE;
	value->if_string = Str__duplicate(S);
	return value;
}

#line 126 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__new_array(void) {
	JSON_value *value = JSON__new_null();
	value->JSON_type = ARRAY_JSONTYPE;
	value->if_list = NEW_LINKED_LIST(JSON_value);
	return value;
}

#line 133 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__add_to_array(JSON_value *array, JSON_value *new_entry) {
	if (array == NULL) internal_error("no array");
	if (array->JSON_type == ERROR_JSONTYPE) return array;
	if (array->JSON_type != ARRAY_JSONTYPE) internal_error("not an array");
	if (new_entry == NULL) internal_error("no new entry");
	if (new_entry->JSON_type == ERROR_JSONTYPE) return new_entry;
	ADD_TO_LINKED_LIST(new_entry, JSON_value, array->if_list);
	return array;
}

#line 147 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__new_object(void) {
	JSON_value *value = JSON__new_null();
	value->JSON_type = OBJECT_JSONTYPE;
	value->dictionary_if_object = Dictionaries__new(16, FALSE);
	value->list_if_object = NEW_LINKED_LIST(text_stream);
	return value;
}

#line 155 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__add_to_object(JSON_value *obj, text_stream *key, JSON_value *value) {
	if (obj == NULL) internal_error("no object");
	if (obj->JSON_type == ERROR_JSONTYPE) return obj;
	if (obj->JSON_type != OBJECT_JSONTYPE) internal_error("not an object");
	if (value == NULL) internal_error("no new entry");
	if (value->JSON_type == ERROR_JSONTYPE) return value;
	key = Str__duplicate(key);
	ADD_TO_LINKED_LIST(key, text_stream, obj->list_if_object);
	dict_entry *de = Dictionaries__create(obj->dictionary_if_object, key);
	if (de) de->value = value;
	return obj;
}

#line 172 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__look_up_object(JSON_value *obj, text_stream *key) {
	if (obj == NULL) internal_error("no object");
	if (obj->JSON_type == ERROR_JSONTYPE) return NULL;
	if (obj->JSON_type != OBJECT_JSONTYPE) internal_error("not an object");
	dict_entry *de = Dictionaries__find(obj->dictionary_if_object, key);
	if (de == NULL) return NULL;
	return de->value;
}

#line 184 "inweb/foundation-module/Chapter 4/JSON.w"
void JSON__change_object(JSON_value *obj, text_stream *key, JSON_value *val) {
	if (obj == NULL) internal_error("no object");
	if (obj->JSON_type == ERROR_JSONTYPE) internal_error("erroneous object");
	if (obj->JSON_type != OBJECT_JSONTYPE) internal_error("not an object");
	dict_entry *de = Dictionaries__find(obj->dictionary_if_object, key);
	if (de == NULL) JSON__add_to_object(obj, key, val);
	else de->value = val;
}

#line 197 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__error(text_stream *msg) {
	JSON_value *value = JSON__new_null();
	value->JSON_type = ERROR_JSONTYPE;
	value->if_error = Str__duplicate(msg);
	return value;
}

#line 208 "inweb/foundation-module/Chapter 4/JSON.w"
int JSON__eq(JSON_value *val1, JSON_value *val2) {
	if ((val1 == NULL) && (val2)) return FALSE;
	if ((val1) && (val2 == NULL)) return FALSE;
	if (val1 == NULL) return TRUE;
	if (val1->JSON_type != val2->JSON_type) return FALSE;
	switch (val1->JSON_type) {
		case NUMBER_JSONTYPE:  if (val1->if_integer == val2->if_integer) return TRUE; break;
		case STRING_JSONTYPE:  if (Str__eq(val1->if_string, val2->if_string)) return TRUE; break;
		case BOOLEAN_JSONTYPE: if (val1->if_boolean == val2->if_boolean) return TRUE; break;
		case NULL_JSONTYPE:    return TRUE;
	}
	return FALSE;
}

#line 232 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__decode(text_stream *T, text_file_position *tfp) {
	return JSON__decode_range(T, 0, Str__len(T), tfp);
}

#line 236 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__decode_error(text_stream *err, text_file_position *tfp) {
	TEMPORARY_TEXT(msg)
	if (tfp) WRITE_TO(msg, "%f: ", tfp->text_file_filename);
	WRITE_TO(msg, "%S", err);
	JSON_value *value = JSON__error(msg);
	DISCARD_TEXT(msg)
	return value;
}

#line 245 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__decode_error_q(text_stream *err, text_file_position *tfp,
	text_stream *T, int from, int to) {
	TEMPORARY_TEXT(msg)
	WRITE_TO(msg, "%S", err);
	if ((T) && (from < to)) {
		WRITE_TO(msg, ": '");
		for (int i=from; ((i<to) && (i-from < 40)); i++) {
			if (Str__get_at(T, i) == '\n') WRITE_TO(msg, " ");
			else WRITE_TO(msg, "%c", Str__get_at(T, i));
		}
		WRITE_TO(msg, "'");
	}
	JSON_value *value = JSON__decode_error(msg, tfp);
	DISCARD_TEXT(msg)
	return value;
}

#line 271 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__decode_range(text_stream *T, int from, int to, text_file_position *tfp) {
	int first_nws = -1, last_nws = -1;
	inchar32_t first_c = 0, last_c = 0;
	
{
#line 300 "inweb/foundation-module/Chapter 4/JSON.w"
	for (int i=from; i<to; i++)
		if (Characters__is_whitespace(Str__get_at(T, i)) == FALSE) {
			first_nws = i; break;
		}
	for (int i=to-1; i>=from; i--)
		if (Characters__is_whitespace(Str__get_at(T, i)) == FALSE) {
			last_nws = i; break;
		}
	if (first_nws < 0) return JSON__decode_error(TL_IS_36, tfp);
	first_c = Str__get_at(T, first_nws);
	last_c = Str__get_at(T, last_nws);

}
#line 274 "inweb/foundation-module/Chapter 4/JSON.w"
;
	switch (first_c) {
		case '[':
			if (last_c != ']') return JSON__decode_error(TL_IS_29, tfp);
			JSON_value *array = JSON__new_array();
			return JSON__decode_array(array, T, first_nws+1, last_nws, tfp);
		case '{':
			if (last_c != '}') return JSON__decode_error(TL_IS_30, tfp);
			JSON_value *obj = JSON__new_object();
			return JSON__decode_object(obj, T, first_nws+1, last_nws, tfp);
		case '"':
			if (last_c != '"') return JSON__decode_error(TL_IS_31, tfp);
			return JSON__decode_string(T, first_nws+1, last_nws, tfp);
	}
	if ((Characters__isdigit(first_c)) || (first_c == '-'))
		return JSON__decode_number(T, first_nws, last_nws+1, tfp);
	if ((Str__includes_at(T, first_nws, TL_IS_32)) && (last_nws - first_nws == 3))
		return JSON__new_boolean(TRUE);
	if ((Str__includes_at(T, first_nws, TL_IS_33)) && (last_nws - first_nws == 4))
		return JSON__new_boolean(FALSE);
	if ((Str__includes_at(T, first_nws, TL_IS_34)) && (last_nws - first_nws == 3))
		return JSON__new_null();
	return JSON__decode_error(TL_IS_35, tfp);
}

#line 318 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__decode_array(JSON_value *array, text_stream *T, int from, int to,
	text_file_position *tfp) {
	int content = FALSE;
	for (int i=from; i<to; i++)
		if (Characters__is_whitespace(Str__get_at(T, i)) == FALSE)
			content = TRUE;
	if (content == FALSE) return array;
	NextEntry: ;
	int first_comma = -1, bl = 0;
	for (int i=from, quoted = FALSE; i<to; i++) {
		inchar32_t c = Str__get_at(T, i);
		switch (c) {
			case '"': quoted = (quoted)?FALSE:TRUE; break;
			case '\\': if (quoted) i++; break;
			case ',': if ((quoted == FALSE) && ((first_comma < 0) && (bl == 0)))
					first_comma = i;
				break;
			case '[': case '{': if (quoted == FALSE) bl++; break;
			case ']': case '}': if (quoted == FALSE) bl--; break;
		}
	}
	if (first_comma >= 0) {
		array = JSON__decode_array_entry(array, T, from, first_comma, tfp);
		from = first_comma + 1;
		goto NextEntry;
	}
	return JSON__decode_array_entry(array, T, from, to, tfp);
}

#line 347 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__decode_array_entry(JSON_value *array, text_stream *T, int from, int to,
	text_file_position *tfp) {
	JSON_value *value = JSON__decode_range(T, from, to, tfp);
	return JSON__add_to_array(array, value);
}

#line 356 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__decode_object(JSON_value *obj, text_stream *T, int from, int to,
	text_file_position *tfp) {
	int content = FALSE;
	for (int i=from; i<to; i++)
		if (Characters__is_whitespace(Str__get_at(T, i)) == FALSE)
			content = TRUE;
	if (content == FALSE) return obj;
	NextEntry: ;
	int first_comma = -1, bl = 0;
	for (int i=from, quoted = FALSE; i<to; i++) {
		inchar32_t c = Str__get_at(T, i);
		switch (c) {
			case '"': quoted = (quoted)?FALSE:TRUE; break;
			case '\\': if (quoted) i++; break;
			case ',': if ((quoted == FALSE) && ((first_comma < 0) && (bl == 0)))
					first_comma = i;
				break;
			case '[': case '{': if (quoted == FALSE) bl++; break;
			case ']': case '}': if (quoted == FALSE) bl--; break;
		}
	}
	if (first_comma >= 0) {
		obj = JSON__decode_object_entry(obj, T, from, first_comma, tfp);
		from = first_comma + 1;
		goto NextEntry;
	}
	return JSON__decode_object_entry(obj, T, from, to, tfp);
}

#line 393 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__decode_object_entry(JSON_value *obj, text_stream *T, int from, int to,
	text_file_position *tfp) {
	while (Characters__is_whitespace(Str__get_at(T, from))) from++;
	int saved_from = from, saved_to = to;
	if (from >= to)
		return JSON__decode_error(TL_IS_37, tfp);
	if (Str__get_at(T, from) != '"')
		return JSON__decode_error_q(TL_IS_38, tfp, T, saved_from, saved_to);
	from++;
	int ended = FALSE;
	TEMPORARY_TEXT(key)
	while (from < to) {
		inchar32_t c = Str__get_at(T, from++);
		if (c == '\"') { ended = TRUE; break; }
		PUT_TO(key, c);
		if ((c == '\\') && (from+1 < to)) {
			c = Str__get_at(T, from++);
			PUT_TO(key, c);
		}
	}
	if (ended == FALSE) return JSON__decode_error_q(TL_IS_39, tfp, T, saved_from, saved_to);
	while (Characters__is_whitespace(Str__get_at(T, from))) from++;
	if ((from >= to) || (Str__get_at(T, from) != ':'))
		return JSON__decode_error_q(TL_IS_40, tfp, T, saved_from, saved_to);
	from++;
	if (JSON__look_up_object(obj, key)) return JSON__decode_error_q(TL_IS_41, tfp, T, saved_from, saved_to);
	JSON_value *value = JSON__decode_range(T, from, to, tfp);
	obj = JSON__add_to_object(obj, key, value);
	DISCARD_TEXT(key)
	return obj;
}

#line 431 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__decode_number(text_stream *T, int from, int to, text_file_position *tfp) {
	while (Characters__is_whitespace(Str__get_at(T, from))) from++;
	while ((to > from) && (Characters__is_whitespace(Str__get_at(T, to-1)))) to--;
	if (to <= from) return JSON__decode_error(TL_IS_42, tfp);
	TEMPORARY_TEXT(integer)
	int at = from;
	if ((Str__get_at(T, at) == '-') && (to > at+1)) { PUT_TO(integer, '-'); at++; }
	int double_me = FALSE;
	for (int i=at; i<to; i++)
		if (Characters__isdigit(Str__get_at(T, i)))
			PUT_TO(integer, Str__get_at(T, i));
		else if ((Str__get_at(T, i) == 'E') || (Str__get_at(T, i) == 'e') ||
			(Str__get_at(T, i) == '.') || (Str__get_at(T, i) == '+'))
			double_me = TRUE;
		else
			return JSON__decode_error(TL_IS_43, tfp);
	JSON_value *value = NULL;
	if (double_me) {
		char double_buffer[32];
		for (int i=0; i<32; i++) double_buffer[i] = 0;
		for (int i=from; (i<to) && (i-from<31); i++)
			double_buffer[i-from] = (char) Str__get_at(T, i);
		double d = atof(double_buffer);
		if (isnan(d)) return JSON__decode_error(TL_IS_44, tfp);
		value = JSON__new_double(d);
	} else {
		int N = Str__atoi(integer, 0);
		value = JSON__new_number(N);
	}
	DISCARD_TEXT(integer)
	return value;
}

#line 468 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value *JSON__decode_string(text_stream *T, int from, int to, text_file_position *tfp) {
	TEMPORARY_TEXT(string)
	for (int i=from; i<to; i++) {
		inchar32_t c = Str__get_at(T, i);
		if (c == '\\') {
			i++;
			c = Str__get_at(T, i);
			if (Characters__iscntrl(c))
				return JSON__decode_error(TL_IS_45, tfp);
			switch (c) {
				case 'b': c = 8; break;
				case 't': c = 9; break;
				case 'n': c = 10; break;
				case 'f': c = 12; break;
				case 'r': c = 13; break;
				case '\\': break;
				case '/': break;
				case '"': break;
				case 'u': 
{
#line 504 "inweb/foundation-module/Chapter 4/JSON.w"
	if (i+4 >= to) return JSON__decode_error(TL_IS_47, tfp);
	int hex = 0;
	for (int j=0; j<4; j++) {
		int v = 0;
		inchar32_t digit = Str__get_at(T, i+1+j);
		if ((digit >= '0') && (digit <= '9')) v = (int) (digit-'0');
		else if ((digit >= 'a') && (digit <= 'f')) v = 10 + ((int) (digit-'a'));
		else if ((digit >= 'A') && (digit <= 'F')) v = 10 + ((int) (digit-'A'));
		else return JSON__decode_error(TL_IS_48, tfp);
		hex = hex * 16 + v;
	}
	c = (inchar32_t) hex;
	i += 4;

}
#line 486 "inweb/foundation-module/Chapter 4/JSON.w"
; break;
				default: return JSON__decode_error(TL_IS_46, tfp);
			}
			PUT_TO(string, c);
		} else {
			PUT_TO(string, c);
		}
	}
	JSON_value *val = JSON__new_string(string);
	DISCARD_TEXT(string)
	return val;
}

#line 521 "inweb/foundation-module/Chapter 4/JSON.w"
void JSON__encode(OUTPUT_STREAM, JSON_value *J) {
	if (J == NULL) internal_error("no JSON value supplied");
	switch (J->JSON_type) {
		case ERROR_JSONTYPE:
			internal_error("tried to encode erroneous JSON");
		case NUMBER_JSONTYPE:
			WRITE("%d", J->if_integer);
			break;
		case DOUBLE_JSONTYPE:
			WRITE("%g", J->if_double);
			break;
		case STRING_JSONTYPE:
			WRITE("\""); JSON__encode_string(OUT, J->if_string); WRITE("\"");
			break;
		case BOOLEAN_JSONTYPE:
			if (J->if_boolean == TRUE) WRITE("true");
			else if (J->if_boolean == FALSE) WRITE("false");
			else internal_error("improper boolean JSON value");
			break;
		case ARRAY_JSONTYPE: {
			WRITE("[");
			int count = 0;
			JSON_value *E;
			LOOP_OVER_LINKED_LIST(E, JSON_value, J->if_list) {
				if (count++ > 0) WRITE(",");
				WRITE(" ");
				JSON__encode(OUT, E);
			}
			if (count > 0) WRITE(" ");
			WRITE("]");
			break;
		}
		case OBJECT_JSONTYPE: {
			WRITE("{\n"); INDENT;
			int count = 0;
			text_stream *key;
			LOOP_OVER_LINKED_LIST(key, text_stream, J->list_if_object) {
				if (count++ > 0) WRITE(",\n");
				JSON_value *E = Dictionaries__read_value(J->dictionary_if_object, key);
				if (E == NULL) internal_error("broken JSON object dictionary");
				WRITE("\"");
				JSON__encode_string(OUT, key);
				WRITE("\": ");
				JSON__encode(OUT, E);
			}
			if (count > 0) WRITE("\n");
			OUTDENT; WRITE("}");
			break;
		}
		case NULL_JSONTYPE:
			WRITE("null");
			break;
		default: internal_error("unsupported JSON value type");
	}
}

#line 581 "inweb/foundation-module/Chapter 4/JSON.w"
void JSON__encode_string(OUTPUT_STREAM, text_stream *T) {
	LOOP_THROUGH_TEXT(pos, T) {
		inchar32_t c = Str__get(pos);
		switch (c) {
			case '\\': WRITE("\\\\"); break;
			case 8: WRITE("\\b"); break;
			case 9: WRITE("\\t"); break;
			case 10: WRITE("\\n"); break;
			case 12: WRITE("\\f"); break;
			case 13: WRITE("\\r"); break;
			default:
				if (Characters__iscntrl(c)) WRITE("\\u%04x", (int)c);
				else PUT(c);
				break;
		}
	}
}

#line 613 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_requirement *JSON__single_choice(JSON_single_requirement *sing) {
	JSON_requirement *req = CREATE(JSON_requirement);
	req->alternatives = NEW_LINKED_LIST(JSON_single_requirement);
	ADD_TO_LINKED_LIST(sing, JSON_single_requirement, req->alternatives);
	return req;
}

#line 620 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_requirement *JSON__add_alternative(JSON_requirement *so_far,
	JSON_single_requirement *sing) {
	if (so_far == NULL) return JSON__single_choice(sing);
	ADD_TO_LINKED_LIST(sing, JSON_single_requirement, so_far->alternatives);
	return so_far;
}

#line 642 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_single_requirement *JSON__require_requirement(JSON_requirement *req) {
	JSON_single_requirement *sing = CREATE(JSON_single_requirement);
	sing->this_requirement = req;
	sing->this_value = NULL;
	sing->this_type = NULL;
	return sing;
}

#line 650 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_single_requirement *JSON__require_value(JSON_value *value) {
	JSON_single_requirement *sing = CREATE(JSON_single_requirement);
	sing->this_requirement = NULL;
	sing->this_value = value;
	sing->this_type = NULL;
	return sing;
}

#line 658 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_single_requirement *JSON__require_type(int t) {
	JSON_single_requirement *sing = CREATE(JSON_single_requirement);
	sing->this_requirement = NULL;
	sing->this_value = NULL;
	sing->this_type = JSON__new_type_requirement(t);
	return sing;
}

#line 686 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_type *JSON__new_type_requirement(int t) {
	JSON_type *type = CREATE(JSON_type);
	type->JSON_type = t;

	if (t == ARRAY_JSONTYPE) {
		type->if_list = NEW_LINKED_LIST(JSON_requirement);
		type->all_if_list = NULL;
	} else {
		type->if_list = NULL;
		type->all_if_list = NULL;
	}

	if (t == OBJECT_JSONTYPE) {
		type->dictionary_if_object = Dictionaries__new(16, FALSE);
		type->list_if_object = NEW_LINKED_LIST(text_stream);
	} else {
		type->dictionary_if_object = NULL;
		type->list_if_object = NULL;
	}

	type->if_error = NULL;
	return type;
}

#line 714 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_single_requirement *JSON__require_array_of(JSON_requirement *E_req) {
	JSON_single_requirement *req = JSON__require_type(ARRAY_JSONTYPE);
	req->this_type->all_if_list = E_req;
	return req;
}

#line 725 "inweb/foundation-module/Chapter 4/JSON.w"
void JSON__require_entry(JSON_single_requirement *array_sr, JSON_requirement *entry_sr) {
	if (array_sr == NULL) internal_error("no array");
	if ((array_sr->this_type == NULL) ||
		(array_sr->this_type->JSON_type != ARRAY_JSONTYPE)) internal_error("not an array");
	if (entry_sr == NULL) internal_error("no new entry");
	ADD_TO_LINKED_LIST(entry_sr, JSON_requirement, array_sr->this_type->if_list);
}

#line 737 "inweb/foundation-module/Chapter 4/JSON.w"
void JSON__require_pair(JSON_single_requirement *obj_sr, text_stream *key, JSON_requirement *req) {
	JSON__require_pair_inner(obj_sr, key, req, FALSE);
}

#line 741 "inweb/foundation-module/Chapter 4/JSON.w"
void JSON__allow_pair(JSON_single_requirement *obj_sr, text_stream *key, JSON_requirement *req) {
	JSON__require_pair_inner(obj_sr, key, req, TRUE);
}

#line 745 "inweb/foundation-module/Chapter 4/JSON.w"
void JSON__require_pair_inner(JSON_single_requirement *obj_sr, text_stream *key,
	JSON_requirement *req, int opt) {
	if (obj_sr == NULL) internal_error("no object");
	if ((obj_sr->this_type == NULL) ||
		(obj_sr->this_type->JSON_type != OBJECT_JSONTYPE)) internal_error("not an object");
	if (req == NULL) internal_error("no val req");
	key = Str__duplicate(key);
	ADD_TO_LINKED_LIST(key, text_stream, obj_sr->this_type->list_if_object);
	JSON_pair_requirement *pr = CREATE(JSON_pair_requirement);
	pr->req = req;
	pr->optional = opt;
	dict_entry *de = Dictionaries__create(obj_sr->this_type->dictionary_if_object, key);
	if (de) de->value = pr;
}

#line 764 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_pair_requirement *JSON__look_up_pair(JSON_single_requirement *obj_sr, text_stream *key) {
	if (obj_sr == NULL) internal_error("no object");
	if ((obj_sr->this_type == NULL) ||
		(obj_sr->this_type->JSON_type != OBJECT_JSONTYPE)) internal_error("not an object");
	dict_entry *de = Dictionaries__find(obj_sr->this_type->dictionary_if_object, key);
	if (de == NULL) return NULL;
	return de->value;
}

#line 777 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_single_requirement *JSON__error_sr(text_stream *msg) {
	JSON_single_requirement *req = JSON__require_type(ERROR_JSONTYPE);
	req->this_type->if_error = Str__duplicate(msg);
	return req;
}

#line 794 "inweb/foundation-module/Chapter 4/JSON.w"
int JSON__validate(JSON_value *val, JSON_requirement *req, linked_list *errs) {
	lifo_stack *location = NEW_LIFO_STACK(text_stream);
	if ((val) && (val->JSON_type == ARRAY_JSONTYPE)) {
		PUSH_TO_LIFO_STACK(TL_IS_49, text_stream, location);
	}
	if ((val) && (val->JSON_type == OBJECT_JSONTYPE)) {
		PUSH_TO_LIFO_STACK(TL_IS_50, text_stream, location);
	}
	return JSON__validate_r(val, req, errs, location);
}

#line 805 "inweb/foundation-module/Chapter 4/JSON.w"
void JSON__validation_error(linked_list *errs, text_stream *err, lifo_stack *location) {
	if (errs) {
		text_stream *msg = Str__new();
		int S = LinkedLists__len(location);
		for (int i=S-1; i>=0; i--) {
			int c = 0;
			text_stream *seg;
			LOOP_OVER_LINKED_LIST(seg, text_stream, location)
				if (c++ == i)
					WRITE_TO(msg, "%S", seg);
		}
		if (Str__len(msg) > 0) WRITE_TO(msg, ": ");
		WRITE_TO(msg, "%S", err);
		ADD_TO_LINKED_LIST(msg, text_stream, errs);
	}
}

#line 828 "inweb/foundation-module/Chapter 4/JSON.w"
int JSON__validate_r(JSON_value *val, JSON_requirement *req, linked_list *errs,
	lifo_stack *location) {
	if (val == NULL) internal_error("no value");
	if (req == NULL) internal_error("no req");
	JSON_single_requirement *sing;
	LOOP_OVER_LINKED_LIST(sing, JSON_single_requirement, req->alternatives) {
		int rv = JSON__validate_single_r(val, sing, NULL, location);
		if (rv) return TRUE;
	}
	LOOP_OVER_LINKED_LIST(sing, JSON_single_requirement, req->alternatives) {
		JSON__validate_single_r(val, sing, errs, location);
		break;
	}
	return FALSE;
}

#line 847 "inweb/foundation-module/Chapter 4/JSON.w"
int JSON__validate_single_r(JSON_value *val, JSON_single_requirement *req,
	linked_list *errs, lifo_stack *location) {
	if (val->JSON_type == ERROR_JSONTYPE) {
		JSON__validation_error(errs,
			TL_IS_51, location);
		return FALSE;
	}
	if (req->this_requirement) 
{
#line 861 "inweb/foundation-module/Chapter 4/JSON.w"
	return JSON__validate_r(val, req->this_requirement, errs, location);

}
#line 854 "inweb/foundation-module/Chapter 4/JSON.w"
;
	if (req->this_value) 
{
#line 864 "inweb/foundation-module/Chapter 4/JSON.w"
	if (JSON__eq(val, req->this_value) == FALSE) {
		TEMPORARY_TEXT(msg)
		WRITE_TO(msg, "value ");
		JSON__encode(msg, val);
		WRITE_TO(msg, " not one of those allowed");
		JSON__validation_error(errs, msg, location);
		DISCARD_TEXT(msg)
		return FALSE;
	}
	return TRUE;

}
#line 855 "inweb/foundation-module/Chapter 4/JSON.w"
;
	if (req->this_type) 
{
#line 876 "inweb/foundation-module/Chapter 4/JSON.w"
	
{
#line 885 "inweb/foundation-module/Chapter 4/JSON.w"
	if (val->JSON_type != req->this_type->JSON_type) {
		if (errs) {
			TEMPORARY_TEXT(msg)
			WRITE_TO(msg, "expected ");
			JSON__write_type(msg, req->this_type->JSON_type);
			WRITE_TO(msg, " but found ");
			JSON__write_type(msg, val->JSON_type);
			JSON__validation_error(errs, msg, location);
			DISCARD_TEXT(msg)
		}
		return FALSE;
	}

}
#line 876 "inweb/foundation-module/Chapter 4/JSON.w"
;
	int outcome = TRUE;
	if (val->JSON_type == ARRAY_JSONTYPE)
		
{
#line 899 "inweb/foundation-module/Chapter 4/JSON.w"
	int count = 0;
	JSON_value *E;
	LOOP_OVER_LINKED_LIST(E, JSON_value, val->if_list) {
		JSON_requirement *E_req = req->this_type->all_if_list;
		if (E_req == NULL) {
			JSON_requirement *A_req;
			int rcount = 0;
			LOOP_OVER_LINKED_LIST(A_req, JSON_requirement, req->this_type->if_list)
				if (rcount++ == count)
					E_req = A_req;
		}
		TEMPORARY_TEXT(at)
		WRITE_TO(at, "[%d]", count);
		PUSH_TO_LIFO_STACK(at, text_stream, location);
		if (E_req == NULL) {
			JSON__validation_error(errs, TL_IS_52, location);
			outcome = FALSE;
		} else {
			if (JSON__validate_r(E, E_req, errs, location) == FALSE) outcome = FALSE;
		}
		POP_LIFO_STACK(text_stream, location);
		DISCARD_TEXT(at)
		count++;
	}

}
#line 879 "inweb/foundation-module/Chapter 4/JSON.w"
;
	if (val->JSON_type == OBJECT_JSONTYPE)
		
{
#line 925 "inweb/foundation-module/Chapter 4/JSON.w"
	text_stream *key;
	LOOP_OVER_LINKED_LIST(key, text_stream, val->list_if_object)
		
{
#line 937 "inweb/foundation-module/Chapter 4/JSON.w"
	JSON_value *E = Dictionaries__read_value(val->dictionary_if_object, key);
	if (E == NULL) internal_error("broken JSON object dictionary");
	JSON_pair_requirement *pr = JSON__look_up_pair(req, key);
	TEMPORARY_TEXT(at)
	WRITE_TO(at, ".%S", key);
	PUSH_TO_LIFO_STACK(at, text_stream, location);
	if (pr == NULL) {
		TEMPORARY_TEXT(msg)
		WRITE_TO(msg, "unexpected member '%S'", key);
		JSON__validation_error(errs, msg, location);
		DISCARD_TEXT(msg)
		outcome = FALSE;
	} else {
		if (JSON__validate_r(E, pr->req, errs, location) == FALSE) outcome = FALSE;
	}
	POP_LIFO_STACK(text_stream, location);
	DISCARD_TEXT(at)

}
#line 927 "inweb/foundation-module/Chapter 4/JSON.w"
;
	LOOP_OVER_LINKED_LIST(key, text_stream, req->this_type->list_if_object) {
		JSON_pair_requirement *pr =
			Dictionaries__read_value(req->this_type->dictionary_if_object, key);
		if (pr == NULL) internal_error("broken JSON object requirement");
		if (pr->optional == FALSE)
			
{
#line 956 "inweb/foundation-module/Chapter 4/JSON.w"
	JSON_value *E = JSON__look_up_object(val, key);
	if (E == NULL) {
		TEMPORARY_TEXT(msg)
		WRITE_TO(msg, "member '%S' missing", key);
		JSON__validation_error(errs, msg, location);
		DISCARD_TEXT(msg)
		outcome = FALSE;
	}

}
#line 933 "inweb/foundation-module/Chapter 4/JSON.w"
;
	}

}
#line 881 "inweb/foundation-module/Chapter 4/JSON.w"
;
	return outcome;

}
#line 856 "inweb/foundation-module/Chapter 4/JSON.w"
;
	internal_error("bad single requirement");
}

#line 999 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_requirement *JSON__decode_req(text_stream *T, dictionary *known_names) {
	return JSON__decode_req_range(T, 0, Str__len(T), known_names);
}

#line 1007 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_requirement *JSON__decode_req_range(text_stream *T, int from, int to,
	dictionary *known_names) {
	int first_nws = -1, last_nws = -1;
	inchar32_t first_c = 0, last_c = 0;
	
{
#line 1125 "inweb/foundation-module/Chapter 4/JSON.w"
	for (int i=from; i<to; i++)
		if (Characters__is_whitespace(Str__get_at(T, i)) == FALSE) {
			first_nws = i; break;
		}
	for (int i=to-1; i>=from; i--)
		if (Characters__is_whitespace(Str__get_at(T, i)) == FALSE) {
			last_nws = i; break;
		}
	first_c = Str__get_at(T, first_nws);
	last_c = Str__get_at(T, last_nws);

}
#line 1011 "inweb/foundation-module/Chapter 4/JSON.w"
;
	if (first_c == '(') {
		if (last_c != ')')
			return JSON__single_choice(JSON__error_sr(TL_IS_53));
		from = first_nws + 1;
		to = last_nws;
		JSON_requirement *req = NULL;
		NextEntry: ;
		int first_pipe = -1, bl = 0;
		for (int i=from, quoted = FALSE; i<to; i++) {
			inchar32_t c = Str__get_at(T, i);
			switch (c) {
				case '"': quoted = (quoted)?FALSE:TRUE; break;
				case '\\': if (quoted) i++; break;
				case '|': if ((first_pipe < 0) && (bl == 0)) first_pipe = i; break;
				case '[': case '{': case '(': if (quoted == FALSE) bl++; break;
				case ']': case '}': case ')': if (quoted == FALSE) bl--; break;
			}
		}
		if (first_pipe >= 0) {
			req = JSON__decode_req_alternative(req, T, from, first_pipe, known_names);
			from = first_pipe + 1;
			goto NextEntry;
		}
		return JSON__decode_req_alternative(req, T, from, to, known_names);
	}
	return JSON__single_choice(JSON__decode_sreq_range(T, from, to, known_names));
}

#line 1040 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_requirement *JSON__decode_req_alternative(JSON_requirement *req, text_stream *T,
	int from, int to, dictionary *known_names) {
	JSON_single_requirement *sing = JSON__decode_sreq_range(T, from, to, known_names);
	return JSON__add_alternative(req, sing);
}

#line 1052 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_single_requirement *JSON__decode_sreq_range(text_stream *T, int from, int to,
	dictionary *known_names) {
	int first_nws = -1, last_nws = -1;
	inchar32_t first_c = 0, last_c = 0;
	
{
#line 1125 "inweb/foundation-module/Chapter 4/JSON.w"
	for (int i=from; i<to; i++)
		if (Characters__is_whitespace(Str__get_at(T, i)) == FALSE) {
			first_nws = i; break;
		}
	for (int i=to-1; i>=from; i--)
		if (Characters__is_whitespace(Str__get_at(T, i)) == FALSE) {
			last_nws = i; break;
		}
	first_c = Str__get_at(T, first_nws);
	last_c = Str__get_at(T, last_nws);

}
#line 1056 "inweb/foundation-module/Chapter 4/JSON.w"
;
	if (first_nws < 0) return JSON__error_sr(TL_IS_54);
	switch (first_c) {
		case '[':
			if (last_c != ']') return JSON__error_sr(TL_IS_55);
			JSON_single_requirement *array_sr = JSON__require_type(ARRAY_JSONTYPE);
			return JSON__decode_req_array(array_sr, T, first_nws+1, last_nws, known_names);
		case '{':
			if (last_c != '}') return JSON__error_sr(TL_IS_56);
			JSON_single_requirement *obj_sr = JSON__require_type(OBJECT_JSONTYPE);
			return JSON__decode_req_object(obj_sr, T, first_nws+1, last_nws, known_names);
		case '<':
			if (last_c != '>') return JSON__error_sr(TL_IS_57);
			JSON_requirement *known = NULL;
			TEMPORARY_TEXT(name)
			for (int i = first_nws+1; i<last_nws; i++)
				PUT_TO(name, Str__get_at(T, i));
			if (known_names) {
				dict_entry *de = Dictionaries__find(known_names, name);
				if (de == NULL) return JSON__error_sr(TL_IS_58);
				known = de->value;
			} else {
				return JSON__error_sr(TL_IS_59);
			}
			DISCARD_TEXT(name)
			if (known) return JSON__require_requirement(known);
			return NULL;
	}

	int require_value = FALSE;

	if ((first_c == '"') || (first_c == '-') || (Characters__isdigit(first_c)))
		require_value = TRUE;
	if ((Str__includes_at(T, first_nws, TL_IS_60)) && (last_nws - first_nws == 3))
		require_value = TRUE;
	if ((Str__includes_at(T, first_nws, TL_IS_61)) && (last_nws - first_nws == 4))
		require_value = TRUE;
	if ((Str__includes_at(T, first_nws, TL_IS_62)) && (last_nws - first_nws == 3))
		require_value = TRUE;

	if (require_value) {
		JSON_value *value = JSON__decode_range(T, from, to, NULL);
		if (value->JSON_type == ERROR_JSONTYPE) {
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "JSON value error: %S", value->if_error);
			JSON_single_requirement *sing = JSON__error_sr(err);
			DISCARD_TEXT(err)
			return sing;
		}
		return JSON__require_value(value);
	}

	if ((Str__includes_at(T, first_nws, TL_IS_63)) && (last_nws - first_nws == 5))
		return JSON__require_type(NUMBER_JSONTYPE);
	if ((Str__includes_at(T, first_nws, TL_IS_64)) && (last_nws - first_nws == 5))
		return JSON__require_type(DOUBLE_JSONTYPE);
	if ((Str__includes_at(T, first_nws, TL_IS_65)) && (last_nws - first_nws == 5))
		return JSON__require_type(STRING_JSONTYPE);
	if ((Str__includes_at(T, first_nws, TL_IS_66)) && (last_nws - first_nws == 6))
		return JSON__require_type(BOOLEAN_JSONTYPE);

	text_stream *msg = Str__new();
	WRITE_TO(msg, "unknown JSON type '");
	for (int i=first_nws; i<last_nws; i++) PUT_TO(msg, Str__get_at(T, i));
	WRITE_TO(msg, "'");
	return JSON__error_sr(msg);
}

#line 1139 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_single_requirement *JSON__decode_req_array(JSON_single_requirement *array_sr,
	text_stream *T, int from, int to, dictionary *known_names) {
	int content = FALSE;
	for (int i=from; i<to; i++)
		if (Characters__is_whitespace(Str__get_at(T, i)) == FALSE)
			content = TRUE;
	if (content == FALSE) return array_sr;
	while ((to > from) && (Characters__is_whitespace(Str__get_at(T, to-1)))) to--;
	if (Str__get_at(T, to-1) == '*') {
		to--;
		return JSON__require_array_of(JSON__decode_req_range(T, from, to, known_names));
	}
	NextEntry: ;
	int first_comma = -1, bl = 0;
	for (int i=from, quoted = FALSE; i<to; i++) {
		inchar32_t c = Str__get_at(T, i);
		switch (c) {
			case '"': quoted = (quoted)?FALSE:TRUE; break;
			case '\\': if (quoted) i++; break;
			case ',': if ((quoted == FALSE) && ((first_comma < 0) && (bl == 0)))
					first_comma = i;
				break;
			case '[': case '{': case '(': if (quoted == FALSE) bl++; break;
			case ']': case '}': case ')': if (quoted == FALSE) bl--; break;
		}
	}
	if (first_comma >= 0) {
		array_sr = JSON__decode_req_array_entry(array_sr, T, from, first_comma, known_names);
		from = first_comma + 1;
		goto NextEntry;
	}
	return JSON__decode_req_array_entry(array_sr, T, from, to, known_names);
}

#line 1173 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_single_requirement *JSON__decode_req_array_entry(JSON_single_requirement *array_sr,
	text_stream *T, int from, int to, dictionary *known_names) {
	JSON_requirement *req = JSON__decode_req_range(T, from, to, known_names);
	JSON__require_entry(array_sr, req);
	return array_sr;
}

#line 1183 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_single_requirement *JSON__decode_req_object(JSON_single_requirement *obj,
	text_stream *T, int from, int to, dictionary *known_names) {
	int content = FALSE;
	for (int i=from; i<to; i++)
		if (Characters__is_whitespace(Str__get_at(T, i)) == FALSE)
			content = TRUE;
	if (content == FALSE) return obj;
	NextEntry: ;
	int first_comma = -1, bl = 0;
	for (int i=from, quoted = FALSE; i<to; i++) {
		inchar32_t c = Str__get_at(T, i);
		switch (c) {
			case '"': quoted = (quoted)?FALSE:TRUE; break;
			case '\\': if (quoted) i++; break;
			case ',': if ((quoted == FALSE) && ((first_comma < 0) && (bl == 0)))
					first_comma = i;
				break;
			case '[': case '{': case '(': if (quoted == FALSE) bl++; break;
			case ']': case '}': case ')': if (quoted == FALSE) bl--; break;
		}
	}
	if (first_comma >= 0) {
		obj = JSON__decode_req_object_entry(obj, T, from, first_comma, known_names);
		from = first_comma + 1;
		goto NextEntry;
	}
	return JSON__decode_req_object_entry(obj, T, from, to, known_names);
}

#line 1212 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_single_requirement *JSON__decode_req_object_entry(JSON_single_requirement *obj,
	text_stream *T, int from, int to, dictionary *known_names) {
	int optional = FALSE;
	while (Characters__is_whitespace(Str__get_at(T, from))) from++;
	if (Str__get_at(T, from) == '?') { optional = TRUE; from++; }
	while (Characters__is_whitespace(Str__get_at(T, from))) from++;
	if (Str__get_at(T, from) != '"')
		return JSON__error_sr(TL_IS_67);
	from++;
	int ended = FALSE;
	TEMPORARY_TEXT(key)
	while (from < to) {
		inchar32_t c = Str__get_at(T, from++);
		if (c == '\"') { ended = TRUE; break; }
		PUT_TO(key, c);
		if ((c == '\\') && (from+1 < to)) {
			c = Str__get_at(T, from++);
			PUT_TO(key, c);
		}
	}
	if (ended == FALSE) return JSON__error_sr(TL_IS_68);
	while (Characters__is_whitespace(Str__get_at(T, from))) from++;
	if ((from >= to) || (Str__get_at(T, from) != ':'))
		return JSON__error_sr(TL_IS_69);
	from++;
	if (JSON__look_up_pair(obj, key)) return JSON__error_sr(TL_IS_70);
	JSON_requirement *req = JSON__decode_req_range(T, from, to, known_names);
	if (optional) JSON__allow_pair(obj, key, req);
	else JSON__require_pair(obj, key, req);
	DISCARD_TEXT(key)
	return obj;
}

#line 1260 "inweb/foundation-module/Chapter 4/JSON.w"
void JSON__encode_req(OUTPUT_STREAM, JSON_requirement *req) {
	JSON__encode_req_r(OUT, req);
}

#line 1264 "inweb/foundation-module/Chapter 4/JSON.w"
void JSON__encode_req_r(OUTPUT_STREAM, JSON_requirement *req) {
	if (req == NULL) internal_error("no JSON value supplied");
	int L = LinkedLists__len(req->alternatives);
	if (L > 1) WRITE("( ");
	int c = 0;
	JSON_single_requirement *sing;
	LOOP_OVER_LINKED_LIST(sing, JSON_single_requirement, req->alternatives) {
		if (c++ > 0) WRITE(" | ");
		JSON__encode_sreq_r(OUT, sing);
	}
	if (L > 1) WRITE(" )");
}

#line 1277 "inweb/foundation-module/Chapter 4/JSON.w"
void JSON__encode_sreq_r(OUTPUT_STREAM, JSON_single_requirement *sing) {
	if (sing->this_requirement) JSON__encode_req_r(OUT, sing->this_requirement);
	if (sing->this_value) JSON__encode(OUT, sing->this_value);
	if (sing->this_type) JSON__encode_type(OUT, sing->this_type);
}

#line 1283 "inweb/foundation-module/Chapter 4/JSON.w"
void JSON__encode_type(OUTPUT_STREAM, JSON_type *type) {
	switch (type->JSON_type) {
		case ARRAY_JSONTYPE: {
			WRITE("[");
			if (type->all_if_list) {
				WRITE(" ");
				JSON__encode_req_r(OUT, type->all_if_list);
				WRITE("* ");
			} else {
				int count = 0;
				JSON_requirement *E_req;
				LOOP_OVER_LINKED_LIST(E_req, JSON_requirement, type->if_list) {
					if (count++ > 0) WRITE(",");
					WRITE(" ");
					JSON__encode_req_r(OUT, E_req);
				}
				if (count > 0) WRITE(" ");
			}
			WRITE("]");
			break;
		}
		case OBJECT_JSONTYPE: {
			WRITE("{\n"); INDENT;
			int count = 0;
			text_stream *key;
			LOOP_OVER_LINKED_LIST(key, text_stream, type->list_if_object) {
				if (count++ > 0) WRITE(",\n");
				JSON_pair_requirement *pr =
					Dictionaries__read_value(type->dictionary_if_object, key);
				if (pr == NULL) internal_error("broken JSON req dictionary");
				if (pr->optional) WRITE("?");
				WRITE("\"");
				JSON__encode_string(OUT, key);
				WRITE("\": ");
				JSON__encode_req_r(OUT, pr->req);
			}
			if (count > 0) WRITE("\n");
			OUTDENT; WRITE("}");
			break;
		}
		default: JSON__write_type(OUT, type->JSON_type);
	}
}

#line 1362 "inweb/foundation-module/Chapter 4/JSON.w"
dictionary *JSON__read_requirements_file(dictionary *known, filename *F) {
	if (known == NULL) known = Dictionaries__new(32, FALSE);
	JSON_rrf_state state;
	state.name = Str__new();
	state.defn = Str__new();
	state.dict = known;
	TextFiles__read(F, FALSE, "unable to read file of JSON requirements", TRUE,
		&JSON__read_requirements_file_helper, NULL, (void *) &state);
	JSON__process_req_defn(&state);
	return known;
}

#line 1374 "inweb/foundation-module/Chapter 4/JSON.w"
void JSON__read_requirements_file_helper(text_stream *text, text_file_position *tfp,
	void *v_state) {
	JSON_rrf_state *state = (JSON_rrf_state *) v_state;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, text, U" *<(%C+)> *::= *(%c*)")) {
		JSON__process_req_defn(state);
		WRITE_TO(state->name, "%S", mr.exp[0]);
		WRITE_TO(state->defn, "%S", mr.exp[1]);
		state->at = *tfp;
	} else if (Regexp__match(&mr, text, U" *!%c*")) {
		
	} else if (Regexp__match(&mr, text, U" *")) {
		
	} else if (Str__len(state->name) > 0) {
		WRITE_TO(state->defn, "%S\n", text);
	} else {
		Errors__in_text_file_S(TL_IS_71, tfp);
	}
}

#line 1398 "inweb/foundation-module/Chapter 4/JSON.w"
void JSON__process_req_defn(JSON_rrf_state *state) {
	if (Str__len(state->name) > 0) {
		JSON_requirement *req =
			JSON__decode_printing_errors(state->defn, state->dict, &(state->at));
		if (req) {
			dict_entry *de = Dictionaries__create(state->dict, state->name);
			if (de) de->value = req;
		}
	}
	Str__clear(state->name);
	Str__clear(state->defn);
}

#line 1411 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_requirement *JSON__decode_printing_errors(text_stream *defn, dictionary *dict,
	text_file_position *tfp) {
	JSON_requirement *req = JSON__decode_req(defn, dict);
	if (req == NULL) internal_error("decode_req returned NULL");
	int errors_found = FALSE;
	JSON_single_requirement *sing;
	LOOP_OVER_LINKED_LIST(sing, JSON_single_requirement, req->alternatives) {
		if ((sing->this_type) && (sing->this_type->JSON_type == ERROR_JSONTYPE)) {
			TEMPORARY_TEXT(err)
			WRITE_TO(err, "JSON requirement error: %S", sing->this_type->if_error);
			Errors__in_text_file_S(err, tfp);
			errors_found = TRUE;
			DISCARD_TEXT(err)
		}
	}
	if (errors_found == FALSE) return req;
	return NULL;
}

#line 1430 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_requirement *JSON__look_up_requirements(dictionary *known, text_stream *name) {
	dict_entry *de = Dictionaries__find(known, name);
	if (de == NULL) return NULL;
	return de->value;
}

#line 8 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__header(OUTPUT_STREAM, text_stream *title, filename *css1, filename *css2,
	filename *js1, filename *js2, void *state) {
	HTML__declare_as_HTML(OUT, FALSE);
	HTML__begin_head(OUT, NULL);
	HTML__title(OUT, title);
	if (css1) HTML__incorporate_CSS(OUT, css1);
	if (css2) HTML__incorporate_CSS(OUT, css2);
	if (js1) HTML__incorporate_javascript(OUT, TRUE, js1);
	if (js2) HTML__incorporate_javascript(OUT, TRUE, js2);
	#ifdef ADDITIONAL_SCRIPTING_HTML_CALLBACK
	ADDITIONAL_SCRIPTING_HTML_CALLBACK(OUT, state);
	#endif
	HTML__end_head(OUT);
	HTML__begin_body(OUT, NULL);
}

#line 24 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__footer(OUTPUT_STREAM) {
	WRITE("\n");
	HTML__end_body(OUT);
}

#line 61 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__declare_as_HTML(OUTPUT_STREAM, int XHTML) {
	HTML_file_state *hs = CREATE(HTML_file_state);
	hs->XHTML_flag = XHTML;
	hs->tag_stack = NEW_LIFO_STACK(HTML_tag);
	hs->CSS_included = 0;
	hs->JS_included = 0;
	Streams__declare_as_HTML(OUT, hs);
}

#line 75 "inweb/foundation-module/Chapter 5/HTML.w"
int unique_xref = 0;

#line 83 "inweb/foundation-module/Chapter 5/HTML.w"
int HTML__push_tag(OUTPUT_STREAM, char *tag, char *fn, int lc) {
	int u = unique_xref++;
	HTML_file_state *hs = Streams__get_HTML_file_state(OUT);
	if (hs) {
		HTML_tag *ht = CREATE(HTML_tag);
		ht->tag_name = tag;
		ht->tag_xref = u;
		ht->from_filename = fn;
		ht->from_line = lc;
		PUSH_TO_LIFO_STACK(ht, HTML_tag, hs->tag_stack);
	}
	return u;
}

#line 98 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__pop_tag(OUTPUT_STREAM, char *tag, char *fn, int lc) {
	HTML_file_state *hs = Streams__get_HTML_file_state(OUT);
	if (hs) {
		if (LIFO_STACK_EMPTY(HTML_tag, hs->tag_stack)) {
			LOG("Trying to close %s at line %d of '%s', but:\n", tag, lc, fn);
			tag_error("closed HTML tag which wasn't open");
		} else {
			HTML_tag *ht = TOP_OF_LIFO_STACK(HTML_tag, hs->tag_stack);
			if ((ht == NULL) || (strcmp(tag, ht->tag_name) != 0)) {
				LOG("Trying to close %s at line %d of '%s', but:\n", tag, lc, fn);
				tag_error("closed HTML tag which wasn't open");
			}
			POP_LIFO_STACK(HTML_tag, hs->tag_stack);
		}
	}
}

#line 118 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__completed(OUTPUT_STREAM) {
	HTML_file_state *hs = Streams__get_HTML_file_state(OUT);
	if ((hs) && (LIFO_STACK_EMPTY(HTML_tag, hs->tag_stack) == FALSE)) {
		tag_error("HTML tags still open");
	}
}

#line 150 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__tag(OUTPUT_STREAM, char *tag, text_stream *details) {
	WRITE("<%s", tag);
	if (Str__len(details) > 0) WRITE(" %S", details);
	HTML_file_state *hs = Streams__get_HTML_file_state(OUT);
	if ((hs) && (hs->XHTML_flag)) WRITE(" /");
	WRITE(">");
	if (HTML__tag_formatting(tag) >= 1) WRITE("\n");
}

#line 159 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__tag_sc(OUTPUT_STREAM, char *tag, text_stream *details) {
	WRITE("<%s", tag);
	if (Str__len(details) > 0) WRITE(" %S", details);
	WRITE(" />");
	if (HTML__tag_formatting(tag) >= 1) WRITE("\n");
}

#line 166 "inweb/foundation-module/Chapter 5/HTML.w"
int HTML__tag_formatting(char *tag) {
	if (strcmp(tag, "meta") == 0) return 1;
	if (strcmp(tag, "link") == 0) return 1;
	if (strcmp(tag, "hr") == 0) return 1;
	if (strcmp(tag, "br") == 0) return 1;

	return 0;
}

#line 175 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__open(OUTPUT_STREAM, char *tag, text_stream *details, char *fn, int lc) {
	int f = HTML__pair_formatting(tag);
	HTML__push_tag(OUT, tag, fn, lc);
	WRITE("<%s", tag);
	if (Str__len(details) > 0) WRITE(" %S", details);
	WRITE(">");
	if (f >= 2) { WRITE("\n"); INDENT; }
}

#line 184 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__close(OUTPUT_STREAM, char *tag, char *fn, int lc) {
	int f = HTML__pair_formatting(tag);
	if (f >= 3) WRITE("\n");
	if (f >= 2) OUTDENT;
	WRITE("</%s>", tag);
	HTML__pop_tag(OUT, tag, fn, lc);
	if (f >= 1) WRITE("\n");
}

#line 193 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__open_indented_p(OUTPUT_STREAM, int depth, char *class) {
	int margin = depth;
	if (margin < 1) internal_error("minimal HTML indentation is 1");
	if (margin > 9) margin = 9;
	HTML_OPEN_WITH("p", "class=\"%sin%d\"", class, margin);
	while (depth > 9) { depth--; WRITE("&nbsp;&nbsp;&nbsp;&nbsp;"); }
}

#line 201 "inweb/foundation-module/Chapter 5/HTML.w"
int HTML__pair_formatting(char *tag) {
	if (strcmp(tag, "td") == 0) return 3;

	if (strcmp(tag, "head") == 0) return 2;
	if (strcmp(tag, "body") == 0) return 2;
	if (strcmp(tag, "div") == 0) return 2;
	if (strcmp(tag, "table") == 0) return 2;
	if (strcmp(tag, "tr") == 0) return 2;
	if (strcmp(tag, "script") == 0) return 2;
	if (strcmp(tag, "style") == 0) return 2;

	if (strcmp(tag, "html") == 0) return 1;
	if (strcmp(tag, "p") == 0) return 1;
	if (strcmp(tag, "title") == 0) return 1;
	if (strcmp(tag, "blockquote") == 0) return 1;

	return 0;
}

#line 223 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__begin_head(OUTPUT_STREAM, filename *CSS_file) {
	HTML_file_state *hs = Streams__get_HTML_file_state(OUT);
	if ((hs) && (hs->XHTML_flag)) {
		WRITE("<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.1//EN\" ");
		WRITE("\"http://www.w3.org/TR/xhtml11/DTD/xhtml11.dtd\">\n");
		HTML_OPEN_WITH("html", "xmlns=\"http://www.w3.org/1999/xhtml\"");
	} else {
		WRITE("<!DOCTYPE html PUBLIC \"-//W3C//DTD HTML 4.01 Transitional//EN\" ");
		WRITE("\"http://www.w3.org/TR/html4/loose.dtd\">\n");
		HTML_OPEN("html");
	}
	WRITE("\n");
	HTML_OPEN("head");
	HTML_TAG_WITH("meta", "http-equiv=\"Content-Type\" content=\"text/html; charset=UTF-8\"");
	if (CSS_file)
		HTML_TAG_WITH("link", "href=\"%/f\" rel=\"stylesheet\" type=\"text/css\"", CSS_file);
}

#line 241 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__end_head(OUTPUT_STREAM) {
	HTML_CLOSE("head");
}

#line 246 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__title(OUTPUT_STREAM, text_stream *title) {
	HTML_OPEN("title");
	WRITE("%S", title);
	HTML_CLOSE("title");
}

#line 255 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__open_javascript(OUTPUT_STREAM, int define_project) {
	HTML_OPEN_WITH("script", "type=\"text/javascript\"");
	if (define_project) {
		WRITE("function project() {\n"); INDENT;
		WRITE("return window.Project;\n");
		OUTDENT; WRITE("}\n");
	}
}

#line 264 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__close_javascript(OUTPUT_STREAM) {
	HTML_CLOSE("script");
}

#line 268 "inweb/foundation-module/Chapter 5/HTML.w"
dictionary *HTML_incorporation_cache = NULL;

#line 270 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__incorporate_javascript(OUTPUT_STREAM, int define_project, filename *M) {
	HTML__open_javascript(OUT, define_project);
	if (HTML_incorporation_cache == NULL)
		HTML_incorporation_cache = Dictionaries__new(32, TRUE);
	TEMPORARY_TEXT(key)
	WRITE_TO(key, "%f", M);
	text_stream *existing_entry = Dictionaries__get_text(HTML_incorporation_cache, key);
	if (existing_entry) {
		WRITE("%S", existing_entry);
	} else {
		text_stream *new_entry = Dictionaries__create_text(HTML_incorporation_cache, key);
		HTML__incorporate_javascript_from_file(new_entry, M);
		WRITE("%S", new_entry);
	}
	DISCARD_TEXT(key)
	HTML__close_javascript(OUT);
	HTML_file_state *hs = Streams__get_HTML_file_state(OUT);
	if (hs) hs->JS_included++;
}

#line 290 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__incorporate_javascript_from_file(OUTPUT_STREAM, filename *M) {
	if (TextFiles__read(M, FALSE, NULL, FALSE, HTML__incorporate_helper, NULL, OUT) == FALSE) {
		WRITE_TO(STDERR, "%f", M);
		internal_error("Unable to open model JS material for reading");
	}
}

#line 297 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__open_CSS(OUTPUT_STREAM) {
	HTML_OPEN_WITH("style", "type=\"text/css\"");
	WRITE("<!--\n");
}

#line 302 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__close_CSS(OUTPUT_STREAM) {
	WRITE("-->\n");
	HTML_CLOSE("style");
}

#line 307 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__incorporate_CSS(OUTPUT_STREAM, filename *M) {
	if (HTML_incorporation_cache == NULL)
		HTML_incorporation_cache = Dictionaries__new(32, TRUE);
	TEMPORARY_TEXT(key)
	WRITE_TO(key, "%f", M);
	text_stream *existing_entry = Dictionaries__get_text(HTML_incorporation_cache, key);
	if (existing_entry) {
		WRITE("%S", existing_entry);
	} else {
		text_stream *new_entry = Dictionaries__create_text(HTML_incorporation_cache, key);
		HTML__incorporate_CSS_from_file(new_entry, M);
		WRITE("%S", new_entry);
	}
	DISCARD_TEXT(key)
	HTML_file_state *hs = Streams__get_HTML_file_state(OUT);
	if (hs) hs->CSS_included++;
}

#line 325 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__incorporate_CSS_from_file(OUTPUT_STREAM, filename *M) {
	HTML__open_CSS(OUT);
	if (TextFiles__read(M, FALSE, NULL, FALSE, HTML__incorporate_helper, NULL, OUT) == FALSE) {
		WRITE_TO(STDERR, "CSS filename: %f\n", M);
		internal_error("Unable to open model CSS material for reading");
	}
	HTML__close_CSS(OUT);
}

#line 334 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__incorporate_HTML(OUTPUT_STREAM, filename *M) {
	if (HTML_incorporation_cache == NULL)
		HTML_incorporation_cache = Dictionaries__new(32, TRUE);
	TEMPORARY_TEXT(key)
	WRITE_TO(key, "%f", M);
	text_stream *existing_entry = Dictionaries__get_text(HTML_incorporation_cache, key);
	if (existing_entry) {
		WRITE("%S", existing_entry);
	} else {
		text_stream *new_entry = Dictionaries__create_text(HTML_incorporation_cache, key);
		HTML__incorporate_HTML_from_file(new_entry, M);
		WRITE("%S", new_entry);
	}
	DISCARD_TEXT(key)
}

#line 350 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__incorporate_HTML_from_file(OUTPUT_STREAM, filename *M) {
	if (TextFiles__read(M, FALSE, NULL, FALSE, HTML__incorporate_helper, NULL, OUT) == FALSE)
		internal_error("Unable to open model HTML material for reading");
}

#line 358 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__incorporate_helper(text_stream *line_of_template,
	text_file_position *tfp, void *OUT) {
	WRITE("%S\n", line_of_template);
}

#line 366 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__begin_body(OUTPUT_STREAM, text_stream *class) {
	if (class) HTML_OPEN_WITH("body", "class=\"%S\"", class)
	else HTML_OPEN("body");
}

#line 371 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__end_body(OUTPUT_STREAM) {
	HTML_CLOSE("body");
	HTML_CLOSE("html");
}

#line 379 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__begin_div_with_id(OUTPUT_STREAM, char *id) {
	HTML_OPEN_WITH("div", "id=\"%s\"", id);
}

#line 383 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__begin_div_with_class(OUTPUT_STREAM, char *cl) {
	HTML_OPEN_WITH("div", "class=\"%s\"", cl);
}

#line 387 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__begin_div_with_class_and_id(OUTPUT_STREAM, char *cl, char *id, int hide) {
	if (hide) HTML_OPEN_WITH("div", "class=\"%s\" id=\"%s\" style=\"display: none;\"", cl, id)
	else HTML_OPEN_WITH("div", "class=\"%s\" id=\"%s\"", cl, id);
}

#line 392 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__begin_div_with_id_S(OUTPUT_STREAM, text_stream *id, char *fn, int lc) {
	TEMPORARY_TEXT(details)
	WRITE_TO(details, "id=\"%S\"", id);
	HTML__open(OUT, "div", details, fn, lc);
	DISCARD_TEXT(details)
}

#line 399 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__begin_div_with_class_S(OUTPUT_STREAM, text_stream *cl, char *fn, int lc) {
	TEMPORARY_TEXT(details)
	WRITE_TO(details, "class=\"%S\"", cl);
	HTML__open(OUT, "div", details, fn, lc);
	DISCARD_TEXT(details)
}

#line 406 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__begin_div_with_class_and_id_S(OUTPUT_STREAM, text_stream *cl,
	text_stream *id, int hide, char *fn, int lc) {
	TEMPORARY_TEXT(details)
	WRITE_TO(details, "class=\"%S\" id=\"%S\"", cl, id);
	if (hide) WRITE_TO(details, " style=\"display: none;\"");
	HTML__open(OUT, "div", details, fn, lc);
	DISCARD_TEXT(details)
}

#line 415 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__end_div(OUTPUT_STREAM) {
	HTML_CLOSE("div");
}

#line 422 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__image(OUTPUT_STREAM, filename *F) {
	HTML_TAG_WITH("img", "src=\"%/f\"", F);
}

#line 426 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__image_to_dimensions(OUTPUT_STREAM, filename *F, text_stream *A, int w, int h) {
	if (Str__len(A) == 0) A = Filenames__get_leafname(F);
	if ((w > 0) && (h > 0)) {
		HTML_TAG_WITH("img", "src=\"%/f\" alt=\"%S\" width=\"%d\" height=\"%d\"", F, A, w, h);
	} else if (w > 0) {
		HTML_TAG_WITH("img", "src=\"%/f\" alt=\"%S\" width=\"%d\"", F, A, w);
	} else if (h > 0) {
		HTML_TAG_WITH("img", "src=\"%/f\" alt=\"%S\" height=\"%d\"", F, A, h);
	} else {
		HTML_TAG_WITH("img", "src=\"%/f\" alt=\"%S\"", F, A);
	}
}

#line 444 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__icon_with_tooltip(OUTPUT_STREAM, text_stream *icon_name,
	text_stream *tip, text_stream *tip2) {
	TEMPORARY_TEXT(img)
	WRITE_TO(img, "border=0 src=%S ", icon_name);
	if (tip) {
		WRITE_TO(img, "title=\"%S", tip);
		if (tip2) WRITE_TO(img, " %S", tip2);
		WRITE_TO(img, "\"");
	}
	HTML_TAG_WITH("img", "%S", img);
	DISCARD_TEXT(img)
}

#line 460 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__anchor(OUTPUT_STREAM, text_stream *id) {
	HTML_OPEN_WITH("a", "id=\"%S\"", id); HTML_CLOSE("a");
}

#line 464 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__anchor_with_class(OUTPUT_STREAM, text_stream *id, text_stream *cl) {
	HTML_OPEN_WITH("a", "id=\"%S\" class=\"%S\"", id, cl); HTML_CLOSE("a");
}

#line 468 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__begin_link(OUTPUT_STREAM, text_stream *to) {
	HTML_OPEN_WITH("a", "href=\"%S\"", to);
}

#line 472 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__begin_download_link(OUTPUT_STREAM, text_stream *to) {
	HTML_OPEN_WITH("a", "href=\"%S\" download", to);
}

#line 476 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__begin_link_with_class(OUTPUT_STREAM, text_stream *cl, text_stream *to) {
	HTML__begin_link_with_class_onclick(OUT, cl, to, NULL);
}

#line 480 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__begin_link_with_class_title(OUTPUT_STREAM, text_stream *cl, text_stream *to, text_stream *ti) {
	HTML__begin_link_with_class_title_onclick(OUT, cl, to, ti, NULL);
}

#line 484 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__begin_link_with_class_onclick(OUTPUT_STREAM, text_stream *cl, text_stream *to, text_stream *on) {
	HTML__begin_link_with_class_title_onclick(OUT, cl, to, NULL, on);
}

#line 488 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__begin_link_with_class_title_onclick(OUTPUT_STREAM, text_stream *cl, text_stream *to, text_stream *ti, text_stream *on) {
	TEMPORARY_TEXT(extras)
	WRITE_TO(extras, "class=\"%S\"", cl);
	if (Str__len(ti) > 0) WRITE_TO(extras, " title=\"%S\"", ti);
	if (Str__len(on) > 0) WRITE_TO(extras, " onclick=\"%S\"", on);
	HTML_OPEN_WITH("a", "href=\"%S\" %S", to, extras);
	DISCARD_TEXT(extras)
}

#line 497 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__end_link(OUTPUT_STREAM) {
	HTML_CLOSE("a");
}

#line 505 "inweb/foundation-module/Chapter 5/HTML.w"
pathname *abbreviate_links_within = NULL;
void HTML__set_link_abbreviation_path(pathname *P) {
	abbreviate_links_within = P;
}
pathname *HTML__get_link_abbreviation_path(void) {
	return abbreviate_links_within;
}

#line 517 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__begin_plain_html_table(OUTPUT_STREAM) {
	HTML__begin_html_table(OUT, NULL, FALSE, 0, 0, 0, 0, 0);
}

#line 521 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__begin_wide_html_table(OUTPUT_STREAM) {
	HTML__begin_html_table(OUT, NULL, TRUE, 0, 0, 0, 0, 0);
}

#line 528 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__begin_html_table(OUTPUT_STREAM, text_stream *classname, int full_width,
	int border, int cellspacing, int cellpadding, int height, int width) {
	TEMPORARY_TEXT(tab)
	WRITE_TO(tab, "border=\"%d\" cellspacing=\"%d\" cellpadding=\"%d\"",
		border, cellspacing, cellpadding);
	if (Str__len(classname) > 0) WRITE_TO(tab, " class=\"%S\"", classname);
	if (full_width) WRITE_TO(tab, " width=100%%");
	if (width > 0) WRITE_TO(tab, " width=\"%d\"", width);
	if (height > 0) WRITE_TO(tab, " height=\"%d\"", height);
	HTML_OPEN_WITH("table", "%S", tab);
	DISCARD_TEXT(tab)
}
void HTML__begin_html_table_bg(OUTPUT_STREAM, text_stream *classname, int full_width,
	int border, int cellspacing, int cellpadding, int height, int width, text_stream *bg) {
	TEMPORARY_TEXT(tab)
	WRITE_TO(tab, "border=\"%d\" cellspacing=\"%d\" cellpadding=\"%d\"",
		border, cellspacing, cellpadding);
	if (Str__len(bg) > 0) WRITE_TO(tab, " background=\"inform:/%S\"", bg);
	if (Str__len(classname) > 0) WRITE_TO(tab, " class=\"%S\"", classname);
	if (full_width) WRITE_TO(tab, " width=100%%");
	if (width > 0) WRITE_TO(tab, " width=\"%d\"", width);
	if (height > 0) WRITE_TO(tab, " height=\"%d\"", height);
	HTML_OPEN_WITH("table", "%S", tab);
	DISCARD_TEXT(tab)
}
void HTML__first_html_column(OUTPUT_STREAM, int width) {
	HTML_OPEN("tr");
	if (width > 0) HTML_OPEN_WITH("td", "align=\"left\" valign=\"top\" width=\"%d\"", width)
	else HTML_OPEN_WITH("td", "align=\"left\" valign=\"top\"");
}
void HTML__first_html_column_nowrap(OUTPUT_STREAM, int width, text_stream *classname) {
	if (Str__len(classname) > 0)
		HTML_OPEN_WITH("tr", "class=\"%S\"", classname)
	else
		HTML_OPEN("tr");
	TEMPORARY_TEXT(col)
	WRITE_TO(col, "style=\"white-space:nowrap;\" align=\"left\" valign=\"top\" height=\"20\"");
	if (width > 0) WRITE_TO(col, " width=\"%d\"", width);
	HTML_OPEN_WITH("td", "%S", col);
	DISCARD_TEXT(col)
}
void HTML__first_html_column_spaced(OUTPUT_STREAM, int width) {
	HTML_OPEN("tr");
	TEMPORARY_TEXT(col)
	WRITE_TO(col, "style=\"padding-top: 3px;\" align=\"left\" valign=\"top\"");
	if (width > 0) WRITE_TO(col, " width=\"%d\"", width);
	HTML_OPEN_WITH("td", "%S", col);
	DISCARD_TEXT(col)
}
void HTML__first_html_column_coloured(OUTPUT_STREAM, int width, text_stream *classname,
	int cs) {
	if (Str__len(classname) > 0)
		HTML_OPEN_WITH("tr", "class=\"%S\"", classname)
	else
		HTML_OPEN("tr");
	TEMPORARY_TEXT(col)
	WRITE_TO(col, "nowrap=\"nowrap\" align=\"left\" valign=\"top\"");
	if (width > 0) WRITE_TO(col, " width=\"%d\"", width);
	if (cs > 0) WRITE_TO(col, " colspan=\"%d\"", cs);
	HTML_OPEN_WITH("td", "%S", col);
	DISCARD_TEXT(col)
}
void HTML__next_html_column(OUTPUT_STREAM, int width) {
	WRITE("&nbsp;&nbsp;&nbsp;&nbsp;");
	HTML_CLOSE("td");
	if (width > 0) HTML_OPEN_WITH("td", "align=\"left\" valign=\"top\" width=\"%d\"", width)
	else HTML_OPEN_WITH("td", "align=\"left\" valign=\"top\"");
}
void HTML__next_html_column_centred(OUTPUT_STREAM, int width) {
	WRITE("&nbsp;");
	HTML_CLOSE("td");
	if (width > 0) HTML_OPEN_WITH("td", "align=\"center\" valign=\"top\" width=\"%d\"", width)
	else HTML_OPEN_WITH("td", "align=\"center\" valign=\"top\"");
}
void HTML__next_html_column_spanning(OUTPUT_STREAM, int width, int sp) {
	WRITE("&nbsp;&nbsp;&nbsp;&nbsp;");
	HTML_CLOSE("td");
	if (width > 0) HTML_OPEN_WITH("td", "align=\"left\" valign=\"top\" colspan=\"%d\" width=\"%d\"", sp, width)
	else HTML_OPEN_WITH("td", "align=\"left\" valign=\"top\" colspan=\"%d\"", sp);
}
void HTML__next_html_column_nowrap(OUTPUT_STREAM, int width) {
	WRITE("&nbsp;");
	HTML_CLOSE("td");
	if (width > 0) HTML_OPEN_WITH("td", "style=\"white-space:nowrap;\" align=\"left\" valign=\"top\" width=\"%d\"", width)
	else HTML_OPEN_WITH("td", "style=\"white-space:nowrap;\" align=\"left\" valign=\"top\"");
}
void HTML__next_html_column_spaced(OUTPUT_STREAM, int width) {
	WRITE("&nbsp;&nbsp;&nbsp;&nbsp;");
	HTML_CLOSE("td");
	if (width > 0) HTML_OPEN_WITH("td", "style=\"padding-top: 3px;\" align=\"left\" valign=\"top\" width=\"%d\"", width)
	else HTML_OPEN_WITH("td", "style=\"padding-top: 3px;\" align=\"left\" valign=\"top\"");
}
void HTML__next_html_column_nw(OUTPUT_STREAM, int width) {
	WRITE("&nbsp;");
	HTML_CLOSE("td");
	if (width > 0) HTML_OPEN_WITH("td", "nowrap=\"nowrap\" align=\"left\" valign=\"top\" width=\"%d\"", width)
	else HTML_OPEN_WITH("td", "nowrap=\"nowrap\" align=\"left\" valign=\"top\"");
}
void HTML__next_html_column_w(OUTPUT_STREAM, int width) {
	WRITE("&nbsp;");
	HTML_CLOSE("td");
	if (width > 0) HTML_OPEN_WITH("td", "align=\"left\" valign=\"top\" width=\"%d\"", width)
	else HTML_OPEN_WITH("td", "align=\"left\" valign=\"top\"");
}
void HTML__next_html_column_right_justified(OUTPUT_STREAM, int width) {
	HTML_CLOSE("td");
	if (width > 0) HTML_OPEN_WITH("td", "align=\"right\" valign=\"top\" width=\"%d\"", width)
	else HTML_OPEN_WITH("td", "align=\"right\" valign=\"top\"");
}
void HTML__end_html_row(OUTPUT_STREAM) {
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
}
void HTML__end_html_table(OUTPUT_STREAM) {
	HTML_CLOSE("table");
}

#line 652 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__open_coloured_box(OUTPUT_STREAM, text_stream *classname, int rounding) {
	HTML_OPEN_WITH("table",
		"width=\"100%%\" cellpadding=\"6\" cellspacing=\"0\" border=\"0\" "
		"class=\"%S\"", classname);
	HTML_OPEN("tr");
	HTML_OPEN("td");
}

#line 660 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__close_coloured_box(OUTPUT_STREAM, text_stream *classname, int rounding) {
	HTML_CLOSE("td");
	HTML_CLOSE("tr");
	HTML__end_html_table(OUT);
}

#line 666 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__box_corner(OUTPUT_STREAM, text_stream *classname, text_stream *corner) {
	HTML_TAG_WITH("img",
		"src=\"inform:/bg_images/%S_corner_%S.gif\" "
		"width=\"%d\" height=\"%d\" border=\"0\" alt=\"...\"",
		corner, classname, CORNER_SIZE, CORNER_SIZE);
}

#line 676 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__comment(OUTPUT_STREAM, text_stream *text) {
	WRITE("<!-- %S -->\n", text);
}

#line 680 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__heading(OUTPUT_STREAM, char *tag, text_stream *text) {
	HTML_OPEN(tag);
	WRITE("%S", text);
	HTML_CLOSE(tag);
	WRITE("\n");
}

#line 687 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__hr(OUTPUT_STREAM, char *class) {
	if (class) HTML_TAG_WITH("hr", "class=\"%s\"", class)
	else HTML_TAG("hr");
}

#line 701 "inweb/foundation-module/Chapter 5/HTML.w"
colour_translation table_of_translations[] = {
	{ U"Alice Blue", U"F0F8FF" },
	{ U"Antique White", U"FAEBD7" },
	{ U"Aqua", U"00FFFF" },
	{ U"Aquamarine", U"7FFFD4" },
	{ U"Azure", U"F0FFFF" },
	{ U"Beige", U"F5F5DC" },
	{ U"Bisque", U"FFE4C4" },
	{ U"Black", U"000000" },
	{ U"Blanched Almond", U"FFEBCD" },
	{ U"Blue", U"0000FF" },
	{ U"Blue Violet", U"8A2BE2" },
	{ U"Brown", U"A52A2A" },
	{ U"Burly Wood", U"DEB887" },
	{ U"Cadet Blue", U"5F9EA0" },
	{ U"Chartreuse", U"7FFF00" },
	{ U"Chocolate", U"D2691E" },
	{ U"Coral", U"FF7F50" },
	{ U"Cornflower Blue", U"6495ED" },
	{ U"Cornsilk", U"FFF8DC" },
	{ U"Crimson", U"DC143C" },
	{ U"Cyan", U"00FFFF" },
	{ U"Dark Blue", U"00008B" },
	{ U"Dark Cyan", U"008B8B" },
	{ U"Dark Golden Rod", U"B8860B" },
	{ U"Dark Gray", U"A9A9A9" },
	{ U"Dark Green", U"006400" },
	{ U"Dark Khaki", U"BDB76B" },
	{ U"Dark Magenta", U"8B008B" },
	{ U"Dark Olive Green", U"556B2F" },
	{ U"Dark Orange", U"FF8C00" },
	{ U"Dark Orchid", U"9932CC" },
	{ U"Dark Red", U"8B0000" },
	{ U"Dark Salmon", U"E9967A" },
	{ U"Dark Sea Green", U"8FBC8F" },
	{ U"Dark Slate Blue", U"483D8B" },
	{ U"Dark Slate Gray", U"2F4F4F" },
	{ U"Dark Turquoise", U"00CED1" },
	{ U"Dark Violet", U"9400D3" },
	{ U"Deep Pink", U"FF1493" },
	{ U"Deep Sky Blue", U"00BFFF" },
	{ U"Dim Gray", U"696969" },
	{ U"Dodger Blue", U"1E90FF" },
	{ U"Feldspar", U"D19275" },
	{ U"Fire Brick", U"B22222" },
	{ U"Floral White", U"FFFAF0" },
	{ U"Forest Green", U"228B22" },
	{ U"Fuchsia", U"FF00FF" },
	{ U"Gainsboro", U"DCDCDC" },
	{ U"Ghost White", U"F8F8FF" },
	{ U"Gold", U"FFD700" },
	{ U"Golden Rod", U"DAA520" },
	{ U"Gray", U"808080" },
	{ U"Green", U"008000" },
	{ U"Green Yellow", U"ADFF2F" },
	{ U"Honey Dew", U"F0FFF0" },
	{ U"Hot Pink", U"FF69B4" },
	{ U"Indian Red", U"CD5C5C" },
	{ U"Indigo", U"4B0082" },
	{ U"Ivory", U"FFFFF0" },
	{ U"Khaki", U"F0E68C" },
	{ U"Lavender", U"E6E6FA" },
	{ U"Lavender Blush", U"FFF0F5" },
	{ U"Lawn Green", U"7CFC00" },
	{ U"Lemon Chiffon", U"FFFACD" },
	{ U"Light Blue", U"ADD8E6" },
	{ U"Light Coral", U"F08080" },
	{ U"Light Cyan", U"E0FFFF" },
	{ U"Light Golden Rod Yellow", U"FAFAD2" },
	{ U"Light Grey", U"D3D3D3" },
	{ U"Light Green", U"90EE90" },
	{ U"Light Pink", U"FFB6C1" },
	{ U"Light Salmon", U"FFA07A" },
	{ U"Light Sea Green", U"20B2AA" },
	{ U"Light Sky Blue", U"87CEFA" },
	{ U"Light Slate Blue", U"8470FF" },
	{ U"Light Slate Gray", U"778899" },
	{ U"Light Steel Blue", U"B0C4DE" },
	{ U"Light Yellow", U"FFFFE0" },
	{ U"Lime", U"00FF00" },
	{ U"Lime Green", U"32CD32" },
	{ U"Linen", U"FAF0E6" },
	{ U"Magenta", U"FF00FF" },
	{ U"Maroon", U"800000" },
	{ U"Medium Aquamarine", U"66CDAA" },
	{ U"Medium Blue", U"0000CD" },
	{ U"Medium Orchid", U"BA55D3" },
	{ U"Medium Purple", U"9370D8" },
	{ U"Medium Sea Green", U"3CB371" },
	{ U"Medium Slate Blue", U"7B68EE" },
	{ U"Medium Spring Green", U"00FA9A" },
	{ U"Medium Turquoise", U"48D1CC" },
	{ U"Medium Violet Red", U"CA226B" },
	{ U"Midnight Blue", U"191970" },
	{ U"Mint Cream", U"F5FFFA" },
	{ U"Misty Rose", U"FFE4E1" },
	{ U"Moccasin", U"FFE4B5" },
	{ U"Navajo White", U"FFDEAD" },
	{ U"Navy", U"000080" },
	{ U"Old Lace", U"FDF5E6" },
	{ U"Olive", U"808000" },
	{ U"Olive Drab", U"6B8E23" },
	{ U"Orange", U"FFA500" },
	{ U"Orange Red", U"FF4500" },
	{ U"Orchid", U"DA70D6" },
	{ U"Pale Golden Rod", U"EEE8AA" },
	{ U"Pale Green", U"98FB98" },
	{ U"Pale Turquoise", U"AFEEEE" },
	{ U"Pale Violet Red", U"D87093" },
	{ U"Papaya Whip", U"FFEFD5" },
	{ U"Peach Puff", U"FFDAB9" },
	{ U"Peru", U"CD853F" },
	{ U"Pink", U"FFC0CB" },
	{ U"Plum", U"DDA0DD" },
	{ U"Powder Blue", U"B0E0E6" },
	{ U"Purple", U"800080" },
	{ U"Red", U"FF0000" },
	{ U"Rosy Brown", U"BC8F8F" },
	{ U"Royal Blue", U"4169E1" },
	{ U"Saddle Brown", U"8B4513" },
	{ U"Salmon", U"FA8072" },
	{ U"Sandy Brown", U"F4A460" },
	{ U"Sea Green", U"2E8B57" },
	{ U"Sea Shell", U"FFF5EE" },
	{ U"Sienna", U"A0522D" },
	{ U"Silver", U"C0C0C0" },
	{ U"Sky Blue", U"87CEEB" },
	{ U"Slate Blue", U"6A5ACD" },
	{ U"Slate Gray", U"708090" },
	{ U"Snow", U"FFFAFA" },
	{ U"Spring Green", U"00FF7F" },
	{ U"Steel Blue", U"4682B4" },
	{ U"Tan", U"D2B48C" },
	{ U"Teal", U"008080" },
	{ U"Thistle", U"D8BFD8" },
	{ U"Tomato", U"FF6347" },
	{ U"Turquoise", U"40E0D0" },
	{ U"Violet", U"EE82EE" },
	{ U"Violet Red", U"D02090" },
	{ U"Wheat", U"F5DEB3" },
	{ U"White", U"FFFFFF" },
	{ U"White Smoke", U"F5F5F5" },
	{ U"Yellow", U"FFFF00" },
	{ U"Yellow Green", U"9ACD32" },
	{ U"", U"" }
};

#line 852 "inweb/foundation-module/Chapter 5/HTML.w"
inchar32_t *HTML__translate_colour_name(inchar32_t *original) {
	for (int j=0; Wide__cmp(table_of_translations[j].chip_name, U""); j++)
		if (Wide__cmp(table_of_translations[j].chip_name, original) == 0)
			return table_of_translations[j].html_colour;
	return NULL;
}

#line 860 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__begin_colour(OUTPUT_STREAM, text_stream *col) {
	HTML_OPEN_WITH("span", "style='color:#%S'", col);
}
void HTML__end_colour(OUTPUT_STREAM) {
	HTML_CLOSE("span");
}

#line 870 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__begin_span(OUTPUT_STREAM, text_stream *class_name) {
	if (Str__len(class_name) > 0) {
		HTML_OPEN_WITH("span", "class=\"%S\"", class_name);
	} else {
		HTML_OPEN("span");
	}
}
void HTML__end_span(OUTPUT_STREAM) {
	HTML_CLOSE("span");
}

#line 885 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__write_xml_safe_text(OUTPUT_STREAM, text_stream *txt) {
	LOOP_THROUGH_TEXT(pos, txt) {
		inchar32_t c = Str__get(pos);
		switch(c) {
			case '&': WRITE("&amp;"); break;
			case '<': WRITE("&lt;"); break;
			case '>': WRITE("&gt;"); break;
			default: PUT(c); break;
		}
	}
}

#line 913 "inweb/foundation-module/Chapter 5/HTML.w"
text_stream *source_ref_fields[3] = { NULL, NULL, NULL }; 
int source_ref_field = -1; 

#line 916 "inweb/foundation-module/Chapter 5/HTML.w"
void HTML__put(OUTPUT_STREAM, inchar32_t charcode) {
	
{
#line 940 "inweb/foundation-module/Chapter 5/HTML.w"
	if ((source_ref_field >= 0) && (charcode != SOURCE_REF_CHAR)) {
		PUT_TO(source_ref_fields[source_ref_field], charcode); return;
	}

}
#line 917 "inweb/foundation-module/Chapter 5/HTML.w"
;
	switch(charcode) {
		case '"': WRITE("&quot;"); break;
		case '<': WRITE("&lt;"); break;
		case '>': WRITE("&gt;"); break;
		case '&': WRITE("&amp;"); break;
		case NEWLINE_IN_STRING: HTML_TAG("br"); break;

		#ifdef PROBLEMS_MODULE
		case FORCE_NEW_PARA_CHAR: HTML_CLOSE("p"); HTML_OPEN_WITH("p", "class=\"in2\"");
			HTML__icon_with_tooltip(OUT, TL_IS_72, NULL, NULL);
			WRITE("&nbsp;"); break;
		#endif

		#ifdef WORDS_MODULE
		case SOURCE_REF_CHAR: 
{
#line 945 "inweb/foundation-module/Chapter 5/HTML.w"
	source_ref_field++;
	if (source_ref_field == 3) {
		source_ref_field = -1;
		source_location sl;
		sl.file_of_origin = TextFromFiles__filename_to_source_file(source_ref_fields[1]);
		sl.line_number = Str__atoi(source_ref_fields[2], 0);
		#ifdef HTML_MODULE
		SourceLinks__link(OUT, sl, TRUE);
		#endif
	} else {
		if (source_ref_fields[source_ref_field] == NULL)
			source_ref_fields[source_ref_field] = Str__new();
		Str__clear(source_ref_fields[source_ref_field]);
	}

}
#line 932 "inweb/foundation-module/Chapter 5/HTML.w"
; break;
		#endif

		default: PUT(charcode); break;
	}
}

#line 16 "inweb/foundation-module/Chapter 5/HTML Entities.w"
int HTMLEntities__parse(text_stream *entity, inchar32_t *A, inchar32_t *B) {
	if (Str__get_at(entity, 0) != '&') return FALSE;
	if (Str__get_at(entity, 1) == '#') {
		int base = 10, from = 2;
		if ((Str__get_at(entity, 2) == 'x') || (Str__get_at(entity, 2) == 'X')) {
			base = 16; from = 3;
		}
		int total = 0, dc = 0;
		while (Str__get_at(entity, from)) {
			int dval = -1;
			inchar32_t digit = Str__get_at(entity, from);
			if ((digit >= '0') && (digit <= '9')) dval = (int) digit - (int) '0';
			else if ((base == 16) && (digit >= 'a') && (digit <= 'f')) dval = 10 + (int) digit - (int) 'a';
			else if ((base == 16) && (digit >= 'A') && (digit <= 'F')) dval = 10 + (int) digit - (int) 'A';
			else if (digit == ';') break;
			else return FALSE;
			total = base*total + dval; dc++;
			from++;
			if (dc > 7) return FALSE;
		}
		if (dc == 0) return FALSE;
		if (A) *A = (inchar32_t)total; if (B) *B = 0;
		return TRUE;
	} else {
		switch (Str__get_at(entity, 1)) {
			case 'A':
				if (Str__eq(entity, TL_IS_73)) { if (A) *A = 198; return TRUE; }
				if (Str__eq(entity, TL_IS_74)) { if (A) *A = 198; return TRUE; }
				if (Str__eq(entity, TL_IS_75)) { if (A) *A = 38; return TRUE; }
				if (Str__eq(entity, TL_IS_76)) { if (A) *A = 38; return TRUE; }
				if (Str__eq(entity, TL_IS_77)) { if (A) *A = 193; return TRUE; }
				if (Str__eq(entity, TL_IS_78)) { if (A) *A = 193; return TRUE; }
				if (Str__eq(entity, TL_IS_79)) { if (A) *A = 258; return TRUE; }
				if (Str__eq(entity, TL_IS_80)) { if (A) *A = 194; return TRUE; }
				if (Str__eq(entity, TL_IS_81)) { if (A) *A = 194; return TRUE; }
				if (Str__eq(entity, TL_IS_82)) { if (A) *A = 1040; return TRUE; }
				if (Str__eq(entity, TL_IS_83)) { if (A) *A = 120068; return TRUE; }
				if (Str__eq(entity, TL_IS_84)) { if (A) *A = 192; return TRUE; }
				if (Str__eq(entity, TL_IS_85)) { if (A) *A = 192; return TRUE; }
				if (Str__eq(entity, TL_IS_86)) { if (A) *A = 913; return TRUE; }
				if (Str__eq(entity, TL_IS_87)) { if (A) *A = 256; return TRUE; }
				if (Str__eq(entity, TL_IS_88)) { if (A) *A = 10835; return TRUE; }
				if (Str__eq(entity, TL_IS_89)) { if (A) *A = 260; return TRUE; }
				if (Str__eq(entity, TL_IS_90)) { if (A) *A = 120120; return TRUE; }
				if (Str__eq(entity, TL_IS_91)) { if (A) *A = 8289; return TRUE; }
				if (Str__eq(entity, TL_IS_92)) { if (A) *A = 197; return TRUE; }
				if (Str__eq(entity, TL_IS_93)) { if (A) *A = 197; return TRUE; }
				if (Str__eq(entity, TL_IS_94)) { if (A) *A = 119964; return TRUE; }
				if (Str__eq(entity, TL_IS_95)) { if (A) *A = 8788; return TRUE; }
				if (Str__eq(entity, TL_IS_96)) { if (A) *A = 195; return TRUE; }
				if (Str__eq(entity, TL_IS_97)) { if (A) *A = 195; return TRUE; }
				if (Str__eq(entity, TL_IS_98)) { if (A) *A = 196; return TRUE; }
				if (Str__eq(entity, TL_IS_99)) { if (A) *A = 196; return TRUE; }
				break;
			case 'B':
				if (Str__eq(entity, TL_IS_100)) { if (A) *A = 8726; return TRUE; }
				if (Str__eq(entity, TL_IS_101)) { if (A) *A = 10983; return TRUE; }
				if (Str__eq(entity, TL_IS_102)) { if (A) *A = 8966; return TRUE; }
				if (Str__eq(entity, TL_IS_103)) { if (A) *A = 1041; return TRUE; }
				if (Str__eq(entity, TL_IS_104)) { if (A) *A = 8757; return TRUE; }
				if (Str__eq(entity, TL_IS_105)) { if (A) *A = 8492; return TRUE; }
				if (Str__eq(entity, TL_IS_106)) { if (A) *A = 914; return TRUE; }
				if (Str__eq(entity, TL_IS_107)) { if (A) *A = 120069; return TRUE; }
				if (Str__eq(entity, TL_IS_108)) { if (A) *A = 120121; return TRUE; }
				if (Str__eq(entity, TL_IS_109)) { if (A) *A = 728; return TRUE; }
				if (Str__eq(entity, TL_IS_110)) { if (A) *A = 8492; return TRUE; }
				if (Str__eq(entity, TL_IS_111)) { if (A) *A = 8782; return TRUE; }
				break;
			case 'C':
				if (Str__eq(entity, TL_IS_112)) { if (A) *A = 1063; return TRUE; }
				if (Str__eq(entity, TL_IS_113)) { if (A) *A = 169; return TRUE; }
				if (Str__eq(entity, TL_IS_114)) { if (A) *A = 169; return TRUE; }
				if (Str__eq(entity, TL_IS_115)) { if (A) *A = 262; return TRUE; }
				if (Str__eq(entity, TL_IS_116)) { if (A) *A = 8914; return TRUE; }
				if (Str__eq(entity, TL_IS_117)) { if (A) *A = 8517; return TRUE; }
				if (Str__eq(entity, TL_IS_118)) { if (A) *A = 8493; return TRUE; }
				if (Str__eq(entity, TL_IS_119)) { if (A) *A = 268; return TRUE; }
				if (Str__eq(entity, TL_IS_120)) { if (A) *A = 199; return TRUE; }
				if (Str__eq(entity, TL_IS_121)) { if (A) *A = 199; return TRUE; }
				if (Str__eq(entity, TL_IS_122)) { if (A) *A = 264; return TRUE; }
				if (Str__eq(entity, TL_IS_123)) { if (A) *A = 8752; return TRUE; }
				if (Str__eq(entity, TL_IS_124)) { if (A) *A = 266; return TRUE; }
				if (Str__eq(entity, TL_IS_125)) { if (A) *A = 184; return TRUE; }
				if (Str__eq(entity, TL_IS_126)) { if (A) *A = 183; return TRUE; }
				if (Str__eq(entity, TL_IS_127)) { if (A) *A = 8493; return TRUE; }
				if (Str__eq(entity, TL_IS_128)) { if (A) *A = 935; return TRUE; }
				if (Str__eq(entity, TL_IS_129)) { if (A) *A = 8857; return TRUE; }
				if (Str__eq(entity, TL_IS_130)) { if (A) *A = 8854; return TRUE; }
				if (Str__eq(entity, TL_IS_131)) { if (A) *A = 8853; return TRUE; }
				if (Str__eq(entity, TL_IS_132)) { if (A) *A = 8855; return TRUE; }
				if (Str__eq(entity, TL_IS_133)) { if (A) *A = 8754; return TRUE; }
				if (Str__eq(entity, TL_IS_134)) { if (A) *A = 8221; return TRUE; }
				if (Str__eq(entity, TL_IS_135)) { if (A) *A = 8217; return TRUE; }
				if (Str__eq(entity, TL_IS_136)) { if (A) *A = 8759; return TRUE; }
				if (Str__eq(entity, TL_IS_137)) { if (A) *A = 10868; return TRUE; }
				if (Str__eq(entity, TL_IS_138)) { if (A) *A = 8801; return TRUE; }
				if (Str__eq(entity, TL_IS_139)) { if (A) *A = 8751; return TRUE; }
				if (Str__eq(entity, TL_IS_140)) { if (A) *A = 8750; return TRUE; }
				if (Str__eq(entity, TL_IS_141)) { if (A) *A = 8450; return TRUE; }
				if (Str__eq(entity, TL_IS_142)) { if (A) *A = 8720; return TRUE; }
				if (Str__eq(entity, TL_IS_143)) { if (A) *A = 8755; return TRUE; }
				if (Str__eq(entity, TL_IS_144)) { if (A) *A = 10799; return TRUE; }
				if (Str__eq(entity, TL_IS_145)) { if (A) *A = 119966; return TRUE; }
				if (Str__eq(entity, TL_IS_146)) { if (A) *A = 8915; return TRUE; }
				if (Str__eq(entity, TL_IS_147)) { if (A) *A = 8781; return TRUE; }
				break;
			case 'D':
				if (Str__eq(entity, TL_IS_148)) { if (A) *A = 8517; return TRUE; }
				if (Str__eq(entity, TL_IS_149)) { if (A) *A = 10513; return TRUE; }
				if (Str__eq(entity, TL_IS_150)) { if (A) *A = 1026; return TRUE; }
				if (Str__eq(entity, TL_IS_151)) { if (A) *A = 1029; return TRUE; }
				if (Str__eq(entity, TL_IS_152)) { if (A) *A = 1039; return TRUE; }
				if (Str__eq(entity, TL_IS_153)) { if (A) *A = 8225; return TRUE; }
				if (Str__eq(entity, TL_IS_154)) { if (A) *A = 8609; return TRUE; }
				if (Str__eq(entity, TL_IS_155)) { if (A) *A = 10980; return TRUE; }
				if (Str__eq(entity, TL_IS_156)) { if (A) *A = 270; return TRUE; }
				if (Str__eq(entity, TL_IS_157)) { if (A) *A = 1044; return TRUE; }
				if (Str__eq(entity, TL_IS_158)) { if (A) *A = 8711; return TRUE; }
				if (Str__eq(entity, TL_IS_159)) { if (A) *A = 916; return TRUE; }
				if (Str__eq(entity, TL_IS_160)) { if (A) *A = 120071; return TRUE; }
				if (Str__eq(entity, TL_IS_161)) { if (A) *A = 180; return TRUE; }
				if (Str__eq(entity, TL_IS_162)) { if (A) *A = 729; return TRUE; }
				if (Str__eq(entity, TL_IS_163)) { if (A) *A = 733; return TRUE; }
				if (Str__eq(entity, TL_IS_164)) { if (A) *A = 96; return TRUE; }
				if (Str__eq(entity, TL_IS_165)) { if (A) *A = 732; return TRUE; }
				if (Str__eq(entity, TL_IS_166)) { if (A) *A = 8900; return TRUE; }
				if (Str__eq(entity, TL_IS_167)) { if (A) *A = 8518; return TRUE; }
				if (Str__eq(entity, TL_IS_168)) { if (A) *A = 120123; return TRUE; }
				if (Str__eq(entity, TL_IS_169)) { if (A) *A = 168; return TRUE; }
				if (Str__eq(entity, TL_IS_170)) { if (A) *A = 8412; return TRUE; }
				if (Str__eq(entity, TL_IS_171)) { if (A) *A = 8784; return TRUE; }
				if (Str__eq(entity, TL_IS_172)) { if (A) *A = 8751; return TRUE; }
				if (Str__eq(entity, TL_IS_173)) { if (A) *A = 168; return TRUE; }
				if (Str__eq(entity, TL_IS_174)) { if (A) *A = 8659; return TRUE; }
				if (Str__eq(entity, TL_IS_175)) { if (A) *A = 8656; return TRUE; }
				if (Str__eq(entity, TL_IS_176)) { if (A) *A = 8660; return TRUE; }
				if (Str__eq(entity, TL_IS_177)) { if (A) *A = 10980; return TRUE; }
				if (Str__eq(entity, TL_IS_178)) { if (A) *A = 10232; return TRUE; }
				if (Str__eq(entity, TL_IS_179)) { if (A) *A = 10234; return TRUE; }
				if (Str__eq(entity, TL_IS_180)) { if (A) *A = 10233; return TRUE; }
				if (Str__eq(entity, TL_IS_181)) { if (A) *A = 8658; return TRUE; }
				if (Str__eq(entity, TL_IS_182)) { if (A) *A = 8872; return TRUE; }
				if (Str__eq(entity, TL_IS_183)) { if (A) *A = 8657; return TRUE; }
				if (Str__eq(entity, TL_IS_184)) { if (A) *A = 8661; return TRUE; }
				if (Str__eq(entity, TL_IS_185)) { if (A) *A = 8741; return TRUE; }
				if (Str__eq(entity, TL_IS_186)) { if (A) *A = 8595; return TRUE; }
				if (Str__eq(entity, TL_IS_187)) { if (A) *A = 10515; return TRUE; }
				if (Str__eq(entity, TL_IS_188)) { if (A) *A = 8693; return TRUE; }
				if (Str__eq(entity, TL_IS_189)) { if (A) *A = 785; return TRUE; }
				if (Str__eq(entity, TL_IS_190)) { if (A) *A = 10576; return TRUE; }
				if (Str__eq(entity, TL_IS_191)) { if (A) *A = 10590; return TRUE; }
				if (Str__eq(entity, TL_IS_192)) { if (A) *A = 8637; return TRUE; }
				if (Str__eq(entity, TL_IS_193)) { if (A) *A = 10582; return TRUE; }
				if (Str__eq(entity, TL_IS_194)) { if (A) *A = 10591; return TRUE; }
				if (Str__eq(entity, TL_IS_195)) { if (A) *A = 8641; return TRUE; }
				if (Str__eq(entity, TL_IS_196)) { if (A) *A = 10583; return TRUE; }
				if (Str__eq(entity, TL_IS_197)) { if (A) *A = 8868; return TRUE; }
				if (Str__eq(entity, TL_IS_198)) { if (A) *A = 8615; return TRUE; }
				if (Str__eq(entity, TL_IS_199)) { if (A) *A = 8659; return TRUE; }
				if (Str__eq(entity, TL_IS_200)) { if (A) *A = 119967; return TRUE; }
				if (Str__eq(entity, TL_IS_201)) { if (A) *A = 272; return TRUE; }
				break;
			case 'E':
				if (Str__eq(entity, TL_IS_202)) { if (A) *A = 330; return TRUE; }
				if (Str__eq(entity, TL_IS_203)) { if (A) *A = 208; return TRUE; }
				if (Str__eq(entity, TL_IS_204)) { if (A) *A = 208; return TRUE; }
				if (Str__eq(entity, TL_IS_205)) { if (A) *A = 201; return TRUE; }
				if (Str__eq(entity, TL_IS_206)) { if (A) *A = 201; return TRUE; }
				if (Str__eq(entity, TL_IS_207)) { if (A) *A = 282; return TRUE; }
				if (Str__eq(entity, TL_IS_208)) { if (A) *A = 202; return TRUE; }
				if (Str__eq(entity, TL_IS_209)) { if (A) *A = 202; return TRUE; }
				if (Str__eq(entity, TL_IS_210)) { if (A) *A = 1069; return TRUE; }
				if (Str__eq(entity, TL_IS_211)) { if (A) *A = 278; return TRUE; }
				if (Str__eq(entity, TL_IS_212)) { if (A) *A = 120072; return TRUE; }
				if (Str__eq(entity, TL_IS_213)) { if (A) *A = 200; return TRUE; }
				if (Str__eq(entity, TL_IS_214)) { if (A) *A = 200; return TRUE; }
				if (Str__eq(entity, TL_IS_215)) { if (A) *A = 8712; return TRUE; }
				if (Str__eq(entity, TL_IS_216)) { if (A) *A = 274; return TRUE; }
				if (Str__eq(entity, TL_IS_217)) { if (A) *A = 9723; return TRUE; }
				if (Str__eq(entity, TL_IS_218)) { if (A) *A = 9643; return TRUE; }
				if (Str__eq(entity, TL_IS_219)) { if (A) *A = 280; return TRUE; }
				if (Str__eq(entity, TL_IS_220)) { if (A) *A = 120124; return TRUE; }
				if (Str__eq(entity, TL_IS_221)) { if (A) *A = 917; return TRUE; }
				if (Str__eq(entity, TL_IS_222)) { if (A) *A = 10869; return TRUE; }
				if (Str__eq(entity, TL_IS_223)) { if (A) *A = 8770; return TRUE; }
				if (Str__eq(entity, TL_IS_224)) { if (A) *A = 8652; return TRUE; }
				if (Str__eq(entity, TL_IS_225)) { if (A) *A = 8496; return TRUE; }
				if (Str__eq(entity, TL_IS_226)) { if (A) *A = 10867; return TRUE; }
				if (Str__eq(entity, TL_IS_227)) { if (A) *A = 919; return TRUE; }
				if (Str__eq(entity, TL_IS_228)) { if (A) *A = 203; return TRUE; }
				if (Str__eq(entity, TL_IS_229)) { if (A) *A = 203; return TRUE; }
				if (Str__eq(entity, TL_IS_230)) { if (A) *A = 8707; return TRUE; }
				if (Str__eq(entity, TL_IS_231)) { if (A) *A = 8519; return TRUE; }
				break;
			case 'F':
				if (Str__eq(entity, TL_IS_232)) { if (A) *A = 1060; return TRUE; }
				if (Str__eq(entity, TL_IS_233)) { if (A) *A = 120073; return TRUE; }
				if (Str__eq(entity, TL_IS_234)) { if (A) *A = 9724; return TRUE; }
				if (Str__eq(entity, TL_IS_235)) { if (A) *A = 9642; return TRUE; }
				if (Str__eq(entity, TL_IS_236)) { if (A) *A = 120125; return TRUE; }
				if (Str__eq(entity, TL_IS_237)) { if (A) *A = 8704; return TRUE; }
				if (Str__eq(entity, TL_IS_238)) { if (A) *A = 8497; return TRUE; }
				if (Str__eq(entity, TL_IS_239)) { if (A) *A = 8497; return TRUE; }
				break;
			case 'G':
				if (Str__eq(entity, TL_IS_240)) { if (A) *A = 1027; return TRUE; }
				if (Str__eq(entity, TL_IS_241)) { if (A) *A = 62; return TRUE; }
				if (Str__eq(entity, TL_IS_242)) { if (A) *A = 62; return TRUE; }
				if (Str__eq(entity, TL_IS_243)) { if (A) *A = 915; return TRUE; }
				if (Str__eq(entity, TL_IS_244)) { if (A) *A = 988; return TRUE; }
				if (Str__eq(entity, TL_IS_245)) { if (A) *A = 286; return TRUE; }
				if (Str__eq(entity, TL_IS_246)) { if (A) *A = 290; return TRUE; }
				if (Str__eq(entity, TL_IS_247)) { if (A) *A = 284; return TRUE; }
				if (Str__eq(entity, TL_IS_248)) { if (A) *A = 1043; return TRUE; }
				if (Str__eq(entity, TL_IS_249)) { if (A) *A = 288; return TRUE; }
				if (Str__eq(entity, TL_IS_250)) { if (A) *A = 120074; return TRUE; }
				if (Str__eq(entity, TL_IS_251)) { if (A) *A = 8921; return TRUE; }
				if (Str__eq(entity, TL_IS_252)) { if (A) *A = 120126; return TRUE; }
				if (Str__eq(entity, TL_IS_253)) { if (A) *A = 8805; return TRUE; }
				if (Str__eq(entity, TL_IS_254)) { if (A) *A = 8923; return TRUE; }
				if (Str__eq(entity, TL_IS_255)) { if (A) *A = 8807; return TRUE; }
				if (Str__eq(entity, TL_IS_256)) { if (A) *A = 10914; return TRUE; }
				if (Str__eq(entity, TL_IS_257)) { if (A) *A = 8823; return TRUE; }
				if (Str__eq(entity, TL_IS_258)) { if (A) *A = 10878; return TRUE; }
				if (Str__eq(entity, TL_IS_259)) { if (A) *A = 8819; return TRUE; }
				if (Str__eq(entity, TL_IS_260)) { if (A) *A = 119970; return TRUE; }
				if (Str__eq(entity, TL_IS_261)) { if (A) *A = 8811; return TRUE; }
				break;
			case 'H':
				if (Str__eq(entity, TL_IS_262)) { if (A) *A = 1066; return TRUE; }
				if (Str__eq(entity, TL_IS_263)) { if (A) *A = 711; return TRUE; }
				if (Str__eq(entity, TL_IS_264)) { if (A) *A = 94; return TRUE; }
				if (Str__eq(entity, TL_IS_265)) { if (A) *A = 292; return TRUE; }
				if (Str__eq(entity, TL_IS_266)) { if (A) *A = 8460; return TRUE; }
				if (Str__eq(entity, TL_IS_267)) { if (A) *A = 8459; return TRUE; }
				if (Str__eq(entity, TL_IS_268)) { if (A) *A = 8461; return TRUE; }
				if (Str__eq(entity, TL_IS_269)) { if (A) *A = 9472; return TRUE; }
				if (Str__eq(entity, TL_IS_270)) { if (A) *A = 8459; return TRUE; }
				if (Str__eq(entity, TL_IS_271)) { if (A) *A = 294; return TRUE; }
				if (Str__eq(entity, TL_IS_272)) { if (A) *A = 8782; return TRUE; }
				if (Str__eq(entity, TL_IS_273)) { if (A) *A = 8783; return TRUE; }
				break;
			case 'I':
				if (Str__eq(entity, TL_IS_274)) { if (A) *A = 1045; return TRUE; }
				if (Str__eq(entity, TL_IS_275)) { if (A) *A = 306; return TRUE; }
				if (Str__eq(entity, TL_IS_276)) { if (A) *A = 1025; return TRUE; }
				if (Str__eq(entity, TL_IS_277)) { if (A) *A = 205; return TRUE; }
				if (Str__eq(entity, TL_IS_278)) { if (A) *A = 205; return TRUE; }
				if (Str__eq(entity, TL_IS_279)) { if (A) *A = 206; return TRUE; }
				if (Str__eq(entity, TL_IS_280)) { if (A) *A = 206; return TRUE; }
				if (Str__eq(entity, TL_IS_281)) { if (A) *A = 1048; return TRUE; }
				if (Str__eq(entity, TL_IS_282)) { if (A) *A = 304; return TRUE; }
				if (Str__eq(entity, TL_IS_283)) { if (A) *A = 8465; return TRUE; }
				if (Str__eq(entity, TL_IS_284)) { if (A) *A = 204; return TRUE; }
				if (Str__eq(entity, TL_IS_285)) { if (A) *A = 204; return TRUE; }
				if (Str__eq(entity, TL_IS_286)) { if (A) *A = 8465; return TRUE; }
				if (Str__eq(entity, TL_IS_287)) { if (A) *A = 298; return TRUE; }
				if (Str__eq(entity, TL_IS_288)) { if (A) *A = 8520; return TRUE; }
				if (Str__eq(entity, TL_IS_289)) { if (A) *A = 8658; return TRUE; }
				if (Str__eq(entity, TL_IS_290)) { if (A) *A = 8748; return TRUE; }
				if (Str__eq(entity, TL_IS_291)) { if (A) *A = 8747; return TRUE; }
				if (Str__eq(entity, TL_IS_292)) { if (A) *A = 8898; return TRUE; }
				if (Str__eq(entity, TL_IS_293)) { if (A) *A = 8291; return TRUE; }
				if (Str__eq(entity, TL_IS_294)) { if (A) *A = 8290; return TRUE; }
				if (Str__eq(entity, TL_IS_295)) { if (A) *A = 302; return TRUE; }
				if (Str__eq(entity, TL_IS_296)) { if (A) *A = 120128; return TRUE; }
				if (Str__eq(entity, TL_IS_297)) { if (A) *A = 921; return TRUE; }
				if (Str__eq(entity, TL_IS_298)) { if (A) *A = 8464; return TRUE; }
				if (Str__eq(entity, TL_IS_299)) { if (A) *A = 296; return TRUE; }
				if (Str__eq(entity, TL_IS_300)) { if (A) *A = 1030; return TRUE; }
				if (Str__eq(entity, TL_IS_301)) { if (A) *A = 207; return TRUE; }
				if (Str__eq(entity, TL_IS_302)) { if (A) *A = 207; return TRUE; }
				break;
			case 'J':
				if (Str__eq(entity, TL_IS_303)) { if (A) *A = 308; return TRUE; }
				if (Str__eq(entity, TL_IS_304)) { if (A) *A = 1049; return TRUE; }
				if (Str__eq(entity, TL_IS_305)) { if (A) *A = 120077; return TRUE; }
				if (Str__eq(entity, TL_IS_306)) { if (A) *A = 120129; return TRUE; }
				if (Str__eq(entity, TL_IS_307)) { if (A) *A = 119973; return TRUE; }
				if (Str__eq(entity, TL_IS_308)) { if (A) *A = 1032; return TRUE; }
				if (Str__eq(entity, TL_IS_309)) { if (A) *A = 1028; return TRUE; }
				break;
			case 'K':
				if (Str__eq(entity, TL_IS_310)) { if (A) *A = 1061; return TRUE; }
				if (Str__eq(entity, TL_IS_311)) { if (A) *A = 1036; return TRUE; }
				if (Str__eq(entity, TL_IS_312)) { if (A) *A = 922; return TRUE; }
				if (Str__eq(entity, TL_IS_313)) { if (A) *A = 310; return TRUE; }
				if (Str__eq(entity, TL_IS_314)) { if (A) *A = 1050; return TRUE; }
				if (Str__eq(entity, TL_IS_315)) { if (A) *A = 120078; return TRUE; }
				if (Str__eq(entity, TL_IS_316)) { if (A) *A = 120130; return TRUE; }
				if (Str__eq(entity, TL_IS_317)) { if (A) *A = 119974; return TRUE; }
				break;
			case 'L':
				if (Str__eq(entity, TL_IS_318)) { if (A) *A = 1033; return TRUE; }
				if (Str__eq(entity, TL_IS_319)) { if (A) *A = 60; return TRUE; }
				if (Str__eq(entity, TL_IS_320)) { if (A) *A = 60; return TRUE; }
				if (Str__eq(entity, TL_IS_321)) { if (A) *A = 313; return TRUE; }
				if (Str__eq(entity, TL_IS_322)) { if (A) *A = 923; return TRUE; }
				if (Str__eq(entity, TL_IS_323)) { if (A) *A = 10218; return TRUE; }
				if (Str__eq(entity, TL_IS_324)) { if (A) *A = 8466; return TRUE; }
				if (Str__eq(entity, TL_IS_325)) { if (A) *A = 8606; return TRUE; }
				if (Str__eq(entity, TL_IS_326)) { if (A) *A = 317; return TRUE; }
				if (Str__eq(entity, TL_IS_327)) { if (A) *A = 315; return TRUE; }
				if (Str__eq(entity, TL_IS_328)) { if (A) *A = 1051; return TRUE; }
				if (Str__eq(entity, TL_IS_329)) { if (A) *A = 10216; return TRUE; }
				if (Str__eq(entity, TL_IS_330)) { if (A) *A = 8592; return TRUE; }
				if (Str__eq(entity, TL_IS_331)) { if (A) *A = 8676; return TRUE; }
				if (Str__eq(entity, TL_IS_332)) { if (A) *A = 8646; return TRUE; }
				if (Str__eq(entity, TL_IS_333)) { if (A) *A = 8968; return TRUE; }
				if (Str__eq(entity, TL_IS_334)) { if (A) *A = 10214; return TRUE; }
				if (Str__eq(entity, TL_IS_335)) { if (A) *A = 10593; return TRUE; }
				if (Str__eq(entity, TL_IS_336)) { if (A) *A = 8643; return TRUE; }
				if (Str__eq(entity, TL_IS_337)) { if (A) *A = 10585; return TRUE; }
				if (Str__eq(entity, TL_IS_338)) { if (A) *A = 8970; return TRUE; }
				if (Str__eq(entity, TL_IS_339)) { if (A) *A = 8596; return TRUE; }
				if (Str__eq(entity, TL_IS_340)) { if (A) *A = 10574; return TRUE; }
				if (Str__eq(entity, TL_IS_341)) { if (A) *A = 8867; return TRUE; }
				if (Str__eq(entity, TL_IS_342)) { if (A) *A = 8612; return TRUE; }
				if (Str__eq(entity, TL_IS_343)) { if (A) *A = 10586; return TRUE; }
				if (Str__eq(entity, TL_IS_344)) { if (A) *A = 8882; return TRUE; }
				if (Str__eq(entity, TL_IS_345)) { if (A) *A = 10703; return TRUE; }
				if (Str__eq(entity, TL_IS_346)) { if (A) *A = 8884; return TRUE; }
				if (Str__eq(entity, TL_IS_347)) { if (A) *A = 10577; return TRUE; }
				if (Str__eq(entity, TL_IS_348)) { if (A) *A = 10592; return TRUE; }
				if (Str__eq(entity, TL_IS_349)) { if (A) *A = 8639; return TRUE; }
				if (Str__eq(entity, TL_IS_350)) { if (A) *A = 10584; return TRUE; }
				if (Str__eq(entity, TL_IS_351)) { if (A) *A = 8636; return TRUE; }
				if (Str__eq(entity, TL_IS_352)) { if (A) *A = 10578; return TRUE; }
				if (Str__eq(entity, TL_IS_353)) { if (A) *A = 8656; return TRUE; }
				if (Str__eq(entity, TL_IS_354)) { if (A) *A = 8660; return TRUE; }
				if (Str__eq(entity, TL_IS_355)) { if (A) *A = 8922; return TRUE; }
				if (Str__eq(entity, TL_IS_356)) { if (A) *A = 8806; return TRUE; }
				if (Str__eq(entity, TL_IS_357)) { if (A) *A = 8822; return TRUE; }
				if (Str__eq(entity, TL_IS_358)) { if (A) *A = 10913; return TRUE; }
				if (Str__eq(entity, TL_IS_359)) { if (A) *A = 10877; return TRUE; }
				if (Str__eq(entity, TL_IS_360)) { if (A) *A = 8818; return TRUE; }
				if (Str__eq(entity, TL_IS_361)) { if (A) *A = 120079; return TRUE; }
				if (Str__eq(entity, TL_IS_362)) { if (A) *A = 8920; return TRUE; }
				if (Str__eq(entity, TL_IS_363)) { if (A) *A = 8666; return TRUE; }
				if (Str__eq(entity, TL_IS_364)) { if (A) *A = 319; return TRUE; }
				if (Str__eq(entity, TL_IS_365)) { if (A) *A = 10229; return TRUE; }
				if (Str__eq(entity, TL_IS_366)) { if (A) *A = 10231; return TRUE; }
				if (Str__eq(entity, TL_IS_367)) { if (A) *A = 10230; return TRUE; }
				if (Str__eq(entity, TL_IS_368)) { if (A) *A = 10232; return TRUE; }
				if (Str__eq(entity, TL_IS_369)) { if (A) *A = 10234; return TRUE; }
				if (Str__eq(entity, TL_IS_370)) { if (A) *A = 10233; return TRUE; }
				if (Str__eq(entity, TL_IS_371)) { if (A) *A = 120131; return TRUE; }
				if (Str__eq(entity, TL_IS_372)) { if (A) *A = 8601; return TRUE; }
				if (Str__eq(entity, TL_IS_373)) { if (A) *A = 8600; return TRUE; }
				if (Str__eq(entity, TL_IS_374)) { if (A) *A = 8466; return TRUE; }
				if (Str__eq(entity, TL_IS_375)) { if (A) *A = 8624; return TRUE; }
				if (Str__eq(entity, TL_IS_376)) { if (A) *A = 321; return TRUE; }
				if (Str__eq(entity, TL_IS_377)) { if (A) *A = 8810; return TRUE; }
				break;
			case 'M':
				if (Str__eq(entity, TL_IS_378)) { if (A) *A = 10501; return TRUE; }
				if (Str__eq(entity, TL_IS_379)) { if (A) *A = 1052; return TRUE; }
				if (Str__eq(entity, TL_IS_380)) { if (A) *A = 8287; return TRUE; }
				if (Str__eq(entity, TL_IS_381)) { if (A) *A = 8499; return TRUE; }
				if (Str__eq(entity, TL_IS_382)) { if (A) *A = 120080; return TRUE; }
				if (Str__eq(entity, TL_IS_383)) { if (A) *A = 8723; return TRUE; }
				if (Str__eq(entity, TL_IS_384)) { if (A) *A = 120132; return TRUE; }
				if (Str__eq(entity, TL_IS_385)) { if (A) *A = 8499; return TRUE; }
				if (Str__eq(entity, TL_IS_386)) { if (A) *A = 924; return TRUE; }
				break;
			case 'N':
				if (Str__eq(entity, TL_IS_387)) { if (A) *A = 1034; return TRUE; }
				if (Str__eq(entity, TL_IS_388)) { if (A) *A = 323; return TRUE; }
				if (Str__eq(entity, TL_IS_389)) { if (A) *A = 327; return TRUE; }
				if (Str__eq(entity, TL_IS_390)) { if (A) *A = 325; return TRUE; }
				if (Str__eq(entity, TL_IS_391)) { if (A) *A = 1053; return TRUE; }
				if (Str__eq(entity, TL_IS_392)) { if (A) *A = 8203; return TRUE; }
				if (Str__eq(entity, TL_IS_393)) { if (A) *A = 8203; return TRUE; }
				if (Str__eq(entity, TL_IS_394)) { if (A) *A = 8203; return TRUE; }
				if (Str__eq(entity, TL_IS_395)) { if (A) *A = 8203; return TRUE; }
				if (Str__eq(entity, TL_IS_396)) { if (A) *A = 8811; return TRUE; }
				if (Str__eq(entity, TL_IS_397)) { if (A) *A = 8810; return TRUE; }
				if (Str__eq(entity, TL_IS_398)) { if (A) *A = 10; return TRUE; }
				if (Str__eq(entity, TL_IS_399)) { if (A) *A = 120081; return TRUE; }
				if (Str__eq(entity, TL_IS_400)) { if (A) *A = 8288; return TRUE; }
				if (Str__eq(entity, TL_IS_401)) { if (A) *A = 160; return TRUE; }
				if (Str__eq(entity, TL_IS_402)) { if (A) *A = 8469; return TRUE; }
				if (Str__eq(entity, TL_IS_403)) { if (A) *A = 10988; return TRUE; }
				if (Str__eq(entity, TL_IS_404)) { if (A) *A = 8802; return TRUE; }
				if (Str__eq(entity, TL_IS_405)) { if (A) *A = 8813; return TRUE; }
				if (Str__eq(entity, TL_IS_406)) { if (A) *A = 8742; return TRUE; }
				if (Str__eq(entity, TL_IS_407)) { if (A) *A = 8713; return TRUE; }
				if (Str__eq(entity, TL_IS_408)) { if (A) *A = 8800; return TRUE; }
				if (Str__eq(entity, TL_IS_409)) { if (A) *A = 8770; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_410)) { if (A) *A = 8708; return TRUE; }
				if (Str__eq(entity, TL_IS_411)) { if (A) *A = 8815; return TRUE; }
				if (Str__eq(entity, TL_IS_412)) { if (A) *A = 8817; return TRUE; }
				if (Str__eq(entity, TL_IS_413)) { if (A) *A = 8807; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_414)) { if (A) *A = 8811; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_415)) { if (A) *A = 8825; return TRUE; }
				if (Str__eq(entity, TL_IS_416)) { if (A) *A = 10878; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_417)) { if (A) *A = 8821; return TRUE; }
				if (Str__eq(entity, TL_IS_418)) { if (A) *A = 8782; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_419)) { if (A) *A = 8783; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_420)) { if (A) *A = 8938; return TRUE; }
				if (Str__eq(entity, TL_IS_421)) { if (A) *A = 10703; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_422)) { if (A) *A = 8940; return TRUE; }
				if (Str__eq(entity, TL_IS_423)) { if (A) *A = 8814; return TRUE; }
				if (Str__eq(entity, TL_IS_424)) { if (A) *A = 8816; return TRUE; }
				if (Str__eq(entity, TL_IS_425)) { if (A) *A = 8824; return TRUE; }
				if (Str__eq(entity, TL_IS_426)) { if (A) *A = 8810; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_427)) { if (A) *A = 10877; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_428)) { if (A) *A = 8820; return TRUE; }
				if (Str__eq(entity, TL_IS_429)) { if (A) *A = 10914; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_430)) { if (A) *A = 10913; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_431)) { if (A) *A = 8832; return TRUE; }
				if (Str__eq(entity, TL_IS_432)) { if (A) *A = 10927; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_433)) { if (A) *A = 8928; return TRUE; }
				if (Str__eq(entity, TL_IS_434)) { if (A) *A = 8716; return TRUE; }
				if (Str__eq(entity, TL_IS_435)) { if (A) *A = 8939; return TRUE; }
				if (Str__eq(entity, TL_IS_436)) { if (A) *A = 10704; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_437)) { if (A) *A = 8941; return TRUE; }
				if (Str__eq(entity, TL_IS_438)) { if (A) *A = 8847; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_439)) { if (A) *A = 8930; return TRUE; }
				if (Str__eq(entity, TL_IS_440)) { if (A) *A = 8848; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_441)) { if (A) *A = 8931; return TRUE; }
				if (Str__eq(entity, TL_IS_442)) { if (A) *A = 8834; if (B) *B = 8402; return TRUE; }
				if (Str__eq(entity, TL_IS_443)) { if (A) *A = 8840; return TRUE; }
				if (Str__eq(entity, TL_IS_444)) { if (A) *A = 8833; return TRUE; }
				if (Str__eq(entity, TL_IS_445)) { if (A) *A = 10928; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_446)) { if (A) *A = 8929; return TRUE; }
				if (Str__eq(entity, TL_IS_447)) { if (A) *A = 8831; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_448)) { if (A) *A = 8835; if (B) *B = 8402; return TRUE; }
				if (Str__eq(entity, TL_IS_449)) { if (A) *A = 8841; return TRUE; }
				if (Str__eq(entity, TL_IS_450)) { if (A) *A = 8769; return TRUE; }
				if (Str__eq(entity, TL_IS_451)) { if (A) *A = 8772; return TRUE; }
				if (Str__eq(entity, TL_IS_452)) { if (A) *A = 8775; return TRUE; }
				if (Str__eq(entity, TL_IS_453)) { if (A) *A = 8777; return TRUE; }
				if (Str__eq(entity, TL_IS_454)) { if (A) *A = 8740; return TRUE; }
				if (Str__eq(entity, TL_IS_455)) { if (A) *A = 119977; return TRUE; }
				if (Str__eq(entity, TL_IS_456)) { if (A) *A = 209; return TRUE; }
				if (Str__eq(entity, TL_IS_457)) { if (A) *A = 209; return TRUE; }
				if (Str__eq(entity, TL_IS_458)) { if (A) *A = 925; return TRUE; }
				break;
			case 'O':
				if (Str__eq(entity, TL_IS_459)) { if (A) *A = 338; return TRUE; }
				if (Str__eq(entity, TL_IS_460)) { if (A) *A = 211; return TRUE; }
				if (Str__eq(entity, TL_IS_461)) { if (A) *A = 211; return TRUE; }
				if (Str__eq(entity, TL_IS_462)) { if (A) *A = 212; return TRUE; }
				if (Str__eq(entity, TL_IS_463)) { if (A) *A = 212; return TRUE; }
				if (Str__eq(entity, TL_IS_464)) { if (A) *A = 1054; return TRUE; }
				if (Str__eq(entity, TL_IS_465)) { if (A) *A = 336; return TRUE; }
				if (Str__eq(entity, TL_IS_466)) { if (A) *A = 120082; return TRUE; }
				if (Str__eq(entity, TL_IS_467)) { if (A) *A = 210; return TRUE; }
				if (Str__eq(entity, TL_IS_468)) { if (A) *A = 210; return TRUE; }
				if (Str__eq(entity, TL_IS_469)) { if (A) *A = 332; return TRUE; }
				if (Str__eq(entity, TL_IS_470)) { if (A) *A = 937; return TRUE; }
				if (Str__eq(entity, TL_IS_471)) { if (A) *A = 927; return TRUE; }
				if (Str__eq(entity, TL_IS_472)) { if (A) *A = 120134; return TRUE; }
				if (Str__eq(entity, TL_IS_473)) { if (A) *A = 8220; return TRUE; }
				if (Str__eq(entity, TL_IS_474)) { if (A) *A = 8216; return TRUE; }
				if (Str__eq(entity, TL_IS_475)) { if (A) *A = 10836; return TRUE; }
				if (Str__eq(entity, TL_IS_476)) { if (A) *A = 119978; return TRUE; }
				if (Str__eq(entity, TL_IS_477)) { if (A) *A = 216; return TRUE; }
				if (Str__eq(entity, TL_IS_478)) { if (A) *A = 216; return TRUE; }
				if (Str__eq(entity, TL_IS_479)) { if (A) *A = 213; return TRUE; }
				if (Str__eq(entity, TL_IS_480)) { if (A) *A = 213; return TRUE; }
				if (Str__eq(entity, TL_IS_481)) { if (A) *A = 10807; return TRUE; }
				if (Str__eq(entity, TL_IS_482)) { if (A) *A = 214; return TRUE; }
				if (Str__eq(entity, TL_IS_483)) { if (A) *A = 214; return TRUE; }
				if (Str__eq(entity, TL_IS_484)) { if (A) *A = 8254; return TRUE; }
				if (Str__eq(entity, TL_IS_485)) { if (A) *A = 9182; return TRUE; }
				if (Str__eq(entity, TL_IS_486)) { if (A) *A = 9140; return TRUE; }
				if (Str__eq(entity, TL_IS_487)) { if (A) *A = 9180; return TRUE; }
				break;
			case 'P':
				if (Str__eq(entity, TL_IS_488)) { if (A) *A = 8706; return TRUE; }
				if (Str__eq(entity, TL_IS_489)) { if (A) *A = 1055; return TRUE; }
				if (Str__eq(entity, TL_IS_490)) { if (A) *A = 120083; return TRUE; }
				if (Str__eq(entity, TL_IS_491)) { if (A) *A = 934; return TRUE; }
				if (Str__eq(entity, TL_IS_492)) { if (A) *A = 928; return TRUE; }
				if (Str__eq(entity, TL_IS_493)) { if (A) *A = 177; return TRUE; }
				if (Str__eq(entity, TL_IS_494)) { if (A) *A = 8460; return TRUE; }
				if (Str__eq(entity, TL_IS_495)) { if (A) *A = 8473; return TRUE; }
				if (Str__eq(entity, TL_IS_496)) { if (A) *A = 10939; return TRUE; }
				if (Str__eq(entity, TL_IS_497)) { if (A) *A = 8826; return TRUE; }
				if (Str__eq(entity, TL_IS_498)) { if (A) *A = 10927; return TRUE; }
				if (Str__eq(entity, TL_IS_499)) { if (A) *A = 8828; return TRUE; }
				if (Str__eq(entity, TL_IS_500)) { if (A) *A = 8830; return TRUE; }
				if (Str__eq(entity, TL_IS_501)) { if (A) *A = 8243; return TRUE; }
				if (Str__eq(entity, TL_IS_502)) { if (A) *A = 8719; return TRUE; }
				if (Str__eq(entity, TL_IS_503)) { if (A) *A = 8759; return TRUE; }
				if (Str__eq(entity, TL_IS_504)) { if (A) *A = 8733; return TRUE; }
				if (Str__eq(entity, TL_IS_505)) { if (A) *A = 119979; return TRUE; }
				if (Str__eq(entity, TL_IS_506)) { if (A) *A = 936; return TRUE; }
				break;
			case 'Q':
				if (Str__eq(entity, TL_IS_507)) { if (A) *A = 34; return TRUE; }
				if (Str__eq(entity, TL_IS_508)) { if (A) *A = 34; return TRUE; }
				if (Str__eq(entity, TL_IS_509)) { if (A) *A = 120084; return TRUE; }
				if (Str__eq(entity, TL_IS_510)) { if (A) *A = 8474; return TRUE; }
				if (Str__eq(entity, TL_IS_511)) { if (A) *A = 119980; return TRUE; }
				break;
			case 'R':
				if (Str__eq(entity, TL_IS_512)) { if (A) *A = 10512; return TRUE; }
				if (Str__eq(entity, TL_IS_513)) { if (A) *A = 174; return TRUE; }
				if (Str__eq(entity, TL_IS_514)) { if (A) *A = 174; return TRUE; }
				if (Str__eq(entity, TL_IS_515)) { if (A) *A = 340; return TRUE; }
				if (Str__eq(entity, TL_IS_516)) { if (A) *A = 10219; return TRUE; }
				if (Str__eq(entity, TL_IS_517)) { if (A) *A = 8608; return TRUE; }
				if (Str__eq(entity, TL_IS_518)) { if (A) *A = 10518; return TRUE; }
				if (Str__eq(entity, TL_IS_519)) { if (A) *A = 344; return TRUE; }
				if (Str__eq(entity, TL_IS_520)) { if (A) *A = 342; return TRUE; }
				if (Str__eq(entity, TL_IS_521)) { if (A) *A = 1056; return TRUE; }
				if (Str__eq(entity, TL_IS_522)) { if (A) *A = 8476; return TRUE; }
				if (Str__eq(entity, TL_IS_523)) { if (A) *A = 8715; return TRUE; }
				if (Str__eq(entity, TL_IS_524)) { if (A) *A = 8651; return TRUE; }
				if (Str__eq(entity, TL_IS_525)) { if (A) *A = 10607; return TRUE; }
				if (Str__eq(entity, TL_IS_526)) { if (A) *A = 8476; return TRUE; }
				if (Str__eq(entity, TL_IS_527)) { if (A) *A = 929; return TRUE; }
				if (Str__eq(entity, TL_IS_528)) { if (A) *A = 10217; return TRUE; }
				if (Str__eq(entity, TL_IS_529)) { if (A) *A = 8594; return TRUE; }
				if (Str__eq(entity, TL_IS_530)) { if (A) *A = 8677; return TRUE; }
				if (Str__eq(entity, TL_IS_531)) { if (A) *A = 8644; return TRUE; }
				if (Str__eq(entity, TL_IS_532)) { if (A) *A = 8969; return TRUE; }
				if (Str__eq(entity, TL_IS_533)) { if (A) *A = 10215; return TRUE; }
				if (Str__eq(entity, TL_IS_534)) { if (A) *A = 10589; return TRUE; }
				if (Str__eq(entity, TL_IS_535)) { if (A) *A = 8642; return TRUE; }
				if (Str__eq(entity, TL_IS_536)) { if (A) *A = 10581; return TRUE; }
				if (Str__eq(entity, TL_IS_537)) { if (A) *A = 8971; return TRUE; }
				if (Str__eq(entity, TL_IS_538)) { if (A) *A = 8866; return TRUE; }
				if (Str__eq(entity, TL_IS_539)) { if (A) *A = 8614; return TRUE; }
				if (Str__eq(entity, TL_IS_540)) { if (A) *A = 10587; return TRUE; }
				if (Str__eq(entity, TL_IS_541)) { if (A) *A = 8883; return TRUE; }
				if (Str__eq(entity, TL_IS_542)) { if (A) *A = 10704; return TRUE; }
				if (Str__eq(entity, TL_IS_543)) { if (A) *A = 8885; return TRUE; }
				if (Str__eq(entity, TL_IS_544)) { if (A) *A = 10575; return TRUE; }
				if (Str__eq(entity, TL_IS_545)) { if (A) *A = 10588; return TRUE; }
				if (Str__eq(entity, TL_IS_546)) { if (A) *A = 8638; return TRUE; }
				if (Str__eq(entity, TL_IS_547)) { if (A) *A = 10580; return TRUE; }
				if (Str__eq(entity, TL_IS_548)) { if (A) *A = 8640; return TRUE; }
				if (Str__eq(entity, TL_IS_549)) { if (A) *A = 10579; return TRUE; }
				if (Str__eq(entity, TL_IS_550)) { if (A) *A = 8658; return TRUE; }
				if (Str__eq(entity, TL_IS_551)) { if (A) *A = 8477; return TRUE; }
				if (Str__eq(entity, TL_IS_552)) { if (A) *A = 10608; return TRUE; }
				if (Str__eq(entity, TL_IS_553)) { if (A) *A = 8667; return TRUE; }
				if (Str__eq(entity, TL_IS_554)) { if (A) *A = 8475; return TRUE; }
				if (Str__eq(entity, TL_IS_555)) { if (A) *A = 8625; return TRUE; }
				if (Str__eq(entity, TL_IS_556)) { if (A) *A = 10740; return TRUE; }
				break;
			case 'S':
				if (Str__eq(entity, TL_IS_557)) { if (A) *A = 1065; return TRUE; }
				if (Str__eq(entity, TL_IS_558)) { if (A) *A = 1064; return TRUE; }
				if (Str__eq(entity, TL_IS_559)) { if (A) *A = 1068; return TRUE; }
				if (Str__eq(entity, TL_IS_560)) { if (A) *A = 346; return TRUE; }
				if (Str__eq(entity, TL_IS_561)) { if (A) *A = 10940; return TRUE; }
				if (Str__eq(entity, TL_IS_562)) { if (A) *A = 352; return TRUE; }
				if (Str__eq(entity, TL_IS_563)) { if (A) *A = 350; return TRUE; }
				if (Str__eq(entity, TL_IS_564)) { if (A) *A = 348; return TRUE; }
				if (Str__eq(entity, TL_IS_565)) { if (A) *A = 1057; return TRUE; }
				if (Str__eq(entity, TL_IS_566)) { if (A) *A = 120086; return TRUE; }
				if (Str__eq(entity, TL_IS_567)) { if (A) *A = 8595; return TRUE; }
				if (Str__eq(entity, TL_IS_568)) { if (A) *A = 8592; return TRUE; }
				if (Str__eq(entity, TL_IS_569)) { if (A) *A = 8594; return TRUE; }
				if (Str__eq(entity, TL_IS_570)) { if (A) *A = 8593; return TRUE; }
				if (Str__eq(entity, TL_IS_571)) { if (A) *A = 931; return TRUE; }
				if (Str__eq(entity, TL_IS_572)) { if (A) *A = 8728; return TRUE; }
				if (Str__eq(entity, TL_IS_573)) { if (A) *A = 120138; return TRUE; }
				if (Str__eq(entity, TL_IS_574)) { if (A) *A = 8730; return TRUE; }
				if (Str__eq(entity, TL_IS_575)) { if (A) *A = 9633; return TRUE; }
				if (Str__eq(entity, TL_IS_576)) { if (A) *A = 8851; return TRUE; }
				if (Str__eq(entity, TL_IS_577)) { if (A) *A = 8847; return TRUE; }
				if (Str__eq(entity, TL_IS_578)) { if (A) *A = 8849; return TRUE; }
				if (Str__eq(entity, TL_IS_579)) { if (A) *A = 8848; return TRUE; }
				if (Str__eq(entity, TL_IS_580)) { if (A) *A = 8850; return TRUE; }
				if (Str__eq(entity, TL_IS_581)) { if (A) *A = 8852; return TRUE; }
				if (Str__eq(entity, TL_IS_582)) { if (A) *A = 119982; return TRUE; }
				if (Str__eq(entity, TL_IS_583)) { if (A) *A = 8902; return TRUE; }
				if (Str__eq(entity, TL_IS_584)) { if (A) *A = 8912; return TRUE; }
				if (Str__eq(entity, TL_IS_585)) { if (A) *A = 8912; return TRUE; }
				if (Str__eq(entity, TL_IS_586)) { if (A) *A = 8838; return TRUE; }
				if (Str__eq(entity, TL_IS_587)) { if (A) *A = 8827; return TRUE; }
				if (Str__eq(entity, TL_IS_588)) { if (A) *A = 10928; return TRUE; }
				if (Str__eq(entity, TL_IS_589)) { if (A) *A = 8829; return TRUE; }
				if (Str__eq(entity, TL_IS_590)) { if (A) *A = 8831; return TRUE; }
				if (Str__eq(entity, TL_IS_591)) { if (A) *A = 8715; return TRUE; }
				if (Str__eq(entity, TL_IS_592)) { if (A) *A = 8721; return TRUE; }
				if (Str__eq(entity, TL_IS_593)) { if (A) *A = 8913; return TRUE; }
				if (Str__eq(entity, TL_IS_594)) { if (A) *A = 8835; return TRUE; }
				if (Str__eq(entity, TL_IS_595)) { if (A) *A = 8839; return TRUE; }
				if (Str__eq(entity, TL_IS_596)) { if (A) *A = 8913; return TRUE; }
				break;
			case 'T':
				if (Str__eq(entity, TL_IS_597)) { if (A) *A = 222; return TRUE; }
				if (Str__eq(entity, TL_IS_598)) { if (A) *A = 222; return TRUE; }
				if (Str__eq(entity, TL_IS_599)) { if (A) *A = 8482; return TRUE; }
				if (Str__eq(entity, TL_IS_600)) { if (A) *A = 1035; return TRUE; }
				if (Str__eq(entity, TL_IS_601)) { if (A) *A = 1062; return TRUE; }
				if (Str__eq(entity, TL_IS_602)) { if (A) *A = 9; return TRUE; }
				if (Str__eq(entity, TL_IS_603)) { if (A) *A = 932; return TRUE; }
				if (Str__eq(entity, TL_IS_604)) { if (A) *A = 356; return TRUE; }
				if (Str__eq(entity, TL_IS_605)) { if (A) *A = 354; return TRUE; }
				if (Str__eq(entity, TL_IS_606)) { if (A) *A = 1058; return TRUE; }
				if (Str__eq(entity, TL_IS_607)) { if (A) *A = 120087; return TRUE; }
				if (Str__eq(entity, TL_IS_608)) { if (A) *A = 8756; return TRUE; }
				if (Str__eq(entity, TL_IS_609)) { if (A) *A = 920; return TRUE; }
				if (Str__eq(entity, TL_IS_610)) { if (A) *A = 8287; if (B) *B = 8202; return TRUE; }
				if (Str__eq(entity, TL_IS_611)) { if (A) *A = 8201; return TRUE; }
				if (Str__eq(entity, TL_IS_612)) { if (A) *A = 8764; return TRUE; }
				if (Str__eq(entity, TL_IS_613)) { if (A) *A = 8771; return TRUE; }
				if (Str__eq(entity, TL_IS_614)) { if (A) *A = 8773; return TRUE; }
				if (Str__eq(entity, TL_IS_615)) { if (A) *A = 8776; return TRUE; }
				if (Str__eq(entity, TL_IS_616)) { if (A) *A = 120139; return TRUE; }
				if (Str__eq(entity, TL_IS_617)) { if (A) *A = 8411; return TRUE; }
				if (Str__eq(entity, TL_IS_618)) { if (A) *A = 119983; return TRUE; }
				if (Str__eq(entity, TL_IS_619)) { if (A) *A = 358; return TRUE; }
				break;
			case 'U':
				if (Str__eq(entity, TL_IS_620)) { if (A) *A = 218; return TRUE; }
				if (Str__eq(entity, TL_IS_621)) { if (A) *A = 218; return TRUE; }
				if (Str__eq(entity, TL_IS_622)) { if (A) *A = 8607; return TRUE; }
				if (Str__eq(entity, TL_IS_623)) { if (A) *A = 10569; return TRUE; }
				if (Str__eq(entity, TL_IS_624)) { if (A) *A = 1038; return TRUE; }
				if (Str__eq(entity, TL_IS_625)) { if (A) *A = 364; return TRUE; }
				if (Str__eq(entity, TL_IS_626)) { if (A) *A = 219; return TRUE; }
				if (Str__eq(entity, TL_IS_627)) { if (A) *A = 219; return TRUE; }
				if (Str__eq(entity, TL_IS_628)) { if (A) *A = 1059; return TRUE; }
				if (Str__eq(entity, TL_IS_629)) { if (A) *A = 368; return TRUE; }
				if (Str__eq(entity, TL_IS_630)) { if (A) *A = 120088; return TRUE; }
				if (Str__eq(entity, TL_IS_631)) { if (A) *A = 217; return TRUE; }
				if (Str__eq(entity, TL_IS_632)) { if (A) *A = 217; return TRUE; }
				if (Str__eq(entity, TL_IS_633)) { if (A) *A = 362; return TRUE; }
				if (Str__eq(entity, TL_IS_634)) { if (A) *A = 95; return TRUE; }
				if (Str__eq(entity, TL_IS_635)) { if (A) *A = 9183; return TRUE; }
				if (Str__eq(entity, TL_IS_636)) { if (A) *A = 9141; return TRUE; }
				if (Str__eq(entity, TL_IS_637)) { if (A) *A = 9181; return TRUE; }
				if (Str__eq(entity, TL_IS_638)) { if (A) *A = 8899; return TRUE; }
				if (Str__eq(entity, TL_IS_639)) { if (A) *A = 8846; return TRUE; }
				if (Str__eq(entity, TL_IS_640)) { if (A) *A = 370; return TRUE; }
				if (Str__eq(entity, TL_IS_641)) { if (A) *A = 120140; return TRUE; }
				if (Str__eq(entity, TL_IS_642)) { if (A) *A = 8593; return TRUE; }
				if (Str__eq(entity, TL_IS_643)) { if (A) *A = 10514; return TRUE; }
				if (Str__eq(entity, TL_IS_644)) { if (A) *A = 8645; return TRUE; }
				if (Str__eq(entity, TL_IS_645)) { if (A) *A = 8597; return TRUE; }
				if (Str__eq(entity, TL_IS_646)) { if (A) *A = 10606; return TRUE; }
				if (Str__eq(entity, TL_IS_647)) { if (A) *A = 8869; return TRUE; }
				if (Str__eq(entity, TL_IS_648)) { if (A) *A = 8613; return TRUE; }
				if (Str__eq(entity, TL_IS_649)) { if (A) *A = 8657; return TRUE; }
				if (Str__eq(entity, TL_IS_650)) { if (A) *A = 8661; return TRUE; }
				if (Str__eq(entity, TL_IS_651)) { if (A) *A = 8598; return TRUE; }
				if (Str__eq(entity, TL_IS_652)) { if (A) *A = 8599; return TRUE; }
				if (Str__eq(entity, TL_IS_653)) { if (A) *A = 978; return TRUE; }
				if (Str__eq(entity, TL_IS_654)) { if (A) *A = 933; return TRUE; }
				if (Str__eq(entity, TL_IS_655)) { if (A) *A = 366; return TRUE; }
				if (Str__eq(entity, TL_IS_656)) { if (A) *A = 119984; return TRUE; }
				if (Str__eq(entity, TL_IS_657)) { if (A) *A = 360; return TRUE; }
				if (Str__eq(entity, TL_IS_658)) { if (A) *A = 220; return TRUE; }
				if (Str__eq(entity, TL_IS_659)) { if (A) *A = 220; return TRUE; }
				break;
			case 'V':
				if (Str__eq(entity, TL_IS_660)) { if (A) *A = 8875; return TRUE; }
				if (Str__eq(entity, TL_IS_661)) { if (A) *A = 10987; return TRUE; }
				if (Str__eq(entity, TL_IS_662)) { if (A) *A = 1042; return TRUE; }
				if (Str__eq(entity, TL_IS_663)) { if (A) *A = 8873; return TRUE; }
				if (Str__eq(entity, TL_IS_664)) { if (A) *A = 10982; return TRUE; }
				if (Str__eq(entity, TL_IS_665)) { if (A) *A = 8897; return TRUE; }
				if (Str__eq(entity, TL_IS_666)) { if (A) *A = 8214; return TRUE; }
				if (Str__eq(entity, TL_IS_667)) { if (A) *A = 8214; return TRUE; }
				if (Str__eq(entity, TL_IS_668)) { if (A) *A = 8739; return TRUE; }
				if (Str__eq(entity, TL_IS_669)) { if (A) *A = 124; return TRUE; }
				if (Str__eq(entity, TL_IS_670)) { if (A) *A = 10072; return TRUE; }
				if (Str__eq(entity, TL_IS_671)) { if (A) *A = 8768; return TRUE; }
				if (Str__eq(entity, TL_IS_672)) { if (A) *A = 8202; return TRUE; }
				if (Str__eq(entity, TL_IS_673)) { if (A) *A = 120089; return TRUE; }
				if (Str__eq(entity, TL_IS_674)) { if (A) *A = 120141; return TRUE; }
				if (Str__eq(entity, TL_IS_675)) { if (A) *A = 119985; return TRUE; }
				if (Str__eq(entity, TL_IS_676)) { if (A) *A = 8874; return TRUE; }
				break;
			case 'W':
				if (Str__eq(entity, TL_IS_677)) { if (A) *A = 372; return TRUE; }
				if (Str__eq(entity, TL_IS_678)) { if (A) *A = 8896; return TRUE; }
				if (Str__eq(entity, TL_IS_679)) { if (A) *A = 120090; return TRUE; }
				if (Str__eq(entity, TL_IS_680)) { if (A) *A = 120142; return TRUE; }
				if (Str__eq(entity, TL_IS_681)) { if (A) *A = 119986; return TRUE; }
				break;
			case 'X':
				if (Str__eq(entity, TL_IS_682)) { if (A) *A = 120091; return TRUE; }
				if (Str__eq(entity, TL_IS_683)) { if (A) *A = 926; return TRUE; }
				if (Str__eq(entity, TL_IS_684)) { if (A) *A = 120143; return TRUE; }
				if (Str__eq(entity, TL_IS_685)) { if (A) *A = 119987; return TRUE; }
				break;
			case 'Y':
				if (Str__eq(entity, TL_IS_686)) { if (A) *A = 1071; return TRUE; }
				if (Str__eq(entity, TL_IS_687)) { if (A) *A = 1031; return TRUE; }
				if (Str__eq(entity, TL_IS_688)) { if (A) *A = 1070; return TRUE; }
				if (Str__eq(entity, TL_IS_689)) { if (A) *A = 221; return TRUE; }
				if (Str__eq(entity, TL_IS_690)) { if (A) *A = 221; return TRUE; }
				if (Str__eq(entity, TL_IS_691)) { if (A) *A = 374; return TRUE; }
				if (Str__eq(entity, TL_IS_692)) { if (A) *A = 1067; return TRUE; }
				if (Str__eq(entity, TL_IS_693)) { if (A) *A = 120092; return TRUE; }
				if (Str__eq(entity, TL_IS_694)) { if (A) *A = 120144; return TRUE; }
				if (Str__eq(entity, TL_IS_695)) { if (A) *A = 119988; return TRUE; }
				if (Str__eq(entity, TL_IS_696)) { if (A) *A = 376; return TRUE; }
				break;
			case 'Z':
				if (Str__eq(entity, TL_IS_697)) { if (A) *A = 1046; return TRUE; }
				if (Str__eq(entity, TL_IS_698)) { if (A) *A = 377; return TRUE; }
				if (Str__eq(entity, TL_IS_699)) { if (A) *A = 381; return TRUE; }
				if (Str__eq(entity, TL_IS_700)) { if (A) *A = 1047; return TRUE; }
				if (Str__eq(entity, TL_IS_701)) { if (A) *A = 379; return TRUE; }
				if (Str__eq(entity, TL_IS_702)) { if (A) *A = 8203; return TRUE; }
				if (Str__eq(entity, TL_IS_703)) { if (A) *A = 918; return TRUE; }
				if (Str__eq(entity, TL_IS_704)) { if (A) *A = 8488; return TRUE; }
				if (Str__eq(entity, TL_IS_705)) { if (A) *A = 8484; return TRUE; }
				if (Str__eq(entity, TL_IS_706)) { if (A) *A = 119989; return TRUE; }
				break;
			case 'a':
				if (Str__eq(entity, TL_IS_707)) { if (A) *A = 225; return TRUE; }
				if (Str__eq(entity, TL_IS_708)) { if (A) *A = 225; return TRUE; }
				if (Str__eq(entity, TL_IS_709)) { if (A) *A = 259; return TRUE; }
				if (Str__eq(entity, TL_IS_710)) { if (A) *A = 8766; return TRUE; }
				if (Str__eq(entity, TL_IS_711)) { if (A) *A = 8766; if (B) *B = 819; return TRUE; }
				if (Str__eq(entity, TL_IS_712)) { if (A) *A = 8767; return TRUE; }
				if (Str__eq(entity, TL_IS_713)) { if (A) *A = 226; return TRUE; }
				if (Str__eq(entity, TL_IS_714)) { if (A) *A = 226; return TRUE; }
				if (Str__eq(entity, TL_IS_715)) { if (A) *A = 180; return TRUE; }
				if (Str__eq(entity, TL_IS_716)) { if (A) *A = 180; return TRUE; }
				if (Str__eq(entity, TL_IS_717)) { if (A) *A = 1072; return TRUE; }
				if (Str__eq(entity, TL_IS_718)) { if (A) *A = 230; return TRUE; }
				if (Str__eq(entity, TL_IS_719)) { if (A) *A = 230; return TRUE; }
				if (Str__eq(entity, TL_IS_720)) { if (A) *A = 8289; return TRUE; }
				if (Str__eq(entity, TL_IS_721)) { if (A) *A = 120094; return TRUE; }
				if (Str__eq(entity, TL_IS_722)) { if (A) *A = 224; return TRUE; }
				if (Str__eq(entity, TL_IS_723)) { if (A) *A = 224; return TRUE; }
				if (Str__eq(entity, TL_IS_724)) { if (A) *A = 8501; return TRUE; }
				if (Str__eq(entity, TL_IS_725)) { if (A) *A = 8501; return TRUE; }
				if (Str__eq(entity, TL_IS_726)) { if (A) *A = 945; return TRUE; }
				if (Str__eq(entity, TL_IS_727)) { if (A) *A = 257; return TRUE; }
				if (Str__eq(entity, TL_IS_728)) { if (A) *A = 10815; return TRUE; }
				if (Str__eq(entity, TL_IS_729)) { if (A) *A = 38; return TRUE; }
				if (Str__eq(entity, TL_IS_730)) { if (A) *A = 38; return TRUE; }
				if (Str__eq(entity, TL_IS_731)) { if (A) *A = 8743; return TRUE; }
				if (Str__eq(entity, TL_IS_732)) { if (A) *A = 10837; return TRUE; }
				if (Str__eq(entity, TL_IS_733)) { if (A) *A = 10844; return TRUE; }
				if (Str__eq(entity, TL_IS_734)) { if (A) *A = 10840; return TRUE; }
				if (Str__eq(entity, TL_IS_735)) { if (A) *A = 10842; return TRUE; }
				if (Str__eq(entity, TL_IS_736)) { if (A) *A = 8736; return TRUE; }
				if (Str__eq(entity, TL_IS_737)) { if (A) *A = 10660; return TRUE; }
				if (Str__eq(entity, TL_IS_738)) { if (A) *A = 8736; return TRUE; }
				if (Str__eq(entity, TL_IS_739)) { if (A) *A = 8737; return TRUE; }
				if (Str__eq(entity, TL_IS_740)) { if (A) *A = 10664; return TRUE; }
				if (Str__eq(entity, TL_IS_741)) { if (A) *A = 10665; return TRUE; }
				if (Str__eq(entity, TL_IS_742)) { if (A) *A = 10666; return TRUE; }
				if (Str__eq(entity, TL_IS_743)) { if (A) *A = 10667; return TRUE; }
				if (Str__eq(entity, TL_IS_744)) { if (A) *A = 10668; return TRUE; }
				if (Str__eq(entity, TL_IS_745)) { if (A) *A = 10669; return TRUE; }
				if (Str__eq(entity, TL_IS_746)) { if (A) *A = 10670; return TRUE; }
				if (Str__eq(entity, TL_IS_747)) { if (A) *A = 10671; return TRUE; }
				if (Str__eq(entity, TL_IS_748)) { if (A) *A = 8735; return TRUE; }
				if (Str__eq(entity, TL_IS_749)) { if (A) *A = 8894; return TRUE; }
				if (Str__eq(entity, TL_IS_750)) { if (A) *A = 10653; return TRUE; }
				if (Str__eq(entity, TL_IS_751)) { if (A) *A = 8738; return TRUE; }
				if (Str__eq(entity, TL_IS_752)) { if (A) *A = 197; return TRUE; }
				if (Str__eq(entity, TL_IS_753)) { if (A) *A = 9084; return TRUE; }
				if (Str__eq(entity, TL_IS_754)) { if (A) *A = 261; return TRUE; }
				if (Str__eq(entity, TL_IS_755)) { if (A) *A = 120146; return TRUE; }
				if (Str__eq(entity, TL_IS_756)) { if (A) *A = 8776; return TRUE; }
				if (Str__eq(entity, TL_IS_757)) { if (A) *A = 10864; return TRUE; }
				if (Str__eq(entity, TL_IS_758)) { if (A) *A = 10863; return TRUE; }
				if (Str__eq(entity, TL_IS_759)) { if (A) *A = 8778; return TRUE; }
				if (Str__eq(entity, TL_IS_760)) { if (A) *A = 8779; return TRUE; }
				if (Str__eq(entity, TL_IS_761)) { if (A) *A = 39; return TRUE; }
				if (Str__eq(entity, TL_IS_762)) { if (A) *A = 8776; return TRUE; }
				if (Str__eq(entity, TL_IS_763)) { if (A) *A = 8778; return TRUE; }
				if (Str__eq(entity, TL_IS_764)) { if (A) *A = 229; return TRUE; }
				if (Str__eq(entity, TL_IS_765)) { if (A) *A = 229; return TRUE; }
				if (Str__eq(entity, TL_IS_766)) { if (A) *A = 119990; return TRUE; }
				if (Str__eq(entity, TL_IS_767)) { if (A) *A = 42; return TRUE; }
				if (Str__eq(entity, TL_IS_768)) { if (A) *A = 8776; return TRUE; }
				if (Str__eq(entity, TL_IS_769)) { if (A) *A = 8781; return TRUE; }
				if (Str__eq(entity, TL_IS_770)) { if (A) *A = 227; return TRUE; }
				if (Str__eq(entity, TL_IS_771)) { if (A) *A = 227; return TRUE; }
				if (Str__eq(entity, TL_IS_772)) { if (A) *A = 228; return TRUE; }
				if (Str__eq(entity, TL_IS_773)) { if (A) *A = 228; return TRUE; }
				if (Str__eq(entity, TL_IS_774)) { if (A) *A = 8755; return TRUE; }
				if (Str__eq(entity, TL_IS_775)) { if (A) *A = 10769; return TRUE; }
				break;
			case 'b':
				if (Str__eq(entity, TL_IS_776)) { if (A) *A = 10989; return TRUE; }
				if (Str__eq(entity, TL_IS_777)) { if (A) *A = 8780; return TRUE; }
				if (Str__eq(entity, TL_IS_778)) { if (A) *A = 1014; return TRUE; }
				if (Str__eq(entity, TL_IS_779)) { if (A) *A = 8245; return TRUE; }
				if (Str__eq(entity, TL_IS_780)) { if (A) *A = 8765; return TRUE; }
				if (Str__eq(entity, TL_IS_781)) { if (A) *A = 8909; return TRUE; }
				if (Str__eq(entity, TL_IS_782)) { if (A) *A = 8893; return TRUE; }
				if (Str__eq(entity, TL_IS_783)) { if (A) *A = 8965; return TRUE; }
				if (Str__eq(entity, TL_IS_784)) { if (A) *A = 8965; return TRUE; }
				if (Str__eq(entity, TL_IS_785)) { if (A) *A = 9141; return TRUE; }
				if (Str__eq(entity, TL_IS_786)) { if (A) *A = 9142; return TRUE; }
				if (Str__eq(entity, TL_IS_787)) { if (A) *A = 8780; return TRUE; }
				if (Str__eq(entity, TL_IS_788)) { if (A) *A = 1073; return TRUE; }
				if (Str__eq(entity, TL_IS_789)) { if (A) *A = 8222; return TRUE; }
				if (Str__eq(entity, TL_IS_790)) { if (A) *A = 8757; return TRUE; }
				if (Str__eq(entity, TL_IS_791)) { if (A) *A = 8757; return TRUE; }
				if (Str__eq(entity, TL_IS_792)) { if (A) *A = 10672; return TRUE; }
				if (Str__eq(entity, TL_IS_793)) { if (A) *A = 1014; return TRUE; }
				if (Str__eq(entity, TL_IS_794)) { if (A) *A = 8492; return TRUE; }
				if (Str__eq(entity, TL_IS_795)) { if (A) *A = 946; return TRUE; }
				if (Str__eq(entity, TL_IS_796)) { if (A) *A = 8502; return TRUE; }
				if (Str__eq(entity, TL_IS_797)) { if (A) *A = 8812; return TRUE; }
				if (Str__eq(entity, TL_IS_798)) { if (A) *A = 120095; return TRUE; }
				if (Str__eq(entity, TL_IS_799)) { if (A) *A = 8898; return TRUE; }
				if (Str__eq(entity, TL_IS_800)) { if (A) *A = 9711; return TRUE; }
				if (Str__eq(entity, TL_IS_801)) { if (A) *A = 8899; return TRUE; }
				if (Str__eq(entity, TL_IS_802)) { if (A) *A = 10752; return TRUE; }
				if (Str__eq(entity, TL_IS_803)) { if (A) *A = 10753; return TRUE; }
				if (Str__eq(entity, TL_IS_804)) { if (A) *A = 10754; return TRUE; }
				if (Str__eq(entity, TL_IS_805)) { if (A) *A = 10758; return TRUE; }
				if (Str__eq(entity, TL_IS_806)) { if (A) *A = 9733; return TRUE; }
				if (Str__eq(entity, TL_IS_807)) { if (A) *A = 9661; return TRUE; }
				if (Str__eq(entity, TL_IS_808)) { if (A) *A = 9651; return TRUE; }
				if (Str__eq(entity, TL_IS_809)) { if (A) *A = 10756; return TRUE; }
				if (Str__eq(entity, TL_IS_810)) { if (A) *A = 8897; return TRUE; }
				if (Str__eq(entity, TL_IS_811)) { if (A) *A = 8896; return TRUE; }
				if (Str__eq(entity, TL_IS_812)) { if (A) *A = 10509; return TRUE; }
				if (Str__eq(entity, TL_IS_813)) { if (A) *A = 10731; return TRUE; }
				if (Str__eq(entity, TL_IS_814)) { if (A) *A = 9642; return TRUE; }
				if (Str__eq(entity, TL_IS_815)) { if (A) *A = 9652; return TRUE; }
				if (Str__eq(entity, TL_IS_816)) { if (A) *A = 9662; return TRUE; }
				if (Str__eq(entity, TL_IS_817)) { if (A) *A = 9666; return TRUE; }
				if (Str__eq(entity, TL_IS_818)) { if (A) *A = 9656; return TRUE; }
				if (Str__eq(entity, TL_IS_819)) { if (A) *A = 9251; return TRUE; }
				if (Str__eq(entity, TL_IS_820)) { if (A) *A = 9618; return TRUE; }
				if (Str__eq(entity, TL_IS_821)) { if (A) *A = 9617; return TRUE; }
				if (Str__eq(entity, TL_IS_822)) { if (A) *A = 9619; return TRUE; }
				if (Str__eq(entity, TL_IS_823)) { if (A) *A = 9608; return TRUE; }
				if (Str__eq(entity, TL_IS_824)) { if (A) *A = 61; if (B) *B = 8421; return TRUE; }
				if (Str__eq(entity, TL_IS_825)) { if (A) *A = 8801; if (B) *B = 8421; return TRUE; }
				if (Str__eq(entity, TL_IS_826)) { if (A) *A = 8976; return TRUE; }
				if (Str__eq(entity, TL_IS_827)) { if (A) *A = 120147; return TRUE; }
				if (Str__eq(entity, TL_IS_828)) { if (A) *A = 8869; return TRUE; }
				if (Str__eq(entity, TL_IS_829)) { if (A) *A = 8869; return TRUE; }
				if (Str__eq(entity, TL_IS_830)) { if (A) *A = 8904; return TRUE; }
				if (Str__eq(entity, TL_IS_831)) { if (A) *A = 9559; return TRUE; }
				if (Str__eq(entity, TL_IS_832)) { if (A) *A = 9556; return TRUE; }
				if (Str__eq(entity, TL_IS_833)) { if (A) *A = 9558; return TRUE; }
				if (Str__eq(entity, TL_IS_834)) { if (A) *A = 9555; return TRUE; }
				if (Str__eq(entity, TL_IS_835)) { if (A) *A = 9552; return TRUE; }
				if (Str__eq(entity, TL_IS_836)) { if (A) *A = 9574; return TRUE; }
				if (Str__eq(entity, TL_IS_837)) { if (A) *A = 9577; return TRUE; }
				if (Str__eq(entity, TL_IS_838)) { if (A) *A = 9572; return TRUE; }
				if (Str__eq(entity, TL_IS_839)) { if (A) *A = 9575; return TRUE; }
				if (Str__eq(entity, TL_IS_840)) { if (A) *A = 9565; return TRUE; }
				if (Str__eq(entity, TL_IS_841)) { if (A) *A = 9562; return TRUE; }
				if (Str__eq(entity, TL_IS_842)) { if (A) *A = 9564; return TRUE; }
				if (Str__eq(entity, TL_IS_843)) { if (A) *A = 9561; return TRUE; }
				if (Str__eq(entity, TL_IS_844)) { if (A) *A = 9553; return TRUE; }
				if (Str__eq(entity, TL_IS_845)) { if (A) *A = 9580; return TRUE; }
				if (Str__eq(entity, TL_IS_846)) { if (A) *A = 9571; return TRUE; }
				if (Str__eq(entity, TL_IS_847)) { if (A) *A = 9568; return TRUE; }
				if (Str__eq(entity, TL_IS_848)) { if (A) *A = 9579; return TRUE; }
				if (Str__eq(entity, TL_IS_849)) { if (A) *A = 9570; return TRUE; }
				if (Str__eq(entity, TL_IS_850)) { if (A) *A = 9567; return TRUE; }
				if (Str__eq(entity, TL_IS_851)) { if (A) *A = 10697; return TRUE; }
				if (Str__eq(entity, TL_IS_852)) { if (A) *A = 9557; return TRUE; }
				if (Str__eq(entity, TL_IS_853)) { if (A) *A = 9554; return TRUE; }
				if (Str__eq(entity, TL_IS_854)) { if (A) *A = 9488; return TRUE; }
				if (Str__eq(entity, TL_IS_855)) { if (A) *A = 9484; return TRUE; }
				if (Str__eq(entity, TL_IS_856)) { if (A) *A = 9472; return TRUE; }
				if (Str__eq(entity, TL_IS_857)) { if (A) *A = 9573; return TRUE; }
				if (Str__eq(entity, TL_IS_858)) { if (A) *A = 9576; return TRUE; }
				if (Str__eq(entity, TL_IS_859)) { if (A) *A = 9516; return TRUE; }
				if (Str__eq(entity, TL_IS_860)) { if (A) *A = 9524; return TRUE; }
				if (Str__eq(entity, TL_IS_861)) { if (A) *A = 8863; return TRUE; }
				if (Str__eq(entity, TL_IS_862)) { if (A) *A = 8862; return TRUE; }
				if (Str__eq(entity, TL_IS_863)) { if (A) *A = 8864; return TRUE; }
				if (Str__eq(entity, TL_IS_864)) { if (A) *A = 9563; return TRUE; }
				if (Str__eq(entity, TL_IS_865)) { if (A) *A = 9560; return TRUE; }
				if (Str__eq(entity, TL_IS_866)) { if (A) *A = 9496; return TRUE; }
				if (Str__eq(entity, TL_IS_867)) { if (A) *A = 9492; return TRUE; }
				if (Str__eq(entity, TL_IS_868)) { if (A) *A = 9474; return TRUE; }
				if (Str__eq(entity, TL_IS_869)) { if (A) *A = 9578; return TRUE; }
				if (Str__eq(entity, TL_IS_870)) { if (A) *A = 9569; return TRUE; }
				if (Str__eq(entity, TL_IS_871)) { if (A) *A = 9566; return TRUE; }
				if (Str__eq(entity, TL_IS_872)) { if (A) *A = 9532; return TRUE; }
				if (Str__eq(entity, TL_IS_873)) { if (A) *A = 9508; return TRUE; }
				if (Str__eq(entity, TL_IS_874)) { if (A) *A = 9500; return TRUE; }
				if (Str__eq(entity, TL_IS_875)) { if (A) *A = 8245; return TRUE; }
				if (Str__eq(entity, TL_IS_876)) { if (A) *A = 728; return TRUE; }
				if (Str__eq(entity, TL_IS_877)) { if (A) *A = 166; return TRUE; }
				if (Str__eq(entity, TL_IS_878)) { if (A) *A = 166; return TRUE; }
				if (Str__eq(entity, TL_IS_879)) { if (A) *A = 119991; return TRUE; }
				if (Str__eq(entity, TL_IS_880)) { if (A) *A = 8271; return TRUE; }
				if (Str__eq(entity, TL_IS_881)) { if (A) *A = 8765; return TRUE; }
				if (Str__eq(entity, TL_IS_882)) { if (A) *A = 8909; return TRUE; }
				if (Str__eq(entity, TL_IS_883)) { if (A) *A = 92; return TRUE; }
				if (Str__eq(entity, TL_IS_884)) { if (A) *A = 10693; return TRUE; }
				if (Str__eq(entity, TL_IS_885)) { if (A) *A = 10184; return TRUE; }
				if (Str__eq(entity, TL_IS_886)) { if (A) *A = 8226; return TRUE; }
				if (Str__eq(entity, TL_IS_887)) { if (A) *A = 8226; return TRUE; }
				if (Str__eq(entity, TL_IS_888)) { if (A) *A = 8782; return TRUE; }
				if (Str__eq(entity, TL_IS_889)) { if (A) *A = 10926; return TRUE; }
				if (Str__eq(entity, TL_IS_890)) { if (A) *A = 8783; return TRUE; }
				if (Str__eq(entity, TL_IS_891)) { if (A) *A = 8783; return TRUE; }
				break;
			case 'c':
				if (Str__eq(entity, TL_IS_892)) { if (A) *A = 263; return TRUE; }
				if (Str__eq(entity, TL_IS_893)) { if (A) *A = 8745; return TRUE; }
				if (Str__eq(entity, TL_IS_894)) { if (A) *A = 10820; return TRUE; }
				if (Str__eq(entity, TL_IS_895)) { if (A) *A = 10825; return TRUE; }
				if (Str__eq(entity, TL_IS_896)) { if (A) *A = 10827; return TRUE; }
				if (Str__eq(entity, TL_IS_897)) { if (A) *A = 10823; return TRUE; }
				if (Str__eq(entity, TL_IS_898)) { if (A) *A = 10816; return TRUE; }
				if (Str__eq(entity, TL_IS_899)) { if (A) *A = 8745; if (B) *B = 65024; return TRUE; }
				if (Str__eq(entity, TL_IS_900)) { if (A) *A = 8257; return TRUE; }
				if (Str__eq(entity, TL_IS_901)) { if (A) *A = 711; return TRUE; }
				if (Str__eq(entity, TL_IS_902)) { if (A) *A = 10829; return TRUE; }
				if (Str__eq(entity, TL_IS_903)) { if (A) *A = 269; return TRUE; }
				if (Str__eq(entity, TL_IS_904)) { if (A) *A = 231; return TRUE; }
				if (Str__eq(entity, TL_IS_905)) { if (A) *A = 231; return TRUE; }
				if (Str__eq(entity, TL_IS_906)) { if (A) *A = 265; return TRUE; }
				if (Str__eq(entity, TL_IS_907)) { if (A) *A = 10828; return TRUE; }
				if (Str__eq(entity, TL_IS_908)) { if (A) *A = 10832; return TRUE; }
				if (Str__eq(entity, TL_IS_909)) { if (A) *A = 267; return TRUE; }
				if (Str__eq(entity, TL_IS_910)) { if (A) *A = 184; return TRUE; }
				if (Str__eq(entity, TL_IS_911)) { if (A) *A = 184; return TRUE; }
				if (Str__eq(entity, TL_IS_912)) { if (A) *A = 10674; return TRUE; }
				if (Str__eq(entity, TL_IS_913)) { if (A) *A = 162; return TRUE; }
				if (Str__eq(entity, TL_IS_914)) { if (A) *A = 162; return TRUE; }
				if (Str__eq(entity, TL_IS_915)) { if (A) *A = 183; return TRUE; }
				if (Str__eq(entity, TL_IS_916)) { if (A) *A = 120096; return TRUE; }
				if (Str__eq(entity, TL_IS_917)) { if (A) *A = 1095; return TRUE; }
				if (Str__eq(entity, TL_IS_918)) { if (A) *A = 10003; return TRUE; }
				if (Str__eq(entity, TL_IS_919)) { if (A) *A = 10003; return TRUE; }
				if (Str__eq(entity, TL_IS_920)) { if (A) *A = 967; return TRUE; }
				if (Str__eq(entity, TL_IS_921)) { if (A) *A = 9675; return TRUE; }
				if (Str__eq(entity, TL_IS_922)) { if (A) *A = 10691; return TRUE; }
				if (Str__eq(entity, TL_IS_923)) { if (A) *A = 710; return TRUE; }
				if (Str__eq(entity, TL_IS_924)) { if (A) *A = 8791; return TRUE; }
				if (Str__eq(entity, TL_IS_925)) { if (A) *A = 8634; return TRUE; }
				if (Str__eq(entity, TL_IS_926)) { if (A) *A = 8635; return TRUE; }
				if (Str__eq(entity, TL_IS_927)) { if (A) *A = 174; return TRUE; }
				if (Str__eq(entity, TL_IS_928)) { if (A) *A = 9416; return TRUE; }
				if (Str__eq(entity, TL_IS_929)) { if (A) *A = 8859; return TRUE; }
				if (Str__eq(entity, TL_IS_930)) { if (A) *A = 8858; return TRUE; }
				if (Str__eq(entity, TL_IS_931)) { if (A) *A = 8861; return TRUE; }
				if (Str__eq(entity, TL_IS_932)) { if (A) *A = 8791; return TRUE; }
				if (Str__eq(entity, TL_IS_933)) { if (A) *A = 10768; return TRUE; }
				if (Str__eq(entity, TL_IS_934)) { if (A) *A = 10991; return TRUE; }
				if (Str__eq(entity, TL_IS_935)) { if (A) *A = 10690; return TRUE; }
				if (Str__eq(entity, TL_IS_936)) { if (A) *A = 9827; return TRUE; }
				if (Str__eq(entity, TL_IS_937)) { if (A) *A = 9827; return TRUE; }
				if (Str__eq(entity, TL_IS_938)) { if (A) *A = 58; return TRUE; }
				if (Str__eq(entity, TL_IS_939)) { if (A) *A = 8788; return TRUE; }
				if (Str__eq(entity, TL_IS_940)) { if (A) *A = 8788; return TRUE; }
				if (Str__eq(entity, TL_IS_941)) { if (A) *A = 44; return TRUE; }
				if (Str__eq(entity, TL_IS_942)) { if (A) *A = 64; return TRUE; }
				if (Str__eq(entity, TL_IS_943)) { if (A) *A = 8705; return TRUE; }
				if (Str__eq(entity, TL_IS_944)) { if (A) *A = 8728; return TRUE; }
				if (Str__eq(entity, TL_IS_945)) { if (A) *A = 8705; return TRUE; }
				if (Str__eq(entity, TL_IS_946)) { if (A) *A = 8450; return TRUE; }
				if (Str__eq(entity, TL_IS_947)) { if (A) *A = 8773; return TRUE; }
				if (Str__eq(entity, TL_IS_948)) { if (A) *A = 10861; return TRUE; }
				if (Str__eq(entity, TL_IS_949)) { if (A) *A = 8750; return TRUE; }
				if (Str__eq(entity, TL_IS_950)) { if (A) *A = 120148; return TRUE; }
				if (Str__eq(entity, TL_IS_951)) { if (A) *A = 8720; return TRUE; }
				if (Str__eq(entity, TL_IS_952)) { if (A) *A = 169; return TRUE; }
				if (Str__eq(entity, TL_IS_953)) { if (A) *A = 169; return TRUE; }
				if (Str__eq(entity, TL_IS_954)) { if (A) *A = 8471; return TRUE; }
				if (Str__eq(entity, TL_IS_955)) { if (A) *A = 8629; return TRUE; }
				if (Str__eq(entity, TL_IS_956)) { if (A) *A = 10007; return TRUE; }
				if (Str__eq(entity, TL_IS_957)) { if (A) *A = 119992; return TRUE; }
				if (Str__eq(entity, TL_IS_958)) { if (A) *A = 10959; return TRUE; }
				if (Str__eq(entity, TL_IS_959)) { if (A) *A = 10961; return TRUE; }
				if (Str__eq(entity, TL_IS_960)) { if (A) *A = 10960; return TRUE; }
				if (Str__eq(entity, TL_IS_961)) { if (A) *A = 10962; return TRUE; }
				if (Str__eq(entity, TL_IS_962)) { if (A) *A = 8943; return TRUE; }
				if (Str__eq(entity, TL_IS_963)) { if (A) *A = 10552; return TRUE; }
				if (Str__eq(entity, TL_IS_964)) { if (A) *A = 10549; return TRUE; }
				if (Str__eq(entity, TL_IS_965)) { if (A) *A = 8926; return TRUE; }
				if (Str__eq(entity, TL_IS_966)) { if (A) *A = 8927; return TRUE; }
				if (Str__eq(entity, TL_IS_967)) { if (A) *A = 8630; return TRUE; }
				if (Str__eq(entity, TL_IS_968)) { if (A) *A = 10557; return TRUE; }
				if (Str__eq(entity, TL_IS_969)) { if (A) *A = 8746; return TRUE; }
				if (Str__eq(entity, TL_IS_970)) { if (A) *A = 10824; return TRUE; }
				if (Str__eq(entity, TL_IS_971)) { if (A) *A = 10822; return TRUE; }
				if (Str__eq(entity, TL_IS_972)) { if (A) *A = 10826; return TRUE; }
				if (Str__eq(entity, TL_IS_973)) { if (A) *A = 8845; return TRUE; }
				if (Str__eq(entity, TL_IS_974)) { if (A) *A = 10821; return TRUE; }
				if (Str__eq(entity, TL_IS_975)) { if (A) *A = 8746; if (B) *B = 65024; return TRUE; }
				if (Str__eq(entity, TL_IS_976)) { if (A) *A = 8631; return TRUE; }
				if (Str__eq(entity, TL_IS_977)) { if (A) *A = 10556; return TRUE; }
				if (Str__eq(entity, TL_IS_978)) { if (A) *A = 8926; return TRUE; }
				if (Str__eq(entity, TL_IS_979)) { if (A) *A = 8927; return TRUE; }
				if (Str__eq(entity, TL_IS_980)) { if (A) *A = 8910; return TRUE; }
				if (Str__eq(entity, TL_IS_981)) { if (A) *A = 8911; return TRUE; }
				if (Str__eq(entity, TL_IS_982)) { if (A) *A = 164; return TRUE; }
				if (Str__eq(entity, TL_IS_983)) { if (A) *A = 164; return TRUE; }
				if (Str__eq(entity, TL_IS_984)) { if (A) *A = 8630; return TRUE; }
				if (Str__eq(entity, TL_IS_985)) { if (A) *A = 8631; return TRUE; }
				if (Str__eq(entity, TL_IS_986)) { if (A) *A = 8910; return TRUE; }
				if (Str__eq(entity, TL_IS_987)) { if (A) *A = 8911; return TRUE; }
				if (Str__eq(entity, TL_IS_988)) { if (A) *A = 8754; return TRUE; }
				if (Str__eq(entity, TL_IS_989)) { if (A) *A = 8753; return TRUE; }
				if (Str__eq(entity, TL_IS_990)) { if (A) *A = 9005; return TRUE; }
				break;
			case 'd':
				if (Str__eq(entity, TL_IS_991)) { if (A) *A = 8659; return TRUE; }
				if (Str__eq(entity, TL_IS_992)) { if (A) *A = 10597; return TRUE; }
				if (Str__eq(entity, TL_IS_993)) { if (A) *A = 8224; return TRUE; }
				if (Str__eq(entity, TL_IS_994)) { if (A) *A = 8504; return TRUE; }
				if (Str__eq(entity, TL_IS_995)) { if (A) *A = 8595; return TRUE; }
				if (Str__eq(entity, TL_IS_996)) { if (A) *A = 8208; return TRUE; }
				if (Str__eq(entity, TL_IS_997)) { if (A) *A = 8867; return TRUE; }
				if (Str__eq(entity, TL_IS_998)) { if (A) *A = 10511; return TRUE; }
				if (Str__eq(entity, TL_IS_999)) { if (A) *A = 733; return TRUE; }
				if (Str__eq(entity, TL_IS_1000)) { if (A) *A = 271; return TRUE; }
				if (Str__eq(entity, TL_IS_1001)) { if (A) *A = 1076; return TRUE; }
				if (Str__eq(entity, TL_IS_1002)) { if (A) *A = 8518; return TRUE; }
				if (Str__eq(entity, TL_IS_1003)) { if (A) *A = 8225; return TRUE; }
				if (Str__eq(entity, TL_IS_1004)) { if (A) *A = 8650; return TRUE; }
				if (Str__eq(entity, TL_IS_1005)) { if (A) *A = 10871; return TRUE; }
				if (Str__eq(entity, TL_IS_1006)) { if (A) *A = 176; return TRUE; }
				if (Str__eq(entity, TL_IS_1007)) { if (A) *A = 176; return TRUE; }
				if (Str__eq(entity, TL_IS_1008)) { if (A) *A = 948; return TRUE; }
				if (Str__eq(entity, TL_IS_1009)) { if (A) *A = 10673; return TRUE; }
				if (Str__eq(entity, TL_IS_1010)) { if (A) *A = 10623; return TRUE; }
				if (Str__eq(entity, TL_IS_1011)) { if (A) *A = 120097; return TRUE; }
				if (Str__eq(entity, TL_IS_1012)) { if (A) *A = 8643; return TRUE; }
				if (Str__eq(entity, TL_IS_1013)) { if (A) *A = 8642; return TRUE; }
				if (Str__eq(entity, TL_IS_1014)) { if (A) *A = 8900; return TRUE; }
				if (Str__eq(entity, TL_IS_1015)) { if (A) *A = 8900; return TRUE; }
				if (Str__eq(entity, TL_IS_1016)) { if (A) *A = 9830; return TRUE; }
				if (Str__eq(entity, TL_IS_1017)) { if (A) *A = 9830; return TRUE; }
				if (Str__eq(entity, TL_IS_1018)) { if (A) *A = 168; return TRUE; }
				if (Str__eq(entity, TL_IS_1019)) { if (A) *A = 989; return TRUE; }
				if (Str__eq(entity, TL_IS_1020)) { if (A) *A = 8946; return TRUE; }
				if (Str__eq(entity, TL_IS_1021)) { if (A) *A = 247; return TRUE; }
				if (Str__eq(entity, TL_IS_1022)) { if (A) *A = 247; return TRUE; }
				if (Str__eq(entity, TL_IS_1023)) { if (A) *A = 247; return TRUE; }
				if (Str__eq(entity, TL_IS_1024)) { if (A) *A = 8903; return TRUE; }
				if (Str__eq(entity, TL_IS_1025)) { if (A) *A = 8903; return TRUE; }
				if (Str__eq(entity, TL_IS_1026)) { if (A) *A = 1106; return TRUE; }
				if (Str__eq(entity, TL_IS_1027)) { if (A) *A = 8990; return TRUE; }
				if (Str__eq(entity, TL_IS_1028)) { if (A) *A = 8973; return TRUE; }
				if (Str__eq(entity, TL_IS_1029)) { if (A) *A = 36; return TRUE; }
				if (Str__eq(entity, TL_IS_1030)) { if (A) *A = 120149; return TRUE; }
				if (Str__eq(entity, TL_IS_1031)) { if (A) *A = 729; return TRUE; }
				if (Str__eq(entity, TL_IS_1032)) { if (A) *A = 8784; return TRUE; }
				if (Str__eq(entity, TL_IS_1033)) { if (A) *A = 8785; return TRUE; }
				if (Str__eq(entity, TL_IS_1034)) { if (A) *A = 8760; return TRUE; }
				if (Str__eq(entity, TL_IS_1035)) { if (A) *A = 8724; return TRUE; }
				if (Str__eq(entity, TL_IS_1036)) { if (A) *A = 8865; return TRUE; }
				if (Str__eq(entity, TL_IS_1037)) { if (A) *A = 8966; return TRUE; }
				if (Str__eq(entity, TL_IS_1038)) { if (A) *A = 8595; return TRUE; }
				if (Str__eq(entity, TL_IS_1039)) { if (A) *A = 8650; return TRUE; }
				if (Str__eq(entity, TL_IS_1040)) { if (A) *A = 8643; return TRUE; }
				if (Str__eq(entity, TL_IS_1041)) { if (A) *A = 8642; return TRUE; }
				if (Str__eq(entity, TL_IS_1042)) { if (A) *A = 10512; return TRUE; }
				if (Str__eq(entity, TL_IS_1043)) { if (A) *A = 8991; return TRUE; }
				if (Str__eq(entity, TL_IS_1044)) { if (A) *A = 8972; return TRUE; }
				if (Str__eq(entity, TL_IS_1045)) { if (A) *A = 119993; return TRUE; }
				if (Str__eq(entity, TL_IS_1046)) { if (A) *A = 1109; return TRUE; }
				if (Str__eq(entity, TL_IS_1047)) { if (A) *A = 10742; return TRUE; }
				if (Str__eq(entity, TL_IS_1048)) { if (A) *A = 273; return TRUE; }
				if (Str__eq(entity, TL_IS_1049)) { if (A) *A = 8945; return TRUE; }
				if (Str__eq(entity, TL_IS_1050)) { if (A) *A = 9663; return TRUE; }
				if (Str__eq(entity, TL_IS_1051)) { if (A) *A = 9662; return TRUE; }
				if (Str__eq(entity, TL_IS_1052)) { if (A) *A = 8693; return TRUE; }
				if (Str__eq(entity, TL_IS_1053)) { if (A) *A = 10607; return TRUE; }
				if (Str__eq(entity, TL_IS_1054)) { if (A) *A = 10662; return TRUE; }
				if (Str__eq(entity, TL_IS_1055)) { if (A) *A = 1119; return TRUE; }
				if (Str__eq(entity, TL_IS_1056)) { if (A) *A = 10239; return TRUE; }
				break;
			case 'e':
				if (Str__eq(entity, TL_IS_1057)) { if (A) *A = 10871; return TRUE; }
				if (Str__eq(entity, TL_IS_1058)) { if (A) *A = 8785; return TRUE; }
				if (Str__eq(entity, TL_IS_1059)) { if (A) *A = 233; return TRUE; }
				if (Str__eq(entity, TL_IS_1060)) { if (A) *A = 233; return TRUE; }
				if (Str__eq(entity, TL_IS_1061)) { if (A) *A = 10862; return TRUE; }
				if (Str__eq(entity, TL_IS_1062)) { if (A) *A = 283; return TRUE; }
				if (Str__eq(entity, TL_IS_1063)) { if (A) *A = 8790; return TRUE; }
				if (Str__eq(entity, TL_IS_1064)) { if (A) *A = 234; return TRUE; }
				if (Str__eq(entity, TL_IS_1065)) { if (A) *A = 234; return TRUE; }
				if (Str__eq(entity, TL_IS_1066)) { if (A) *A = 8789; return TRUE; }
				if (Str__eq(entity, TL_IS_1067)) { if (A) *A = 1101; return TRUE; }
				if (Str__eq(entity, TL_IS_1068)) { if (A) *A = 279; return TRUE; }
				if (Str__eq(entity, TL_IS_1069)) { if (A) *A = 8519; return TRUE; }
				if (Str__eq(entity, TL_IS_1070)) { if (A) *A = 8786; return TRUE; }
				if (Str__eq(entity, TL_IS_1071)) { if (A) *A = 120098; return TRUE; }
				if (Str__eq(entity, TL_IS_1072)) { if (A) *A = 10906; return TRUE; }
				if (Str__eq(entity, TL_IS_1073)) { if (A) *A = 232; return TRUE; }
				if (Str__eq(entity, TL_IS_1074)) { if (A) *A = 232; return TRUE; }
				if (Str__eq(entity, TL_IS_1075)) { if (A) *A = 10902; return TRUE; }
				if (Str__eq(entity, TL_IS_1076)) { if (A) *A = 10904; return TRUE; }
				if (Str__eq(entity, TL_IS_1077)) { if (A) *A = 10905; return TRUE; }
				if (Str__eq(entity, TL_IS_1078)) { if (A) *A = 9191; return TRUE; }
				if (Str__eq(entity, TL_IS_1079)) { if (A) *A = 8467; return TRUE; }
				if (Str__eq(entity, TL_IS_1080)) { if (A) *A = 10901; return TRUE; }
				if (Str__eq(entity, TL_IS_1081)) { if (A) *A = 10903; return TRUE; }
				if (Str__eq(entity, TL_IS_1082)) { if (A) *A = 275; return TRUE; }
				if (Str__eq(entity, TL_IS_1083)) { if (A) *A = 8709; return TRUE; }
				if (Str__eq(entity, TL_IS_1084)) { if (A) *A = 8709; return TRUE; }
				if (Str__eq(entity, TL_IS_1085)) { if (A) *A = 8709; return TRUE; }
				if (Str__eq(entity, TL_IS_1086)) { if (A) *A = 8196; return TRUE; }
				if (Str__eq(entity, TL_IS_1087)) { if (A) *A = 8197; return TRUE; }
				if (Str__eq(entity, TL_IS_1088)) { if (A) *A = 8195; return TRUE; }
				if (Str__eq(entity, TL_IS_1089)) { if (A) *A = 331; return TRUE; }
				if (Str__eq(entity, TL_IS_1090)) { if (A) *A = 8194; return TRUE; }
				if (Str__eq(entity, TL_IS_1091)) { if (A) *A = 281; return TRUE; }
				if (Str__eq(entity, TL_IS_1092)) { if (A) *A = 120150; return TRUE; }
				if (Str__eq(entity, TL_IS_1093)) { if (A) *A = 8917; return TRUE; }
				if (Str__eq(entity, TL_IS_1094)) { if (A) *A = 10723; return TRUE; }
				if (Str__eq(entity, TL_IS_1095)) { if (A) *A = 10865; return TRUE; }
				if (Str__eq(entity, TL_IS_1096)) { if (A) *A = 949; return TRUE; }
				if (Str__eq(entity, TL_IS_1097)) { if (A) *A = 949; return TRUE; }
				if (Str__eq(entity, TL_IS_1098)) { if (A) *A = 1013; return TRUE; }
				if (Str__eq(entity, TL_IS_1099)) { if (A) *A = 8790; return TRUE; }
				if (Str__eq(entity, TL_IS_1100)) { if (A) *A = 8789; return TRUE; }
				if (Str__eq(entity, TL_IS_1101)) { if (A) *A = 8770; return TRUE; }
				if (Str__eq(entity, TL_IS_1102)) { if (A) *A = 10902; return TRUE; }
				if (Str__eq(entity, TL_IS_1103)) { if (A) *A = 10901; return TRUE; }
				if (Str__eq(entity, TL_IS_1104)) { if (A) *A = 61; return TRUE; }
				if (Str__eq(entity, TL_IS_1105)) { if (A) *A = 8799; return TRUE; }
				if (Str__eq(entity, TL_IS_1106)) { if (A) *A = 8801; return TRUE; }
				if (Str__eq(entity, TL_IS_1107)) { if (A) *A = 10872; return TRUE; }
				if (Str__eq(entity, TL_IS_1108)) { if (A) *A = 10725; return TRUE; }
				if (Str__eq(entity, TL_IS_1109)) { if (A) *A = 8787; return TRUE; }
				if (Str__eq(entity, TL_IS_1110)) { if (A) *A = 10609; return TRUE; }
				if (Str__eq(entity, TL_IS_1111)) { if (A) *A = 8495; return TRUE; }
				if (Str__eq(entity, TL_IS_1112)) { if (A) *A = 8784; return TRUE; }
				if (Str__eq(entity, TL_IS_1113)) { if (A) *A = 8770; return TRUE; }
				if (Str__eq(entity, TL_IS_1114)) { if (A) *A = 951; return TRUE; }
				if (Str__eq(entity, TL_IS_1115)) { if (A) *A = 240; return TRUE; }
				if (Str__eq(entity, TL_IS_1116)) { if (A) *A = 240; return TRUE; }
				if (Str__eq(entity, TL_IS_1117)) { if (A) *A = 235; return TRUE; }
				if (Str__eq(entity, TL_IS_1118)) { if (A) *A = 235; return TRUE; }
				if (Str__eq(entity, TL_IS_1119)) { if (A) *A = 8364; return TRUE; }
				if (Str__eq(entity, TL_IS_1120)) { if (A) *A = 33; return TRUE; }
				if (Str__eq(entity, TL_IS_1121)) { if (A) *A = 8707; return TRUE; }
				if (Str__eq(entity, TL_IS_1122)) { if (A) *A = 8496; return TRUE; }
				if (Str__eq(entity, TL_IS_1123)) { if (A) *A = 8519; return TRUE; }
				break;
			case 'f':
				if (Str__eq(entity, TL_IS_1124)) { if (A) *A = 8786; return TRUE; }
				if (Str__eq(entity, TL_IS_1125)) { if (A) *A = 1092; return TRUE; }
				if (Str__eq(entity, TL_IS_1126)) { if (A) *A = 9792; return TRUE; }
				if (Str__eq(entity, TL_IS_1127)) { if (A) *A = 64259; return TRUE; }
				if (Str__eq(entity, TL_IS_1128)) { if (A) *A = 64256; return TRUE; }
				if (Str__eq(entity, TL_IS_1129)) { if (A) *A = 64260; return TRUE; }
				if (Str__eq(entity, TL_IS_1130)) { if (A) *A = 120099; return TRUE; }
				if (Str__eq(entity, TL_IS_1131)) { if (A) *A = 64257; return TRUE; }
				if (Str__eq(entity, TL_IS_1132)) { if (A) *A = 102; if (B) *B = 106; return TRUE; }
				if (Str__eq(entity, TL_IS_1133)) { if (A) *A = 9837; return TRUE; }
				if (Str__eq(entity, TL_IS_1134)) { if (A) *A = 64258; return TRUE; }
				if (Str__eq(entity, TL_IS_1135)) { if (A) *A = 9649; return TRUE; }
				if (Str__eq(entity, TL_IS_1136)) { if (A) *A = 402; return TRUE; }
				if (Str__eq(entity, TL_IS_1137)) { if (A) *A = 120151; return TRUE; }
				if (Str__eq(entity, TL_IS_1138)) { if (A) *A = 8704; return TRUE; }
				if (Str__eq(entity, TL_IS_1139)) { if (A) *A = 8916; return TRUE; }
				if (Str__eq(entity, TL_IS_1140)) { if (A) *A = 10969; return TRUE; }
				if (Str__eq(entity, TL_IS_1141)) { if (A) *A = 10765; return TRUE; }
				if (Str__eq(entity, TL_IS_1142)) { if (A) *A = 189; return TRUE; }
				if (Str__eq(entity, TL_IS_1143)) { if (A) *A = 189; return TRUE; }
				if (Str__eq(entity, TL_IS_1144)) { if (A) *A = 8531; return TRUE; }
				if (Str__eq(entity, TL_IS_1145)) { if (A) *A = 188; return TRUE; }
				if (Str__eq(entity, TL_IS_1146)) { if (A) *A = 188; return TRUE; }
				if (Str__eq(entity, TL_IS_1147)) { if (A) *A = 8533; return TRUE; }
				if (Str__eq(entity, TL_IS_1148)) { if (A) *A = 8537; return TRUE; }
				if (Str__eq(entity, TL_IS_1149)) { if (A) *A = 8539; return TRUE; }
				if (Str__eq(entity, TL_IS_1150)) { if (A) *A = 8532; return TRUE; }
				if (Str__eq(entity, TL_IS_1151)) { if (A) *A = 8534; return TRUE; }
				if (Str__eq(entity, TL_IS_1152)) { if (A) *A = 190; return TRUE; }
				if (Str__eq(entity, TL_IS_1153)) { if (A) *A = 190; return TRUE; }
				if (Str__eq(entity, TL_IS_1154)) { if (A) *A = 8535; return TRUE; }
				if (Str__eq(entity, TL_IS_1155)) { if (A) *A = 8540; return TRUE; }
				if (Str__eq(entity, TL_IS_1156)) { if (A) *A = 8536; return TRUE; }
				if (Str__eq(entity, TL_IS_1157)) { if (A) *A = 8538; return TRUE; }
				if (Str__eq(entity, TL_IS_1158)) { if (A) *A = 8541; return TRUE; }
				if (Str__eq(entity, TL_IS_1159)) { if (A) *A = 8542; return TRUE; }
				if (Str__eq(entity, TL_IS_1160)) { if (A) *A = 8260; return TRUE; }
				if (Str__eq(entity, TL_IS_1161)) { if (A) *A = 8994; return TRUE; }
				if (Str__eq(entity, TL_IS_1162)) { if (A) *A = 119995; return TRUE; }
				break;
			case 'g':
				if (Str__eq(entity, TL_IS_1163)) { if (A) *A = 8807; return TRUE; }
				if (Str__eq(entity, TL_IS_1164)) { if (A) *A = 10892; return TRUE; }
				if (Str__eq(entity, TL_IS_1165)) { if (A) *A = 501; return TRUE; }
				if (Str__eq(entity, TL_IS_1166)) { if (A) *A = 947; return TRUE; }
				if (Str__eq(entity, TL_IS_1167)) { if (A) *A = 989; return TRUE; }
				if (Str__eq(entity, TL_IS_1168)) { if (A) *A = 10886; return TRUE; }
				if (Str__eq(entity, TL_IS_1169)) { if (A) *A = 287; return TRUE; }
				if (Str__eq(entity, TL_IS_1170)) { if (A) *A = 285; return TRUE; }
				if (Str__eq(entity, TL_IS_1171)) { if (A) *A = 1075; return TRUE; }
				if (Str__eq(entity, TL_IS_1172)) { if (A) *A = 289; return TRUE; }
				if (Str__eq(entity, TL_IS_1173)) { if (A) *A = 8805; return TRUE; }
				if (Str__eq(entity, TL_IS_1174)) { if (A) *A = 8923; return TRUE; }
				if (Str__eq(entity, TL_IS_1175)) { if (A) *A = 8805; return TRUE; }
				if (Str__eq(entity, TL_IS_1176)) { if (A) *A = 8807; return TRUE; }
				if (Str__eq(entity, TL_IS_1177)) { if (A) *A = 10878; return TRUE; }
				if (Str__eq(entity, TL_IS_1178)) { if (A) *A = 10878; return TRUE; }
				if (Str__eq(entity, TL_IS_1179)) { if (A) *A = 10921; return TRUE; }
				if (Str__eq(entity, TL_IS_1180)) { if (A) *A = 10880; return TRUE; }
				if (Str__eq(entity, TL_IS_1181)) { if (A) *A = 10882; return TRUE; }
				if (Str__eq(entity, TL_IS_1182)) { if (A) *A = 10884; return TRUE; }
				if (Str__eq(entity, TL_IS_1183)) { if (A) *A = 8923; if (B) *B = 65024; return TRUE; }
				if (Str__eq(entity, TL_IS_1184)) { if (A) *A = 10900; return TRUE; }
				if (Str__eq(entity, TL_IS_1185)) { if (A) *A = 120100; return TRUE; }
				if (Str__eq(entity, TL_IS_1186)) { if (A) *A = 8811; return TRUE; }
				if (Str__eq(entity, TL_IS_1187)) { if (A) *A = 8921; return TRUE; }
				if (Str__eq(entity, TL_IS_1188)) { if (A) *A = 8503; return TRUE; }
				if (Str__eq(entity, TL_IS_1189)) { if (A) *A = 1107; return TRUE; }
				if (Str__eq(entity, TL_IS_1190)) { if (A) *A = 8823; return TRUE; }
				if (Str__eq(entity, TL_IS_1191)) { if (A) *A = 10898; return TRUE; }
				if (Str__eq(entity, TL_IS_1192)) { if (A) *A = 10917; return TRUE; }
				if (Str__eq(entity, TL_IS_1193)) { if (A) *A = 10916; return TRUE; }
				if (Str__eq(entity, TL_IS_1194)) { if (A) *A = 8809; return TRUE; }
				if (Str__eq(entity, TL_IS_1195)) { if (A) *A = 10890; return TRUE; }
				if (Str__eq(entity, TL_IS_1196)) { if (A) *A = 10890; return TRUE; }
				if (Str__eq(entity, TL_IS_1197)) { if (A) *A = 10888; return TRUE; }
				if (Str__eq(entity, TL_IS_1198)) { if (A) *A = 10888; return TRUE; }
				if (Str__eq(entity, TL_IS_1199)) { if (A) *A = 8809; return TRUE; }
				if (Str__eq(entity, TL_IS_1200)) { if (A) *A = 8935; return TRUE; }
				if (Str__eq(entity, TL_IS_1201)) { if (A) *A = 120152; return TRUE; }
				if (Str__eq(entity, TL_IS_1202)) { if (A) *A = 96; return TRUE; }
				if (Str__eq(entity, TL_IS_1203)) { if (A) *A = 8458; return TRUE; }
				if (Str__eq(entity, TL_IS_1204)) { if (A) *A = 8819; return TRUE; }
				if (Str__eq(entity, TL_IS_1205)) { if (A) *A = 10894; return TRUE; }
				if (Str__eq(entity, TL_IS_1206)) { if (A) *A = 10896; return TRUE; }
				if (Str__eq(entity, TL_IS_1207)) { if (A) *A = 62; return TRUE; }
				if (Str__eq(entity, TL_IS_1208)) { if (A) *A = 62; return TRUE; }
				if (Str__eq(entity, TL_IS_1209)) { if (A) *A = 10919; return TRUE; }
				if (Str__eq(entity, TL_IS_1210)) { if (A) *A = 10874; return TRUE; }
				if (Str__eq(entity, TL_IS_1211)) { if (A) *A = 8919; return TRUE; }
				if (Str__eq(entity, TL_IS_1212)) { if (A) *A = 10645; return TRUE; }
				if (Str__eq(entity, TL_IS_1213)) { if (A) *A = 10876; return TRUE; }
				if (Str__eq(entity, TL_IS_1214)) { if (A) *A = 10886; return TRUE; }
				if (Str__eq(entity, TL_IS_1215)) { if (A) *A = 10616; return TRUE; }
				if (Str__eq(entity, TL_IS_1216)) { if (A) *A = 8919; return TRUE; }
				if (Str__eq(entity, TL_IS_1217)) { if (A) *A = 8923; return TRUE; }
				if (Str__eq(entity, TL_IS_1218)) { if (A) *A = 10892; return TRUE; }
				if (Str__eq(entity, TL_IS_1219)) { if (A) *A = 8823; return TRUE; }
				if (Str__eq(entity, TL_IS_1220)) { if (A) *A = 8819; return TRUE; }
				if (Str__eq(entity, TL_IS_1221)) { if (A) *A = 8809; if (B) *B = 65024; return TRUE; }
				if (Str__eq(entity, TL_IS_1222)) { if (A) *A = 8809; if (B) *B = 65024; return TRUE; }
				break;
			case 'h':
				if (Str__eq(entity, TL_IS_1223)) { if (A) *A = 8660; return TRUE; }
				if (Str__eq(entity, TL_IS_1224)) { if (A) *A = 8202; return TRUE; }
				if (Str__eq(entity, TL_IS_1225)) { if (A) *A = 189; return TRUE; }
				if (Str__eq(entity, TL_IS_1226)) { if (A) *A = 8459; return TRUE; }
				if (Str__eq(entity, TL_IS_1227)) { if (A) *A = 1098; return TRUE; }
				if (Str__eq(entity, TL_IS_1228)) { if (A) *A = 8596; return TRUE; }
				if (Str__eq(entity, TL_IS_1229)) { if (A) *A = 10568; return TRUE; }
				if (Str__eq(entity, TL_IS_1230)) { if (A) *A = 8621; return TRUE; }
				if (Str__eq(entity, TL_IS_1231)) { if (A) *A = 8463; return TRUE; }
				if (Str__eq(entity, TL_IS_1232)) { if (A) *A = 293; return TRUE; }
				if (Str__eq(entity, TL_IS_1233)) { if (A) *A = 9829; return TRUE; }
				if (Str__eq(entity, TL_IS_1234)) { if (A) *A = 9829; return TRUE; }
				if (Str__eq(entity, TL_IS_1235)) { if (A) *A = 8230; return TRUE; }
				if (Str__eq(entity, TL_IS_1236)) { if (A) *A = 8889; return TRUE; }
				if (Str__eq(entity, TL_IS_1237)) { if (A) *A = 120101; return TRUE; }
				if (Str__eq(entity, TL_IS_1238)) { if (A) *A = 10533; return TRUE; }
				if (Str__eq(entity, TL_IS_1239)) { if (A) *A = 10534; return TRUE; }
				if (Str__eq(entity, TL_IS_1240)) { if (A) *A = 8703; return TRUE; }
				if (Str__eq(entity, TL_IS_1241)) { if (A) *A = 8763; return TRUE; }
				if (Str__eq(entity, TL_IS_1242)) { if (A) *A = 8617; return TRUE; }
				if (Str__eq(entity, TL_IS_1243)) { if (A) *A = 8618; return TRUE; }
				if (Str__eq(entity, TL_IS_1244)) { if (A) *A = 120153; return TRUE; }
				if (Str__eq(entity, TL_IS_1245)) { if (A) *A = 8213; return TRUE; }
				if (Str__eq(entity, TL_IS_1246)) { if (A) *A = 119997; return TRUE; }
				if (Str__eq(entity, TL_IS_1247)) { if (A) *A = 8463; return TRUE; }
				if (Str__eq(entity, TL_IS_1248)) { if (A) *A = 295; return TRUE; }
				if (Str__eq(entity, TL_IS_1249)) { if (A) *A = 8259; return TRUE; }
				if (Str__eq(entity, TL_IS_1250)) { if (A) *A = 8208; return TRUE; }
				break;
			case 'i':
				if (Str__eq(entity, TL_IS_1251)) { if (A) *A = 237; return TRUE; }
				if (Str__eq(entity, TL_IS_1252)) { if (A) *A = 237; return TRUE; }
				if (Str__eq(entity, TL_IS_1253)) { if (A) *A = 8291; return TRUE; }
				if (Str__eq(entity, TL_IS_1254)) { if (A) *A = 238; return TRUE; }
				if (Str__eq(entity, TL_IS_1255)) { if (A) *A = 238; return TRUE; }
				if (Str__eq(entity, TL_IS_1256)) { if (A) *A = 1080; return TRUE; }
				if (Str__eq(entity, TL_IS_1257)) { if (A) *A = 1077; return TRUE; }
				if (Str__eq(entity, TL_IS_1258)) { if (A) *A = 161; return TRUE; }
				if (Str__eq(entity, TL_IS_1259)) { if (A) *A = 161; return TRUE; }
				if (Str__eq(entity, TL_IS_1260)) { if (A) *A = 8660; return TRUE; }
				if (Str__eq(entity, TL_IS_1261)) { if (A) *A = 120102; return TRUE; }
				if (Str__eq(entity, TL_IS_1262)) { if (A) *A = 236; return TRUE; }
				if (Str__eq(entity, TL_IS_1263)) { if (A) *A = 236; return TRUE; }
				if (Str__eq(entity, TL_IS_1264)) { if (A) *A = 8520; return TRUE; }
				if (Str__eq(entity, TL_IS_1265)) { if (A) *A = 10764; return TRUE; }
				if (Str__eq(entity, TL_IS_1266)) { if (A) *A = 8749; return TRUE; }
				if (Str__eq(entity, TL_IS_1267)) { if (A) *A = 10716; return TRUE; }
				if (Str__eq(entity, TL_IS_1268)) { if (A) *A = 8489; return TRUE; }
				if (Str__eq(entity, TL_IS_1269)) { if (A) *A = 307; return TRUE; }
				if (Str__eq(entity, TL_IS_1270)) { if (A) *A = 299; return TRUE; }
				if (Str__eq(entity, TL_IS_1271)) { if (A) *A = 8465; return TRUE; }
				if (Str__eq(entity, TL_IS_1272)) { if (A) *A = 8464; return TRUE; }
				if (Str__eq(entity, TL_IS_1273)) { if (A) *A = 8465; return TRUE; }
				if (Str__eq(entity, TL_IS_1274)) { if (A) *A = 305; return TRUE; }
				if (Str__eq(entity, TL_IS_1275)) { if (A) *A = 8887; return TRUE; }
				if (Str__eq(entity, TL_IS_1276)) { if (A) *A = 437; return TRUE; }
				if (Str__eq(entity, TL_IS_1277)) { if (A) *A = 8712; return TRUE; }
				if (Str__eq(entity, TL_IS_1278)) { if (A) *A = 8453; return TRUE; }
				if (Str__eq(entity, TL_IS_1279)) { if (A) *A = 8734; return TRUE; }
				if (Str__eq(entity, TL_IS_1280)) { if (A) *A = 10717; return TRUE; }
				if (Str__eq(entity, TL_IS_1281)) { if (A) *A = 305; return TRUE; }
				if (Str__eq(entity, TL_IS_1282)) { if (A) *A = 8747; return TRUE; }
				if (Str__eq(entity, TL_IS_1283)) { if (A) *A = 8890; return TRUE; }
				if (Str__eq(entity, TL_IS_1284)) { if (A) *A = 8484; return TRUE; }
				if (Str__eq(entity, TL_IS_1285)) { if (A) *A = 8890; return TRUE; }
				if (Str__eq(entity, TL_IS_1286)) { if (A) *A = 10775; return TRUE; }
				if (Str__eq(entity, TL_IS_1287)) { if (A) *A = 10812; return TRUE; }
				if (Str__eq(entity, TL_IS_1288)) { if (A) *A = 1105; return TRUE; }
				if (Str__eq(entity, TL_IS_1289)) { if (A) *A = 303; return TRUE; }
				if (Str__eq(entity, TL_IS_1290)) { if (A) *A = 120154; return TRUE; }
				if (Str__eq(entity, TL_IS_1291)) { if (A) *A = 953; return TRUE; }
				if (Str__eq(entity, TL_IS_1292)) { if (A) *A = 10812; return TRUE; }
				if (Str__eq(entity, TL_IS_1293)) { if (A) *A = 191; return TRUE; }
				if (Str__eq(entity, TL_IS_1294)) { if (A) *A = 191; return TRUE; }
				if (Str__eq(entity, TL_IS_1295)) { if (A) *A = 119998; return TRUE; }
				if (Str__eq(entity, TL_IS_1296)) { if (A) *A = 8712; return TRUE; }
				if (Str__eq(entity, TL_IS_1297)) { if (A) *A = 8953; return TRUE; }
				if (Str__eq(entity, TL_IS_1298)) { if (A) *A = 8949; return TRUE; }
				if (Str__eq(entity, TL_IS_1299)) { if (A) *A = 8948; return TRUE; }
				if (Str__eq(entity, TL_IS_1300)) { if (A) *A = 8947; return TRUE; }
				if (Str__eq(entity, TL_IS_1301)) { if (A) *A = 8712; return TRUE; }
				if (Str__eq(entity, TL_IS_1302)) { if (A) *A = 8290; return TRUE; }
				if (Str__eq(entity, TL_IS_1303)) { if (A) *A = 297; return TRUE; }
				if (Str__eq(entity, TL_IS_1304)) { if (A) *A = 1110; return TRUE; }
				if (Str__eq(entity, TL_IS_1305)) { if (A) *A = 239; return TRUE; }
				if (Str__eq(entity, TL_IS_1306)) { if (A) *A = 239; return TRUE; }
				break;
			case 'j':
				if (Str__eq(entity, TL_IS_1307)) { if (A) *A = 309; return TRUE; }
				if (Str__eq(entity, TL_IS_1308)) { if (A) *A = 1081; return TRUE; }
				if (Str__eq(entity, TL_IS_1309)) { if (A) *A = 120103; return TRUE; }
				if (Str__eq(entity, TL_IS_1310)) { if (A) *A = 567; return TRUE; }
				if (Str__eq(entity, TL_IS_1311)) { if (A) *A = 120155; return TRUE; }
				if (Str__eq(entity, TL_IS_1312)) { if (A) *A = 119999; return TRUE; }
				if (Str__eq(entity, TL_IS_1313)) { if (A) *A = 1112; return TRUE; }
				if (Str__eq(entity, TL_IS_1314)) { if (A) *A = 1108; return TRUE; }
				break;
			case 'k':
				if (Str__eq(entity, TL_IS_1315)) { if (A) *A = 954; return TRUE; }
				if (Str__eq(entity, TL_IS_1316)) { if (A) *A = 1008; return TRUE; }
				if (Str__eq(entity, TL_IS_1317)) { if (A) *A = 311; return TRUE; }
				if (Str__eq(entity, TL_IS_1318)) { if (A) *A = 1082; return TRUE; }
				if (Str__eq(entity, TL_IS_1319)) { if (A) *A = 120104; return TRUE; }
				if (Str__eq(entity, TL_IS_1320)) { if (A) *A = 312; return TRUE; }
				if (Str__eq(entity, TL_IS_1321)) { if (A) *A = 1093; return TRUE; }
				if (Str__eq(entity, TL_IS_1322)) { if (A) *A = 1116; return TRUE; }
				if (Str__eq(entity, TL_IS_1323)) { if (A) *A = 120156; return TRUE; }
				if (Str__eq(entity, TL_IS_1324)) { if (A) *A = 120000; return TRUE; }
				break;
			case 'l':
				if (Str__eq(entity, TL_IS_1325)) { if (A) *A = 8666; return TRUE; }
				if (Str__eq(entity, TL_IS_1326)) { if (A) *A = 8656; return TRUE; }
				if (Str__eq(entity, TL_IS_1327)) { if (A) *A = 10523; return TRUE; }
				if (Str__eq(entity, TL_IS_1328)) { if (A) *A = 10510; return TRUE; }
				if (Str__eq(entity, TL_IS_1329)) { if (A) *A = 8806; return TRUE; }
				if (Str__eq(entity, TL_IS_1330)) { if (A) *A = 10891; return TRUE; }
				if (Str__eq(entity, TL_IS_1331)) { if (A) *A = 10594; return TRUE; }
				if (Str__eq(entity, TL_IS_1332)) { if (A) *A = 314; return TRUE; }
				if (Str__eq(entity, TL_IS_1333)) { if (A) *A = 10676; return TRUE; }
				if (Str__eq(entity, TL_IS_1334)) { if (A) *A = 8466; return TRUE; }
				if (Str__eq(entity, TL_IS_1335)) { if (A) *A = 955; return TRUE; }
				if (Str__eq(entity, TL_IS_1336)) { if (A) *A = 10216; return TRUE; }
				if (Str__eq(entity, TL_IS_1337)) { if (A) *A = 10641; return TRUE; }
				if (Str__eq(entity, TL_IS_1338)) { if (A) *A = 10216; return TRUE; }
				if (Str__eq(entity, TL_IS_1339)) { if (A) *A = 10885; return TRUE; }
				if (Str__eq(entity, TL_IS_1340)) { if (A) *A = 171; return TRUE; }
				if (Str__eq(entity, TL_IS_1341)) { if (A) *A = 171; return TRUE; }
				if (Str__eq(entity, TL_IS_1342)) { if (A) *A = 8592; return TRUE; }
				if (Str__eq(entity, TL_IS_1343)) { if (A) *A = 8676; return TRUE; }
				if (Str__eq(entity, TL_IS_1344)) { if (A) *A = 10527; return TRUE; }
				if (Str__eq(entity, TL_IS_1345)) { if (A) *A = 10525; return TRUE; }
				if (Str__eq(entity, TL_IS_1346)) { if (A) *A = 8617; return TRUE; }
				if (Str__eq(entity, TL_IS_1347)) { if (A) *A = 8619; return TRUE; }
				if (Str__eq(entity, TL_IS_1348)) { if (A) *A = 10553; return TRUE; }
				if (Str__eq(entity, TL_IS_1349)) { if (A) *A = 10611; return TRUE; }
				if (Str__eq(entity, TL_IS_1350)) { if (A) *A = 8610; return TRUE; }
				if (Str__eq(entity, TL_IS_1351)) { if (A) *A = 10923; return TRUE; }
				if (Str__eq(entity, TL_IS_1352)) { if (A) *A = 10521; return TRUE; }
				if (Str__eq(entity, TL_IS_1353)) { if (A) *A = 10925; return TRUE; }
				if (Str__eq(entity, TL_IS_1354)) { if (A) *A = 10925; if (B) *B = 65024; return TRUE; }
				if (Str__eq(entity, TL_IS_1355)) { if (A) *A = 10508; return TRUE; }
				if (Str__eq(entity, TL_IS_1356)) { if (A) *A = 10098; return TRUE; }
				if (Str__eq(entity, TL_IS_1357)) { if (A) *A = 123; return TRUE; }
				if (Str__eq(entity, TL_IS_1358)) { if (A) *A = 91; return TRUE; }
				if (Str__eq(entity, TL_IS_1359)) { if (A) *A = 10635; return TRUE; }
				if (Str__eq(entity, TL_IS_1360)) { if (A) *A = 10639; return TRUE; }
				if (Str__eq(entity, TL_IS_1361)) { if (A) *A = 10637; return TRUE; }
				if (Str__eq(entity, TL_IS_1362)) { if (A) *A = 318; return TRUE; }
				if (Str__eq(entity, TL_IS_1363)) { if (A) *A = 316; return TRUE; }
				if (Str__eq(entity, TL_IS_1364)) { if (A) *A = 8968; return TRUE; }
				if (Str__eq(entity, TL_IS_1365)) { if (A) *A = 123; return TRUE; }
				if (Str__eq(entity, TL_IS_1366)) { if (A) *A = 1083; return TRUE; }
				if (Str__eq(entity, TL_IS_1367)) { if (A) *A = 10550; return TRUE; }
				if (Str__eq(entity, TL_IS_1368)) { if (A) *A = 8220; return TRUE; }
				if (Str__eq(entity, TL_IS_1369)) { if (A) *A = 8222; return TRUE; }
				if (Str__eq(entity, TL_IS_1370)) { if (A) *A = 10599; return TRUE; }
				if (Str__eq(entity, TL_IS_1371)) { if (A) *A = 10571; return TRUE; }
				if (Str__eq(entity, TL_IS_1372)) { if (A) *A = 8626; return TRUE; }
				if (Str__eq(entity, TL_IS_1373)) { if (A) *A = 8804; return TRUE; }
				if (Str__eq(entity, TL_IS_1374)) { if (A) *A = 8592; return TRUE; }
				if (Str__eq(entity, TL_IS_1375)) { if (A) *A = 8610; return TRUE; }
				if (Str__eq(entity, TL_IS_1376)) { if (A) *A = 8637; return TRUE; }
				if (Str__eq(entity, TL_IS_1377)) { if (A) *A = 8636; return TRUE; }
				if (Str__eq(entity, TL_IS_1378)) { if (A) *A = 8647; return TRUE; }
				if (Str__eq(entity, TL_IS_1379)) { if (A) *A = 8596; return TRUE; }
				if (Str__eq(entity, TL_IS_1380)) { if (A) *A = 8646; return TRUE; }
				if (Str__eq(entity, TL_IS_1381)) { if (A) *A = 8651; return TRUE; }
				if (Str__eq(entity, TL_IS_1382)) { if (A) *A = 8621; return TRUE; }
				if (Str__eq(entity, TL_IS_1383)) { if (A) *A = 8907; return TRUE; }
				if (Str__eq(entity, TL_IS_1384)) { if (A) *A = 8922; return TRUE; }
				if (Str__eq(entity, TL_IS_1385)) { if (A) *A = 8804; return TRUE; }
				if (Str__eq(entity, TL_IS_1386)) { if (A) *A = 8806; return TRUE; }
				if (Str__eq(entity, TL_IS_1387)) { if (A) *A = 10877; return TRUE; }
				if (Str__eq(entity, TL_IS_1388)) { if (A) *A = 10877; return TRUE; }
				if (Str__eq(entity, TL_IS_1389)) { if (A) *A = 10920; return TRUE; }
				if (Str__eq(entity, TL_IS_1390)) { if (A) *A = 10879; return TRUE; }
				if (Str__eq(entity, TL_IS_1391)) { if (A) *A = 10881; return TRUE; }
				if (Str__eq(entity, TL_IS_1392)) { if (A) *A = 10883; return TRUE; }
				if (Str__eq(entity, TL_IS_1393)) { if (A) *A = 8922; if (B) *B = 65024; return TRUE; }
				if (Str__eq(entity, TL_IS_1394)) { if (A) *A = 10899; return TRUE; }
				if (Str__eq(entity, TL_IS_1395)) { if (A) *A = 10885; return TRUE; }
				if (Str__eq(entity, TL_IS_1396)) { if (A) *A = 8918; return TRUE; }
				if (Str__eq(entity, TL_IS_1397)) { if (A) *A = 8922; return TRUE; }
				if (Str__eq(entity, TL_IS_1398)) { if (A) *A = 10891; return TRUE; }
				if (Str__eq(entity, TL_IS_1399)) { if (A) *A = 8822; return TRUE; }
				if (Str__eq(entity, TL_IS_1400)) { if (A) *A = 8818; return TRUE; }
				if (Str__eq(entity, TL_IS_1401)) { if (A) *A = 10620; return TRUE; }
				if (Str__eq(entity, TL_IS_1402)) { if (A) *A = 8970; return TRUE; }
				if (Str__eq(entity, TL_IS_1403)) { if (A) *A = 120105; return TRUE; }
				if (Str__eq(entity, TL_IS_1404)) { if (A) *A = 8822; return TRUE; }
				if (Str__eq(entity, TL_IS_1405)) { if (A) *A = 10897; return TRUE; }
				if (Str__eq(entity, TL_IS_1406)) { if (A) *A = 8637; return TRUE; }
				if (Str__eq(entity, TL_IS_1407)) { if (A) *A = 8636; return TRUE; }
				if (Str__eq(entity, TL_IS_1408)) { if (A) *A = 10602; return TRUE; }
				if (Str__eq(entity, TL_IS_1409)) { if (A) *A = 9604; return TRUE; }
				if (Str__eq(entity, TL_IS_1410)) { if (A) *A = 1113; return TRUE; }
				if (Str__eq(entity, TL_IS_1411)) { if (A) *A = 8810; return TRUE; }
				if (Str__eq(entity, TL_IS_1412)) { if (A) *A = 8647; return TRUE; }
				if (Str__eq(entity, TL_IS_1413)) { if (A) *A = 8990; return TRUE; }
				if (Str__eq(entity, TL_IS_1414)) { if (A) *A = 10603; return TRUE; }
				if (Str__eq(entity, TL_IS_1415)) { if (A) *A = 9722; return TRUE; }
				if (Str__eq(entity, TL_IS_1416)) { if (A) *A = 320; return TRUE; }
				if (Str__eq(entity, TL_IS_1417)) { if (A) *A = 9136; return TRUE; }
				if (Str__eq(entity, TL_IS_1418)) { if (A) *A = 9136; return TRUE; }
				if (Str__eq(entity, TL_IS_1419)) { if (A) *A = 8808; return TRUE; }
				if (Str__eq(entity, TL_IS_1420)) { if (A) *A = 10889; return TRUE; }
				if (Str__eq(entity, TL_IS_1421)) { if (A) *A = 10889; return TRUE; }
				if (Str__eq(entity, TL_IS_1422)) { if (A) *A = 10887; return TRUE; }
				if (Str__eq(entity, TL_IS_1423)) { if (A) *A = 10887; return TRUE; }
				if (Str__eq(entity, TL_IS_1424)) { if (A) *A = 8808; return TRUE; }
				if (Str__eq(entity, TL_IS_1425)) { if (A) *A = 8934; return TRUE; }
				if (Str__eq(entity, TL_IS_1426)) { if (A) *A = 10220; return TRUE; }
				if (Str__eq(entity, TL_IS_1427)) { if (A) *A = 8701; return TRUE; }
				if (Str__eq(entity, TL_IS_1428)) { if (A) *A = 10214; return TRUE; }
				if (Str__eq(entity, TL_IS_1429)) { if (A) *A = 10229; return TRUE; }
				if (Str__eq(entity, TL_IS_1430)) { if (A) *A = 10231; return TRUE; }
				if (Str__eq(entity, TL_IS_1431)) { if (A) *A = 10236; return TRUE; }
				if (Str__eq(entity, TL_IS_1432)) { if (A) *A = 10230; return TRUE; }
				if (Str__eq(entity, TL_IS_1433)) { if (A) *A = 8619; return TRUE; }
				if (Str__eq(entity, TL_IS_1434)) { if (A) *A = 8620; return TRUE; }
				if (Str__eq(entity, TL_IS_1435)) { if (A) *A = 10629; return TRUE; }
				if (Str__eq(entity, TL_IS_1436)) { if (A) *A = 120157; return TRUE; }
				if (Str__eq(entity, TL_IS_1437)) { if (A) *A = 10797; return TRUE; }
				if (Str__eq(entity, TL_IS_1438)) { if (A) *A = 10804; return TRUE; }
				if (Str__eq(entity, TL_IS_1439)) { if (A) *A = 8727; return TRUE; }
				if (Str__eq(entity, TL_IS_1440)) { if (A) *A = 95; return TRUE; }
				if (Str__eq(entity, TL_IS_1441)) { if (A) *A = 9674; return TRUE; }
				if (Str__eq(entity, TL_IS_1442)) { if (A) *A = 9674; return TRUE; }
				if (Str__eq(entity, TL_IS_1443)) { if (A) *A = 10731; return TRUE; }
				if (Str__eq(entity, TL_IS_1444)) { if (A) *A = 40; return TRUE; }
				if (Str__eq(entity, TL_IS_1445)) { if (A) *A = 10643; return TRUE; }
				if (Str__eq(entity, TL_IS_1446)) { if (A) *A = 8646; return TRUE; }
				if (Str__eq(entity, TL_IS_1447)) { if (A) *A = 8991; return TRUE; }
				if (Str__eq(entity, TL_IS_1448)) { if (A) *A = 8651; return TRUE; }
				if (Str__eq(entity, TL_IS_1449)) { if (A) *A = 10605; return TRUE; }
				if (Str__eq(entity, TL_IS_1450)) { if (A) *A = 8206; return TRUE; }
				if (Str__eq(entity, TL_IS_1451)) { if (A) *A = 8895; return TRUE; }
				if (Str__eq(entity, TL_IS_1452)) { if (A) *A = 8249; return TRUE; }
				if (Str__eq(entity, TL_IS_1453)) { if (A) *A = 120001; return TRUE; }
				if (Str__eq(entity, TL_IS_1454)) { if (A) *A = 8624; return TRUE; }
				if (Str__eq(entity, TL_IS_1455)) { if (A) *A = 8818; return TRUE; }
				if (Str__eq(entity, TL_IS_1456)) { if (A) *A = 10893; return TRUE; }
				if (Str__eq(entity, TL_IS_1457)) { if (A) *A = 10895; return TRUE; }
				if (Str__eq(entity, TL_IS_1458)) { if (A) *A = 91; return TRUE; }
				if (Str__eq(entity, TL_IS_1459)) { if (A) *A = 8216; return TRUE; }
				if (Str__eq(entity, TL_IS_1460)) { if (A) *A = 8218; return TRUE; }
				if (Str__eq(entity, TL_IS_1461)) { if (A) *A = 322; return TRUE; }
				if (Str__eq(entity, TL_IS_1462)) { if (A) *A = 60; return TRUE; }
				if (Str__eq(entity, TL_IS_1463)) { if (A) *A = 60; return TRUE; }
				if (Str__eq(entity, TL_IS_1464)) { if (A) *A = 10918; return TRUE; }
				if (Str__eq(entity, TL_IS_1465)) { if (A) *A = 10873; return TRUE; }
				if (Str__eq(entity, TL_IS_1466)) { if (A) *A = 8918; return TRUE; }
				if (Str__eq(entity, TL_IS_1467)) { if (A) *A = 8907; return TRUE; }
				if (Str__eq(entity, TL_IS_1468)) { if (A) *A = 8905; return TRUE; }
				if (Str__eq(entity, TL_IS_1469)) { if (A) *A = 10614; return TRUE; }
				if (Str__eq(entity, TL_IS_1470)) { if (A) *A = 10875; return TRUE; }
				if (Str__eq(entity, TL_IS_1471)) { if (A) *A = 10646; return TRUE; }
				if (Str__eq(entity, TL_IS_1472)) { if (A) *A = 9667; return TRUE; }
				if (Str__eq(entity, TL_IS_1473)) { if (A) *A = 8884; return TRUE; }
				if (Str__eq(entity, TL_IS_1474)) { if (A) *A = 9666; return TRUE; }
				if (Str__eq(entity, TL_IS_1475)) { if (A) *A = 10570; return TRUE; }
				if (Str__eq(entity, TL_IS_1476)) { if (A) *A = 10598; return TRUE; }
				if (Str__eq(entity, TL_IS_1477)) { if (A) *A = 8808; if (B) *B = 65024; return TRUE; }
				if (Str__eq(entity, TL_IS_1478)) { if (A) *A = 8808; if (B) *B = 65024; return TRUE; }
				break;
			case 'm':
				if (Str__eq(entity, TL_IS_1479)) { if (A) *A = 8762; return TRUE; }
				if (Str__eq(entity, TL_IS_1480)) { if (A) *A = 175; return TRUE; }
				if (Str__eq(entity, TL_IS_1481)) { if (A) *A = 175; return TRUE; }
				if (Str__eq(entity, TL_IS_1482)) { if (A) *A = 9794; return TRUE; }
				if (Str__eq(entity, TL_IS_1483)) { if (A) *A = 10016; return TRUE; }
				if (Str__eq(entity, TL_IS_1484)) { if (A) *A = 10016; return TRUE; }
				if (Str__eq(entity, TL_IS_1485)) { if (A) *A = 8614; return TRUE; }
				if (Str__eq(entity, TL_IS_1486)) { if (A) *A = 8614; return TRUE; }
				if (Str__eq(entity, TL_IS_1487)) { if (A) *A = 8615; return TRUE; }
				if (Str__eq(entity, TL_IS_1488)) { if (A) *A = 8612; return TRUE; }
				if (Str__eq(entity, TL_IS_1489)) { if (A) *A = 8613; return TRUE; }
				if (Str__eq(entity, TL_IS_1490)) { if (A) *A = 9646; return TRUE; }
				if (Str__eq(entity, TL_IS_1491)) { if (A) *A = 10793; return TRUE; }
				if (Str__eq(entity, TL_IS_1492)) { if (A) *A = 1084; return TRUE; }
				if (Str__eq(entity, TL_IS_1493)) { if (A) *A = 8212; return TRUE; }
				if (Str__eq(entity, TL_IS_1494)) { if (A) *A = 8737; return TRUE; }
				if (Str__eq(entity, TL_IS_1495)) { if (A) *A = 120106; return TRUE; }
				if (Str__eq(entity, TL_IS_1496)) { if (A) *A = 8487; return TRUE; }
				if (Str__eq(entity, TL_IS_1497)) { if (A) *A = 181; return TRUE; }
				if (Str__eq(entity, TL_IS_1498)) { if (A) *A = 181; return TRUE; }
				if (Str__eq(entity, TL_IS_1499)) { if (A) *A = 8739; return TRUE; }
				if (Str__eq(entity, TL_IS_1500)) { if (A) *A = 42; return TRUE; }
				if (Str__eq(entity, TL_IS_1501)) { if (A) *A = 10992; return TRUE; }
				if (Str__eq(entity, TL_IS_1502)) { if (A) *A = 183; return TRUE; }
				if (Str__eq(entity, TL_IS_1503)) { if (A) *A = 183; return TRUE; }
				if (Str__eq(entity, TL_IS_1504)) { if (A) *A = 8722; return TRUE; }
				if (Str__eq(entity, TL_IS_1505)) { if (A) *A = 8863; return TRUE; }
				if (Str__eq(entity, TL_IS_1506)) { if (A) *A = 8760; return TRUE; }
				if (Str__eq(entity, TL_IS_1507)) { if (A) *A = 10794; return TRUE; }
				if (Str__eq(entity, TL_IS_1508)) { if (A) *A = 10971; return TRUE; }
				if (Str__eq(entity, TL_IS_1509)) { if (A) *A = 8230; return TRUE; }
				if (Str__eq(entity, TL_IS_1510)) { if (A) *A = 8723; return TRUE; }
				if (Str__eq(entity, TL_IS_1511)) { if (A) *A = 8871; return TRUE; }
				if (Str__eq(entity, TL_IS_1512)) { if (A) *A = 120158; return TRUE; }
				if (Str__eq(entity, TL_IS_1513)) { if (A) *A = 8723; return TRUE; }
				if (Str__eq(entity, TL_IS_1514)) { if (A) *A = 120002; return TRUE; }
				if (Str__eq(entity, TL_IS_1515)) { if (A) *A = 8766; return TRUE; }
				if (Str__eq(entity, TL_IS_1516)) { if (A) *A = 956; return TRUE; }
				if (Str__eq(entity, TL_IS_1517)) { if (A) *A = 8888; return TRUE; }
				if (Str__eq(entity, TL_IS_1518)) { if (A) *A = 8888; return TRUE; }
				break;
			case 'n':
				if (Str__eq(entity, TL_IS_1519)) { if (A) *A = 8921; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1520)) { if (A) *A = 8811; if (B) *B = 8402; return TRUE; }
				if (Str__eq(entity, TL_IS_1521)) { if (A) *A = 8811; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1522)) { if (A) *A = 8653; return TRUE; }
				if (Str__eq(entity, TL_IS_1523)) { if (A) *A = 8654; return TRUE; }
				if (Str__eq(entity, TL_IS_1524)) { if (A) *A = 8920; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1525)) { if (A) *A = 8810; if (B) *B = 8402; return TRUE; }
				if (Str__eq(entity, TL_IS_1526)) { if (A) *A = 8810; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1527)) { if (A) *A = 8655; return TRUE; }
				if (Str__eq(entity, TL_IS_1528)) { if (A) *A = 8879; return TRUE; }
				if (Str__eq(entity, TL_IS_1529)) { if (A) *A = 8878; return TRUE; }
				if (Str__eq(entity, TL_IS_1530)) { if (A) *A = 8711; return TRUE; }
				if (Str__eq(entity, TL_IS_1531)) { if (A) *A = 324; return TRUE; }
				if (Str__eq(entity, TL_IS_1532)) { if (A) *A = 8736; if (B) *B = 8402; return TRUE; }
				if (Str__eq(entity, TL_IS_1533)) { if (A) *A = 8777; return TRUE; }
				if (Str__eq(entity, TL_IS_1534)) { if (A) *A = 10864; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1535)) { if (A) *A = 8779; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1536)) { if (A) *A = 329; return TRUE; }
				if (Str__eq(entity, TL_IS_1537)) { if (A) *A = 8777; return TRUE; }
				if (Str__eq(entity, TL_IS_1538)) { if (A) *A = 9838; return TRUE; }
				if (Str__eq(entity, TL_IS_1539)) { if (A) *A = 9838; return TRUE; }
				if (Str__eq(entity, TL_IS_1540)) { if (A) *A = 8469; return TRUE; }
				if (Str__eq(entity, TL_IS_1541)) { if (A) *A = 160; return TRUE; }
				if (Str__eq(entity, TL_IS_1542)) { if (A) *A = 160; return TRUE; }
				if (Str__eq(entity, TL_IS_1543)) { if (A) *A = 8782; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1544)) { if (A) *A = 8783; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1545)) { if (A) *A = 10819; return TRUE; }
				if (Str__eq(entity, TL_IS_1546)) { if (A) *A = 328; return TRUE; }
				if (Str__eq(entity, TL_IS_1547)) { if (A) *A = 326; return TRUE; }
				if (Str__eq(entity, TL_IS_1548)) { if (A) *A = 8775; return TRUE; }
				if (Str__eq(entity, TL_IS_1549)) { if (A) *A = 10861; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1550)) { if (A) *A = 10818; return TRUE; }
				if (Str__eq(entity, TL_IS_1551)) { if (A) *A = 1085; return TRUE; }
				if (Str__eq(entity, TL_IS_1552)) { if (A) *A = 8211; return TRUE; }
				if (Str__eq(entity, TL_IS_1553)) { if (A) *A = 8800; return TRUE; }
				if (Str__eq(entity, TL_IS_1554)) { if (A) *A = 8663; return TRUE; }
				if (Str__eq(entity, TL_IS_1555)) { if (A) *A = 10532; return TRUE; }
				if (Str__eq(entity, TL_IS_1556)) { if (A) *A = 8599; return TRUE; }
				if (Str__eq(entity, TL_IS_1557)) { if (A) *A = 8599; return TRUE; }
				if (Str__eq(entity, TL_IS_1558)) { if (A) *A = 8784; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1559)) { if (A) *A = 8802; return TRUE; }
				if (Str__eq(entity, TL_IS_1560)) { if (A) *A = 10536; return TRUE; }
				if (Str__eq(entity, TL_IS_1561)) { if (A) *A = 8770; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1562)) { if (A) *A = 8708; return TRUE; }
				if (Str__eq(entity, TL_IS_1563)) { if (A) *A = 8708; return TRUE; }
				if (Str__eq(entity, TL_IS_1564)) { if (A) *A = 120107; return TRUE; }
				if (Str__eq(entity, TL_IS_1565)) { if (A) *A = 8807; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1566)) { if (A) *A = 8817; return TRUE; }
				if (Str__eq(entity, TL_IS_1567)) { if (A) *A = 8817; return TRUE; }
				if (Str__eq(entity, TL_IS_1568)) { if (A) *A = 8807; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1569)) { if (A) *A = 10878; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1570)) { if (A) *A = 10878; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1571)) { if (A) *A = 8821; return TRUE; }
				if (Str__eq(entity, TL_IS_1572)) { if (A) *A = 8815; return TRUE; }
				if (Str__eq(entity, TL_IS_1573)) { if (A) *A = 8815; return TRUE; }
				if (Str__eq(entity, TL_IS_1574)) { if (A) *A = 8654; return TRUE; }
				if (Str__eq(entity, TL_IS_1575)) { if (A) *A = 8622; return TRUE; }
				if (Str__eq(entity, TL_IS_1576)) { if (A) *A = 10994; return TRUE; }
				if (Str__eq(entity, TL_IS_1577)) { if (A) *A = 8715; return TRUE; }
				if (Str__eq(entity, TL_IS_1578)) { if (A) *A = 8956; return TRUE; }
				if (Str__eq(entity, TL_IS_1579)) { if (A) *A = 8954; return TRUE; }
				if (Str__eq(entity, TL_IS_1580)) { if (A) *A = 8715; return TRUE; }
				if (Str__eq(entity, TL_IS_1581)) { if (A) *A = 1114; return TRUE; }
				if (Str__eq(entity, TL_IS_1582)) { if (A) *A = 8653; return TRUE; }
				if (Str__eq(entity, TL_IS_1583)) { if (A) *A = 8806; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1584)) { if (A) *A = 8602; return TRUE; }
				if (Str__eq(entity, TL_IS_1585)) { if (A) *A = 8229; return TRUE; }
				if (Str__eq(entity, TL_IS_1586)) { if (A) *A = 8816; return TRUE; }
				if (Str__eq(entity, TL_IS_1587)) { if (A) *A = 8602; return TRUE; }
				if (Str__eq(entity, TL_IS_1588)) { if (A) *A = 8622; return TRUE; }
				if (Str__eq(entity, TL_IS_1589)) { if (A) *A = 8816; return TRUE; }
				if (Str__eq(entity, TL_IS_1590)) { if (A) *A = 8806; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1591)) { if (A) *A = 10877; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1592)) { if (A) *A = 10877; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1593)) { if (A) *A = 8814; return TRUE; }
				if (Str__eq(entity, TL_IS_1594)) { if (A) *A = 8820; return TRUE; }
				if (Str__eq(entity, TL_IS_1595)) { if (A) *A = 8814; return TRUE; }
				if (Str__eq(entity, TL_IS_1596)) { if (A) *A = 8938; return TRUE; }
				if (Str__eq(entity, TL_IS_1597)) { if (A) *A = 8940; return TRUE; }
				if (Str__eq(entity, TL_IS_1598)) { if (A) *A = 8740; return TRUE; }
				if (Str__eq(entity, TL_IS_1599)) { if (A) *A = 120159; return TRUE; }
				if (Str__eq(entity, TL_IS_1600)) { if (A) *A = 172; return TRUE; }
				if (Str__eq(entity, TL_IS_1601)) { if (A) *A = 172; return TRUE; }
				if (Str__eq(entity, TL_IS_1602)) { if (A) *A = 8713; return TRUE; }
				if (Str__eq(entity, TL_IS_1603)) { if (A) *A = 8953; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1604)) { if (A) *A = 8949; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1605)) { if (A) *A = 8713; return TRUE; }
				if (Str__eq(entity, TL_IS_1606)) { if (A) *A = 8951; return TRUE; }
				if (Str__eq(entity, TL_IS_1607)) { if (A) *A = 8950; return TRUE; }
				if (Str__eq(entity, TL_IS_1608)) { if (A) *A = 8716; return TRUE; }
				if (Str__eq(entity, TL_IS_1609)) { if (A) *A = 8716; return TRUE; }
				if (Str__eq(entity, TL_IS_1610)) { if (A) *A = 8958; return TRUE; }
				if (Str__eq(entity, TL_IS_1611)) { if (A) *A = 8957; return TRUE; }
				if (Str__eq(entity, TL_IS_1612)) { if (A) *A = 8742; return TRUE; }
				if (Str__eq(entity, TL_IS_1613)) { if (A) *A = 8742; return TRUE; }
				if (Str__eq(entity, TL_IS_1614)) { if (A) *A = 11005; if (B) *B = 8421; return TRUE; }
				if (Str__eq(entity, TL_IS_1615)) { if (A) *A = 8706; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1616)) { if (A) *A = 10772; return TRUE; }
				if (Str__eq(entity, TL_IS_1617)) { if (A) *A = 8832; return TRUE; }
				if (Str__eq(entity, TL_IS_1618)) { if (A) *A = 8928; return TRUE; }
				if (Str__eq(entity, TL_IS_1619)) { if (A) *A = 10927; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1620)) { if (A) *A = 8832; return TRUE; }
				if (Str__eq(entity, TL_IS_1621)) { if (A) *A = 10927; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1622)) { if (A) *A = 8655; return TRUE; }
				if (Str__eq(entity, TL_IS_1623)) { if (A) *A = 8603; return TRUE; }
				if (Str__eq(entity, TL_IS_1624)) { if (A) *A = 10547; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1625)) { if (A) *A = 8605; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1626)) { if (A) *A = 8603; return TRUE; }
				if (Str__eq(entity, TL_IS_1627)) { if (A) *A = 8939; return TRUE; }
				if (Str__eq(entity, TL_IS_1628)) { if (A) *A = 8941; return TRUE; }
				if (Str__eq(entity, TL_IS_1629)) { if (A) *A = 8833; return TRUE; }
				if (Str__eq(entity, TL_IS_1630)) { if (A) *A = 8929; return TRUE; }
				if (Str__eq(entity, TL_IS_1631)) { if (A) *A = 10928; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1632)) { if (A) *A = 120003; return TRUE; }
				if (Str__eq(entity, TL_IS_1633)) { if (A) *A = 8740; return TRUE; }
				if (Str__eq(entity, TL_IS_1634)) { if (A) *A = 8742; return TRUE; }
				if (Str__eq(entity, TL_IS_1635)) { if (A) *A = 8769; return TRUE; }
				if (Str__eq(entity, TL_IS_1636)) { if (A) *A = 8772; return TRUE; }
				if (Str__eq(entity, TL_IS_1637)) { if (A) *A = 8772; return TRUE; }
				if (Str__eq(entity, TL_IS_1638)) { if (A) *A = 8740; return TRUE; }
				if (Str__eq(entity, TL_IS_1639)) { if (A) *A = 8742; return TRUE; }
				if (Str__eq(entity, TL_IS_1640)) { if (A) *A = 8930; return TRUE; }
				if (Str__eq(entity, TL_IS_1641)) { if (A) *A = 8931; return TRUE; }
				if (Str__eq(entity, TL_IS_1642)) { if (A) *A = 8836; return TRUE; }
				if (Str__eq(entity, TL_IS_1643)) { if (A) *A = 10949; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1644)) { if (A) *A = 8840; return TRUE; }
				if (Str__eq(entity, TL_IS_1645)) { if (A) *A = 8834; if (B) *B = 8402; return TRUE; }
				if (Str__eq(entity, TL_IS_1646)) { if (A) *A = 8840; return TRUE; }
				if (Str__eq(entity, TL_IS_1647)) { if (A) *A = 10949; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1648)) { if (A) *A = 8833; return TRUE; }
				if (Str__eq(entity, TL_IS_1649)) { if (A) *A = 10928; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1650)) { if (A) *A = 8837; return TRUE; }
				if (Str__eq(entity, TL_IS_1651)) { if (A) *A = 10950; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1652)) { if (A) *A = 8841; return TRUE; }
				if (Str__eq(entity, TL_IS_1653)) { if (A) *A = 8835; if (B) *B = 8402; return TRUE; }
				if (Str__eq(entity, TL_IS_1654)) { if (A) *A = 8841; return TRUE; }
				if (Str__eq(entity, TL_IS_1655)) { if (A) *A = 10950; if (B) *B = 824; return TRUE; }
				if (Str__eq(entity, TL_IS_1656)) { if (A) *A = 8825; return TRUE; }
				if (Str__eq(entity, TL_IS_1657)) { if (A) *A = 241; return TRUE; }
				if (Str__eq(entity, TL_IS_1658)) { if (A) *A = 241; return TRUE; }
				if (Str__eq(entity, TL_IS_1659)) { if (A) *A = 8824; return TRUE; }
				if (Str__eq(entity, TL_IS_1660)) { if (A) *A = 8938; return TRUE; }
				if (Str__eq(entity, TL_IS_1661)) { if (A) *A = 8940; return TRUE; }
				if (Str__eq(entity, TL_IS_1662)) { if (A) *A = 8939; return TRUE; }
				if (Str__eq(entity, TL_IS_1663)) { if (A) *A = 8941; return TRUE; }
				if (Str__eq(entity, TL_IS_1664)) { if (A) *A = 957; return TRUE; }
				if (Str__eq(entity, TL_IS_1665)) { if (A) *A = 35; return TRUE; }
				if (Str__eq(entity, TL_IS_1666)) { if (A) *A = 8470; return TRUE; }
				if (Str__eq(entity, TL_IS_1667)) { if (A) *A = 8199; return TRUE; }
				if (Str__eq(entity, TL_IS_1668)) { if (A) *A = 8877; return TRUE; }
				if (Str__eq(entity, TL_IS_1669)) { if (A) *A = 10500; return TRUE; }
				if (Str__eq(entity, TL_IS_1670)) { if (A) *A = 8781; if (B) *B = 8402; return TRUE; }
				if (Str__eq(entity, TL_IS_1671)) { if (A) *A = 8876; return TRUE; }
				if (Str__eq(entity, TL_IS_1672)) { if (A) *A = 8805; if (B) *B = 8402; return TRUE; }
				if (Str__eq(entity, TL_IS_1673)) { if (A) *A = 62; if (B) *B = 8402; return TRUE; }
				if (Str__eq(entity, TL_IS_1674)) { if (A) *A = 10718; return TRUE; }
				if (Str__eq(entity, TL_IS_1675)) { if (A) *A = 10498; return TRUE; }
				if (Str__eq(entity, TL_IS_1676)) { if (A) *A = 8804; if (B) *B = 8402; return TRUE; }
				if (Str__eq(entity, TL_IS_1677)) { if (A) *A = 60; if (B) *B = 8402; return TRUE; }
				if (Str__eq(entity, TL_IS_1678)) { if (A) *A = 8884; if (B) *B = 8402; return TRUE; }
				if (Str__eq(entity, TL_IS_1679)) { if (A) *A = 10499; return TRUE; }
				if (Str__eq(entity, TL_IS_1680)) { if (A) *A = 8885; if (B) *B = 8402; return TRUE; }
				if (Str__eq(entity, TL_IS_1681)) { if (A) *A = 8764; if (B) *B = 8402; return TRUE; }
				if (Str__eq(entity, TL_IS_1682)) { if (A) *A = 8662; return TRUE; }
				if (Str__eq(entity, TL_IS_1683)) { if (A) *A = 10531; return TRUE; }
				if (Str__eq(entity, TL_IS_1684)) { if (A) *A = 8598; return TRUE; }
				if (Str__eq(entity, TL_IS_1685)) { if (A) *A = 8598; return TRUE; }
				if (Str__eq(entity, TL_IS_1686)) { if (A) *A = 10535; return TRUE; }
				break;
			case 'o':
				if (Str__eq(entity, TL_IS_1687)) { if (A) *A = 9416; return TRUE; }
				if (Str__eq(entity, TL_IS_1688)) { if (A) *A = 243; return TRUE; }
				if (Str__eq(entity, TL_IS_1689)) { if (A) *A = 243; return TRUE; }
				if (Str__eq(entity, TL_IS_1690)) { if (A) *A = 8859; return TRUE; }
				if (Str__eq(entity, TL_IS_1691)) { if (A) *A = 8858; return TRUE; }
				if (Str__eq(entity, TL_IS_1692)) { if (A) *A = 244; return TRUE; }
				if (Str__eq(entity, TL_IS_1693)) { if (A) *A = 244; return TRUE; }
				if (Str__eq(entity, TL_IS_1694)) { if (A) *A = 1086; return TRUE; }
				if (Str__eq(entity, TL_IS_1695)) { if (A) *A = 8861; return TRUE; }
				if (Str__eq(entity, TL_IS_1696)) { if (A) *A = 337; return TRUE; }
				if (Str__eq(entity, TL_IS_1697)) { if (A) *A = 10808; return TRUE; }
				if (Str__eq(entity, TL_IS_1698)) { if (A) *A = 8857; return TRUE; }
				if (Str__eq(entity, TL_IS_1699)) { if (A) *A = 10684; return TRUE; }
				if (Str__eq(entity, TL_IS_1700)) { if (A) *A = 339; return TRUE; }
				if (Str__eq(entity, TL_IS_1701)) { if (A) *A = 10687; return TRUE; }
				if (Str__eq(entity, TL_IS_1702)) { if (A) *A = 120108; return TRUE; }
				if (Str__eq(entity, TL_IS_1703)) { if (A) *A = 731; return TRUE; }
				if (Str__eq(entity, TL_IS_1704)) { if (A) *A = 242; return TRUE; }
				if (Str__eq(entity, TL_IS_1705)) { if (A) *A = 242; return TRUE; }
				if (Str__eq(entity, TL_IS_1706)) { if (A) *A = 10689; return TRUE; }
				if (Str__eq(entity, TL_IS_1707)) { if (A) *A = 10677; return TRUE; }
				if (Str__eq(entity, TL_IS_1708)) { if (A) *A = 937; return TRUE; }
				if (Str__eq(entity, TL_IS_1709)) { if (A) *A = 8750; return TRUE; }
				if (Str__eq(entity, TL_IS_1710)) { if (A) *A = 8634; return TRUE; }
				if (Str__eq(entity, TL_IS_1711)) { if (A) *A = 10686; return TRUE; }
				if (Str__eq(entity, TL_IS_1712)) { if (A) *A = 10683; return TRUE; }
				if (Str__eq(entity, TL_IS_1713)) { if (A) *A = 8254; return TRUE; }
				if (Str__eq(entity, TL_IS_1714)) { if (A) *A = 10688; return TRUE; }
				if (Str__eq(entity, TL_IS_1715)) { if (A) *A = 333; return TRUE; }
				if (Str__eq(entity, TL_IS_1716)) { if (A) *A = 969; return TRUE; }
				if (Str__eq(entity, TL_IS_1717)) { if (A) *A = 959; return TRUE; }
				if (Str__eq(entity, TL_IS_1718)) { if (A) *A = 10678; return TRUE; }
				if (Str__eq(entity, TL_IS_1719)) { if (A) *A = 8854; return TRUE; }
				if (Str__eq(entity, TL_IS_1720)) { if (A) *A = 120160; return TRUE; }
				if (Str__eq(entity, TL_IS_1721)) { if (A) *A = 10679; return TRUE; }
				if (Str__eq(entity, TL_IS_1722)) { if (A) *A = 10681; return TRUE; }
				if (Str__eq(entity, TL_IS_1723)) { if (A) *A = 8853; return TRUE; }
				if (Str__eq(entity, TL_IS_1724)) { if (A) *A = 8744; return TRUE; }
				if (Str__eq(entity, TL_IS_1725)) { if (A) *A = 8635; return TRUE; }
				if (Str__eq(entity, TL_IS_1726)) { if (A) *A = 10845; return TRUE; }
				if (Str__eq(entity, TL_IS_1727)) { if (A) *A = 8500; return TRUE; }
				if (Str__eq(entity, TL_IS_1728)) { if (A) *A = 8500; return TRUE; }
				if (Str__eq(entity, TL_IS_1729)) { if (A) *A = 170; return TRUE; }
				if (Str__eq(entity, TL_IS_1730)) { if (A) *A = 170; return TRUE; }
				if (Str__eq(entity, TL_IS_1731)) { if (A) *A = 186; return TRUE; }
				if (Str__eq(entity, TL_IS_1732)) { if (A) *A = 186; return TRUE; }
				if (Str__eq(entity, TL_IS_1733)) { if (A) *A = 8886; return TRUE; }
				if (Str__eq(entity, TL_IS_1734)) { if (A) *A = 10838; return TRUE; }
				if (Str__eq(entity, TL_IS_1735)) { if (A) *A = 10839; return TRUE; }
				if (Str__eq(entity, TL_IS_1736)) { if (A) *A = 10843; return TRUE; }
				if (Str__eq(entity, TL_IS_1737)) { if (A) *A = 8500; return TRUE; }
				if (Str__eq(entity, TL_IS_1738)) { if (A) *A = 248; return TRUE; }
				if (Str__eq(entity, TL_IS_1739)) { if (A) *A = 248; return TRUE; }
				if (Str__eq(entity, TL_IS_1740)) { if (A) *A = 8856; return TRUE; }
				if (Str__eq(entity, TL_IS_1741)) { if (A) *A = 245; return TRUE; }
				if (Str__eq(entity, TL_IS_1742)) { if (A) *A = 245; return TRUE; }
				if (Str__eq(entity, TL_IS_1743)) { if (A) *A = 8855; return TRUE; }
				if (Str__eq(entity, TL_IS_1744)) { if (A) *A = 10806; return TRUE; }
				if (Str__eq(entity, TL_IS_1745)) { if (A) *A = 246; return TRUE; }
				if (Str__eq(entity, TL_IS_1746)) { if (A) *A = 246; return TRUE; }
				if (Str__eq(entity, TL_IS_1747)) { if (A) *A = 9021; return TRUE; }
				break;
			case 'p':
				if (Str__eq(entity, TL_IS_1748)) { if (A) *A = 8741; return TRUE; }
				if (Str__eq(entity, TL_IS_1749)) { if (A) *A = 182; return TRUE; }
				if (Str__eq(entity, TL_IS_1750)) { if (A) *A = 182; return TRUE; }
				if (Str__eq(entity, TL_IS_1751)) { if (A) *A = 8741; return TRUE; }
				if (Str__eq(entity, TL_IS_1752)) { if (A) *A = 10995; return TRUE; }
				if (Str__eq(entity, TL_IS_1753)) { if (A) *A = 11005; return TRUE; }
				if (Str__eq(entity, TL_IS_1754)) { if (A) *A = 8706; return TRUE; }
				if (Str__eq(entity, TL_IS_1755)) { if (A) *A = 1087; return TRUE; }
				if (Str__eq(entity, TL_IS_1756)) { if (A) *A = 37; return TRUE; }
				if (Str__eq(entity, TL_IS_1757)) { if (A) *A = 46; return TRUE; }
				if (Str__eq(entity, TL_IS_1758)) { if (A) *A = 8240; return TRUE; }
				if (Str__eq(entity, TL_IS_1759)) { if (A) *A = 8869; return TRUE; }
				if (Str__eq(entity, TL_IS_1760)) { if (A) *A = 8241; return TRUE; }
				if (Str__eq(entity, TL_IS_1761)) { if (A) *A = 120109; return TRUE; }
				if (Str__eq(entity, TL_IS_1762)) { if (A) *A = 966; return TRUE; }
				if (Str__eq(entity, TL_IS_1763)) { if (A) *A = 981; return TRUE; }
				if (Str__eq(entity, TL_IS_1764)) { if (A) *A = 8499; return TRUE; }
				if (Str__eq(entity, TL_IS_1765)) { if (A) *A = 9742; return TRUE; }
				if (Str__eq(entity, TL_IS_1766)) { if (A) *A = 960; return TRUE; }
				if (Str__eq(entity, TL_IS_1767)) { if (A) *A = 8916; return TRUE; }
				if (Str__eq(entity, TL_IS_1768)) { if (A) *A = 982; return TRUE; }
				if (Str__eq(entity, TL_IS_1769)) { if (A) *A = 8463; return TRUE; }
				if (Str__eq(entity, TL_IS_1770)) { if (A) *A = 8462; return TRUE; }
				if (Str__eq(entity, TL_IS_1771)) { if (A) *A = 8463; return TRUE; }
				if (Str__eq(entity, TL_IS_1772)) { if (A) *A = 43; return TRUE; }
				if (Str__eq(entity, TL_IS_1773)) { if (A) *A = 10787; return TRUE; }
				if (Str__eq(entity, TL_IS_1774)) { if (A) *A = 8862; return TRUE; }
				if (Str__eq(entity, TL_IS_1775)) { if (A) *A = 10786; return TRUE; }
				if (Str__eq(entity, TL_IS_1776)) { if (A) *A = 8724; return TRUE; }
				if (Str__eq(entity, TL_IS_1777)) { if (A) *A = 10789; return TRUE; }
				if (Str__eq(entity, TL_IS_1778)) { if (A) *A = 10866; return TRUE; }
				if (Str__eq(entity, TL_IS_1779)) { if (A) *A = 177; return TRUE; }
				if (Str__eq(entity, TL_IS_1780)) { if (A) *A = 177; return TRUE; }
				if (Str__eq(entity, TL_IS_1781)) { if (A) *A = 10790; return TRUE; }
				if (Str__eq(entity, TL_IS_1782)) { if (A) *A = 10791; return TRUE; }
				if (Str__eq(entity, TL_IS_1783)) { if (A) *A = 177; return TRUE; }
				if (Str__eq(entity, TL_IS_1784)) { if (A) *A = 10773; return TRUE; }
				if (Str__eq(entity, TL_IS_1785)) { if (A) *A = 120161; return TRUE; }
				if (Str__eq(entity, TL_IS_1786)) { if (A) *A = 163; return TRUE; }
				if (Str__eq(entity, TL_IS_1787)) { if (A) *A = 163; return TRUE; }
				if (Str__eq(entity, TL_IS_1788)) { if (A) *A = 8826; return TRUE; }
				if (Str__eq(entity, TL_IS_1789)) { if (A) *A = 10931; return TRUE; }
				if (Str__eq(entity, TL_IS_1790)) { if (A) *A = 10935; return TRUE; }
				if (Str__eq(entity, TL_IS_1791)) { if (A) *A = 8828; return TRUE; }
				if (Str__eq(entity, TL_IS_1792)) { if (A) *A = 10927; return TRUE; }
				if (Str__eq(entity, TL_IS_1793)) { if (A) *A = 8826; return TRUE; }
				if (Str__eq(entity, TL_IS_1794)) { if (A) *A = 10935; return TRUE; }
				if (Str__eq(entity, TL_IS_1795)) { if (A) *A = 8828; return TRUE; }
				if (Str__eq(entity, TL_IS_1796)) { if (A) *A = 10927; return TRUE; }
				if (Str__eq(entity, TL_IS_1797)) { if (A) *A = 10937; return TRUE; }
				if (Str__eq(entity, TL_IS_1798)) { if (A) *A = 10933; return TRUE; }
				if (Str__eq(entity, TL_IS_1799)) { if (A) *A = 8936; return TRUE; }
				if (Str__eq(entity, TL_IS_1800)) { if (A) *A = 8830; return TRUE; }
				if (Str__eq(entity, TL_IS_1801)) { if (A) *A = 8242; return TRUE; }
				if (Str__eq(entity, TL_IS_1802)) { if (A) *A = 8473; return TRUE; }
				if (Str__eq(entity, TL_IS_1803)) { if (A) *A = 10933; return TRUE; }
				if (Str__eq(entity, TL_IS_1804)) { if (A) *A = 10937; return TRUE; }
				if (Str__eq(entity, TL_IS_1805)) { if (A) *A = 8936; return TRUE; }
				if (Str__eq(entity, TL_IS_1806)) { if (A) *A = 8719; return TRUE; }
				if (Str__eq(entity, TL_IS_1807)) { if (A) *A = 9006; return TRUE; }
				if (Str__eq(entity, TL_IS_1808)) { if (A) *A = 8978; return TRUE; }
				if (Str__eq(entity, TL_IS_1809)) { if (A) *A = 8979; return TRUE; }
				if (Str__eq(entity, TL_IS_1810)) { if (A) *A = 8733; return TRUE; }
				if (Str__eq(entity, TL_IS_1811)) { if (A) *A = 8733; return TRUE; }
				if (Str__eq(entity, TL_IS_1812)) { if (A) *A = 8830; return TRUE; }
				if (Str__eq(entity, TL_IS_1813)) { if (A) *A = 8880; return TRUE; }
				if (Str__eq(entity, TL_IS_1814)) { if (A) *A = 120005; return TRUE; }
				if (Str__eq(entity, TL_IS_1815)) { if (A) *A = 968; return TRUE; }
				if (Str__eq(entity, TL_IS_1816)) { if (A) *A = 8200; return TRUE; }
				break;
			case 'q':
				if (Str__eq(entity, TL_IS_1817)) { if (A) *A = 120110; return TRUE; }
				if (Str__eq(entity, TL_IS_1818)) { if (A) *A = 10764; return TRUE; }
				if (Str__eq(entity, TL_IS_1819)) { if (A) *A = 120162; return TRUE; }
				if (Str__eq(entity, TL_IS_1820)) { if (A) *A = 8279; return TRUE; }
				if (Str__eq(entity, TL_IS_1821)) { if (A) *A = 120006; return TRUE; }
				if (Str__eq(entity, TL_IS_1822)) { if (A) *A = 8461; return TRUE; }
				if (Str__eq(entity, TL_IS_1823)) { if (A) *A = 10774; return TRUE; }
				if (Str__eq(entity, TL_IS_1824)) { if (A) *A = 63; return TRUE; }
				if (Str__eq(entity, TL_IS_1825)) { if (A) *A = 8799; return TRUE; }
				if (Str__eq(entity, TL_IS_1826)) { if (A) *A = 34; return TRUE; }
				if (Str__eq(entity, TL_IS_1827)) { if (A) *A = 34; return TRUE; }
				break;
			case 'r':
				if (Str__eq(entity, TL_IS_1828)) { if (A) *A = 8667; return TRUE; }
				if (Str__eq(entity, TL_IS_1829)) { if (A) *A = 8658; return TRUE; }
				if (Str__eq(entity, TL_IS_1830)) { if (A) *A = 10524; return TRUE; }
				if (Str__eq(entity, TL_IS_1831)) { if (A) *A = 10511; return TRUE; }
				if (Str__eq(entity, TL_IS_1832)) { if (A) *A = 10596; return TRUE; }
				if (Str__eq(entity, TL_IS_1833)) { if (A) *A = 8765; if (B) *B = 817; return TRUE; }
				if (Str__eq(entity, TL_IS_1834)) { if (A) *A = 341; return TRUE; }
				if (Str__eq(entity, TL_IS_1835)) { if (A) *A = 8730; return TRUE; }
				if (Str__eq(entity, TL_IS_1836)) { if (A) *A = 10675; return TRUE; }
				if (Str__eq(entity, TL_IS_1837)) { if (A) *A = 10217; return TRUE; }
				if (Str__eq(entity, TL_IS_1838)) { if (A) *A = 10642; return TRUE; }
				if (Str__eq(entity, TL_IS_1839)) { if (A) *A = 10661; return TRUE; }
				if (Str__eq(entity, TL_IS_1840)) { if (A) *A = 10217; return TRUE; }
				if (Str__eq(entity, TL_IS_1841)) { if (A) *A = 187; return TRUE; }
				if (Str__eq(entity, TL_IS_1842)) { if (A) *A = 187; return TRUE; }
				if (Str__eq(entity, TL_IS_1843)) { if (A) *A = 8594; return TRUE; }
				if (Str__eq(entity, TL_IS_1844)) { if (A) *A = 10613; return TRUE; }
				if (Str__eq(entity, TL_IS_1845)) { if (A) *A = 8677; return TRUE; }
				if (Str__eq(entity, TL_IS_1846)) { if (A) *A = 10528; return TRUE; }
				if (Str__eq(entity, TL_IS_1847)) { if (A) *A = 10547; return TRUE; }
				if (Str__eq(entity, TL_IS_1848)) { if (A) *A = 10526; return TRUE; }
				if (Str__eq(entity, TL_IS_1849)) { if (A) *A = 8618; return TRUE; }
				if (Str__eq(entity, TL_IS_1850)) { if (A) *A = 8620; return TRUE; }
				if (Str__eq(entity, TL_IS_1851)) { if (A) *A = 10565; return TRUE; }
				if (Str__eq(entity, TL_IS_1852)) { if (A) *A = 10612; return TRUE; }
				if (Str__eq(entity, TL_IS_1853)) { if (A) *A = 8611; return TRUE; }
				if (Str__eq(entity, TL_IS_1854)) { if (A) *A = 8605; return TRUE; }
				if (Str__eq(entity, TL_IS_1855)) { if (A) *A = 10522; return TRUE; }
				if (Str__eq(entity, TL_IS_1856)) { if (A) *A = 8758; return TRUE; }
				if (Str__eq(entity, TL_IS_1857)) { if (A) *A = 8474; return TRUE; }
				if (Str__eq(entity, TL_IS_1858)) { if (A) *A = 10509; return TRUE; }
				if (Str__eq(entity, TL_IS_1859)) { if (A) *A = 10099; return TRUE; }
				if (Str__eq(entity, TL_IS_1860)) { if (A) *A = 125; return TRUE; }
				if (Str__eq(entity, TL_IS_1861)) { if (A) *A = 93; return TRUE; }
				if (Str__eq(entity, TL_IS_1862)) { if (A) *A = 10636; return TRUE; }
				if (Str__eq(entity, TL_IS_1863)) { if (A) *A = 10638; return TRUE; }
				if (Str__eq(entity, TL_IS_1864)) { if (A) *A = 10640; return TRUE; }
				if (Str__eq(entity, TL_IS_1865)) { if (A) *A = 345; return TRUE; }
				if (Str__eq(entity, TL_IS_1866)) { if (A) *A = 343; return TRUE; }
				if (Str__eq(entity, TL_IS_1867)) { if (A) *A = 8969; return TRUE; }
				if (Str__eq(entity, TL_IS_1868)) { if (A) *A = 125; return TRUE; }
				if (Str__eq(entity, TL_IS_1869)) { if (A) *A = 1088; return TRUE; }
				if (Str__eq(entity, TL_IS_1870)) { if (A) *A = 10551; return TRUE; }
				if (Str__eq(entity, TL_IS_1871)) { if (A) *A = 10601; return TRUE; }
				if (Str__eq(entity, TL_IS_1872)) { if (A) *A = 8221; return TRUE; }
				if (Str__eq(entity, TL_IS_1873)) { if (A) *A = 8221; return TRUE; }
				if (Str__eq(entity, TL_IS_1874)) { if (A) *A = 8627; return TRUE; }
				if (Str__eq(entity, TL_IS_1875)) { if (A) *A = 8476; return TRUE; }
				if (Str__eq(entity, TL_IS_1876)) { if (A) *A = 8475; return TRUE; }
				if (Str__eq(entity, TL_IS_1877)) { if (A) *A = 8476; return TRUE; }
				if (Str__eq(entity, TL_IS_1878)) { if (A) *A = 8477; return TRUE; }
				if (Str__eq(entity, TL_IS_1879)) { if (A) *A = 9645; return TRUE; }
				if (Str__eq(entity, TL_IS_1880)) { if (A) *A = 174; return TRUE; }
				if (Str__eq(entity, TL_IS_1881)) { if (A) *A = 174; return TRUE; }
				if (Str__eq(entity, TL_IS_1882)) { if (A) *A = 10621; return TRUE; }
				if (Str__eq(entity, TL_IS_1883)) { if (A) *A = 8971; return TRUE; }
				if (Str__eq(entity, TL_IS_1884)) { if (A) *A = 120111; return TRUE; }
				if (Str__eq(entity, TL_IS_1885)) { if (A) *A = 8641; return TRUE; }
				if (Str__eq(entity, TL_IS_1886)) { if (A) *A = 8640; return TRUE; }
				if (Str__eq(entity, TL_IS_1887)) { if (A) *A = 10604; return TRUE; }
				if (Str__eq(entity, TL_IS_1888)) { if (A) *A = 961; return TRUE; }
				if (Str__eq(entity, TL_IS_1889)) { if (A) *A = 1009; return TRUE; }
				if (Str__eq(entity, TL_IS_1890)) { if (A) *A = 8594; return TRUE; }
				if (Str__eq(entity, TL_IS_1891)) { if (A) *A = 8611; return TRUE; }
				if (Str__eq(entity, TL_IS_1892)) { if (A) *A = 8641; return TRUE; }
				if (Str__eq(entity, TL_IS_1893)) { if (A) *A = 8640; return TRUE; }
				if (Str__eq(entity, TL_IS_1894)) { if (A) *A = 8644; return TRUE; }
				if (Str__eq(entity, TL_IS_1895)) { if (A) *A = 8652; return TRUE; }
				if (Str__eq(entity, TL_IS_1896)) { if (A) *A = 8649; return TRUE; }
				if (Str__eq(entity, TL_IS_1897)) { if (A) *A = 8605; return TRUE; }
				if (Str__eq(entity, TL_IS_1898)) { if (A) *A = 8908; return TRUE; }
				if (Str__eq(entity, TL_IS_1899)) { if (A) *A = 730; return TRUE; }
				if (Str__eq(entity, TL_IS_1900)) { if (A) *A = 8787; return TRUE; }
				if (Str__eq(entity, TL_IS_1901)) { if (A) *A = 8644; return TRUE; }
				if (Str__eq(entity, TL_IS_1902)) { if (A) *A = 8652; return TRUE; }
				if (Str__eq(entity, TL_IS_1903)) { if (A) *A = 8207; return TRUE; }
				if (Str__eq(entity, TL_IS_1904)) { if (A) *A = 9137; return TRUE; }
				if (Str__eq(entity, TL_IS_1905)) { if (A) *A = 9137; return TRUE; }
				if (Str__eq(entity, TL_IS_1906)) { if (A) *A = 10990; return TRUE; }
				if (Str__eq(entity, TL_IS_1907)) { if (A) *A = 10221; return TRUE; }
				if (Str__eq(entity, TL_IS_1908)) { if (A) *A = 8702; return TRUE; }
				if (Str__eq(entity, TL_IS_1909)) { if (A) *A = 10215; return TRUE; }
				if (Str__eq(entity, TL_IS_1910)) { if (A) *A = 10630; return TRUE; }
				if (Str__eq(entity, TL_IS_1911)) { if (A) *A = 120163; return TRUE; }
				if (Str__eq(entity, TL_IS_1912)) { if (A) *A = 10798; return TRUE; }
				if (Str__eq(entity, TL_IS_1913)) { if (A) *A = 10805; return TRUE; }
				if (Str__eq(entity, TL_IS_1914)) { if (A) *A = 41; return TRUE; }
				if (Str__eq(entity, TL_IS_1915)) { if (A) *A = 10644; return TRUE; }
				if (Str__eq(entity, TL_IS_1916)) { if (A) *A = 10770; return TRUE; }
				if (Str__eq(entity, TL_IS_1917)) { if (A) *A = 8649; return TRUE; }
				if (Str__eq(entity, TL_IS_1918)) { if (A) *A = 8250; return TRUE; }
				if (Str__eq(entity, TL_IS_1919)) { if (A) *A = 120007; return TRUE; }
				if (Str__eq(entity, TL_IS_1920)) { if (A) *A = 8625; return TRUE; }
				if (Str__eq(entity, TL_IS_1921)) { if (A) *A = 93; return TRUE; }
				if (Str__eq(entity, TL_IS_1922)) { if (A) *A = 8217; return TRUE; }
				if (Str__eq(entity, TL_IS_1923)) { if (A) *A = 8217; return TRUE; }
				if (Str__eq(entity, TL_IS_1924)) { if (A) *A = 8908; return TRUE; }
				if (Str__eq(entity, TL_IS_1925)) { if (A) *A = 8906; return TRUE; }
				if (Str__eq(entity, TL_IS_1926)) { if (A) *A = 9657; return TRUE; }
				if (Str__eq(entity, TL_IS_1927)) { if (A) *A = 8885; return TRUE; }
				if (Str__eq(entity, TL_IS_1928)) { if (A) *A = 9656; return TRUE; }
				if (Str__eq(entity, TL_IS_1929)) { if (A) *A = 10702; return TRUE; }
				if (Str__eq(entity, TL_IS_1930)) { if (A) *A = 10600; return TRUE; }
				if (Str__eq(entity, TL_IS_1931)) { if (A) *A = 8478; return TRUE; }
				break;
			case 's':
				if (Str__eq(entity, TL_IS_1932)) { if (A) *A = 347; return TRUE; }
				if (Str__eq(entity, TL_IS_1933)) { if (A) *A = 8218; return TRUE; }
				if (Str__eq(entity, TL_IS_1934)) { if (A) *A = 8827; return TRUE; }
				if (Str__eq(entity, TL_IS_1935)) { if (A) *A = 10932; return TRUE; }
				if (Str__eq(entity, TL_IS_1936)) { if (A) *A = 10936; return TRUE; }
				if (Str__eq(entity, TL_IS_1937)) { if (A) *A = 353; return TRUE; }
				if (Str__eq(entity, TL_IS_1938)) { if (A) *A = 8829; return TRUE; }
				if (Str__eq(entity, TL_IS_1939)) { if (A) *A = 10928; return TRUE; }
				if (Str__eq(entity, TL_IS_1940)) { if (A) *A = 351; return TRUE; }
				if (Str__eq(entity, TL_IS_1941)) { if (A) *A = 349; return TRUE; }
				if (Str__eq(entity, TL_IS_1942)) { if (A) *A = 10934; return TRUE; }
				if (Str__eq(entity, TL_IS_1943)) { if (A) *A = 10938; return TRUE; }
				if (Str__eq(entity, TL_IS_1944)) { if (A) *A = 8937; return TRUE; }
				if (Str__eq(entity, TL_IS_1945)) { if (A) *A = 10771; return TRUE; }
				if (Str__eq(entity, TL_IS_1946)) { if (A) *A = 8831; return TRUE; }
				if (Str__eq(entity, TL_IS_1947)) { if (A) *A = 1089; return TRUE; }
				if (Str__eq(entity, TL_IS_1948)) { if (A) *A = 8901; return TRUE; }
				if (Str__eq(entity, TL_IS_1949)) { if (A) *A = 8865; return TRUE; }
				if (Str__eq(entity, TL_IS_1950)) { if (A) *A = 10854; return TRUE; }
				if (Str__eq(entity, TL_IS_1951)) { if (A) *A = 8664; return TRUE; }
				if (Str__eq(entity, TL_IS_1952)) { if (A) *A = 10533; return TRUE; }
				if (Str__eq(entity, TL_IS_1953)) { if (A) *A = 8600; return TRUE; }
				if (Str__eq(entity, TL_IS_1954)) { if (A) *A = 8600; return TRUE; }
				if (Str__eq(entity, TL_IS_1955)) { if (A) *A = 167; return TRUE; }
				if (Str__eq(entity, TL_IS_1956)) { if (A) *A = 167; return TRUE; }
				if (Str__eq(entity, TL_IS_1957)) { if (A) *A = 59; return TRUE; }
				if (Str__eq(entity, TL_IS_1958)) { if (A) *A = 10537; return TRUE; }
				if (Str__eq(entity, TL_IS_1959)) { if (A) *A = 8726; return TRUE; }
				if (Str__eq(entity, TL_IS_1960)) { if (A) *A = 8726; return TRUE; }
				if (Str__eq(entity, TL_IS_1961)) { if (A) *A = 10038; return TRUE; }
				if (Str__eq(entity, TL_IS_1962)) { if (A) *A = 120112; return TRUE; }
				if (Str__eq(entity, TL_IS_1963)) { if (A) *A = 8994; return TRUE; }
				if (Str__eq(entity, TL_IS_1964)) { if (A) *A = 9839; return TRUE; }
				if (Str__eq(entity, TL_IS_1965)) { if (A) *A = 1097; return TRUE; }
				if (Str__eq(entity, TL_IS_1966)) { if (A) *A = 1096; return TRUE; }
				if (Str__eq(entity, TL_IS_1967)) { if (A) *A = 8739; return TRUE; }
				if (Str__eq(entity, TL_IS_1968)) { if (A) *A = 8741; return TRUE; }
				if (Str__eq(entity, TL_IS_1969)) { if (A) *A = 173; return TRUE; }
				if (Str__eq(entity, TL_IS_1970)) { if (A) *A = 173; return TRUE; }
				if (Str__eq(entity, TL_IS_1971)) { if (A) *A = 963; return TRUE; }
				if (Str__eq(entity, TL_IS_1972)) { if (A) *A = 962; return TRUE; }
				if (Str__eq(entity, TL_IS_1973)) { if (A) *A = 962; return TRUE; }
				if (Str__eq(entity, TL_IS_1974)) { if (A) *A = 8764; return TRUE; }
				if (Str__eq(entity, TL_IS_1975)) { if (A) *A = 10858; return TRUE; }
				if (Str__eq(entity, TL_IS_1976)) { if (A) *A = 8771; return TRUE; }
				if (Str__eq(entity, TL_IS_1977)) { if (A) *A = 8771; return TRUE; }
				if (Str__eq(entity, TL_IS_1978)) { if (A) *A = 10910; return TRUE; }
				if (Str__eq(entity, TL_IS_1979)) { if (A) *A = 10912; return TRUE; }
				if (Str__eq(entity, TL_IS_1980)) { if (A) *A = 10909; return TRUE; }
				if (Str__eq(entity, TL_IS_1981)) { if (A) *A = 10911; return TRUE; }
				if (Str__eq(entity, TL_IS_1982)) { if (A) *A = 8774; return TRUE; }
				if (Str__eq(entity, TL_IS_1983)) { if (A) *A = 10788; return TRUE; }
				if (Str__eq(entity, TL_IS_1984)) { if (A) *A = 10610; return TRUE; }
				if (Str__eq(entity, TL_IS_1985)) { if (A) *A = 8592; return TRUE; }
				if (Str__eq(entity, TL_IS_1986)) { if (A) *A = 8726; return TRUE; }
				if (Str__eq(entity, TL_IS_1987)) { if (A) *A = 10803; return TRUE; }
				if (Str__eq(entity, TL_IS_1988)) { if (A) *A = 10724; return TRUE; }
				if (Str__eq(entity, TL_IS_1989)) { if (A) *A = 8739; return TRUE; }
				if (Str__eq(entity, TL_IS_1990)) { if (A) *A = 8995; return TRUE; }
				if (Str__eq(entity, TL_IS_1991)) { if (A) *A = 10922; return TRUE; }
				if (Str__eq(entity, TL_IS_1992)) { if (A) *A = 10924; return TRUE; }
				if (Str__eq(entity, TL_IS_1993)) { if (A) *A = 10924; if (B) *B = 65024; return TRUE; }
				if (Str__eq(entity, TL_IS_1994)) { if (A) *A = 1100; return TRUE; }
				if (Str__eq(entity, TL_IS_1995)) { if (A) *A = 47; return TRUE; }
				if (Str__eq(entity, TL_IS_1996)) { if (A) *A = 10692; return TRUE; }
				if (Str__eq(entity, TL_IS_1997)) { if (A) *A = 9023; return TRUE; }
				if (Str__eq(entity, TL_IS_1998)) { if (A) *A = 120164; return TRUE; }
				if (Str__eq(entity, TL_IS_1999)) { if (A) *A = 9824; return TRUE; }
				if (Str__eq(entity, TL_IS_2000)) { if (A) *A = 9824; return TRUE; }
				if (Str__eq(entity, TL_IS_2001)) { if (A) *A = 8741; return TRUE; }
				if (Str__eq(entity, TL_IS_2002)) { if (A) *A = 8851; return TRUE; }
				if (Str__eq(entity, TL_IS_2003)) { if (A) *A = 8851; if (B) *B = 65024; return TRUE; }
				if (Str__eq(entity, TL_IS_2004)) { if (A) *A = 8852; return TRUE; }
				if (Str__eq(entity, TL_IS_2005)) { if (A) *A = 8852; if (B) *B = 65024; return TRUE; }
				if (Str__eq(entity, TL_IS_2006)) { if (A) *A = 8847; return TRUE; }
				if (Str__eq(entity, TL_IS_2007)) { if (A) *A = 8849; return TRUE; }
				if (Str__eq(entity, TL_IS_2008)) { if (A) *A = 8847; return TRUE; }
				if (Str__eq(entity, TL_IS_2009)) { if (A) *A = 8849; return TRUE; }
				if (Str__eq(entity, TL_IS_2010)) { if (A) *A = 8848; return TRUE; }
				if (Str__eq(entity, TL_IS_2011)) { if (A) *A = 8850; return TRUE; }
				if (Str__eq(entity, TL_IS_2012)) { if (A) *A = 8848; return TRUE; }
				if (Str__eq(entity, TL_IS_2013)) { if (A) *A = 8850; return TRUE; }
				if (Str__eq(entity, TL_IS_2014)) { if (A) *A = 9633; return TRUE; }
				if (Str__eq(entity, TL_IS_2015)) { if (A) *A = 9633; return TRUE; }
				if (Str__eq(entity, TL_IS_2016)) { if (A) *A = 9642; return TRUE; }
				if (Str__eq(entity, TL_IS_2017)) { if (A) *A = 9642; return TRUE; }
				if (Str__eq(entity, TL_IS_2018)) { if (A) *A = 8594; return TRUE; }
				if (Str__eq(entity, TL_IS_2019)) { if (A) *A = 120008; return TRUE; }
				if (Str__eq(entity, TL_IS_2020)) { if (A) *A = 8726; return TRUE; }
				if (Str__eq(entity, TL_IS_2021)) { if (A) *A = 8995; return TRUE; }
				if (Str__eq(entity, TL_IS_2022)) { if (A) *A = 8902; return TRUE; }
				if (Str__eq(entity, TL_IS_2023)) { if (A) *A = 9734; return TRUE; }
				if (Str__eq(entity, TL_IS_2024)) { if (A) *A = 9733; return TRUE; }
				if (Str__eq(entity, TL_IS_2025)) { if (A) *A = 1013; return TRUE; }
				if (Str__eq(entity, TL_IS_2026)) { if (A) *A = 981; return TRUE; }
				if (Str__eq(entity, TL_IS_2027)) { if (A) *A = 175; return TRUE; }
				if (Str__eq(entity, TL_IS_2028)) { if (A) *A = 8834; return TRUE; }
				if (Str__eq(entity, TL_IS_2029)) { if (A) *A = 10949; return TRUE; }
				if (Str__eq(entity, TL_IS_2030)) { if (A) *A = 10941; return TRUE; }
				if (Str__eq(entity, TL_IS_2031)) { if (A) *A = 8838; return TRUE; }
				if (Str__eq(entity, TL_IS_2032)) { if (A) *A = 10947; return TRUE; }
				if (Str__eq(entity, TL_IS_2033)) { if (A) *A = 10945; return TRUE; }
				if (Str__eq(entity, TL_IS_2034)) { if (A) *A = 10955; return TRUE; }
				if (Str__eq(entity, TL_IS_2035)) { if (A) *A = 8842; return TRUE; }
				if (Str__eq(entity, TL_IS_2036)) { if (A) *A = 10943; return TRUE; }
				if (Str__eq(entity, TL_IS_2037)) { if (A) *A = 10617; return TRUE; }
				if (Str__eq(entity, TL_IS_2038)) { if (A) *A = 8834; return TRUE; }
				if (Str__eq(entity, TL_IS_2039)) { if (A) *A = 8838; return TRUE; }
				if (Str__eq(entity, TL_IS_2040)) { if (A) *A = 10949; return TRUE; }
				if (Str__eq(entity, TL_IS_2041)) { if (A) *A = 8842; return TRUE; }
				if (Str__eq(entity, TL_IS_2042)) { if (A) *A = 10955; return TRUE; }
				if (Str__eq(entity, TL_IS_2043)) { if (A) *A = 10951; return TRUE; }
				if (Str__eq(entity, TL_IS_2044)) { if (A) *A = 10965; return TRUE; }
				if (Str__eq(entity, TL_IS_2045)) { if (A) *A = 10963; return TRUE; }
				if (Str__eq(entity, TL_IS_2046)) { if (A) *A = 8827; return TRUE; }
				if (Str__eq(entity, TL_IS_2047)) { if (A) *A = 10936; return TRUE; }
				if (Str__eq(entity, TL_IS_2048)) { if (A) *A = 8829; return TRUE; }
				if (Str__eq(entity, TL_IS_2049)) { if (A) *A = 10928; return TRUE; }
				if (Str__eq(entity, TL_IS_2050)) { if (A) *A = 10938; return TRUE; }
				if (Str__eq(entity, TL_IS_2051)) { if (A) *A = 10934; return TRUE; }
				if (Str__eq(entity, TL_IS_2052)) { if (A) *A = 8937; return TRUE; }
				if (Str__eq(entity, TL_IS_2053)) { if (A) *A = 8831; return TRUE; }
				if (Str__eq(entity, TL_IS_2054)) { if (A) *A = 8721; return TRUE; }
				if (Str__eq(entity, TL_IS_2055)) { if (A) *A = 9834; return TRUE; }
				if (Str__eq(entity, TL_IS_2056)) { if (A) *A = 185; return TRUE; }
				if (Str__eq(entity, TL_IS_2057)) { if (A) *A = 185; return TRUE; }
				if (Str__eq(entity, TL_IS_2058)) { if (A) *A = 178; return TRUE; }
				if (Str__eq(entity, TL_IS_2059)) { if (A) *A = 178; return TRUE; }
				if (Str__eq(entity, TL_IS_2060)) { if (A) *A = 179; return TRUE; }
				if (Str__eq(entity, TL_IS_2061)) { if (A) *A = 179; return TRUE; }
				if (Str__eq(entity, TL_IS_2062)) { if (A) *A = 8835; return TRUE; }
				if (Str__eq(entity, TL_IS_2063)) { if (A) *A = 10950; return TRUE; }
				if (Str__eq(entity, TL_IS_2064)) { if (A) *A = 10942; return TRUE; }
				if (Str__eq(entity, TL_IS_2065)) { if (A) *A = 10968; return TRUE; }
				if (Str__eq(entity, TL_IS_2066)) { if (A) *A = 8839; return TRUE; }
				if (Str__eq(entity, TL_IS_2067)) { if (A) *A = 10948; return TRUE; }
				if (Str__eq(entity, TL_IS_2068)) { if (A) *A = 10185; return TRUE; }
				if (Str__eq(entity, TL_IS_2069)) { if (A) *A = 10967; return TRUE; }
				if (Str__eq(entity, TL_IS_2070)) { if (A) *A = 10619; return TRUE; }
				if (Str__eq(entity, TL_IS_2071)) { if (A) *A = 10946; return TRUE; }
				if (Str__eq(entity, TL_IS_2072)) { if (A) *A = 10956; return TRUE; }
				if (Str__eq(entity, TL_IS_2073)) { if (A) *A = 8843; return TRUE; }
				if (Str__eq(entity, TL_IS_2074)) { if (A) *A = 10944; return TRUE; }
				if (Str__eq(entity, TL_IS_2075)) { if (A) *A = 8835; return TRUE; }
				if (Str__eq(entity, TL_IS_2076)) { if (A) *A = 8839; return TRUE; }
				if (Str__eq(entity, TL_IS_2077)) { if (A) *A = 10950; return TRUE; }
				if (Str__eq(entity, TL_IS_2078)) { if (A) *A = 8843; return TRUE; }
				if (Str__eq(entity, TL_IS_2079)) { if (A) *A = 10956; return TRUE; }
				if (Str__eq(entity, TL_IS_2080)) { if (A) *A = 10952; return TRUE; }
				if (Str__eq(entity, TL_IS_2081)) { if (A) *A = 10964; return TRUE; }
				if (Str__eq(entity, TL_IS_2082)) { if (A) *A = 10966; return TRUE; }
				if (Str__eq(entity, TL_IS_2083)) { if (A) *A = 8665; return TRUE; }
				if (Str__eq(entity, TL_IS_2084)) { if (A) *A = 10534; return TRUE; }
				if (Str__eq(entity, TL_IS_2085)) { if (A) *A = 8601; return TRUE; }
				if (Str__eq(entity, TL_IS_2086)) { if (A) *A = 8601; return TRUE; }
				if (Str__eq(entity, TL_IS_2087)) { if (A) *A = 10538; return TRUE; }
				if (Str__eq(entity, TL_IS_2088)) { if (A) *A = 223; return TRUE; }
				if (Str__eq(entity, TL_IS_2089)) { if (A) *A = 223; return TRUE; }
				break;
			case 't':
				if (Str__eq(entity, TL_IS_2090)) { if (A) *A = 8982; return TRUE; }
				if (Str__eq(entity, TL_IS_2091)) { if (A) *A = 964; return TRUE; }
				if (Str__eq(entity, TL_IS_2092)) { if (A) *A = 9140; return TRUE; }
				if (Str__eq(entity, TL_IS_2093)) { if (A) *A = 357; return TRUE; }
				if (Str__eq(entity, TL_IS_2094)) { if (A) *A = 355; return TRUE; }
				if (Str__eq(entity, TL_IS_2095)) { if (A) *A = 1090; return TRUE; }
				if (Str__eq(entity, TL_IS_2096)) { if (A) *A = 8411; return TRUE; }
				if (Str__eq(entity, TL_IS_2097)) { if (A) *A = 8981; return TRUE; }
				if (Str__eq(entity, TL_IS_2098)) { if (A) *A = 120113; return TRUE; }
				if (Str__eq(entity, TL_IS_2099)) { if (A) *A = 8756; return TRUE; }
				if (Str__eq(entity, TL_IS_2100)) { if (A) *A = 8756; return TRUE; }
				if (Str__eq(entity, TL_IS_2101)) { if (A) *A = 952; return TRUE; }
				if (Str__eq(entity, TL_IS_2102)) { if (A) *A = 977; return TRUE; }
				if (Str__eq(entity, TL_IS_2103)) { if (A) *A = 977; return TRUE; }
				if (Str__eq(entity, TL_IS_2104)) { if (A) *A = 8776; return TRUE; }
				if (Str__eq(entity, TL_IS_2105)) { if (A) *A = 8764; return TRUE; }
				if (Str__eq(entity, TL_IS_2106)) { if (A) *A = 8201; return TRUE; }
				if (Str__eq(entity, TL_IS_2107)) { if (A) *A = 8776; return TRUE; }
				if (Str__eq(entity, TL_IS_2108)) { if (A) *A = 8764; return TRUE; }
				if (Str__eq(entity, TL_IS_2109)) { if (A) *A = 254; return TRUE; }
				if (Str__eq(entity, TL_IS_2110)) { if (A) *A = 254; return TRUE; }
				if (Str__eq(entity, TL_IS_2111)) { if (A) *A = 732; return TRUE; }
				if (Str__eq(entity, TL_IS_2112)) { if (A) *A = 215; return TRUE; }
				if (Str__eq(entity, TL_IS_2113)) { if (A) *A = 215; return TRUE; }
				if (Str__eq(entity, TL_IS_2114)) { if (A) *A = 8864; return TRUE; }
				if (Str__eq(entity, TL_IS_2115)) { if (A) *A = 10801; return TRUE; }
				if (Str__eq(entity, TL_IS_2116)) { if (A) *A = 10800; return TRUE; }
				if (Str__eq(entity, TL_IS_2117)) { if (A) *A = 8749; return TRUE; }
				if (Str__eq(entity, TL_IS_2118)) { if (A) *A = 10536; return TRUE; }
				if (Str__eq(entity, TL_IS_2119)) { if (A) *A = 8868; return TRUE; }
				if (Str__eq(entity, TL_IS_2120)) { if (A) *A = 9014; return TRUE; }
				if (Str__eq(entity, TL_IS_2121)) { if (A) *A = 10993; return TRUE; }
				if (Str__eq(entity, TL_IS_2122)) { if (A) *A = 120165; return TRUE; }
				if (Str__eq(entity, TL_IS_2123)) { if (A) *A = 10970; return TRUE; }
				if (Str__eq(entity, TL_IS_2124)) { if (A) *A = 10537; return TRUE; }
				if (Str__eq(entity, TL_IS_2125)) { if (A) *A = 8244; return TRUE; }
				if (Str__eq(entity, TL_IS_2126)) { if (A) *A = 8482; return TRUE; }
				if (Str__eq(entity, TL_IS_2127)) { if (A) *A = 9653; return TRUE; }
				if (Str__eq(entity, TL_IS_2128)) { if (A) *A = 9663; return TRUE; }
				if (Str__eq(entity, TL_IS_2129)) { if (A) *A = 9667; return TRUE; }
				if (Str__eq(entity, TL_IS_2130)) { if (A) *A = 8884; return TRUE; }
				if (Str__eq(entity, TL_IS_2131)) { if (A) *A = 8796; return TRUE; }
				if (Str__eq(entity, TL_IS_2132)) { if (A) *A = 9657; return TRUE; }
				if (Str__eq(entity, TL_IS_2133)) { if (A) *A = 8885; return TRUE; }
				if (Str__eq(entity, TL_IS_2134)) { if (A) *A = 9708; return TRUE; }
				if (Str__eq(entity, TL_IS_2135)) { if (A) *A = 8796; return TRUE; }
				if (Str__eq(entity, TL_IS_2136)) { if (A) *A = 10810; return TRUE; }
				if (Str__eq(entity, TL_IS_2137)) { if (A) *A = 10809; return TRUE; }
				if (Str__eq(entity, TL_IS_2138)) { if (A) *A = 10701; return TRUE; }
				if (Str__eq(entity, TL_IS_2139)) { if (A) *A = 10811; return TRUE; }
				if (Str__eq(entity, TL_IS_2140)) { if (A) *A = 9186; return TRUE; }
				if (Str__eq(entity, TL_IS_2141)) { if (A) *A = 120009; return TRUE; }
				if (Str__eq(entity, TL_IS_2142)) { if (A) *A = 1094; return TRUE; }
				if (Str__eq(entity, TL_IS_2143)) { if (A) *A = 1115; return TRUE; }
				if (Str__eq(entity, TL_IS_2144)) { if (A) *A = 359; return TRUE; }
				if (Str__eq(entity, TL_IS_2145)) { if (A) *A = 8812; return TRUE; }
				if (Str__eq(entity, TL_IS_2146)) { if (A) *A = 8606; return TRUE; }
				if (Str__eq(entity, TL_IS_2147)) { if (A) *A = 8608; return TRUE; }
				break;
			case 'u':
				if (Str__eq(entity, TL_IS_2148)) { if (A) *A = 8657; return TRUE; }
				if (Str__eq(entity, TL_IS_2149)) { if (A) *A = 10595; return TRUE; }
				if (Str__eq(entity, TL_IS_2150)) { if (A) *A = 250; return TRUE; }
				if (Str__eq(entity, TL_IS_2151)) { if (A) *A = 250; return TRUE; }
				if (Str__eq(entity, TL_IS_2152)) { if (A) *A = 8593; return TRUE; }
				if (Str__eq(entity, TL_IS_2153)) { if (A) *A = 1118; return TRUE; }
				if (Str__eq(entity, TL_IS_2154)) { if (A) *A = 365; return TRUE; }
				if (Str__eq(entity, TL_IS_2155)) { if (A) *A = 251; return TRUE; }
				if (Str__eq(entity, TL_IS_2156)) { if (A) *A = 251; return TRUE; }
				if (Str__eq(entity, TL_IS_2157)) { if (A) *A = 1091; return TRUE; }
				if (Str__eq(entity, TL_IS_2158)) { if (A) *A = 8645; return TRUE; }
				if (Str__eq(entity, TL_IS_2159)) { if (A) *A = 369; return TRUE; }
				if (Str__eq(entity, TL_IS_2160)) { if (A) *A = 10606; return TRUE; }
				if (Str__eq(entity, TL_IS_2161)) { if (A) *A = 10622; return TRUE; }
				if (Str__eq(entity, TL_IS_2162)) { if (A) *A = 120114; return TRUE; }
				if (Str__eq(entity, TL_IS_2163)) { if (A) *A = 249; return TRUE; }
				if (Str__eq(entity, TL_IS_2164)) { if (A) *A = 249; return TRUE; }
				if (Str__eq(entity, TL_IS_2165)) { if (A) *A = 8639; return TRUE; }
				if (Str__eq(entity, TL_IS_2166)) { if (A) *A = 8638; return TRUE; }
				if (Str__eq(entity, TL_IS_2167)) { if (A) *A = 9600; return TRUE; }
				if (Str__eq(entity, TL_IS_2168)) { if (A) *A = 8988; return TRUE; }
				if (Str__eq(entity, TL_IS_2169)) { if (A) *A = 8988; return TRUE; }
				if (Str__eq(entity, TL_IS_2170)) { if (A) *A = 8975; return TRUE; }
				if (Str__eq(entity, TL_IS_2171)) { if (A) *A = 9720; return TRUE; }
				if (Str__eq(entity, TL_IS_2172)) { if (A) *A = 363; return TRUE; }
				if (Str__eq(entity, TL_IS_2173)) { if (A) *A = 168; return TRUE; }
				if (Str__eq(entity, TL_IS_2174)) { if (A) *A = 168; return TRUE; }
				if (Str__eq(entity, TL_IS_2175)) { if (A) *A = 371; return TRUE; }
				if (Str__eq(entity, TL_IS_2176)) { if (A) *A = 120166; return TRUE; }
				if (Str__eq(entity, TL_IS_2177)) { if (A) *A = 8593; return TRUE; }
				if (Str__eq(entity, TL_IS_2178)) { if (A) *A = 8597; return TRUE; }
				if (Str__eq(entity, TL_IS_2179)) { if (A) *A = 8639; return TRUE; }
				if (Str__eq(entity, TL_IS_2180)) { if (A) *A = 8638; return TRUE; }
				if (Str__eq(entity, TL_IS_2181)) { if (A) *A = 8846; return TRUE; }
				if (Str__eq(entity, TL_IS_2182)) { if (A) *A = 965; return TRUE; }
				if (Str__eq(entity, TL_IS_2183)) { if (A) *A = 978; return TRUE; }
				if (Str__eq(entity, TL_IS_2184)) { if (A) *A = 965; return TRUE; }
				if (Str__eq(entity, TL_IS_2185)) { if (A) *A = 8648; return TRUE; }
				if (Str__eq(entity, TL_IS_2186)) { if (A) *A = 8989; return TRUE; }
				if (Str__eq(entity, TL_IS_2187)) { if (A) *A = 8989; return TRUE; }
				if (Str__eq(entity, TL_IS_2188)) { if (A) *A = 8974; return TRUE; }
				if (Str__eq(entity, TL_IS_2189)) { if (A) *A = 367; return TRUE; }
				if (Str__eq(entity, TL_IS_2190)) { if (A) *A = 9721; return TRUE; }
				if (Str__eq(entity, TL_IS_2191)) { if (A) *A = 120010; return TRUE; }
				if (Str__eq(entity, TL_IS_2192)) { if (A) *A = 8944; return TRUE; }
				if (Str__eq(entity, TL_IS_2193)) { if (A) *A = 361; return TRUE; }
				if (Str__eq(entity, TL_IS_2194)) { if (A) *A = 9653; return TRUE; }
				if (Str__eq(entity, TL_IS_2195)) { if (A) *A = 9652; return TRUE; }
				if (Str__eq(entity, TL_IS_2196)) { if (A) *A = 8648; return TRUE; }
				if (Str__eq(entity, TL_IS_2197)) { if (A) *A = 252; return TRUE; }
				if (Str__eq(entity, TL_IS_2198)) { if (A) *A = 252; return TRUE; }
				if (Str__eq(entity, TL_IS_2199)) { if (A) *A = 10663; return TRUE; }
				break;
			case 'v':
				if (Str__eq(entity, TL_IS_2200)) { if (A) *A = 8661; return TRUE; }
				if (Str__eq(entity, TL_IS_2201)) { if (A) *A = 10984; return TRUE; }
				if (Str__eq(entity, TL_IS_2202)) { if (A) *A = 10985; return TRUE; }
				if (Str__eq(entity, TL_IS_2203)) { if (A) *A = 8872; return TRUE; }
				if (Str__eq(entity, TL_IS_2204)) { if (A) *A = 10652; return TRUE; }
				if (Str__eq(entity, TL_IS_2205)) { if (A) *A = 1013; return TRUE; }
				if (Str__eq(entity, TL_IS_2206)) { if (A) *A = 1008; return TRUE; }
				if (Str__eq(entity, TL_IS_2207)) { if (A) *A = 8709; return TRUE; }
				if (Str__eq(entity, TL_IS_2208)) { if (A) *A = 981; return TRUE; }
				if (Str__eq(entity, TL_IS_2209)) { if (A) *A = 982; return TRUE; }
				if (Str__eq(entity, TL_IS_2210)) { if (A) *A = 8733; return TRUE; }
				if (Str__eq(entity, TL_IS_2211)) { if (A) *A = 8597; return TRUE; }
				if (Str__eq(entity, TL_IS_2212)) { if (A) *A = 1009; return TRUE; }
				if (Str__eq(entity, TL_IS_2213)) { if (A) *A = 962; return TRUE; }
				if (Str__eq(entity, TL_IS_2214)) { if (A) *A = 8842; if (B) *B = 65024; return TRUE; }
				if (Str__eq(entity, TL_IS_2215)) { if (A) *A = 10955; if (B) *B = 65024; return TRUE; }
				if (Str__eq(entity, TL_IS_2216)) { if (A) *A = 8843; if (B) *B = 65024; return TRUE; }
				if (Str__eq(entity, TL_IS_2217)) { if (A) *A = 10956; if (B) *B = 65024; return TRUE; }
				if (Str__eq(entity, TL_IS_2218)) { if (A) *A = 977; return TRUE; }
				if (Str__eq(entity, TL_IS_2219)) { if (A) *A = 8882; return TRUE; }
				if (Str__eq(entity, TL_IS_2220)) { if (A) *A = 8883; return TRUE; }
				if (Str__eq(entity, TL_IS_2221)) { if (A) *A = 1074; return TRUE; }
				if (Str__eq(entity, TL_IS_2222)) { if (A) *A = 8866; return TRUE; }
				if (Str__eq(entity, TL_IS_2223)) { if (A) *A = 8744; return TRUE; }
				if (Str__eq(entity, TL_IS_2224)) { if (A) *A = 8891; return TRUE; }
				if (Str__eq(entity, TL_IS_2225)) { if (A) *A = 8794; return TRUE; }
				if (Str__eq(entity, TL_IS_2226)) { if (A) *A = 8942; return TRUE; }
				if (Str__eq(entity, TL_IS_2227)) { if (A) *A = 124; return TRUE; }
				if (Str__eq(entity, TL_IS_2228)) { if (A) *A = 124; return TRUE; }
				if (Str__eq(entity, TL_IS_2229)) { if (A) *A = 120115; return TRUE; }
				if (Str__eq(entity, TL_IS_2230)) { if (A) *A = 8882; return TRUE; }
				if (Str__eq(entity, TL_IS_2231)) { if (A) *A = 8834; if (B) *B = 8402; return TRUE; }
				if (Str__eq(entity, TL_IS_2232)) { if (A) *A = 8835; if (B) *B = 8402; return TRUE; }
				if (Str__eq(entity, TL_IS_2233)) { if (A) *A = 120167; return TRUE; }
				if (Str__eq(entity, TL_IS_2234)) { if (A) *A = 8733; return TRUE; }
				if (Str__eq(entity, TL_IS_2235)) { if (A) *A = 8883; return TRUE; }
				if (Str__eq(entity, TL_IS_2236)) { if (A) *A = 120011; return TRUE; }
				if (Str__eq(entity, TL_IS_2237)) { if (A) *A = 10955; if (B) *B = 65024; return TRUE; }
				if (Str__eq(entity, TL_IS_2238)) { if (A) *A = 8842; if (B) *B = 65024; return TRUE; }
				if (Str__eq(entity, TL_IS_2239)) { if (A) *A = 10956; if (B) *B = 65024; return TRUE; }
				if (Str__eq(entity, TL_IS_2240)) { if (A) *A = 8843; if (B) *B = 65024; return TRUE; }
				if (Str__eq(entity, TL_IS_2241)) { if (A) *A = 10650; return TRUE; }
				break;
			case 'w':
				if (Str__eq(entity, TL_IS_2242)) { if (A) *A = 373; return TRUE; }
				if (Str__eq(entity, TL_IS_2243)) { if (A) *A = 10847; return TRUE; }
				if (Str__eq(entity, TL_IS_2244)) { if (A) *A = 8743; return TRUE; }
				if (Str__eq(entity, TL_IS_2245)) { if (A) *A = 8793; return TRUE; }
				if (Str__eq(entity, TL_IS_2246)) { if (A) *A = 8472; return TRUE; }
				if (Str__eq(entity, TL_IS_2247)) { if (A) *A = 120116; return TRUE; }
				if (Str__eq(entity, TL_IS_2248)) { if (A) *A = 120168; return TRUE; }
				if (Str__eq(entity, TL_IS_2249)) { if (A) *A = 8472; return TRUE; }
				if (Str__eq(entity, TL_IS_2250)) { if (A) *A = 8768; return TRUE; }
				if (Str__eq(entity, TL_IS_2251)) { if (A) *A = 8768; return TRUE; }
				if (Str__eq(entity, TL_IS_2252)) { if (A) *A = 120012; return TRUE; }
				break;
			case 'x':
				if (Str__eq(entity, TL_IS_2253)) { if (A) *A = 8898; return TRUE; }
				if (Str__eq(entity, TL_IS_2254)) { if (A) *A = 9711; return TRUE; }
				if (Str__eq(entity, TL_IS_2255)) { if (A) *A = 8899; return TRUE; }
				if (Str__eq(entity, TL_IS_2256)) { if (A) *A = 9661; return TRUE; }
				if (Str__eq(entity, TL_IS_2257)) { if (A) *A = 120117; return TRUE; }
				if (Str__eq(entity, TL_IS_2258)) { if (A) *A = 10234; return TRUE; }
				if (Str__eq(entity, TL_IS_2259)) { if (A) *A = 10231; return TRUE; }
				if (Str__eq(entity, TL_IS_2260)) { if (A) *A = 958; return TRUE; }
				if (Str__eq(entity, TL_IS_2261)) { if (A) *A = 10232; return TRUE; }
				if (Str__eq(entity, TL_IS_2262)) { if (A) *A = 10229; return TRUE; }
				if (Str__eq(entity, TL_IS_2263)) { if (A) *A = 10236; return TRUE; }
				if (Str__eq(entity, TL_IS_2264)) { if (A) *A = 8955; return TRUE; }
				if (Str__eq(entity, TL_IS_2265)) { if (A) *A = 10752; return TRUE; }
				if (Str__eq(entity, TL_IS_2266)) { if (A) *A = 120169; return TRUE; }
				if (Str__eq(entity, TL_IS_2267)) { if (A) *A = 10753; return TRUE; }
				if (Str__eq(entity, TL_IS_2268)) { if (A) *A = 10754; return TRUE; }
				if (Str__eq(entity, TL_IS_2269)) { if (A) *A = 10233; return TRUE; }
				if (Str__eq(entity, TL_IS_2270)) { if (A) *A = 10230; return TRUE; }
				if (Str__eq(entity, TL_IS_2271)) { if (A) *A = 120013; return TRUE; }
				if (Str__eq(entity, TL_IS_2272)) { if (A) *A = 10758; return TRUE; }
				if (Str__eq(entity, TL_IS_2273)) { if (A) *A = 10756; return TRUE; }
				if (Str__eq(entity, TL_IS_2274)) { if (A) *A = 9651; return TRUE; }
				if (Str__eq(entity, TL_IS_2275)) { if (A) *A = 8897; return TRUE; }
				if (Str__eq(entity, TL_IS_2276)) { if (A) *A = 8896; return TRUE; }
				break;
			case 'y':
				if (Str__eq(entity, TL_IS_2277)) { if (A) *A = 253; return TRUE; }
				if (Str__eq(entity, TL_IS_2278)) { if (A) *A = 253; return TRUE; }
				if (Str__eq(entity, TL_IS_2279)) { if (A) *A = 1103; return TRUE; }
				if (Str__eq(entity, TL_IS_2280)) { if (A) *A = 375; return TRUE; }
				if (Str__eq(entity, TL_IS_2281)) { if (A) *A = 1099; return TRUE; }
				if (Str__eq(entity, TL_IS_2282)) { if (A) *A = 165; return TRUE; }
				if (Str__eq(entity, TL_IS_2283)) { if (A) *A = 165; return TRUE; }
				if (Str__eq(entity, TL_IS_2284)) { if (A) *A = 120118; return TRUE; }
				if (Str__eq(entity, TL_IS_2285)) { if (A) *A = 1111; return TRUE; }
				if (Str__eq(entity, TL_IS_2286)) { if (A) *A = 120170; return TRUE; }
				if (Str__eq(entity, TL_IS_2287)) { if (A) *A = 120014; return TRUE; }
				if (Str__eq(entity, TL_IS_2288)) { if (A) *A = 1102; return TRUE; }
				if (Str__eq(entity, TL_IS_2289)) { if (A) *A = 255; return TRUE; }
				if (Str__eq(entity, TL_IS_2290)) { if (A) *A = 255; return TRUE; }
				break;
			case 'z':
				if (Str__eq(entity, TL_IS_2291)) { if (A) *A = 378; return TRUE; }
				if (Str__eq(entity, TL_IS_2292)) { if (A) *A = 382; return TRUE; }
				if (Str__eq(entity, TL_IS_2293)) { if (A) *A = 1079; return TRUE; }
				if (Str__eq(entity, TL_IS_2294)) { if (A) *A = 380; return TRUE; }
				if (Str__eq(entity, TL_IS_2295)) { if (A) *A = 8488; return TRUE; }
				if (Str__eq(entity, TL_IS_2296)) { if (A) *A = 950; return TRUE; }
				if (Str__eq(entity, TL_IS_2297)) { if (A) *A = 120119; return TRUE; }
				if (Str__eq(entity, TL_IS_2298)) { if (A) *A = 1078; return TRUE; }
				if (Str__eq(entity, TL_IS_2299)) { if (A) *A = 8669; return TRUE; }
				if (Str__eq(entity, TL_IS_2300)) { if (A) *A = 120171; return TRUE; }
				if (Str__eq(entity, TL_IS_2301)) { if (A) *A = 120015; return TRUE; }
				if (Str__eq(entity, TL_IS_2302)) { if (A) *A = 8205; return TRUE; }
				if (Str__eq(entity, TL_IS_2303)) { if (A) *A = 8204; return TRUE; }
				break;
		}
		return FALSE;
	}
}

#line 56 "inweb/foundation-module/Chapter 5/Markdown.w"
int tracing_Markdown_parser = FALSE;
void Markdown__set_tracing(int state) {
	tracing_Markdown_parser = state;
}

#line 99 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__parse(text_stream *text) {
	return Markdown__parse_general(NULL, text, NULL, TRUE, TRUE, NULL);
}

#line 103 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__parse_using(text_stream *text, md_links_dictionary *dict) {
	return Markdown__parse_general(NULL, text, dict, TRUE, TRUE, NULL);
}

#line 107 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__parse_block_structure(text_stream *text) {
	return Markdown__parse_general(NULL, text, NULL, TRUE, FALSE, NULL);
}

#line 111 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__parse_block_structure_using(text_stream *text,
	md_links_dictionary *dict) {
	return Markdown__parse_general(NULL, text, dict, TRUE, FALSE, NULL);
}

#line 116 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__parse_inline(text_stream *text) {
	return Markdown__parse_general(NULL, text, NULL, FALSE, TRUE, NULL);
}

#line 120 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__parse_inline_using(text_stream *text, md_links_dictionary *dict) {
	return Markdown__parse_general(NULL, text, dict, FALSE, TRUE, NULL);
}

#line 124 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__parse_all_blocks_inline(markdown_item *tree, text_stream *text) {
	return Markdown__parse_general(tree, text, NULL, FALSE, TRUE, NULL);
}

#line 128 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__parse_all_blocks_inline_using(markdown_item *tree,
	text_stream *text, md_links_dictionary *dict) {
	return Markdown__parse_general(tree, text, dict, FALSE, TRUE, NULL);
}

#line 133 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__parse_extended(text_stream *text, markdown_variation *variation) {
	return Markdown__parse_general(NULL, text, NULL, TRUE, TRUE, variation);
}

#line 137 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__parse_using_extended(text_stream *text, md_links_dictionary *dict,
	markdown_variation *variation) {
	return Markdown__parse_general(NULL, text, dict, TRUE, TRUE, variation);
}

#line 142 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__parse_block_structure_extended(text_stream *text,
	markdown_variation *variation) {
	return Markdown__parse_general(NULL, text, NULL, TRUE, FALSE, variation);
}

#line 147 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__parse_block_structure_using_extended(text_stream *text,
	md_links_dictionary *dict, markdown_variation *variation) {
	return Markdown__parse_general(NULL, text, dict, TRUE, FALSE, variation);
}

#line 152 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__parse_inline_extended(text_stream *text,
	markdown_variation *variation) {
	return Markdown__parse_general(NULL, text, NULL, FALSE, TRUE, variation);
}

#line 157 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__parse_inline_using_extended(text_stream *text,
	md_links_dictionary *dict, markdown_variation *variation) {
	return Markdown__parse_general(NULL, text, dict, FALSE, TRUE, variation);
}

#line 162 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__parse_all_blocks_inline_extended(markdown_item *tree,
	text_stream *text, markdown_variation *variation) {
	return Markdown__parse_general(tree, text, NULL, FALSE, TRUE, variation);
}

#line 167 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__parse_all_blocks_inline_using_extended(markdown_item *tree,
	text_stream *text, md_links_dictionary *dict, markdown_variation *variation) {
	return Markdown__parse_general(tree, text, dict, FALSE, TRUE, variation);
}

#line 176 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__parse_general(markdown_item *tree, text_stream *text,
	md_links_dictionary *dict, int phase_I, int phase_II, markdown_variation *variation) {
	if (variation == NULL) variation = MarkdownVariations__CommonMark();
	if (tracing_Markdown_parser) PRINT("Syntax variation: %S\n", variation->name);
	int tree_supplied = TRUE;
	if (tree == NULL) { tree_supplied = FALSE; tree = Markdown__new_item(DOCUMENT_MIT); }
	if (phase_I) {
		if (tracing_Markdown_parser) PRINT("Markdown parse, phase I\n");
		if (dict == NULL) dict = Markdown__new_links_dictionary();
		md_doc_state *state = MDBlockParser__initialise(variation, tree, dict);
		
{
#line 223 "inweb/foundation-module/Chapter 5/Markdown.w"
	TEMPORARY_TEXT(line)
	LOOP_THROUGH_TEXT(pos, text) {
		inchar32_t c = Str__get(pos);
		if (c == '\n') {
			MDBlockParser__add_to_document(state, line);
			Str__clear(line);
		} else {
			PUT_TO(line, c);
		}
	}
	if (Str__len(line) > 0) MDBlockParser__add_to_document(state, line);
	MDBlockParser__close_block(state, tree);
	if (tracing_Markdown_parser) PRINT("======\nGathering lists\n");
	MDBlockParser__gather_lists(state, tree);
	MDBlockParser__propagate_white_space_follows(state, tree);
	if (MarkdownVariations__supports(state->variation, TASK_LIST_ITEMS_MARKDOWNFEATURE))
		MDBlockParser__task_list_items(state, tree);
	MarkdownVariations__intervene_after_Phase_I(variation, tree, dict);

}
#line 186 "inweb/foundation-module/Chapter 5/Markdown.w"
;
		if (tracing_Markdown_parser) {
			PRINT("Tree at end of phase I:\n");
			Markdown__debug_subtree(STDOUT, tree);
			PRINT("======\nPhase II\n");
		}
	} else {
		if (text != NULL) {
			tree->down = Markdown__new_item(PARAGRAPH_MIT);
			tree->down->stashed = Str__duplicate(text);
		}
	}
	if (phase_II) {
		if (tracing_Markdown_parser) PRINT("Markdown parse, phase II\n");
		
{
#line 246 "inweb/foundation-module/Chapter 5/Markdown.w"
	MDInlineParser__inline_recursion(variation, dict, tree);
	MarkdownVariations__intervene_after_Phase_II(variation, tree, dict);

}
#line 200 "inweb/foundation-module/Chapter 5/Markdown.w"
;
		if (tracing_Markdown_parser) {
			PRINT("======\nTree at end of phase II:\n");
			Markdown__debug_subtree(STDOUT, tree);
		}
	}
	if (tracing_Markdown_parser) PRINT("======\n");
	if (tree_supplied) return tree; 
	if ((phase_I == FALSE) && (phase_II == TRUE))
		return tree->down->down;    
	return tree;                    
}

#line 252 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__render(OUTPUT_STREAM, markdown_item *tree) {
	MDRenderer__render_extended(OUT, NULL, tree, MarkdownVariations__CommonMark(), 0);
}

#line 256 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__render_extended(OUTPUT_STREAM, markdown_item *tree,
	markdown_variation *variation) {
	MDRenderer__render_extended(OUT, NULL, tree, variation, 0);
}

#line 261 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__render_bodied_extended(OUTPUT_STREAM, markdown_item *tree,
	markdown_variation *variation) {
	MDRenderer__render_extended(OUT, NULL, tree, variation, EXAMPLE_BODIES_MDRMODE);
}

#line 351 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_type_metadata markdown_type_metadata_registry[NO_DEFINED_MIT_VALUES+1];

#line 362 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__new_item_type(int mit, text_stream *name) {
	markdown_type_metadata_registry[mit].name = Str__duplicate(name);
	markdown_type_metadata_registry[mit].is_container = FALSE;
	markdown_type_metadata_registry[mit].is_block = FALSE;
	markdown_type_metadata_registry[mit].is_inline = FALSE;
	markdown_type_metadata_registry[mit].is_plainish = FALSE;
	markdown_type_metadata_registry[mit].is_quasiplainish = FALSE;
}

#line 371 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__new_container_block_type(int mit, text_stream *name) {
	Markdown__new_item_type(mit, name);
	markdown_type_metadata_registry[mit].is_container = TRUE;
	markdown_type_metadata_registry[mit].is_block = TRUE;
}

#line 377 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__new_leaf_block_type(int mit, text_stream *name) {
	Markdown__new_item_type(mit, name);
	markdown_type_metadata_registry[mit].is_block = TRUE;
}

#line 382 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__new_inline_type(int mit, text_stream *name) {
	Markdown__new_item_type(mit, name);
	markdown_type_metadata_registry[mit].is_inline = TRUE;
}

#line 387 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__new_plainish_inline_type(int mit, text_stream *name) {
	Markdown__new_item_type(mit, name);
	markdown_type_metadata_registry[mit].is_inline = TRUE;
	markdown_type_metadata_registry[mit].is_plainish = TRUE;
	markdown_type_metadata_registry[mit].is_quasiplainish = TRUE;
}

#line 394 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__new_quasiplainish_inline_type(int mit, text_stream *name) {
	Markdown__new_item_type(mit, name);
	markdown_type_metadata_registry[mit].is_inline = TRUE;
	markdown_type_metadata_registry[mit].is_quasiplainish = TRUE;
}

#line 400 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__create_item_types(void) {
	for (int mit = 1; mit <= NO_DEFINED_MIT_VALUES; mit++)
		Markdown__new_item_type(mit, TL_IS_2304);

	Markdown__new_container_block_type(DOCUMENT_MIT, TL_IS_2305);
	Markdown__new_container_block_type(VOLUME_MIT, TL_IS_2306);
	Markdown__new_container_block_type(FILE_MIT, TL_IS_2307);

	Markdown__new_container_block_type(BLOCK_QUOTE_MIT, TL_IS_2308);
	Markdown__new_container_block_type(ALERT_MIT, TL_IS_2309);
	Markdown__new_container_block_type(UNORDERED_LIST_MIT, TL_IS_2310);
	Markdown__new_container_block_type(ORDERED_LIST_MIT, TL_IS_2311);
	Markdown__new_container_block_type(UNORDERED_LIST_ITEM_MIT, TL_IS_2312);
	Markdown__new_container_block_type(ORDERED_LIST_ITEM_MIT, TL_IS_2313);

	Markdown__new_leaf_block_type(PARAGRAPH_MIT, TL_IS_2314);
	Markdown__new_leaf_block_type(THEMATIC_MIT, TL_IS_2315);
	Markdown__new_leaf_block_type(HEADING_MIT, TL_IS_2316);
	Markdown__new_leaf_block_type(CODE_BLOCK_MIT, TL_IS_2317);
	Markdown__new_leaf_block_type(HTML_MIT, TL_IS_2318);
	Markdown__new_leaf_block_type(EMPTY_MIT, TL_IS_2319);

	Markdown__new_inline_type(MATERIAL_MIT, TL_IS_2320);

	Markdown__new_plainish_inline_type(PLAIN_MIT, TL_IS_2321);
	Markdown__new_plainish_inline_type(LINE_BREAK_MIT, TL_IS_2322);
	Markdown__new_plainish_inline_type(SOFT_BREAK_MIT, TL_IS_2323);

	Markdown__new_quasiplainish_inline_type(INLINE_HTML_MIT, TL_IS_2324);

	Markdown__new_inline_type(EMPHASIS_MIT, TL_IS_2325);
	Markdown__new_inline_type(STRONG_MIT, TL_IS_2326);
	Markdown__new_inline_type(CODE_MIT, TL_IS_2327);
	Markdown__new_inline_type(URI_AUTOLINK_MIT, TL_IS_2328);
	Markdown__new_inline_type(EMAIL_AUTOLINK_MIT, TL_IS_2329);
	Markdown__new_inline_type(LINK_MIT, TL_IS_2330);
	Markdown__new_inline_type(IMAGE_MIT, TL_IS_2331);
	Markdown__new_inline_type(LINK_DEST_MIT, TL_IS_2332);
	Markdown__new_inline_type(LINK_TITLE_MIT, TL_IS_2333);

	Markdown__new_leaf_block_type(TABLE_MIT, TL_IS_2334);
	Markdown__new_leaf_block_type(TABLE_COLUMN_MIT, TL_IS_2335);
	Markdown__new_leaf_block_type(TABLE_ROW_MIT, TL_IS_2336);
	Markdown__new_inline_type(STRIKETHROUGH_MIT, TL_IS_2337);
	Markdown__new_leaf_block_type(TICKBOX_MIT, TL_IS_2338);
	Markdown__new_inline_type(XMPP_AUTOLINK_MIT, TL_IS_2339);

	Markdown__new_inline_type(TEX_MIT, TL_IS_2340);
	Markdown__new_inline_type(DISPLAYED_TEX_MIT, TL_IS_2341);
	Markdown__new_inline_type(INWEB_LINK_MIT, TL_IS_2342);
	Markdown__new_container_block_type(FOOTNOTE_BODY_MIT, TL_IS_2343);
}

#line 453 "inweb/foundation-module/Chapter 5/Markdown.w"
text_stream *Markdown__item_type_name(int t) {
	if ((t<1) || (t>NO_DEFINED_MIT_VALUES)) return TL_IS_2344;
	return markdown_type_metadata_registry[t].name;
}

#line 458 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__item_type_container_block(int t) {
	if ((t<1) || (t>NO_DEFINED_MIT_VALUES)) return FALSE;
	return markdown_type_metadata_registry[t].is_container;
}

#line 463 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__item_type_leaf_block(int t) {
	if ((t<1) || (t>NO_DEFINED_MIT_VALUES)) return FALSE;
	return ((markdown_type_metadata_registry[t].is_container == FALSE) &&
			(markdown_type_metadata_registry[t].is_block));
}

#line 472 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__item_type_inline(int t) {
	if ((t<1) || (t>NO_DEFINED_MIT_VALUES)) return FALSE;
	return markdown_type_metadata_registry[t].is_inline;
}

#line 480 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__plainish(markdown_item *md) {
	if (md) return Markdown__item_type_plainish(md->type);
	return FALSE;
}

#line 485 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__item_type_plainish(int t) {
	if ((t<1) || (t>NO_DEFINED_MIT_VALUES)) return FALSE;
	return markdown_type_metadata_registry[t].is_plainish;
}

#line 493 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__quasi_plainish(markdown_item *md) {
	if (md) return Markdown__item_type_quasi_plainish(md->type);
	return FALSE;
}

#line 498 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__item_type_quasi_plainish(int t) {
	if ((t<1) || (t>NO_DEFINED_MIT_VALUES)) return FALSE;
	return markdown_type_metadata_registry[t].is_quasiplainish;
}

#line 538 "inweb/foundation-module/Chapter 5/Markdown.w"
int md_ids = 1;
markdown_item *Markdown__new_item(int type) {
	markdown_item *md = CREATE(markdown_item);
	md->type = type;

	md->open = NOT_APPLICABLE;
	md->copied_from = NULL;

	md->info_string = NULL;
	md->details = 0;

	md->sliced_from = NULL; md->from = 0; md->to = -1;
	md->stashed = NULL;

	md->next = NULL; md->down = NULL;
	md->whitespace_follows = FALSE;

	md->user_state = NULL_GENERAL_POINTER;

	md->cycle_count = 0;
	md->id = md_ids++;
	return md;
}

#line 566 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__deep_copy(markdown_item *md) {
	if (md == NULL) internal_error("cannot copy null node");
	if (Markdown__item_type_inline(md->type) == FALSE)
		internal_error("can only copy inline nodes");
	markdown_item *copied = Markdown__new_item(md->type);
	if (Str__len(md->sliced_from) > 0) {
		copied->sliced_from = Str__duplicate(md->sliced_from);
	}
	copied->from = md->from;
	copied->to = md->to;
	copied->stashed = md->stashed;
	copied->copied_from = md;
	for (markdown_item *c = md->down; c; c = c->next)
		Markdown__add_to(Markdown__deep_copy(c), copied);
	copied->details = md->details;
	return copied;
}

#line 587 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__add_to(markdown_item *md, markdown_item *owner) {
	md->next = NULL;
	if (owner->down == NULL) { owner->down = md; return; }
	for (markdown_item *ch = owner->down; ch; ch = ch->next)
		if (ch->next == NULL) { ch->next = md; return; }
}

#line 597 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__get_heading_level(markdown_item *md) {
	if ((md == NULL) || (md->type != HEADING_MIT)) return 0;
	return md->details;
}

#line 602 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__set_heading_level(markdown_item *md, int L) {
	if ((md == NULL) || (md->type != HEADING_MIT)) internal_error("not a heading");
	if ((L < 1) || (L > 6)) internal_error("bad heading level");
	md->details = L;
}

#line 611 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__get_column_count(markdown_item *md) {
	if ((md == NULL) || (md->type != TABLE_MIT)) return 0;
	return md->details;
}

#line 616 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__set_column_count(markdown_item *md, int L) {
	if ((md == NULL) || (md->type != TABLE_MIT)) internal_error("not a table");
	if (L < 1) internal_error("bad column count");
	md->details = L;
}

#line 625 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__get_alignment(markdown_item *md) {
	if ((md == NULL) || (md->type != TABLE_COLUMN_MIT)) return 0;
	return md->details;
}

#line 630 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__set_alignment(markdown_item *md, int L) {
	if ((md == NULL) || (md->type != TABLE_COLUMN_MIT)) internal_error("not a table col");
	if ((L < 0) || (L > 3)) internal_error("bad alignment");
	md->details = L;
}

#line 639 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__get_filtered_state(markdown_item *md) {
	if ((md == NULL) || (md->type != INLINE_HTML_MIT)) return FALSE;
	return md->details;
}

#line 644 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__set_filtered_state(markdown_item *md, int L) {
	if ((md == NULL) || (md->type != INLINE_HTML_MIT)) internal_error("not inline HTML");
	if ((L != FALSE) && (L != TRUE)) internal_error("bad filtered state");
	md->details = L;
}

#line 650 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__tag_should_be_filtered(text_stream *tag) {
	if (Str__eq_insensitive(tag, TL_IS_2345)) return TRUE;
	if (Str__eq_insensitive(tag, TL_IS_2346)) return TRUE;
	if (Str__eq_insensitive(tag, TL_IS_2347)) return TRUE;
	if (Str__eq_insensitive(tag, TL_IS_2348)) return TRUE;
	if (Str__eq_insensitive(tag, TL_IS_2349)) return TRUE;
	if (Str__eq_insensitive(tag, TL_IS_2350)) return TRUE;
	if (Str__eq_insensitive(tag, TL_IS_2351)) return TRUE;
	if (Str__eq_insensitive(tag, TL_IS_2352)) return TRUE;
	if (Str__eq_insensitive(tag, TL_IS_2353)) return TRUE;
	return FALSE;
}

#line 666 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__get_add_protocol_state(markdown_item *md) {
	if ((md == NULL) ||
		((md->type != URI_AUTOLINK_MIT) && (md->type != EMAIL_AUTOLINK_MIT) && (md->type != XMPP_AUTOLINK_MIT)))
		return FALSE;
	return md->details;
}

#line 673 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__set_add_protocol_state(markdown_item *md, int L) {
	if ((md == NULL) ||
		((md->type != URI_AUTOLINK_MIT) && (md->type != EMAIL_AUTOLINK_MIT) && (md->type != XMPP_AUTOLINK_MIT)))
		internal_error("not an autolink");
	if ((L != FALSE) && (L != TRUE)) internal_error("bad add http state");
	md->details = L;
}

#line 684 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__get_tick_state(markdown_item *md) {
	if ((md == NULL) || (md->type != TICKBOX_MIT)) return FALSE;
	return md->details;
}

#line 689 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__set_tick_state(markdown_item *md, int L) {
	if ((md == NULL) || (md->type != TICKBOX_MIT)) internal_error("not a tickbox");
	if ((L != FALSE) && (L != TRUE)) internal_error("bad tick state");
	md->details = L;
}

#line 699 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__get_backtick_count(markdown_item *md) {
	if ((md == NULL) || (md->type != CODE_MIT)) return FALSE;
	return md->details;
}

#line 704 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__set_backtick_count(markdown_item *md, int L) {
	if ((md == NULL) || (md->type != CODE_MIT)) internal_error("not a code item");
	if (L < 0) internal_error("bad backtick count");
	md->details = L;
}

#line 713 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__get_item_number(markdown_item *md) {
	if ((md == NULL) || (md->type != ORDERED_LIST_ITEM_MIT)) return 0;
	if (md->details < 0) return -(md->details+1);
	return md->details;
}

#line 719 "inweb/foundation-module/Chapter 5/Markdown.w"
inchar32_t Markdown__get_item_flavour(markdown_item *md) {
	if ((md == NULL) ||
		((md->type != ORDERED_LIST_ITEM_MIT) && (md->type != UNORDERED_LIST_ITEM_MIT)))
		return 0;
	if (md->type == ORDERED_LIST_ITEM_MIT) {
		if (md->details >= 0) return ')';
		return '.';
	}
	return (inchar32_t) md->details;
}

#line 730 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__set_item_number_and_flavour(markdown_item *md, int L, inchar32_t f) {
	if (md->type == ORDERED_LIST_ITEM_MIT) {
		if (L < 0) internal_error("bad list item number");
		if (f == ')') md->details = L;
		else md->details = -1 - L;
	}
	if (md->type == UNORDERED_LIST_ITEM_MIT) {
		if (L != 0) internal_error("inappropriate list item number");
		md->details = (int)f;
	}
	if (md->type == FOOTNOTE_BODY_MIT) {
		md->details = L;
	}
}

#line 754 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__get_alert_type(markdown_item *md) {
	if ((md == NULL) || (md->type != ALERT_MIT)) return 0;
	return md->details;
}

#line 759 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__set_alert_type(markdown_item *md, int L) {
	if ((md == NULL) || (md->type != ALERT_MIT)) internal_error("not an alert");
	if (L < 1) internal_error("bad alert");
	md->details = L;
}

#line 773 "inweb/foundation-module/Chapter 5/Markdown.w"
inchar32_t Markdown__get_unescaped(md_charpos pos, int offset) {
	inchar32_t c = Markdown__get_offset(pos, offset);
	int preceding_backslashes = 0;
	while (Markdown__get_offset(pos, offset - 1 - preceding_backslashes) == '\\')
		preceding_backslashes++;
	if (preceding_backslashes % 2 == 1) return 'a';
	return c;
}

#line 786 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__unescaped_run(md_charpos pos, inchar32_t of) {
	int count = 0;
	while (Markdown__get_unescaped(pos, count) == of) count++;
	if (Markdown__get_unescaped(pos, -1) == of) count = 0;
	return count;
}

#line 796 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__new_volume_marker(text_stream *title) {
	markdown_item *md = Markdown__new_item(VOLUME_MIT);
	md->stashed = Str__duplicate(title);
	return md;
}

#line 802 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__new_file_marker(filename *F) {
	markdown_item *md = Markdown__new_item(FILE_MIT);
	md->user_state = STORE_POINTER_filename(F);
	return md;
}

#line 808 "inweb/foundation-module/Chapter 5/Markdown.w"
filename *Markdown__get_filename(markdown_item *md) {
	if ((md == NULL) || (md->type != FILE_MIT)) return NULL;
	return RETRIEVE_POINTER_filename(md->user_state);
}

#line 820 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item *Markdown__new_slice(int type, text_stream *text, int from, int to) {
	markdown_item *md = Markdown__new_item(type);
	md->sliced_from = text;
	md->from = from;
	md->to = to;
	return md;
}

#line 834 "inweb/foundation-module/Chapter 5/Markdown.w"
inchar32_t Markdown__get_at(markdown_item *md, int at) {
	if (md == NULL) return 0;
	if (Str__len(md->sliced_from) == 0) return 0;
	return Str__get_at(md->sliced_from, at);
}

#line 845 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__width(markdown_item *md) {
	if (md) {
		int width = 0;
		if (md->type == PLAIN_MIT) {
			for (int i=md->from; i<=md->to; i++) {
				inchar32_t c = Markdown__get_at(md, i);
				if (c == '\\') i++;
				width++;
			}
		}
		if ((md->type == CODE_MIT) || (md->type == URI_AUTOLINK_MIT) ||
			(md->type == EMAIL_AUTOLINK_MIT) || (md->type == INLINE_HTML_MIT)) {
			for (int i=md->from; i<=md->to; i++) {
				width++;
			}
		}
		if (md->type == LINE_BREAK_MIT) width++;
		if (md->type == SOFT_BREAK_MIT) width++;
		for (markdown_item *c = md->down; c; c = c->next)
			width += Markdown__width(c);
		return width;
	}
	return 0;
}

#line 884 "inweb/foundation-module/Chapter 5/Markdown.w"
md_charpos Markdown__nowhere(void) {
	md_charpos pos;
	pos.md = NULL;
	pos.at = -1;
	return pos;
}

#line 891 "inweb/foundation-module/Chapter 5/Markdown.w"
md_charpos Markdown__pos(markdown_item *md, int at) {
	if (md == NULL) return Markdown__nowhere();
	md_charpos pos;
	pos.md = md;
	pos.at = at;
	return pos;
}

#line 899 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__somewhere(md_charpos pos) {
	if (pos.md) return TRUE;
	return FALSE;
}

#line 907 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__pos_eq(md_charpos A, md_charpos B) {
	if ((A.md) && (A.md == B.md) && (A.at == B.at)) return TRUE;
	if ((A.md == NULL) && (B.md == NULL)) return TRUE;
	return FALSE;
}

#line 918 "inweb/foundation-module/Chapter 5/Markdown.w"
int Markdown__is_in(md_charpos pos, markdown_item *md) {
	if ((Markdown__somewhere(pos)) && (md)) {
		if ((md->sliced_from) && (md->sliced_from == pos.md->sliced_from) &&
			(pos.at >= md->from) && (pos.at <= md->to)) return TRUE;
	}
	return FALSE;
}

#line 930 "inweb/foundation-module/Chapter 5/Markdown.w"
md_charpos Markdown__left_edge_of(markdown_item *md) {
	if (md == NULL) return Markdown__nowhere();
	return Markdown__pos(md, md->from);
}

#line 940 "inweb/foundation-module/Chapter 5/Markdown.w"
md_charpos Markdown__advance(md_charpos pos) {
	if (Markdown__somewhere(pos)) {
		if (pos.at < pos.md->to) { pos.at++; return pos; }
		pos.md = pos.md->next;
		while ((pos.md) && (Markdown__plainish(pos.md) == FALSE)) pos.md = pos.md->next;
		if (pos.md) { pos.at = pos.md->from; return pos; }
	}
	return Markdown__nowhere();
}

#line 953 "inweb/foundation-module/Chapter 5/Markdown.w"
md_charpos Markdown__advance_plainish_only(md_charpos pos) {
	if (Markdown__somewhere(pos)) {
		if (pos.at < pos.md->to) { pos.at++; return pos; }
		pos.md = pos.md->next;
		if ((pos.md) && (Markdown__plainish(pos.md))) { pos.at = pos.md->from; return pos; }
	}
	return Markdown__nowhere();
}

#line 965 "inweb/foundation-module/Chapter 5/Markdown.w"
md_charpos Markdown__advance_quasi_plainish_only(md_charpos pos) {
	if (Markdown__somewhere(pos)) {
		if (pos.at < pos.md->to) { pos.at++; return pos; }
		pos.md = pos.md->next;
		if ((pos.md) && (Markdown__quasi_plainish(pos.md))) { pos.at = pos.md->from; return pos; }
	}
	return Markdown__nowhere();
}

#line 977 "inweb/foundation-module/Chapter 5/Markdown.w"
md_charpos Markdown__advance_up_to(md_charpos pos, md_charpos end) {
	if ((Markdown__somewhere(end)) &&
		(pos.md->sliced_from == end.md->sliced_from) && (pos.at >= end.at))
		return Markdown__nowhere();
	return Markdown__advance(pos);
}

#line 984 "inweb/foundation-module/Chapter 5/Markdown.w"
md_charpos Markdown__advance_up_to_plainish_only(md_charpos pos, md_charpos end) {
	if ((Markdown__somewhere(end)) &&
		(pos.md->sliced_from == end.md->sliced_from) && (pos.at >= end.at))
		return Markdown__nowhere();
	return Markdown__advance_plainish_only(pos);
}

#line 991 "inweb/foundation-module/Chapter 5/Markdown.w"
md_charpos Markdown__advance_up_to_quasi_plainish_only(md_charpos pos, md_charpos end) {
	if ((Markdown__somewhere(end)) &&
		(pos.md->sliced_from == end.md->sliced_from) && (pos.at >= end.at))
		return Markdown__nowhere();
	return Markdown__advance_quasi_plainish_only(pos);
}

#line 1001 "inweb/foundation-module/Chapter 5/Markdown.w"
inchar32_t Markdown__get(md_charpos pos) {
	return Markdown__get_offset(pos, 0);
}

#line 1005 "inweb/foundation-module/Chapter 5/Markdown.w"
inchar32_t Markdown__get_offset(md_charpos pos, int by) {
	if (Markdown__somewhere(pos)) return Markdown__get_at(pos.md, pos.at + by);
	return 0;
}

#line 1010 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__put(md_charpos pos, inchar32_t c) {
	Markdown__put_offset(pos, 0, c);
}

#line 1014 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__put_offset(md_charpos pos, int by, inchar32_t c) {
	if (Markdown__somewhere(pos)) Str__put_at(pos.md->sliced_from, pos.at + by, c);
}

#line 1027 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__cut_to_just_before(markdown_item *chain_from, md_charpos cut_point,
	markdown_item **left_segment, markdown_item **right_segment) {
	markdown_item *L = chain_from, *R = NULL;
	if ((chain_from) && (Markdown__somewhere(cut_point))) {
		markdown_item *md, *md_prev = NULL;
		for (md = chain_from; (md) && (Markdown__is_in(cut_point, md) == FALSE);
			md_prev = md, md = md->next) ;
		if (md) {
			if (cut_point.at <= md->from) {
				if (md_prev) md_prev->next = NULL; else L = NULL;
				R = md;
			} else {
				int old_to = md->to;
				md->to = cut_point.at - 1;
				markdown_item *splinter =
					Markdown__new_slice(md->type, md->sliced_from, cut_point.at, old_to);
				splinter->next = md->next;
				md->next = NULL;
				R = splinter;
			}
		}
	}
	if (left_segment) *left_segment = L;
	if (right_segment) *right_segment = R;
}

#line 1057 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__cut_to_just_at(markdown_item *chain_from, md_charpos cut_point,
	markdown_item **left_segment, markdown_item **right_segment) {
	markdown_item *L = chain_from, *R = NULL;
	if ((chain_from) && (Markdown__somewhere(cut_point))) {
		markdown_item *md, *md_prev = NULL;
		for (md = chain_from; (md) && (Markdown__is_in(cut_point, md) == FALSE);
			md_prev = md, md = md->next) ;
		if (md) {
			if (cut_point.at >= md->to) {
				R = md->next;
				md->next = NULL;
			} else {
				int old_to = md->to;
				md->to = cut_point.at;
				markdown_item *splinter =
					Markdown__new_slice(md->type, md->sliced_from, cut_point.at + 1, old_to);
				splinter->next = md->next;
				md->next = NULL;
				R = splinter;
			}
		}
	}
	if (left_segment) *left_segment = L;
	if (right_segment) *right_segment = R;
}

#line 1087 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__cut_interval(markdown_item *chain_from, md_charpos A, md_charpos B,
	markdown_item **left_segment, markdown_item **middle_segment, markdown_item **right_segment) {
	markdown_item *interstitial = NULL;
	Markdown__cut_to_just_before(chain_from, A, left_segment, &interstitial);
	Markdown__cut_to_just_at(interstitial, B, &interstitial, right_segment);
	if (middle_segment) *middle_segment = interstitial;
}

#line 1110 "inweb/foundation-module/Chapter 5/Markdown.w"
md_links_dictionary *Markdown__new_links_dictionary(void) {
	md_links_dictionary *dict = CREATE(md_links_dictionary);
	dict->dict = Dictionaries__new(32, FALSE); 
	return dict;
}

#line 1123 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__create(md_links_dictionary *dict, text_stream *label,
	text_stream *destination, text_stream *title) {
	if (dict) {
		Markdown__normalise_link_label(label);
		if (tracing_Markdown_parser) {
			PRINT("[%S] := %S", label, destination);
			if (Str__len(title) > 0) PRINT(" with title %S", title);
			PRINT("\n");
		}
		md_link_dictionary_entry *link_ref = CREATE(md_link_dictionary_entry);
		link_ref->destination = Str__duplicate(destination);
		link_ref->title = Str__duplicate(title);
		if (Dictionaries__find(dict->dict, label) == NULL) {
			dict_entry *de = Dictionaries__create(dict->dict, label);
			if (de) de->value = link_ref;
		}
	}
}

#line 1146 "inweb/foundation-module/Chapter 5/Markdown.w"
md_link_dictionary_entry *Markdown__look_up(md_links_dictionary *dict, text_stream *label) {
	if (dict == NULL) return NULL;
	if (Str__is_whitespace(label)) return NULL;
	if (Str__len(label) > 999) return NULL;
	if (tracing_Markdown_parser) PRINT("Looking up reference '%S' -> ", label);
	Markdown__normalise_link_label(label);
	if (tracing_Markdown_parser) PRINT("'%S'\n", label);
	dict_entry *de = Dictionaries__find(dict->dict, label);
	if (de) return (md_link_dictionary_entry *) Dictionaries__value_for_entry(de);
	return NULL;
}

#line 1167 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__normalise_link_label(text_stream *label) {
	TEMPORARY_TEXT(normal)
	for (int i=0, ws = FALSE; i<Str__len(label); i++) {
		inchar32_t c = Str__get_at(label, i);
		if ((c == ' ') || (c == '\t') || (c == '\n')) {
			ws = TRUE; continue;
		} else if (ws) {
			PUT_TO(normal, ' ');
		}
		ws = FALSE;
		inchar32_t F[4];
		Characters__full_Unicode_fold(c, F);
		for (int j=0; j<4; j++) if (F[j]) PUT_TO(normal, F[j]);
	}
	Str__clear(label); WRITE_TO(label, "%S", normal);
	DISCARD_TEXT(normal)
}

#line 1190 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__debug_char(OUTPUT_STREAM, inchar32_t c) {
	switch (c) {
		case 0:    WRITE("NULL"); break;
		case '\n': WRITE("NEWLINE"); break;
		case '\t': WRITE("TAB"); break;
		case ' ':  WRITE("SPACE"); break;
		case 0xA0: WRITE("NONBREAKING-SPACE"); break;
		default:   WRITE("'%c'", c); break;
	}
}

#line 1201 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__debug_char_briefly(OUTPUT_STREAM, inchar32_t c) {
	switch (c) {
		case 0:    WRITE("\\x0000"); break;
		case '\n': WRITE("\\n"); break;
		case '\t': WRITE("\\t"); break;
		case '\\': WRITE("\\\\"); break;
		default:   WRITE("%c", c); break;
	}
}

#line 1211 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__debug_pos(OUTPUT_STREAM, md_charpos A) {
	if (Markdown__somewhere(A) == FALSE) { WRITE("{nowhere}"); return; }
	WRITE("{");
	Markdown__debug_item(OUT, A.md);
	WRITE(" at %d = ", A.at);
	Markdown__debug_char(OUT, Markdown__get(A));
	WRITE("}");
}

#line 1220 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__debug_interval(OUTPUT_STREAM, md_charpos A, md_charpos B) {
	if (Markdown__somewhere(A) == FALSE) { WRITE("NONE\n"); return; }
	WRITE("[");
	Markdown__debug_pos(OUT, A);
	WRITE("...");
	Markdown__debug_pos(OUT, B);
	WRITE(" - ");
	for (md_charpos pos = A; Markdown__somewhere(pos); pos = Markdown__advance(pos)) {
		Markdown__debug_char(OUT, Markdown__get(pos));
		if (Markdown__pos_eq(pos, B)) break;
		WRITE(",");
	}
	WRITE("]\n");
}

#line 1235 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__debug_item(OUTPUT_STREAM, markdown_item *md) {
	if (md == NULL) { WRITE("<no-item>"); return; }
	if (md->open == TRUE) WRITE("*");
	if (md->open == FALSE) WRITE(".");
	WRITE("%S-", Markdown__item_type_name(md->type));
	WRITE("M%d", md->id);
	if (md->copied_from) WRITE("<-M%d", md->copied_from->id);
	if (md->sliced_from) {
		WRITE("(%d = '", md->from);
		for (int i = md->from; i <= md->to; i++) {
			Markdown__debug_char_briefly(OUT, Str__get_at(md->sliced_from, i));
		}
		WRITE("' = %d", md->to);
		WRITE(")");
	} else if (Str__len(md->stashed) > 0) {
		WRITE(" = (", md->from);
		for (int i=0; i<Str__len(md->stashed); i++)
			Markdown__debug_char_briefly(OUT, Str__get_at(md->stashed, i));
		WRITE(")");
	}
	if (md->type == TICKBOX_MIT) {
		if (Markdown__get_tick_state(md)) WRITE("-ticked");
		else WRITE("-unticked");
	}
	if (md->type == FILE_MIT) {
		WRITE(": %f", RETRIEVE_POINTER_filename(md->user_state));
	}
	if (md->type == LINK_MIT) {
		if (md->details > 0) WRITE(": footnote cue %d", md->details);
	}
	if (md->type == GATE_MIT) {
		if (md->details) WRITE("-if-true");
		else WRITE("-if-false");
	}
	if (md->type == INLINE_HTML_MIT) {
		if (Markdown__get_filtered_state(md)) WRITE("-filtered");
	}
	if (md->whitespace_follows) WRITE("+ws");
}

#line 1281 "inweb/foundation-module/Chapter 5/Markdown.w"
int md_db_cycle_count = 1;

#line 1283 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__debug_subtree(OUTPUT_STREAM, markdown_item *md) {
	md_db_cycle_count++;
	Markdown__debug_item_r(OUT, md);
}

#line 1288 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__debug_chain(OUTPUT_STREAM, markdown_item *md) {
	Markdown__debug_chain_label(OUT, md, TL_IS_2354);
}

#line 1292 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__debug_chain_label(OUTPUT_STREAM, markdown_item *md, text_stream *label) {
	md_db_cycle_count++;
	WRITE("%S:\n", label);
	INDENT;
	if (md)
		for (; md; md = md->next) {
			WRITE(" -> ");
			Markdown__debug_item_r(OUT, md);
		}
	else
		WRITE("<none>\n");
	OUTDENT;
}

#line 1309 "inweb/foundation-module/Chapter 5/Markdown.w"
void Markdown__debug_item_r(OUTPUT_STREAM, markdown_item *md) {
	if (md) {
		Markdown__debug_item(OUT, md);
		if (md->cycle_count == md_db_cycle_count) {
			WRITE("AGAIN!\n");
		} else {
			md->cycle_count = md_db_cycle_count;
			WRITE("\n");
			INDENT;
			for (markdown_item *c = md->down; c; c = c->next)
				Markdown__debug_item_r(OUT, c);
			OUTDENT;
		}
	}
}

#line 75 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
md_doc_state *MDBlockParser__initialise(markdown_variation *variation,
	markdown_item *head, md_links_dictionary *dict) {
	md_doc_state *state = CREATE(md_doc_state);

	state->variation = variation;
	state->tree_head = head;
	state->link_references = dict;

	
{
#line 91 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	state->marker_sp = 0;
	for (int i=0; i < MAX_MARKDOWN_CONTAINER_DEPTH; i++)
		MDBlockParser__clear_marker(&(state->markers[i]));
	MDBlockParser__lift_marker_limit(state);

	state->container_sp = 1;
	for (int i=0; i < MAX_MARKDOWN_CONTAINER_DEPTH; i++) state->containers[i] = NULL;
	state->containers[0] = head;

}
#line 83 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	
{
#line 101 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	state->receiving_PARAGRAPH = NULL;
	state->receiving_CODE_ITEM = NULL;
	state->receiving_HTML = NULL;
	state->blank_matter_after_receiver = Str__new();

	MDBlockParser__clear_fencing_data(state);
	MDBlockParser__clear_HTML_data(state);

}
#line 84 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;

	MDBlockParser__open_block(state, head);
	return state;
}

#line 121 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
markdown_item *MDBlockParser__latest_paragraph(md_doc_state *state) {
	return state->receiving_PARAGRAPH;
}

#line 125 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
markdown_item *MDBlockParser__latest_HTML_block(md_doc_state *state) {
	return state->receiving_HTML;
}

#line 129 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
markdown_item *MDBlockParser__latest_code_block(md_doc_state *state) {
	return state->receiving_CODE_ITEM;
}
markdown_item *MDBlockParser__latest_receiver(md_doc_state *state, int type) {
	switch (type) {
		case PARAGRAPH_MIT: return state->receiving_PARAGRAPH;
		case CODE_BLOCK_MIT: return state->receiving_CODE_ITEM;
		case HTML_MIT: return state->receiving_HTML;
	}
	return NULL;
}

#line 144 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void MDBlockParser__make_receiver(md_doc_state *state, markdown_item *block) {
	if (block) {
		switch (block->type) {
			case PARAGRAPH_MIT:  state->receiving_PARAGRAPH = block; break;
			case CODE_BLOCK_MIT: state->receiving_CODE_ITEM = block; break;
			case HTML_MIT:       state->receiving_HTML = block; break;
		}
	}
	Str__clear(state->blank_matter_after_receiver);
}

#line 155 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void MDBlockParser__remove_receiver(md_doc_state *state, markdown_item *block) {
	if (block) {
		switch (block->type) {
			case PARAGRAPH_MIT:  state->receiving_PARAGRAPH = NULL; break;
			case CODE_BLOCK_MIT: state->receiving_CODE_ITEM = NULL; break;
			case HTML_MIT:       state->receiving_HTML = NULL; break;
		}
	}
}

#line 187 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void MDBlockParser__clear_fencing_data(md_doc_state *state) {
	state->fencing.material = 0;
	state->fencing.width = 0;
	state->fencing.fenced_code = NULL;
	state->fencing.left_margin = -1; 
}

#line 198 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void MDBlockParser__clear_HTML_data(md_doc_state *state) {
	state->HTML_end_condition = 0;
}

#line 242 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void MDBlockParser__clear_marker(positional_marker *marker) {
	marker->item_type = 0; 
	marker->width = 0;
	marker->indent = 0;
	marker->at = 0;
	marker->continues_from_earlier_line = FALSE;
	marker->list_item_value = 0;
	marker->list_item_flavour = 0;
	marker->blank_counts = 0;
}

#line 268 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void MDBlockParser__impose_marker_limit(md_doc_state *state, int limit) {
	state->temporary_marker_limit = limit;
}

#line 272 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void MDBlockParser__lift_marker_limit(md_doc_state *state) {
	state->temporary_marker_limit = 100000000;
}

#line 281 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
positional_marker *MDBlockParser__new_marker_at(md_doc_state *state, int position, int type) {
	if ((type != BLOCK_QUOTE_MIT) &&
		(type != UNORDERED_LIST_ITEM_MIT) &&
		(type != ORDERED_LIST_ITEM_MIT) &&
		(type != FOOTNOTE_BODY_MIT))
		internal_error("bad type for marker stack");
	if ((position <= 0) || (position >= MAX_MARKDOWN_CONTAINER_DEPTH))
		internal_error("marker out of range");
	positional_marker *marker = &(state->markers[position]);
	MDBlockParser__clear_marker(marker);
	marker->item_type = type;
	return marker;
}

#line 298 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
positional_marker *MDBlockParser__marker_at(md_doc_state *state, int position) {
	if ((position <= 0) || (position >= MAX_MARKDOWN_CONTAINER_DEPTH)) return NULL;
	positional_marker *marker = &(state->markers[position]);
	if (marker->item_type == 0) return NULL;
	return marker;
}

#line 308 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void MDBlockParser__debug_positional_stack(OUTPUT_STREAM,
	md_doc_state *state) {
	for (int i=1; i<MAX_MARKDOWN_CONTAINER_DEPTH; i++) {
		if (i == state->marker_sp) WRITE("[top] ");
		if ((i > state->marker_sp) && (state->markers[i].item_type == 0)) break;
		MDBlockParser__debug_marker(OUT, &(state->markers[i]), (i == state->marker_sp-1)?TRUE:FALSE);
	}
	if (state->marker_sp == 0) WRITE("empty");
	WRITE("\n");
}

#line 319 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void MDBlockParser__debug_marker(OUTPUT_STREAM, positional_marker *marker, int in_full) {
	if (marker == NULL) { WRITE("<no-marker>"); return; }
	if (marker->continues_from_earlier_line) WRITE("continuing:");
	switch (marker->item_type) {
		case BLOCK_QUOTE_MIT:         WRITE("> "); break;
		case FOOTNOTE_BODY_MIT:       WRITE("[%d] ", marker->list_item_value); break;
		case UNORDERED_LIST_ITEM_MIT: WRITE("(%c) ", marker->list_item_flavour); break;
		case ORDERED_LIST_ITEM_MIT:   WRITE("%d%c ",
										marker->list_item_value, marker->list_item_flavour);
									  break;
		default: WRITE("<invalid-marker>"); break;
	}
	if (in_full) {
		WRITE("[at=%d] ", marker->at);
		WRITE("[min-indent=%d] ", marker->indent);
		if (marker->blank_counts) WRITE("[blanks=%d] ", marker->blank_counts);
	}
}

#line 343 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
tabbed_string_iterator MDBlockParser__block_quote_marker(tabbed_string_iterator line_scanner) {
	if (TabbedStr__get_character(&line_scanner) != '>') return line_scanner;
	TabbedStr__advance(&line_scanner);
	return line_scanner;
}

#line 352 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
tabbed_string_iterator MDBlockParser__bullet_list_marker(tabbed_string_iterator line_scanner,
	inchar32_t *flavour) {
	tabbed_string_iterator old = line_scanner;
	if (MDBlockParser__thematic_marker(line_scanner.line, TabbedStr__get_index(&line_scanner))) return old;
	inchar32_t c = TabbedStr__get_character(&line_scanner);
	if ((c == '-') || (c == '+') || (c == '*')) {
		TabbedStr__advance(&line_scanner);
		*flavour = c;
	}
	return line_scanner;
}

#line 371 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
tabbed_string_iterator MDBlockParser__ordered_list_marker(tabbed_string_iterator line_scanner,
	int *v, inchar32_t *flavour) {
	tabbed_string_iterator old = line_scanner;
	if (MDBlockParser__thematic_marker(line_scanner.line,
		TabbedStr__get_index(&line_scanner))) return old;
	inchar32_t c = TabbedStr__get_character(&line_scanner);
	int dc = 0, val = 0;
	while (Characters__is_ASCII_digit(c)) {
		val = 10*val + (int) (c - '0');
		TabbedStr__advance(&line_scanner); dc++;
		c = TabbedStr__get_character(&line_scanner);
	}
	if ((dc < 1) || (dc > 9)) return old;
	c = TabbedStr__get_character(&line_scanner);
	if ((c == '.') || (c == ')')) {
		*flavour = c;
		*v = val;
		TabbedStr__advance(&line_scanner);
		return line_scanner;
	}
	return old;
}

#line 398 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
tabbed_string_iterator MDBlockParser__footnote_text_marker(tabbed_string_iterator line_scanner,
	int *v) {
	tabbed_string_iterator old = line_scanner;
	if (MDBlockParser__thematic_marker(line_scanner.line,
		TabbedStr__get_index(&line_scanner))) return old;
	inchar32_t c = TabbedStr__get_character(&line_scanner);
	if (c != '[') return old;
	TabbedStr__advance(&line_scanner);
	int dc = 0, val = 0;
	c = TabbedStr__get_character(&line_scanner);
	while (Characters__is_ASCII_digit(c)) {
		if ((c == '0') && (val == 0)) return old;
		val = 10*val + (int) (c - '0');
		TabbedStr__advance(&line_scanner); dc++;
		c = TabbedStr__get_character(&line_scanner);
	}
	if ((dc < 1) || (dc > 9)) return old;
	c = TabbedStr__get_character(&line_scanner);
	if (c == ']') {
		*v = val;
		TabbedStr__advance(&line_scanner);
		return line_scanner;
	}
	return old;
}

#line 430 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int MDBlockParser__thematic_marker(text_stream *line, int index) {
	inchar32_t c = Str__get_at(line, index);
	if ((c == '-') || (c == '_') || (c == '*')) {
		int ornament_count = 1;
		for (int j=index+1; j<Str__len(line); j++) {
			inchar32_t d = Str__get_at(line, j);
			if (d == c) {
				if (ornament_count > 0) ornament_count++;
			} else {
				if ((d != ' ') && (d != '\t')) ornament_count = 0;
			}
		}
		if (ornament_count >= 3) return TRUE;
	}
	return FALSE;
}

#line 463 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int MDBlockParser__parse_positional_markers(md_doc_state *state, tabbed_string_iterator *line_scanner) {
	int sp = 1; 

	int left_margin = TabbedStr__spaces_available(line_scanner);

	while (TRUE) {
		if (sp >= MAX_MARKDOWN_CONTAINER_DEPTH) break;
		if (sp >= state->temporary_marker_limit) break;

		tabbed_string_iterator rewind_point = *line_scanner;

		int interrupts_paragraph = FALSE;
		if (MDBlockParser__latest_paragraph(state)) interrupts_paragraph = TRUE;
		if ((sp < state->container_sp) &&
			((state->containers[sp]->type == UNORDERED_LIST_ITEM_MIT) ||
				(state->containers[sp]->type == ORDERED_LIST_ITEM_MIT)))
			interrupts_paragraph = FALSE;

		int available = TabbedStr__spaces_available(line_scanner);
		
{
#line 505 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	positional_marker *marker = MDBlockParser__marker_at(state, sp);
	if ((sp < state->marker_sp) && (marker) && (marker->item_type != BLOCK_QUOTE_MIT) &&
		((TabbedStr__blank_from_here(line_scanner)) || (available >= marker->indent))) {
			TabbedStr__eat_spaces(state->markers[sp].indent, line_scanner);
			marker->continues_from_earlier_line = TRUE;
			sp++;
			continue;
	}

}
#line 482 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
		
{
#line 519 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if (available < 4) {
		TabbedStr__eat_spaces(available, line_scanner);
		tabbed_string_iterator starts_at = *line_scanner;
		
{
#line 537 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if (MarkdownVariations__supports(state->variation, BLOCK_QUOTES_MARKDOWNFEATURE)) {
		tabbed_string_iterator adv = MDBlockParser__block_quote_marker(starts_at);
		int black_width = TabbedStr__get_position(&adv) - TabbedStr__get_position(line_scanner);
		if (black_width > 0) {
			TabbedStr__eat_space(&adv);
			int white_width = black_width;
			*line_scanner = adv;
			positional_marker *bq_m = MDBlockParser__new_marker_at(state, sp, BLOCK_QUOTE_MIT);
			bq_m->width = black_width;
			bq_m->at = TabbedStr__get_position(&starts_at);
			bq_m->indent = white_width + TabbedStr__spaces_available(line_scanner);
			if (sp == 1) bq_m->indent += left_margin;
			sp++;
			continue;
		}
	}

}
#line 522 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
		
{
#line 562 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if (MarkdownVariations__supports(state->variation, UNORDERED_LISTS_MARKDOWNFEATURE)) {
		inchar32_t flavour = 0;
		tabbed_string_iterator adv = MDBlockParser__bullet_list_marker(starts_at, &flavour);
		int black_width = TabbedStr__get_position(&adv) - TabbedStr__get_position(line_scanner);
		if (black_width > 0) {
			inchar32_t next = TabbedStr__get_character(&adv);
			if ((next == ' ') || (next == 0)) {
				TabbedStr__eat_space(&adv);
				int white_width = TabbedStr__get_position(&adv) - TabbedStr__get_position(line_scanner);
				*line_scanner = adv;
				if ((TabbedStr__blank_from_here(line_scanner)) && (interrupts_paragraph)) {
					*line_scanner = rewind_point;
				} else {
					positional_marker *li_m =
						MDBlockParser__new_marker_at(state, sp, UNORDERED_LIST_ITEM_MIT);
					li_m->width = black_width;
					li_m->at = TabbedStr__get_position(&starts_at);
					li_m->indent = white_width + TabbedStr__spaces_available(line_scanner);
					if (sp == 1) li_m->indent += left_margin;
					li_m->list_item_flavour = flavour;
					sp++;
					continue;
				}
			}
		}
	}

}
#line 523 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
		
{
#line 603 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if (MarkdownVariations__supports(state->variation, ORDERED_LISTS_MARKDOWNFEATURE)) {
		inchar32_t flavour = 0;
		int val = 0;
		tabbed_string_iterator adv = MDBlockParser__ordered_list_marker(starts_at, &val, &flavour);
		int black_width = TabbedStr__get_position(&adv) - TabbedStr__get_position(line_scanner);
		if (black_width > 0) {
			inchar32_t next = TabbedStr__get_character(&adv);
			if ((next == ' ') || (next == 0)) {
				TabbedStr__eat_space(&adv);
				int white_width = TabbedStr__get_position(&adv) - TabbedStr__get_position(line_scanner);
				*line_scanner = adv;
				if (((TabbedStr__blank_from_here(line_scanner)) || (val != 1)) && (interrupts_paragraph)) {
					*line_scanner = rewind_point;
				} else {
					positional_marker *li_m =
						MDBlockParser__new_marker_at(state, sp, ORDERED_LIST_ITEM_MIT);
					li_m->width = black_width;
					li_m->at = TabbedStr__get_position(&starts_at);
					li_m->indent = white_width + TabbedStr__spaces_available(line_scanner);
					if (sp == 1) li_m->indent += left_margin;
					li_m->list_item_flavour = flavour;
					li_m->list_item_value = val;
					sp++;
					continue;
				}
			}
		}
	}

}
#line 524 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
		
{
#line 633 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if (MarkdownVariations__supports(state->variation, FOOTNOTES_MARKDOWNFEATURE)) {
		int val = 0;
		tabbed_string_iterator adv = MDBlockParser__footnote_text_marker(starts_at, &val);
		int black_width = TabbedStr__get_position(&adv) - TabbedStr__get_position(line_scanner);
		if (black_width > 0) {
			inchar32_t next = TabbedStr__get_character(&adv);
			if ((next == ' ') || (next == 0)) {
				TabbedStr__eat_space(&adv);
				int white_width = TabbedStr__get_position(&adv) - TabbedStr__get_position(line_scanner);
				*line_scanner = adv;
				if (((TabbedStr__blank_from_here(line_scanner)) || (val != 1)) && (interrupts_paragraph)) {
					*line_scanner = rewind_point;
				} else {
					positional_marker *li_m =
						MDBlockParser__new_marker_at(state, sp, FOOTNOTE_BODY_MIT);
					li_m->width = black_width;
					li_m->at = TabbedStr__get_position(&starts_at);
					li_m->indent = white_width + TabbedStr__spaces_available(line_scanner);
					if (sp == 1) li_m->indent += left_margin;
					li_m->list_item_value = val;
					sp++;
					continue;
				}
			}
		}
	}

}
#line 525 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
		*line_scanner = rewind_point;
	}

}
#line 483 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
		break;
	}
	return sp;
}

#line 664 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
positional_marker *MDBlockParser__innermost_marker(md_doc_state *state) {
	if (state->marker_sp == 1) return NULL;
	return MDBlockParser__marker_at(state, state->marker_sp - 1);
}

#line 669 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int MDBlockParser__marker_is_list_entry(positional_marker *marker) {
	if ((marker) &&
		((marker->item_type == ORDERED_LIST_ITEM_MIT) ||
			(marker->item_type == UNORDERED_LIST_ITEM_MIT)))
		return TRUE;
	return FALSE;
}

#line 677 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int MDBlockParser__marker_is_new_list_entry(positional_marker *marker) {
	if ((MDBlockParser__marker_is_list_entry(marker)) &&
		(marker->continues_from_earlier_line == FALSE))
		return TRUE;
	return FALSE;
}

#line 684 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int MDBlockParser__marker_is_new_footnote_body(positional_marker *marker) {
	if ((marker) &&
		(marker->item_type == FOOTNOTE_BODY_MIT) &&
		(marker->continues_from_earlier_line == FALSE))
		return TRUE;
	return FALSE;
}

#line 701 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void MDBlockParser__change_type(md_doc_state *state, markdown_item *block, int t) {
	if (block == NULL) internal_error("no block");
	if (tracing_Markdown_parser) {
		PRINT("Change type: "); Markdown__debug_item(STDOUT, block);
	}
	if ((state) && (block->open)) MDBlockParser__remove_receiver(state, block);
	block->type = t;
	if ((state) && (block->open)) MDBlockParser__make_receiver(state, block);
	if (tracing_Markdown_parser) {
		PRINT(" -> "); Markdown__debug_item(STDOUT, block); PRINT("\n");
	}
}

#line 719 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void MDBlockParser__mark_block_with_ws(md_doc_state *state, markdown_item *block) {
	if (block) {
		if (tracing_Markdown_parser) {
			PRINT("Mark as whitespace-following: "); Markdown__debug_item(STDOUT, block);
		}
		block->whitespace_follows = TRUE;
	}
}

#line 734 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void MDBlockParser__open_block(md_doc_state *state, markdown_item *block) {
	if (block->open == NOT_APPLICABLE) {
		block->open = TRUE;
		MDBlockParser__close_block(state, MDBlockParser__latest_receiver(state, block->type));
		MDBlockParser__make_receiver(state, block);
	}
}

#line 742 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void MDBlockParser__close_block(md_doc_state *state, markdown_item *at) {
	if (at == NULL) return;
	if (at->open != TRUE) return;
	if (tracing_Markdown_parser) {
		PRINT("Closing: "); Markdown__debug_item(STDOUT, at); PRINT("\n");
		STREAM_INDENT(STDOUT);
	}
	at->open = FALSE;
	for (markdown_item *ch = at->down; ch; ch = ch->next)
		MDBlockParser__close_block(state, ch);
	if (tracing_Markdown_parser) {
		STREAM_OUTDENT(STDOUT);
	}
	MDBlockParser__remove_receiver(state, at);
	MDBlockParser__remove_link_references(state, at);
}

#line 765 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void MDBlockParser__turn_over_a_new_leaf(md_doc_state *state, markdown_item *block) {
	MDBlockParser__open_block(state, block);
	Markdown__add_to(block, state->containers[state->container_sp-1]);
}

#line 776 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int MDBlockParser__container_will_change(md_doc_state *state) {
	if (state->marker_sp > state->container_sp) return TRUE;
	for (int sp = 1; sp<state->marker_sp; sp++) {
		positional_marker *marker = MDBlockParser__marker_at(state, sp);
		if (marker->item_type != state->containers[sp]->type) return TRUE;
		if (MDBlockParser__marker_is_new_list_entry(marker)) return TRUE;
		if (MDBlockParser__marker_is_new_footnote_body(marker)) return TRUE;
	}
	return FALSE;
}

#line 809 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void MDBlockParser__add_to_document(md_doc_state *state, text_stream *line) {
	if (tracing_Markdown_parser) {
		PRINT("=======\nAdding '%S' to tree:\n", line);
		Markdown__debug_subtree(STDOUT, state->tree_head);
		PRINT("Positional stack carried over: ");
		MDBlockParser__debug_positional_stack(STDOUT, state);
		if (state->temporary_marker_limit < 100000000)
			PRINT("(Marker limit %d is in force)", state->temporary_marker_limit);
	}

	int marker_sp_left_over_from_last_line = state->marker_sp;

	tabbed_string_iterator line_scanner = TabbedStr__new(line, 4);
	
{
#line 838 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	state->marker_sp = MDBlockParser__parse_positional_markers(state, &line_scanner);

}
#line 822 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;

	int indentation = FALSE;
	
{
#line 841 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	ReparseIntervening: ;
	positional_marker *innermost = MDBlockParser__innermost_marker(state);
	
{
#line 878 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if (TabbedStr__blank_from_here(&line_scanner))
		if ((innermost) && (innermost->continues_from_earlier_line))
			TabbedStr__seek(&line_scanner, innermost->at + innermost->indent);

}
#line 843 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;

	int intervening_space_width = TabbedStr__spaces_available(&line_scanner);

	if ((intervening_space_width >= 4) &&
		(MarkdownVariations__supports(state->variation, INDENTED_CODE_BLOCKS_MARKDOWNFEATURE)))
		
{
#line 889 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	indentation = TRUE; intervening_space_width = 4;
	if ((MDBlockParser__marker_is_new_list_entry(innermost)) ||
		(MDBlockParser__marker_is_new_footnote_body(innermost))) {
		if (tracing_Markdown_parser) {
			PRINT("Opening line is code rule applies, and sets pos indent[%d] = %d\n",
				state->marker_sp, innermost->width + 1);
		}
		innermost->indent = innermost->width + 1;
	}

}
#line 849 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;

	if (TabbedStr__blank_from_here(&line_scanner)) {
		if (MDBlockParser__marker_is_new_list_entry(innermost))
			
{
#line 911 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if (tracing_Markdown_parser) {
		PRINT("Opening line is empty rule applies, and sets pos indent[%d] = %d\n",
			state->marker_sp, innermost->width + 1);
	}
	innermost->indent = innermost->width + 1;
	innermost->blank_counts = 1;

}
#line 853 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

		else if (MDBlockParser__marker_is_list_entry(innermost))
			
{
#line 938 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if (innermost->blank_counts > 0) {
		if (tracing_Markdown_parser) {
			PRINT("Blank after blank opening rule applies\n");
		}
		MDBlockParser__mark_block_with_ws(state, state->containers[state->marker_sp-1]);
		state->marker_sp--;
		goto ReparseIntervening;
	}

}
#line 855 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	}

	TabbedStr__eat_spaces(intervening_space_width, &line_scanner);

}
#line 825 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;

	if (tracing_Markdown_parser) {
		PRINT("Line '%S' ", line);
		PRINT("\n");
		PRINT("New positional stack: ");
		MDBlockParser__debug_positional_stack(STDOUT, state);
	}

	
{
#line 958 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	int content_index = TabbedStr__get_index(&line_scanner);

	if (tracing_Markdown_parser) {
		if (indentation) PRINT("Indentation present. ");
		PRINT("Content: '");
		for (int i=content_index; i<Str__len(line); i++)
			Markdown__debug_char_briefly(STDOUT, Str__get_at(line, i));
		PRINT("'\n");
	}

	int interpretations[NO_MDINTERPRETATIONS], details[NO_MDINTERPRETATIONS];
	
{
#line 982 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	for (int which=0; which<NO_MDINTERPRETATIONS; which++)
		interpretations[which] =
			MDBlockParser__can_interpret_as(state, line, indentation, content_index,
				which, NULL, &(details[which]));
	
{
#line 1060 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if ((MDBlockParser__latest_paragraph(state)) &&
		(MDBlockParser__container_will_change(state) == FALSE)) {
		int lazy = TRUE;
		if ((interpretations[SETEXT_UNDERLINE_MDINTERPRETATION]) &&
			(state->marker_sp == state->container_sp))
			interpretations[THEMATIC_MDINTERPRETATION] = FALSE;
		for (int which=0; which<NO_MDINTERPRETATIONS; which++)
			if (interpretations[which]) {
				if (which == SETEXT_UNDERLINE_MDINTERPRETATION) continue;
				if ((which == HTML_MDINTERPRETATION) &&
					(details[which] == MISCPAIR_MDHTMLC)) continue;
				lazy = FALSE;
			}
		interpretations[LAZY_CONTINUATION_MDINTERPRETATION] = lazy;
	}
	if (interpretations[LAZY_CONTINUATION_MDINTERPRETATION] == FALSE)
		interpretations[SETEXT_UNDERLINE_MDINTERPRETATION] = FALSE;

}
#line 986 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;

	if (tracing_Markdown_parser) {
		PRINT("interpretations: ");
		int c = 0;
		for (int which=0; which<NO_MDINTERPRETATIONS; which++) {
			if (interpretations[which]) {
				c++;
				switch (which) {
					case WHITESPACE_MDINTERPRETATION:        PRINT("white? "); break;
					case THEMATIC_MDINTERPRETATION:          PRINT("thematic? "); break;
					case ATX_HEADING_MDINTERPRETATION:       PRINT("atx? "); break;
					case SETEXT_UNDERLINE_MDINTERPRETATION:  PRINT("setext? "); break;
					case HTML_MDINTERPRETATION:              PRINT("html-open? "); break;
					case CODE_FENCE_OPEN_MDINTERPRETATION:   PRINT("fence-open? "); break;
					case CODE_FENCE_CLOSE_MDINTERPRETATION:  PRINT("fence-close? "); break;
					case CODE_BLOCK_MDINTERPRETATION:        PRINT("code? "); break;
					case FENCED_CODE_BLOCK_MDINTERPRETATION: PRINT("fenced-code? "); break;
					case LAZY_CONTINUATION_MDINTERPRETATION: PRINT("lazy-continuation? "); break;
					case HTML_CONTINUATION_MDINTERPRETATION: PRINT("html-continuation? "); break;
				}
			}
		}
		if (c == 0) PRINT("(none)");
		PRINT("\n");
		if (MDBlockParser__container_will_change(state)) PRINT("Container change coming\n");
	}

}
#line 969 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;

	if (interpretations[LAZY_CONTINUATION_MDINTERPRETATION])
		
{
#line 1087 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	int sp = state->marker_sp;
	state->marker_sp = marker_sp_left_over_from_last_line;

	if ((sp == state->container_sp) && (interpretations[SETEXT_UNDERLINE_MDINTERPRETATION]))
		
{
#line 1285 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	inchar32_t c = Str__get_at(line, content_index);
	markdown_item *headb = MDBlockParser__latest_paragraph(state);
	if (headb) {
		MDBlockParser__remove_link_references(state, headb);
		if (headb->type == EMPTY_MIT) 
{
#line 1582 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	markdown_item *parb = Markdown__new_item(PARAGRAPH_MIT);
	parb->stashed = Str__new();
	MDBlockParser__turn_over_a_new_leaf(state, parb);
	for (int i=content_index; i<Str__len(line); i++)
		PUT_TO(parb->stashed, Str__get_at(line, i));
	return;

}
#line 1289 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
		MDBlockParser__change_type(state, headb, HEADING_MIT);
		if (c == '=') Markdown__set_heading_level(headb, 1);
		else Markdown__set_heading_level(headb, 2);
		Str__trim_white_space(headb->stashed);
	}
	return;

}
#line 1091 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	
{
#line 1300 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	markdown_item *parb = MDBlockParser__latest_paragraph(state);
	if ((parb) && (parb->type == PARAGRAPH_MIT)) {
		WRITE_TO(parb->stashed, "\n");
		for (int i = content_index; i<Str__len(line); i++) {
			inchar32_t c = Str__get_at(line, i);
			PUT_TO(parb->stashed, c);
		}
	} else internal_error("no paragraph is open after all");
	return;

}
#line 1092 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;

}
#line 972 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

	else
		
{
#line 1106 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if (MDBlockParser__latest_paragraph(state))
		MDBlockParser__close_block(state, MDBlockParser__latest_paragraph(state));
	if ((MDBlockParser__latest_code_block(state)) &&
		(interpretations[CODE_BLOCK_MDINTERPRETATION] == FALSE) &&
		(interpretations[WHITESPACE_MDINTERPRETATION] == FALSE))
		MDBlockParser__close_block(state, MDBlockParser__latest_code_block(state));

	
{
#line 1134 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	int wipe_down_to_pos;
	
{
#line 1174 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	int min_sp = state->marker_sp, max_sp = state->marker_sp;
	if (state->container_sp < min_sp) min_sp = state->container_sp;
	if (state->container_sp > max_sp) max_sp = state->container_sp;
	wipe_down_to_pos = min_sp;
	for (int sp = 1; sp<min_sp; sp++) {
		positional_marker *marker = MDBlockParser__marker_at(state, sp);
		if ((MDBlockParser__marker_is_new_list_entry(marker) == TRUE)  ||
			(MDBlockParser__marker_is_new_footnote_body(marker) == TRUE)) {
			wipe_down_to_pos = sp; break;
		}
	}
	if (tracing_Markdown_parser) {
		PRINT("Stacks compared: ");
		if (wipe_down_to_pos == 1) PRINT(" WIPE");
		for (int sp=1; (sp<state->container_sp) || (sp<state->marker_sp); sp++) {
			PRINT(" ");
			if (sp >= state->marker_sp) PRINT("--");
			else MDBlockParser__debug_marker(STDOUT, MDBlockParser__marker_at(state, sp), TRUE);
			PRINT(" vs ");
			if (sp >= state->container_sp) PRINT("--");
			else Markdown__debug_item(STDOUT, state->containers[sp]);
			if (sp+1 == wipe_down_to_pos) PRINT(" WIPE");
		}
		PRINT("\n");
	}

}
#line 1135 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	
{
#line 1207 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	for (int sp = state->container_sp-1; sp >= wipe_down_to_pos; sp--) {
		MDBlockParser__close_block(state, state->containers[sp]);
		state->containers[sp] = NULL;
	}
	state->container_sp = wipe_down_to_pos;
	if (state->container_sp < state->temporary_marker_limit) {
		if (state->fencing.material != 0) {
			
{
#line 1363 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	MDBlockParser__clear_fencing_data(state);
	MDBlockParser__lift_marker_limit(state);

}
#line 1214 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
			interpretations[FENCED_CODE_BLOCK_MDINTERPRETATION] = FALSE;
		} else if (state->HTML_end_condition) {
			
{
#line 1547 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	markdown_item *latest = MDBlockParser__latest_HTML_block(state);
	MDBlockParser__clear_HTML_data(state);
	MDBlockParser__lift_marker_limit(state);
	if (latest) MDBlockParser__close_block(state, latest);

}
#line 1217 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
			interpretations[HTML_CONTINUATION_MDINTERPRETATION] = FALSE;
		}
		MDBlockParser__lift_marker_limit(state);
	}

}
#line 1136 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	
{
#line 1227 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	for (int sp = wipe_down_to_pos; sp<state->marker_sp; sp++) {
		positional_marker *marker = MDBlockParser__marker_at(state, sp);
		markdown_item *newbq = Markdown__new_item(marker->item_type);
		Markdown__set_item_number_and_flavour(newbq,
			marker->list_item_value, marker->list_item_flavour);
		Markdown__add_to(newbq, state->containers[sp-1]);
		state->containers[state->container_sp++] = newbq;
		MDBlockParser__open_block(state, newbq);
	}

}
#line 1137 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	if (tracing_Markdown_parser) {
		PRINT("Container stack:");
		for (int sp = 0; sp<state->container_sp; sp++) {
			PRINT(" -> "); Markdown__debug_item(STDOUT, state->containers[sp]);
		}
		PRINT("\n");
	}

}
#line 1113 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;

	if (interpretations[HTML_CONTINUATION_MDINTERPRETATION]) 
{
#line 1317 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	markdown_item *latest = MDBlockParser__latest_HTML_block(state);
	if (latest == NULL) 
{
#line 1547 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	markdown_item *latest = MDBlockParser__latest_HTML_block(state);
	MDBlockParser__clear_HTML_data(state);
	MDBlockParser__lift_marker_limit(state);
	if (latest) MDBlockParser__close_block(state, latest);

}
#line 1318 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

	else {
		int ends = FALSE;
		
{
#line 1507 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if (MDBlockParser__latest_HTML_block(state) == NULL) {
		if (tracing_Markdown_parser) {
			PRINT("HTML forcibly ended by closure of container\n");
		}
	} else {
		if (tracing_Markdown_parser) {
			PRINT("test '%S' for HTML_end_condition = %d\n", line, state->HTML_end_condition);
		}
		switch (state->HTML_end_condition) {
			case PRE_MDHTMLC:
				if ((Str__includes_insensitive(line, TL_IS_2355)) ||
					(Str__includes_insensitive(line, TL_IS_2356)) ||
					(Str__includes_insensitive(line, TL_IS_2357)) ||
					(Str__includes_insensitive(line, TL_IS_2358)))
					ends = TRUE;
				break;
			case COMMENT_MDHTMLC:
				if (Str__includes(line, TL_IS_2359)) ends = TRUE;
				break;
			case QUERY_MDHTMLC:
				if (Str__includes(line, TL_IS_2360)) ends = TRUE;
				break;
			case PLING_MDHTMLC:
				if (Str__includes(line, TL_IS_2361)) ends = TRUE;
				break;
			case CDATA_MDHTMLC:
				if (Str__includes(line, TL_IS_2362)) ends = TRUE;
				break;
			case MISCSINGLE_MDHTMLC:
			case MISCPAIR_MDHTMLC:
				if (Str__is_whitespace(line)) ends = TRUE;
				break;
		}
	}

	if (tracing_Markdown_parser) {
		PRINT("test outcome: %s\n", (ends)?"yes":"no");
	}

}
#line 1321 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
		if ((latest) && (!((ends) &&
			((state->HTML_end_condition == MISCSINGLE_MDHTMLC) ||
				(state->HTML_end_condition == MISCPAIR_MDHTMLC)))))
			
{
#line 1497 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	markdown_item *latest = MDBlockParser__latest_HTML_block(state);
	int from = content_index;
	if (state->temporary_marker_limit == 1) from = 0;
	for (int i = from; i<Str__len(line); i++) {
		inchar32_t c = Str__get_at(line, i);
		PUT_TO(latest->stashed, c);
	}
	PUT_TO(latest->stashed, '\n');

}
#line 1325 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
		if (ends) 
{
#line 1547 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	markdown_item *latest = MDBlockParser__latest_HTML_block(state);
	MDBlockParser__clear_HTML_data(state);
	MDBlockParser__lift_marker_limit(state);
	if (latest) MDBlockParser__close_block(state, latest);

}
#line 1326 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

		return;
	}

}
#line 1115 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	if (interpretations[CODE_FENCE_OPEN_MDINTERPRETATION])   
{
#line 1337 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	int post_count = details[CODE_FENCE_OPEN_MDINTERPRETATION];
	text_stream *info_string = Str__new();
	MDBlockParser__can_interpret_as(state, line, indentation, content_index,
		CODE_FENCE_OPEN_MDINTERPRETATION, info_string, NULL);
	inchar32_t c = Str__get_at(line, content_index);
	markdown_item *cb = Markdown__new_item(CODE_BLOCK_MIT);
	cb->stashed = Str__new();
	cb->info_string = info_string;
	MDBlockParser__turn_over_a_new_leaf(state, cb);
	state->fencing.left_margin = TabbedStr__get_position(&line_scanner);
	state->fencing.material = c;
	state->fencing.width = post_count;
	state->fencing.fenced_code = cb;
	MDBlockParser__make_receiver(state, cb);
	MDBlockParser__impose_marker_limit(state, state->container_sp);
	return;

}
#line 1116 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	if (interpretations[CODE_FENCE_CLOSE_MDINTERPRETATION])  
{
#line 1359 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	
{
#line 1363 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	MDBlockParser__clear_fencing_data(state);
	MDBlockParser__lift_marker_limit(state);

}
#line 1359 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	return;

}
#line 1117 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	if (interpretations[FENCED_CODE_BLOCK_MDINTERPRETATION]) 
{
#line 1375 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	markdown_item *code_block = state->fencing.fenced_code;
	if ((state->fencing.left_margin >= 0) &&
		(state->fencing.left_margin < TabbedStr__get_position(&line_scanner)))
		TabbedStr__seek(&line_scanner, state->fencing.left_margin);
	while (TabbedStr__at_whole_character(&line_scanner) == FALSE) {
		PUT_TO(code_block->stashed, ' ');
		TabbedStr__advance(&line_scanner);
	}
	for (int i = TabbedStr__get_index(&line_scanner); i<Str__len(line); i++) {
		inchar32_t c = Str__get_at(line, i);
		PUT_TO(code_block->stashed, c);
	}
	PUT_TO(code_block->stashed, '\n');
	return;

}
#line 1118 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	if (interpretations[WHITESPACE_MDINTERPRETATION])        
{
#line 1413 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	int sp = state->container_sp-1;
	if (state->markers[sp].continues_from_earlier_line) {
		if (state->containers[sp]->down) {
			for (markdown_item *ch = state->containers[sp]->down; ch; ch = ch->next)
				if ((ch->next == NULL) && (ch->type != BLOCK_QUOTE_MIT))
					MDBlockParser__mark_block_with_ws(state, ch);
		} else {
			MDBlockParser__mark_block_with_ws(state, state->containers[sp]);
		}
	}

	if (indentation)
		for (int i=content_index; i<Str__len(line); i++) {
			inchar32_t c = Str__get_at(line, i);
			PUT_TO(state->blank_matter_after_receiver, c);
		}
	PUT_TO(state->blank_matter_after_receiver, '\n');
	return;

}
#line 1119 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	if (interpretations[ATX_HEADING_MDINTERPRETATION])       
{
#line 1444 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	int hash_count = details[ATX_HEADING_MDINTERPRETATION];
	markdown_item *headb = Markdown__new_item(HEADING_MIT);
	Markdown__set_heading_level(headb, hash_count);
	text_stream *H = Str__new();
	headb->stashed = H;
	for (int i=content_index+hash_count; i<Str__len(line); i++) {
		inchar32_t c = Str__get_at(line, i);
		if ((Str__len(H) == 0) && ((c == ' ') || (c == '\t')))
			continue;
		PUT_TO(H, c);
	}
	while ((Str__get_last_char(H) == ' ') || (Str__get_last_char(H) == '\t'))
		Str__delete_last_character(H);
	for (int i=Str__len(H)-1; i>=0; i--) {
		if ((Str__get_at(H, i) == ' ') || (Str__get_at(H, i) == '\t')) {
			Str__truncate(H, i); break;
		}
		if (Str__get_at(H, i) != '#') break;
		if (i == 0) Str__clear(H);
	}
	while ((Str__get_last_char(H) == ' ') || (Str__get_last_char(H) == '\t'))
		Str__delete_last_character(H);
	MDBlockParser__turn_over_a_new_leaf(state, headb);
	return;

}
#line 1120 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	if (interpretations[THEMATIC_MDINTERPRETATION])          
{
#line 1473 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	markdown_item *themb = Markdown__new_item(THEMATIC_MIT);
	MDBlockParser__turn_over_a_new_leaf(state, themb);
	return;

}
#line 1121 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	if (interpretations[HTML_MDINTERPRETATION])              
{
#line 1482 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	state->HTML_end_condition = details[HTML_MDINTERPRETATION];
	if (tracing_Markdown_parser) {
		PRINT("enter HTML with end_condition = %d\n", state->HTML_end_condition);
	}
	markdown_item *htmlb = Markdown__new_item(HTML_MIT);
	htmlb->stashed = Str__new();
	MDBlockParser__turn_over_a_new_leaf(state, htmlb);
	MDBlockParser__impose_marker_limit(state, state->container_sp);
	
{
#line 1497 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	markdown_item *latest = MDBlockParser__latest_HTML_block(state);
	int from = content_index;
	if (state->temporary_marker_limit == 1) from = 0;
	for (int i = from; i<Str__len(line); i++) {
		inchar32_t c = Str__get_at(line, i);
		PUT_TO(latest->stashed, c);
	}
	PUT_TO(latest->stashed, '\n');

}
#line 1490 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	int ends = FALSE;
	
{
#line 1507 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if (MDBlockParser__latest_HTML_block(state) == NULL) {
		if (tracing_Markdown_parser) {
			PRINT("HTML forcibly ended by closure of container\n");
		}
	} else {
		if (tracing_Markdown_parser) {
			PRINT("test '%S' for HTML_end_condition = %d\n", line, state->HTML_end_condition);
		}
		switch (state->HTML_end_condition) {
			case PRE_MDHTMLC:
				if ((Str__includes_insensitive(line, TL_IS_2355)) ||
					(Str__includes_insensitive(line, TL_IS_2356)) ||
					(Str__includes_insensitive(line, TL_IS_2357)) ||
					(Str__includes_insensitive(line, TL_IS_2358)))
					ends = TRUE;
				break;
			case COMMENT_MDHTMLC:
				if (Str__includes(line, TL_IS_2359)) ends = TRUE;
				break;
			case QUERY_MDHTMLC:
				if (Str__includes(line, TL_IS_2360)) ends = TRUE;
				break;
			case PLING_MDHTMLC:
				if (Str__includes(line, TL_IS_2361)) ends = TRUE;
				break;
			case CDATA_MDHTMLC:
				if (Str__includes(line, TL_IS_2362)) ends = TRUE;
				break;
			case MISCSINGLE_MDHTMLC:
			case MISCPAIR_MDHTMLC:
				if (Str__is_whitespace(line)) ends = TRUE;
				break;
		}
	}

	if (tracing_Markdown_parser) {
		PRINT("test outcome: %s\n", (ends)?"yes":"no");
	}

}
#line 1492 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	if (ends) 
{
#line 1547 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	markdown_item *latest = MDBlockParser__latest_HTML_block(state);
	MDBlockParser__clear_HTML_data(state);
	MDBlockParser__lift_marker_limit(state);
	if (latest) MDBlockParser__close_block(state, latest);

}
#line 1493 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	return;

}
#line 1122 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	if (interpretations[CODE_BLOCK_MDINTERPRETATION])        
{
#line 1556 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	markdown_item *latest = MDBlockParser__latest_code_block(state);
	if (latest) {
		WRITE_TO(latest->stashed, "%S", state->blank_matter_after_receiver);
		Str__clear(state->blank_matter_after_receiver);
	} else {
		markdown_item *cb = Markdown__new_item(CODE_BLOCK_MIT);
		cb->stashed = Str__new();
		state->fencing.left_margin = -1;
		MDBlockParser__turn_over_a_new_leaf(state, cb);
		latest = cb;
	}
	while (TabbedStr__at_whole_character(&line_scanner) == FALSE) {
		PUT_TO(latest->stashed, ' ');
		TabbedStr__advance(&line_scanner);
	}
	for (int i = TabbedStr__get_index(&line_scanner); i<Str__len(line); i++) {
		inchar32_t c = Str__get_at(line, i);
		PUT_TO(latest->stashed, c);
	}
	PUT_TO(latest->stashed, '\n');
	return;

}
#line 1123 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	
{
#line 1582 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	markdown_item *parb = Markdown__new_item(PARAGRAPH_MIT);
	parb->stashed = Str__new();
	MDBlockParser__turn_over_a_new_leaf(state, parb);
	for (int i=content_index; i<Str__len(line); i++)
		PUT_TO(parb->stashed, Str__get_at(line, i));
	return;

}
#line 1124 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;

}
#line 974 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;

}
#line 834 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
}

#line 1614 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int MDBlockParser__can_interpret_as(md_doc_state *state, text_stream *line,
	int indentation, int content_index, int which, text_stream *text_details, int *int_detail) {
	switch (which) {
		case WHITESPACE_MDINTERPRETATION:        
{
#line 1633 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	for (int i=content_index; i<Str__len(line); i++)
		if ((Str__get_at(line, i) != ' ') && (Str__get_at(line, i) != '\t'))
			return FALSE;
	return TRUE;

}
#line 1617 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
		case THEMATIC_MDINTERPRETATION:          
{
#line 1642 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if ((MarkdownVariations__supports(state->variation, INDENTED_CODE_BLOCKS_MARKDOWNFEATURE))
		&& (indentation)) return FALSE;
	if (MarkdownVariations__supports(state->variation, THEMATIC_MARKERS_MARKDOWNFEATURE))
		return MDBlockParser__thematic_marker(line, content_index);
	return FALSE;

}
#line 1618 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
		case ATX_HEADING_MDINTERPRETATION:       
{
#line 1653 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if ((MarkdownVariations__supports(state->variation, INDENTED_CODE_BLOCKS_MARKDOWNFEATURE))
		&& (indentation)) return FALSE;
	if (MarkdownVariations__supports(state->variation, ATX_HEADINGS_MARKDOWNFEATURE)) {
		int hash_count = 0;
		while (Str__get_at(line, content_index+hash_count) == '#') hash_count++;
		if ((hash_count >= 1) && (hash_count <= 6) &&
			((Str__get_at(line, content_index+hash_count) == ' ') ||
				(Str__get_at(line, content_index+hash_count) == '\t') ||
				(Str__get_at(line, content_index+hash_count) == 0))) {
			if (int_detail) *int_detail = hash_count;
			return TRUE;
		}
	}
	return FALSE;

}
#line 1619 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
		case SETEXT_UNDERLINE_MDINTERPRETATION:  
{
#line 1673 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if (MDBlockParser__latest_paragraph(state) == NULL) return FALSE;
	if ((MarkdownVariations__supports(state->variation, INDENTED_CODE_BLOCKS_MARKDOWNFEATURE))
		&& (indentation)) return FALSE;
	if (MarkdownVariations__supports(state->variation, SETEXT_HEADINGS_MARKDOWNFEATURE)) {
		inchar32_t c = Str__get_at(line, content_index);
		if ((c == '-') || (c == '=')) {
			int ornament_count = 1, extraneous = 0;
			int j=content_index+1;
			for (; j<Str__len(line); j++) {
				inchar32_t d = Str__get_at(line, j);
				if (d == c) ornament_count++;
				else break;
			}
			for (; j<Str__len(line); j++) {
				inchar32_t d = Str__get_at(line, j);
				if ((d != ' ') && (d != '\t')) extraneous++;
			}
			if ((ornament_count > 0) && (extraneous == 0)) return TRUE;
		}
	}
	return FALSE;

}
#line 1620 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
		case CODE_FENCE_OPEN_MDINTERPRETATION:
		case CODE_FENCE_CLOSE_MDINTERPRETATION:  
{
#line 1713 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if ((MarkdownVariations__supports(state->variation, INDENTED_CODE_BLOCKS_MARKDOWNFEATURE))
		&& (indentation)) return FALSE;
	if (MarkdownVariations__supports(state->variation, FENCED_CODE_BLOCKS_MARKDOWNFEATURE)) {
		if ((which == CODE_FENCE_OPEN_MDINTERPRETATION) && (state->fencing.material != 0))
			return FALSE;
		if ((which == CODE_FENCE_CLOSE_MDINTERPRETATION) && (state->fencing.material == 0))
			return FALSE;
		text_stream *info_string = text_details;
		inchar32_t c = Str__get_at(line, content_index);
		if ((which == CODE_FENCE_CLOSE_MDINTERPRETATION) && (state->fencing.material != c))
			return FALSE;
		if ((c == '`') || (c == '~')) {
			int post_count = 0;
			int j = content_index;
			for (; j<Str__len(line); j++) {
				inchar32_t d = Str__get_at(line, j);
				if (d == c) post_count++;
				else break;
			}
			if (post_count >= 3) {
				if ((which == CODE_FENCE_CLOSE_MDINTERPRETATION) &&
					(post_count < state->fencing.width)) return FALSE;
				
{
#line 1749 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	int ambiguous = FALSE, count = 0, escaped = FALSE;
	for (; j<Str__len(line); j++) {
		inchar32_t d = Str__get_at(line, j);
		if ((escaped == FALSE) && (d == '\\') &&
			(Characters__is_ASCII_punctuation(Str__get_at(line, j+1))))
			escaped = TRUE;
		else {
			if ((escaped == FALSE) && (d == '`') && (c == d)) ambiguous = TRUE;
			PUT_TO(info_string, d); count++;
			escaped = FALSE;
		}
	}
	Str__trim_white_space(info_string);
	if ((which == CODE_FENCE_CLOSE_MDINTERPRETATION) && (count > 0)) return FALSE;
	if (ambiguous == FALSE) {
		if (int_detail) *int_detail = post_count;
		return TRUE;
	}

}
#line 1735 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
			}
		}
	}
	return FALSE;

}
#line 1622 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
		case HTML_MDINTERPRETATION:              
{
#line 1790 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if ((MarkdownVariations__supports(state->variation, INDENTED_CODE_BLOCKS_MARKDOWNFEATURE))
		&& (indentation)) return FALSE;
	if (MarkdownVariations__supports(state->variation, HTML_BLOCKS_MARKDOWNFEATURE) == FALSE)
		return FALSE;
	inchar32_t c = Str__get_at(line, content_index);
	if (c != '<') return FALSE;

	int condition_type = 0; 

	int i = content_index+1; 
	TEMPORARY_TEXT(tag)
	for (; i<Str__len(line); i++) {
		inchar32_t c = Str__get_at(line, i);
		if ((c == ' ') || (c == '\t') || (c == '>')) break;
		PUT_TO(tag, c);
	}

	
{
#line 1837 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if ((Str__eq_insensitive(tag, TL_IS_2363)) ||
		(Str__eq_insensitive(tag, TL_IS_2364)) ||
		(Str__eq_insensitive(tag, TL_IS_2365)) ||
		(Str__eq_insensitive(tag, TL_IS_2366))) {
		condition_type = PRE_MDHTMLC; goto HTML_Start_Found;
	}

}
#line 1807 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	
{
#line 1845 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if (Str__begins_with(tag, TL_IS_2367)) {
		condition_type = COMMENT_MDHTMLC; goto HTML_Start_Found;
	}

}
#line 1808 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	
{
#line 1850 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if (Str__begins_with(tag, TL_IS_2368)) {
		condition_type = QUERY_MDHTMLC; goto HTML_Start_Found;
	}

}
#line 1809 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	
{
#line 1855 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if (Str__begins_with(tag, TL_IS_2369)) {
		condition_type = CDATA_MDHTMLC; goto HTML_Start_Found;
	}

}
#line 1810 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	
{
#line 1860 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if (Str__begins_with(tag, TL_IS_2370)) {
		condition_type = PLING_MDHTMLC; goto HTML_Start_Found;
	}

}
#line 1811 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;

	if (Str__get_first_char(tag) == '/') Str__delete_first_character(tag);
	for (int i=0; i<Str__len(tag); i++) {
		if (Str__get_at(tag, i) == '>') {
			Str__put_at(tag, i, 0); break;
		}
		if ((Str__get_at(tag, i) == '/') && (Str__get_at(tag, i+1) == '>')) {
			Str__put_at(tag, i, 0); break;
		}
	}

	
{
#line 1865 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if ((Str__eq_insensitive(tag, TL_IS_2371)) ||
		(Str__eq_insensitive(tag, TL_IS_2372)) ||
		(Str__eq_insensitive(tag, TL_IS_2373)) ||
		(Str__eq_insensitive(tag, TL_IS_2374)) ||
		(Str__eq_insensitive(tag, TL_IS_2375)) ||
		(Str__eq_insensitive(tag, TL_IS_2376)) ||
		(Str__eq_insensitive(tag, TL_IS_2377)) ||
		(Str__eq_insensitive(tag, TL_IS_2378)) ||
		(Str__eq_insensitive(tag, TL_IS_2379)) ||
		(Str__eq_insensitive(tag, TL_IS_2380)) ||
		(Str__eq_insensitive(tag, TL_IS_2381)) ||
		(Str__eq_insensitive(tag, TL_IS_2382)) ||
		(Str__eq_insensitive(tag, TL_IS_2383)) ||
		(Str__eq_insensitive(tag, TL_IS_2384)) ||
		(Str__eq_insensitive(tag, TL_IS_2385)) ||
		(Str__eq_insensitive(tag, TL_IS_2386)) ||
		(Str__eq_insensitive(tag, TL_IS_2387)) ||
		(Str__eq_insensitive(tag, TL_IS_2388)) ||
		(Str__eq_insensitive(tag, TL_IS_2389)) ||
		(Str__eq_insensitive(tag, TL_IS_2390)) ||
		(Str__eq_insensitive(tag, TL_IS_2391)) ||
		(Str__eq_insensitive(tag, TL_IS_2392)) ||
		(Str__eq_insensitive(tag, TL_IS_2393)) ||
		(Str__eq_insensitive(tag, TL_IS_2394)) ||
		(Str__eq_insensitive(tag, TL_IS_2395)) ||
		(Str__eq_insensitive(tag, TL_IS_2396)) ||
		(Str__eq_insensitive(tag, TL_IS_2397)) ||
		(Str__eq_insensitive(tag, TL_IS_2398)) ||
		(Str__eq_insensitive(tag, TL_IS_2399)) ||
		(Str__eq_insensitive(tag, TL_IS_2400)) ||
		(Str__eq_insensitive(tag, TL_IS_2401)) ||
		(Str__eq_insensitive(tag, TL_IS_2402)) ||
		(Str__eq_insensitive(tag, TL_IS_2403)) ||
		(Str__eq_insensitive(tag, TL_IS_2404)) ||
		(Str__eq_insensitive(tag, TL_IS_2405)) ||
		(Str__eq_insensitive(tag, TL_IS_2406)) ||
		(Str__eq_insensitive(tag, TL_IS_2407)) ||
		(Str__eq_insensitive(tag, TL_IS_2408)) ||
		(Str__eq_insensitive(tag, TL_IS_2409)) ||
		(Str__eq_insensitive(tag, TL_IS_2410)) ||
		(Str__eq_insensitive(tag, TL_IS_2411)) ||
		(Str__eq_insensitive(tag, TL_IS_2412)) ||
		(Str__eq_insensitive(tag, TL_IS_2413)) ||
		(Str__eq_insensitive(tag, TL_IS_2414)) ||
		(Str__eq_insensitive(tag, TL_IS_2415)) ||
		(Str__eq_insensitive(tag, TL_IS_2416)) ||
		(Str__eq_insensitive(tag, TL_IS_2417)) ||
		(Str__eq_insensitive(tag, TL_IS_2418)) ||
		(Str__eq_insensitive(tag, TL_IS_2419)) ||
		(Str__eq_insensitive(tag, TL_IS_2420)) ||
		(Str__eq_insensitive(tag, TL_IS_2421)) ||
		(Str__eq_insensitive(tag, TL_IS_2422)) ||
		(Str__eq_insensitive(tag, TL_IS_2423)) ||
		(Str__eq_insensitive(tag, TL_IS_2424)) ||
		(Str__eq_insensitive(tag, TL_IS_2425)) ||
		(Str__eq_insensitive(tag, TL_IS_2426)) ||
		(Str__eq_insensitive(tag, TL_IS_2427)) ||
		(Str__eq_insensitive(tag, TL_IS_2428)) ||
		(Str__eq_insensitive(tag, TL_IS_2429)) ||
		(Str__eq_insensitive(tag, TL_IS_2430)) ||
		(Str__eq_insensitive(tag, TL_IS_2431)) ||
		(Str__eq_insensitive(tag, TL_IS_2432))) {
		condition_type = MISCSINGLE_MDHTMLC; goto HTML_Start_Found;
	}

}
#line 1823 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	
{
#line 1936 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	Str__clear(tag);
	WRITE_TO(tag, "%S", line);
	Str__trim_white_space(tag);
	if (Str__get_first_char(tag) == '<') { Str__delete_first_character(tag); Str__trim_white_space(tag); }
	int valid = TRUE, closing = FALSE;
	if (Str__get_first_char(tag) == '/') { closing = TRUE; Str__delete_first_character(tag); }
	TEMPORARY_TEXT(tag_name)
	int i = 0;
	for (; i<Str__len(tag); i++) {
		inchar32_t c = Str__get_at(tag, i);
		if ((Characters__is_ASCII_letter(c)) ||
			((i > 0) && ((Characters__is_ASCII_digit(c)) || (c == '-'))))
			PUT_TO(tag_name, c);
		else break;
	}
	if (Str__len(tag_name) == 0) valid = FALSE;
	if ((Str__eq_insensitive(tag_name, TL_IS_2433)) ||
		(Str__eq_insensitive(tag_name, TL_IS_2434)) ||
		(Str__eq_insensitive(tag_name, TL_IS_2435)) ||
		(Str__eq_insensitive(tag_name, TL_IS_2436))) valid = FALSE;
	DISCARD_TEXT(tag_name)
	if (closing == FALSE) {
		while (TRUE) {
			inchar32_t c = Str__get_at(tag, i);
			if ((c != ' ') && (c != '\t')) break;
			i = MDBlockParser__advance_past_spacing(tag, i);
			c = Str__get_at(tag, i);
			if ((c == '_') || (c == ':') || (Characters__is_ASCII_letter(c))) {
				i++; c = Str__get_at(tag, i);
				while ((c == '_') || (c == ':') || (c == '.') || (c == '-') ||
					(Characters__is_ASCII_letter(c)) || (Characters__is_ASCII_digit(c))) {
					i++; c = Str__get_at(tag, i);
				}
				i = MDBlockParser__advance_past_spacing(tag, i);
				if (Str__get_at(tag, i) == '=') {
					i++;
					i = MDBlockParser__advance_past_spacing(tag, i);
					inchar32_t c = Str__get_at(tag, i);
					if (c == '\'') {
						i++; c = Str__get_at(tag, i);
						while ((c) && (c != '\'')) {
							i++; c = Str__get_at(tag, i);
						}
						if (c == 0) valid = FALSE;
						i++;
					} else if (c == '"') {
						i++; c = Str__get_at(tag, i);
						while ((c) && (c != '"')) {
							i++; c = Str__get_at(tag, i);
						}
						if (c == 0) valid = FALSE;
						i++;
					} else {
						int nc = 0;
						while ((c != 0) && (c != ' ') && (c != '\t') && (c != '\n') && (c != '"') &&
							(c != '\'') && (c != '=') && (c != '<') && (c != '>') && (c != '`')) {
							nc++; i++; c = Str__get_at(tag, i);
						}
						if (nc == 0) valid = FALSE;
						i++;
					}
					i = MDBlockParser__advance_past_spacing(tag, i);
				}
			} else break;
		}
	}
	if ((closing == FALSE) && (Str__get_at(tag, i) == '/')) i++;
	if (Str__get_at(tag, i) != '>') valid = FALSE; i++;
	i = MDBlockParser__advance_past_spacing(tag, i);
	if (Str__get_at(tag, i) != 0) valid = FALSE;
	if (valid) {
		condition_type = MISCPAIR_MDHTMLC; goto HTML_Start_Found;
	}

}
#line 1824 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;

	HTML_Start_Found: ;

	DISCARD_TEXT(tag)

	if (condition_type != 0) {
		if (int_detail) *int_detail = condition_type;
		return TRUE;
	}
	return FALSE;

}
#line 1623 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
		case CODE_BLOCK_MDINTERPRETATION:        
{
#line 2014 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if (MDBlockParser__latest_paragraph(state)) return FALSE;
	if (indentation) return TRUE;
	return FALSE;

}
#line 1624 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
		case FENCED_CODE_BLOCK_MDINTERPRETATION: 
{
#line 2019 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if (state->fencing.material != 0) return TRUE;
	return FALSE;

}
#line 1625 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
		case HTML_CONTINUATION_MDINTERPRETATION: 
{
#line 2023 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	if ((MDBlockParser__latest_HTML_block(state)) &&
		(state->HTML_end_condition != 0)) return TRUE;
	return FALSE;

}
#line 1626 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
		case LAZY_CONTINUATION_MDINTERPRETATION: return FALSE;
		default: return FALSE;
	}
}

#line 2031 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int MDBlockParser__advance_past_spacing(text_stream *tag, int i) {
	int newlines = 0;
	inchar32_t c = Str__get_at(tag, i);
	while ((c == ' ') || (c == '\t') || (c == '\n')) {
		if (c == '\n') {
			newlines++; if (newlines == 2) break;
		}
		i++; c = Str__get_at(tag, i);
	}
	return i;
}

#line 2049 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int MDBlockParser__remove_link_references(md_doc_state *state, markdown_item *at) {
	if (at->type == PARAGRAPH_MIT) {
		int matched_to = 0;
		while (matched_to >= 0) {
			matched_to = -1;
			text_stream *X = at->stashed;
			
{
#line 2071 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	int i = 0;
	while ((Str__get_at(X, i) == ' ') || (Str__get_at(X, i) == '\t')) i++;
	if (Str__get_at(X, i) == '[') {
		i++;
		int count = 0, ws_count = 0;
		TEMPORARY_TEXT(label)
		
{
#line 2099 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	for (; i<Str__len(X); i++) {
		inchar32_t c = Str__get_at(X, i);
		if ((c == '\\') && (Characters__is_ASCII_punctuation(Str__get_at(X, i+1)))) {
			i++; c = Str__get_at(X, i);
		} else if (c == ']') { i++; break; }
		else if (c == '[') { count = 0; break; }
		if ((c == ' ') || (c == '\t') || (c == '\n')) ws_count++;
		PUT_TO(label, c);
		count++;
	}

}
#line 2077 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
		if ((Str__get_at(X, i) == ':') && (count <= 999) && (ws_count < count)) {
			i++;
			i = MDBlockParser__advance_past_spacing(X, i);

			int valid = TRUE;

			TEMPORARY_TEXT(destination)
			TEMPORARY_TEXT(title)
			
{
#line 2111 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	inchar32_t c = Str__get_at(X, i);
	if (c == '<') {
		i++; c = Str__get_at(X, i);
		while ((c != 0) && (c != '\n')) {
			if ((c == '\\') && (Characters__is_ASCII_punctuation(Str__get_at(X, i+1)))) {
				i++; c = Str__get_at(X, i);
			} else if (c == '>') break;
			PUT_TO(destination, c);
			i++; c = Str__get_at(X, i);
		}
		if (Str__get_at(X, i) == '>') i++; else valid = FALSE;
	} else if ((c != 0) && (Characters__is_control_character(c) == FALSE)) {
		int bl = 0;
		while ((c != 0) && (c != ' ') && (Characters__is_control_character(c) == FALSE)) {
			if ((c == '\\') && (Characters__is_ASCII_punctuation(Str__get_at(X, i+1)))) {
				i++; c = Str__get_at(X, i);
			} else if (c == '(') bl++;
			else if (c == ')') { bl--; if (bl < 0) valid = FALSE; }
			PUT_TO(destination, c);
			i++; c = Str__get_at(X, i);
		}
		if (bl != 0) valid = FALSE;
	} else valid = FALSE;

	ws_count = i;
	while ((Str__get_at(X, i) == ' ') || (Str__get_at(X, i) == '\t')) i++;
	int stop_here = -1;
	if ((valid) && (Str__get_at(X, i) == '\n')) stop_here = i;
	i = MDBlockParser__advance_past_spacing(X, i);
	ws_count = i - ws_count;
	inchar32_t quot = 0;
	if (Str__get_at(X, i) == '"') quot = '"';
	if (Str__get_at(X, i) == '\'') quot = '\'';
	if ((ws_count > 0) && (quot)) {
		for (i++; i<Str__len(X); i++) {
			inchar32_t c = Str__get_at(X, i);
			if ((c == '\\') && (Characters__is_ASCII_punctuation(Str__get_at(X, i+1)))) {
				i++; c = Str__get_at(X, i);
			} else if (c == quot) break;
			PUT_TO(title, c);
		}
		if (Str__get_at(X, i) == quot) i++; else valid = FALSE;
	}
	while ((Str__get_at(X, i) == ' ') || (Str__get_at(X, i) == '\t')) i++;
	if ((Str__get_at(X, i) != 0) && (Str__get_at(X, i) != '\n')) valid = FALSE;
	i++;

	if ((valid == FALSE) && (stop_here >= 0)) { valid = TRUE; i = stop_here+1; }

}
#line 2086 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;

			if (valid) {
				Markdown__create(state->link_references, label, destination, title);
				matched_to = i;
			}
			DISCARD_TEXT(destination)
			DISCARD_TEXT(title)
		}
		DISCARD_TEXT(label)
	}

}
#line 2055 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
			if (matched_to > 0) {
				Str__delete_n_characters(at->stashed, matched_to);
				if (Str__len(at->stashed) == 0) {
					MDBlockParser__change_type(state, at, EMPTY_MIT);
					return TRUE;
				}
			}
		}
		if (MarkdownVariations__supports(state->variation, TABLES_MARKDOWNFEATURE))
			
{
#line 2177 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	text_stream *X = at->stashed;
	TEMPORARY_TEXT(line1)
	TEMPORARY_TEXT(line2)
	int remainder_at = -1;
	for (int i=0, counter=1; i<Str__len(X); i++) {
		inchar32_t c = Str__get_at(X, i);
		if (c == '\n') counter++;
		else if (counter == 1) PUT_TO(line1, c);
		else if (counter == 2) PUT_TO(line2, c);
		else if (counter == 3) { remainder_at = i; break; }
	}
	int cell_count1 = MDBlockParser__count_cells(line1, FALSE, NULL);
	int cell_count2 = MDBlockParser__count_cells(line2, TRUE, NULL);
	if (tracing_Markdown_parser) PRINT("Try as table: cells %d, %d\n", cell_count1, cell_count2);

	if ((cell_count1 == cell_count2) && (cell_count1 > 0)) {
		MDBlockParser__change_type(state, at, TABLE_MIT);
		Markdown__set_column_count(at, cell_count1);
		MDBlockParser__count_cells(line2, TRUE, at);
		MDBlockParser__count_cells(line1, FALSE, at);
		if (remainder_at > 0) {
			Str__clear(line1);
			for (int i=remainder_at; i<Str__len(X); i++) {
				inchar32_t c = Str__get_at(X, i);
				if (c == '\n') {
					MDBlockParser__count_cells(line1, FALSE, at);
					Str__clear(line1);
				} else {
					PUT_TO(line1, c);
				}
			}
			MDBlockParser__count_cells(line1, FALSE, at);
		}
	}
	DISCARD_TEXT(line1)
	DISCARD_TEXT(line2)

}
#line 2065 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	}
	return FALSE;
}

#line 2215 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int MDBlockParser__count_cells(text_stream *line, int is_delimiter_row,
	markdown_item *table_item) {
	int col_count = 0;
	if ((table_item) && (is_delimiter_row == FALSE)) {
		for (markdown_item *md = table_item->down->down; md; md = md->next) col_count++;
	}
	markdown_item *row_item = NULL;
	if (table_item) {
		row_item = Markdown__new_item(TABLE_ROW_MIT);
		Markdown__add_to(row_item, table_item);
	}
	int i = 0, edge_pipes = 0;
	while ((Str__get_at(line, i) == ' ') || (Str__get_at(line, i) == '\t')) i++;
	if (Str__get_at(line, i) == '|') { edge_pipes++; i++; }
	int j = Str__len(line) - 1;
	while ((Str__get_at(line, j) == ' ') || (Str__get_at(line, j) == '\t')) j--;
	if (Str__get_at(line, j) == '|') { edge_pipes++; j--; }
	int cell_count = 0, escaped = FALSE, cell_number = 0;
	TEMPORARY_TEXT(cell)
	for (int k = i; k <= j; k++) {
		inchar32_t c = Str__get_at(line, k);
		if ((escaped == FALSE) && (c == '\\')) {
			escaped = TRUE;
		} else {
			if ((escaped == FALSE) && (c == '|')) {
				if (cell_count == 0) cell_count = 2;
				else cell_count++;
				
{
#line 2265 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	Str__trim_white_space(cell);
	int from = 0, to = Str__len(cell) - 1, alignment = 0;
	if (is_delimiter_row) {
		if (Str__get_at(cell, from) == ':') {
			from++; alignment = 1;
			if (Str__get_at(cell, to) == ':') {
				to--; alignment = 3;
			}
		} else if (Str__get_at(cell, to) == ':') {
			to--; alignment = 2;
		}
		for (int i=from; i<=to; i++)
			if (Str__get_at(cell, i) != '-')
				return 0;
		if (table_item) {
			markdown_item *tc = Markdown__new_item(TABLE_COLUMN_MIT);
			Markdown__set_alignment(tc, alignment);
			Markdown__add_to(tc, row_item);
		}
	} else if (table_item) {
		if (cell_number < col_count) {
			markdown_item *cell_item = Markdown__new_item(TABLE_COLUMN_MIT);
			cell_item->stashed = Str__duplicate(cell);
			Markdown__add_to(cell_item, row_item);
		}
	}
	cell_number++;

}
#line 2242 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
				Str__clear(cell);
			} else {
				if (escaped) PUT_TO(cell, '\\');
				PUT_TO(cell, c);
			}
			escaped = FALSE;
		}
	}
	
{
#line 2265 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
	Str__trim_white_space(cell);
	int from = 0, to = Str__len(cell) - 1, alignment = 0;
	if (is_delimiter_row) {
		if (Str__get_at(cell, from) == ':') {
			from++; alignment = 1;
			if (Str__get_at(cell, to) == ':') {
				to--; alignment = 3;
			}
		} else if (Str__get_at(cell, to) == ':') {
			to--; alignment = 2;
		}
		for (int i=from; i<=to; i++)
			if (Str__get_at(cell, i) != '-')
				return 0;
		if (table_item) {
			markdown_item *tc = Markdown__new_item(TABLE_COLUMN_MIT);
			Markdown__set_alignment(tc, alignment);
			Markdown__add_to(tc, row_item);
		}
	} else if (table_item) {
		if (cell_number < col_count) {
			markdown_item *cell_item = Markdown__new_item(TABLE_COLUMN_MIT);
			cell_item->stashed = Str__duplicate(cell);
			Markdown__add_to(cell_item, row_item);
		}
	}
	cell_number++;

}
#line 2251 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
;
	DISCARD_TEXT(cell)
	if ((cell_count == 0) && (edge_pipes == 2)) cell_count = 1;
	if ((table_item) && (is_delimiter_row == FALSE)) {
		for (; cell_number < col_count; cell_number++) {
			markdown_item *cell_item = Markdown__new_item(TABLE_COLUMN_MIT);
			cell_item->stashed = Str__new();
			Markdown__add_to(cell_item, row_item);
		}
	}
	return cell_count;
}

#line 2301 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void MDBlockParser__gather_lists(md_doc_state *state, markdown_item *at) {
	if (at == NULL) return;
	for (markdown_item *c = at->down; c; c = c->next)
		MDBlockParser__gather_lists(state, c);
	for (markdown_item *c = at->down, *d = NULL; c; d = c, c = c->next) {
		if (MDBlockParser__in_same_list(c, c)) {
			int type = ORDERED_LIST_MIT;
			if (c->type == UNORDERED_LIST_ITEM_MIT) type = UNORDERED_LIST_MIT;
			markdown_item *list = Markdown__new_item(type);
			if (d) d->next = list; else at->down = list;
			list->down = c;
			while (MDBlockParser__in_same_list(c, c->next)) c = c->next;
			list->next = c->next;
			c->next = NULL;
			c = list;
		}
	}
}

#line 2320 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int MDBlockParser__in_same_list(markdown_item *A, markdown_item *B) {
	if ((A) && (B) &&
		(Markdown__get_item_flavour(A)) &&
		(Markdown__get_item_flavour(A) == Markdown__get_item_flavour(B)))
		return TRUE;
	return FALSE;
}

#line 2334 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void MDBlockParser__propagate_white_space_follows(md_doc_state *state, markdown_item *at) {
	if (at == NULL) return;
	for (markdown_item *c = at->down; c; c = c->next)
		MDBlockParser__propagate_white_space_follows(state, c);
	for (markdown_item *c = at->down; c; c = c->next)
		if ((c->next == NULL) && (c->whitespace_follows))
			MDBlockParser__mark_block_with_ws(state, at);
}

#line 2354 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void MDBlockParser__task_list_items(md_doc_state *state, markdown_item *at) {
	if (at == NULL) return;
	if ((at->type == ORDERED_LIST_ITEM_MIT) || (at->type == UNORDERED_LIST_ITEM_MIT)) {
		if ((at->down) && (at->down->type == PARAGRAPH_MIT)) {
			text_stream *X = at->down->stashed;
			int i=0;
			while ((Str__get_at(X, i) == ' ') || (Str__get_at(X, i) == '\t')) i++;
			if ((Str__get_at(X, i) == '[') && (Str__get_at(X, i+2) == ']')) {
				inchar32_t middle = Str__get_at(X, i+1);
				int ticked = NOT_APPLICABLE;
				if ((middle == 'x') || (middle == 'X')) ticked = TRUE;
				if ((middle == ' ') || (middle == '\t')) ticked = FALSE;
				if (ticked != NOT_APPLICABLE) {
					markdown_item *tickbox = Markdown__new_item(TICKBOX_MIT);
					Markdown__set_tick_state(tickbox, ticked);
					at->down->down = tickbox;
					i+=3;
					while ((Str__get_at(X, i) == ' ') || (Str__get_at(X, i) == '\t')) i++;
					Str__delete_n_characters(X, i);
				}
			}
		}
	}
	for (markdown_item *c = at->down; c; c = c->next)
		MDBlockParser__task_list_items(state, c);
}

#line 14 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
void MDInlineParser__inline_recursion(markdown_variation *variation,
	md_links_dictionary *link_refs, markdown_item *at) {
	if (at == NULL) return;
	if ((at->type == PARAGRAPH_MIT) ||
		(at->type == HEADING_MIT) ||
		((at->type == TABLE_COLUMN_MIT) && (Str__len(at->stashed) > 0))) {
		markdown_item *matter = MDInlineParser__inline(variation, link_refs, at->stashed);
		Markdown__add_to(matter, at);
	}
	for (markdown_item *c = at->down; c; c = c->next)
		MDInlineParser__inline_recursion(variation, link_refs, c);
}

#line 54 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
markdown_item *MDInlineParser__inline(markdown_variation *variation,
	md_links_dictionary *link_refs, text_stream *text) {
	markdown_item *owner = Markdown__new_item(MATERIAL_MIT);
	MDInlineParser__make_inline_chain(variation, owner, text);
	MDInlineParser__links_and_images(variation, link_refs, owner, FALSE);
	int mask = 0;
	if (MarkdownVariations__supports(variation, ASTERISK_EMPHASIS_MARKDOWNFEATURE))
		mask += ASTERISK_EMPHASIS_BIT;
	if (MarkdownVariations__supports(variation, UNDERSCORE_EMPHASIS_MARKDOWNFEATURE))
		mask += UNDERSCORE_EMPHASIS_BIT;
	if (MarkdownVariations__supports(variation, STRIKETHROUGH_MARKDOWNFEATURE))
		mask += TILDE_STRIKETHROUGH_BIT;
	if (MarkdownVariations__supports(variation, ALT_TEX_MARKDOWNFEATURE))
		mask += DOLLAR_TEX_BIT;
	if (MarkdownVariations__supports(variation, ALT_INWEB_LINKS_MARKDOWNFEATURE))
		mask += SLASHSLASH_LINK_BIT;
	if (mask) MDInlineParser__emphasis(variation, owner, mask);
	return owner;
}

#line 74 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
markdown_item *MDInlineParser__make_inline_chain(markdown_variation *variation,
	markdown_item *owner, text_stream *text) {
	int i = 0;
	while (Str__get_at(text, i) == ' ') i++;
	int from = i, escaped = FALSE;
	for (; i<Str__len(text); i++) {
		inchar32_t c = Str__get_at(text, i), next_c = Str__get_at(text, i+1);
		if ((escaped == FALSE) && (c == '\\') &&
			(Characters__is_ASCII_punctuation(next_c))) {
			escaped = TRUE;
		} else {
			if (escaped == FALSE) {
				
{
#line 124 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	inchar32_t btc = 0;
	if (MarkdownVariations__supports(variation, BACKTICKED_CODE_MARKDOWNFEATURE)) btc = '`';
	if (MarkdownVariations__supports(variation, STROKED_CODE_MARKDOWNFEATURE)) btc = '|';

	if (btc) {
		int count = MDInlineParser__backtick_string(text, i, btc);
		if (count > 0) {
			for (int j=i+count+1; j<Str__len(text); j++) {
				if (MDInlineParser__backtick_string(text, j, btc) == count) {
					if (i-1 >= from) {
						markdown_item *md = Markdown__new_slice(PLAIN_MIT, text, from, i-1);
						Markdown__add_to(md, owner);
					}
					
{
#line 151 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int start = i+count, end = j-1;
	text_stream *codespan = Str__new();
	int all_spaces = TRUE;
	for (int k=start; k<=end; k++) {
		inchar32_t c = Str__get_at(text, k);
		if (c == '\n') c = ' ';
		if (c != ' ') all_spaces = FALSE;
		PUT_TO(codespan, c);
	}
	if ((all_spaces == FALSE) && (Str__get_first_char(codespan) == ' ')
		 && (Str__get_last_char(codespan) == ' ')) {
		markdown_item *md = Markdown__new_slice(CODE_MIT, codespan, 1, Str__len(codespan)-2);
		Markdown__set_backtick_count(md, count);
		Markdown__add_to(md, owner);
	} else {
		markdown_item *md = Markdown__new_slice(CODE_MIT, codespan, 0, Str__len(codespan)-1);
		Markdown__set_backtick_count(md, count);
		Markdown__add_to(md, owner);
	}

}
#line 137 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
					i = j+count; from = j+count;
					goto ContinueOuter;
				}
			}
		}
	}

}
#line 86 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
				
{
#line 184 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (MarkdownVariations__supports(variation, TEX_MARKDOWNFEATURE)) {
		if (Str__get_at(text, i) == '$') {
			int j = i+1, count = 1;
			if (Str__get_at(text, j) == '$') j++, count++;
			for (; j<Str__len(text); j++) {
				if ((Str__get_at(text, j) == '$') &&
					((count == 1) || (Str__get_at(text, j+1) == '$'))) {
					if (i-1 >= from) {
						markdown_item *md = Markdown__new_slice(PLAIN_MIT, text, from, i-1);
						Markdown__add_to(md, owner);
					}
					
{
#line 205 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int start = i+count, end = j-1;
	markdown_item *md =
		Markdown__new_slice((count == 1)?TEX_MIT:DISPLAYED_TEX_MIT, Str__duplicate(text), start, end);
	Markdown__add_to(md, owner);

}
#line 195 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
					i = j+count; from = j+count;
					goto ContinueOuter;
				}
			}

		}
	}

}
#line 87 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
				
{
#line 213 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (MarkdownVariations__supports(variation, INWEB_LINKS_MARKDOWNFEATURE)) {
		inchar32_t pc = 0;
		if (i > 0) pc = Str__get_at(text, i-1);
		if ((pc != '/') && (pc != ':') &&
			(Str__get_at(text, i) == '/') && (Str__get_at(text, i+1) == '/')) {
			int j = i+2;
			for (; j<Str__len(text); j++) {
				if ((Str__get_at(text, j-1) != ':') &&
					(Str__get_at(text, j) == '/') && (Str__get_at(text, j+1) == '/')) {
					if (i-1 >= from) {
						markdown_item *md = Markdown__new_slice(PLAIN_MIT, text, from, i-1);
						Markdown__add_to(md, owner);
					}
					
{
#line 236 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int start = i+2, end = j-1;
	markdown_item *md = Markdown__new_item(INWEB_LINK_MIT);
	markdown_item *address_md = Markdown__new_slice(PLAIN_MIT, Str__duplicate(text), start, end);
	Markdown__add_to(address_md, md);
	Markdown__add_to(md, owner);

}
#line 226 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
					i = j+2; from = j+2;
					goto ContinueOuter;
				}
			}

		}
	}

}
#line 88 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
				
{
#line 246 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (MarkdownVariations__supports(variation, INDEXING_MARKS_MARKDOWNFEATURE)) {
		if (Str__get_at(text, i) == '^') {
			int j = i+1, count = 1;
			if (Str__get_at(text, j) == '^') j++, count++;
			if (Str__get_at(text, j) == '^') j++, count++;
			if (Str__get_at(text, j) == '{') {
				TEMPORARY_TEXT(lemma)
				j++;
				int escaped = FALSE, end_found = FALSE;
				while (Str__get_at(text, j)) {
					if ((escaped == FALSE) && (Str__get_at(text, j) == '\\'))
						escaped = TRUE;
					else {
						if ((escaped == FALSE) && (Str__get_at(text, j) == '}')) {
							end_found = TRUE; break;
						}
						PUT_TO(lemma, Str__get_at(text, j));
						escaped = FALSE;
					}
					j++;
				}
				if (end_found) {
					if (i-1 >= from) {
						markdown_item *md = Markdown__new_slice(PLAIN_MIT, text, from, i-1);
						Markdown__add_to(md, owner);
					}
					
{
#line 282 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	markdown_item *md = Markdown__new_item(INDEX_MARKER_MIT);
	md->stashed = Str__duplicate(lemma);
	md->details = count;
	Markdown__add_to(md, owner);
	if (count == 1) {
		markdown_item *md = Markdown__new_slice(PLAIN_MIT, Str__duplicate(lemma), 0, Str__len(lemma)-1);
		Markdown__add_to(md, owner);
	}

}
#line 272 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
					i = j; from = j+1;
				}
				DISCARD_TEXT(lemma)
				if (end_found) goto ContinueOuter;
			}
		}
	}

}
#line 89 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
				
{
#line 292 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (Str__get_at(text, i) == '<') {
		for (int j=i+1; j<Str__len(text); j++) {
			inchar32_t c = Str__get_at(text, j);
			if (c == '>') {
				int link_from = i+1, link_to = j-1, count = j-i+1;
				if (tracing_Markdown_parser) {
					text_stream *OUT = STDOUT;
					WRITE("Investigating potential autolink: ");
					for (int k=i; k<=j; k++) PUT(Str__get_at(text, k));
					WRITE("\n");
				}
				if (MarkdownVariations__supports(variation, WEB_AUTOLINKS_MARKDOWNFEATURE))
					
{
#line 334 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int colon_at = -1;
	for (int k=link_from; k<=link_to; k++) if (Str__get_at(text, k) == ':') { colon_at = k; break; }
	if (colon_at >= 0) {
		int scheme_valid = TRUE;
		
{
#line 361 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int scheme_length = colon_at - link_from;
	if ((scheme_length < 2) || (scheme_length > 32)) scheme_valid = FALSE;
	for (int i=link_from; i<colon_at; i++) {
		inchar32_t c = Str__get_at(text, i);
		if (!((Characters__is_ASCII_letter(c)) ||
			((i > link_from) &&
				((Characters__is_ASCII_digit(c)) || (c == '+') || (c == '-') || (c == '.')))))
			scheme_valid = FALSE;
	}

}
#line 338 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
		int link_valid = TRUE;
		
{
#line 372 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	for (int i=colon_at+1; i<=link_to; i++) {
		inchar32_t c = Str__get_at(text, i);
		if ((c == '<') || (c == '>') || (c == ' ') ||
			(Characters__is_control_character(c)))
			link_valid = FALSE;
	}

}
#line 340 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
		if ((scheme_valid) && (link_valid)) {
			if (i-1 >= from) {
				markdown_item *md = Markdown__new_slice(PLAIN_MIT, text, from, i-1);
				Markdown__add_to(md, owner);
			}
			markdown_item *md = Markdown__new_slice(URI_AUTOLINK_MIT,
				text, link_from, link_to);
			Markdown__add_to(md, owner);
			i = link_to+1; from = link_to+2;
			if (tracing_Markdown_parser) PRINT("Found URI from = %c\n", Markdown__get_at(md, from));
			goto ContinueOuter;
		} else if (tracing_Markdown_parser) {
			if (scheme_valid == FALSE) PRINT("Colon suggested URI but scheme invalid\n");
			if (link_valid == FALSE) PRINT("Colon suggested URI but link invalid\n");
		}
	} else {
		if (tracing_Markdown_parser) PRINT("Not a URI: no colon\n");
	}

}
#line 304 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
				if (MarkdownVariations__supports(variation, EMAIL_AUTOLINKS_MARKDOWNFEATURE))
					
{
#line 380 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int atsign_at = -1;
	for (int k=link_from; k<=link_to; k++) if (Str__get_at(text, k) == '@') { atsign_at = k; break; }
	if (atsign_at >= 0) {
		int username_valid = TRUE;
		
{
#line 412 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int username_length = atsign_at - link_from;
	if (username_length < 1) username_valid = FALSE;
	for (int i=link_from; i<atsign_at; i++) {
		inchar32_t c = Str__get_at(text, i);
		if (!((Characters__is_ASCII_letter(c)) ||
				(Characters__is_ASCII_digit(c)) ||
				(c == '.') ||
				(c == '!') ||
				(c == '#') ||
				(c == '$') ||
				(c == '%') ||
				(c == '&') ||
				(c == '\'') ||
				(c == '*') ||
				(c == '+') ||
				(c == '/') ||
				(c == '=') ||
				(c == '?') ||
				(c == '^') ||
				(c == '_') ||
				(c == '`') ||
				(c == '{') ||
				(c == '|') ||
				(c == '}') ||
				(c == '~') ||
				(c == '-')))
			username_valid = FALSE;
	}

}
#line 384 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
		int domain_valid = TRUE;
		
{
#line 442 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int segment_length = 0;
	for (int i=atsign_at+1; i<=link_to; i++) {
		inchar32_t c = Str__get_at(text, i);
		if (segment_length == 0) {
			if (!((Characters__is_ASCII_letter(c)) || (Characters__is_ASCII_digit(c))))
				domain_valid = FALSE;
		} else {
			if (c == '.') { segment_length = 0; continue; }
			if (c == '-') {
				if ((Str__get_at(text, i+1) == 0) || (Str__get_at(text, i+1) == '.'))
					domain_valid = FALSE;
			} else if (!((Characters__is_ASCII_letter(c)) || (Characters__is_ASCII_digit(c))))
				domain_valid = FALSE;
		}
		segment_length++;
		if (segment_length >= 64) domain_valid = FALSE;
	}
	if (segment_length >= 64) domain_valid = FALSE;

}
#line 386 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
		if ((username_valid) && (domain_valid)) {
			if (i-1 >= from) {
				markdown_item *md = Markdown__new_slice(PLAIN_MIT, text, from, i-1);
				Markdown__add_to(md, owner);
			}
			markdown_item *md = Markdown__new_slice(EMAIL_AUTOLINK_MIT,
				text, link_from, link_to);
			Markdown__set_add_protocol_state(md, TRUE);
			Markdown__add_to(md, owner);
			i = j+count; from = j+count;
			if (tracing_Markdown_parser) PRINT("Found email\n");
			goto ContinueOuter;
		} else if (tracing_Markdown_parser) {
			if (username_valid == FALSE) PRINT("At suggested email but username invalid\n");
			if (domain_valid == FALSE) PRINT("At suggested email but domain invalid\n");
		}
	} else {
		if (tracing_Markdown_parser) PRINT("Not an email: no at-sign\n");
	}

}
#line 306 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
				break;
			}
			if ((c == '<') ||
				(Characters__is_Unicode_whitespace(c)) ||
				(Characters__is_control_character(c)))
				break;
		}
	}
	if (MarkdownVariations__supports(variation, EXTENDED_AUTOLINKS_MARKDOWNFEATURE)) {
		if ((MDInlineParser__extended_autolink_domain_char(Str__get_at(text, i))) &&
			((i == 0) ||
				(Str__get_at(text, i-1) == '\n') ||
				(Str__get_at(text, i-1) == '*') ||
				(Str__get_at(text, i-1) == '_') ||
				(Str__get_at(text, i-1) == '~') ||
				((Str__get_at(text, i-1) == '(') && (Str__get_at(text, i-2) != ']')) ||
				(Characters__is_Unicode_whitespace(Str__get_at(text, i-1)))))
					
{
#line 468 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int domain_from = i, to = i;
	int add_protocol = FALSE, email_address = FALSE, email_required = FALSE, xmpp = FALSE;
	
{
#line 488 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if ((Str__get_at(text, domain_from) == 'w') &&
		(Str__get_at(text, domain_from+1) == 'w') &&
		(Str__get_at(text, domain_from+2) == 'w') &&
		(Str__get_at(text, domain_from+3) == '.') &&
		(MDInlineParser__extended_autolink_domain_char(Str__get_at(text, domain_from+4)))) {
		add_protocol = TRUE;
		to = domain_from+4;
	} else if ((Str__get_at(text, domain_from) == 'm') &&
		(Str__get_at(text, domain_from+1) == 'a') &&
		(Str__get_at(text, domain_from+2) == 'i') &&
		(Str__get_at(text, domain_from+3) == 'l') &&
		(Str__get_at(text, domain_from+4) == 't') &&
		(Str__get_at(text, domain_from+5) == 'o') &&
		(Str__get_at(text, domain_from+6) == ':') &&
		(MDInlineParser__extended_autolink_domain_char(Str__get_at(text, domain_from+7)))) {
		to = domain_from+7; email_required = TRUE;
	} else if ((Str__get_at(text, domain_from) == 'x') &&
		(Str__get_at(text, domain_from+1) == 'm') &&
		(Str__get_at(text, domain_from+2) == 'p') &&
		(Str__get_at(text, domain_from+3) == 'p') &&
		(Str__get_at(text, domain_from+4) == ':') &&
		(MDInlineParser__extended_autolink_domain_char(Str__get_at(text, domain_from+5)))) {
		to = domain_from+5; email_required = TRUE; xmpp = TRUE;
	} else if ((Str__get_at(text, domain_from) == 'h') &&
		(Str__get_at(text, domain_from+1) == 't') &&
		(Str__get_at(text, domain_from+2) == 't') &&
		(Str__get_at(text, domain_from+3) == 'p') &&
		(Str__get_at(text, domain_from+4) == ':') &&
		(Str__get_at(text, domain_from+5) == '/') &&
		(Str__get_at(text, domain_from+6) == '/') &&
		(MDInlineParser__extended_autolink_domain_char(Str__get_at(text, domain_from+7)))) {
		to = domain_from+7;
	} else if ((Str__get_at(text, domain_from) == 'h') &&
		(Str__get_at(text, domain_from+1) == 't') &&
		(Str__get_at(text, domain_from+2) == 't') &&
		(Str__get_at(text, domain_from+3) == 'p') &&
		(Str__get_at(text, domain_from+4) == 's') &&
		(Str__get_at(text, domain_from+5) == ':') &&
		(Str__get_at(text, domain_from+6) == '/') &&
		(Str__get_at(text, domain_from+7) == '/') &&
		(MDInlineParser__extended_autolink_domain_char(Str__get_at(text, domain_from+8)))) {
		to = domain_from+8;
	}

}
#line 470 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
	if ((email_required) || (to == domain_from)) 
{
#line 533 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int j = to;
	while ((MDInlineParser__extended_autolink_email_char(Str__get_at(text, j))) ||
		(Str__get_at(text, j) == '+') ||
		(Str__get_at(text, j) == '.')) j++;
	if ((j > to) && (Str__get_at(text, j) == '@')) {
		to = j+1; email_address = TRUE;
		if (email_required == FALSE) add_protocol = TRUE;
	}

}
#line 471 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
	if (((email_required == FALSE) || (email_address)) && (to > domain_from)) {
		if (tracing_Markdown_parser) {
			PRINT("Found valid extended autolink prefix: ");
			for (int j=domain_from; j<=to; j++) PUT_TO(STDOUT, Str__get_at(text, j));
			PRINT("\n");
		}
		
{
#line 543 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (email_address) {
		while (TRUE) {
			if (MDInlineParser__extended_autolink_email_char(Str__get_at(text, to+1))) to++;
			else if ((Str__get_at(text, to+1) == '.') && (Str__get_at(text, to) != '.')) to++;
			else break;
		}
	} else {
		while (TRUE) {
			if (MDInlineParser__extended_autolink_domain_char(Str__get_at(text, to+1))) to++;
			else if ((Str__get_at(text, to+1) == '.') && (Str__get_at(text, to) != '.')) to++;
			else break;
		}
	}
	if (Str__get_at(text, to) == '.') to--;

}
#line 478 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
		int domain_name_invalid = FALSE;
		
{
#line 559 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int dot_count = 0;
	for (int j=domain_from; j<=to; j++) if (Str__get_at(text, j) == '.') dot_count++;
	if (dot_count == 0) domain_name_invalid = TRUE;
	if (email_address) {
		if ((Str__get_at(text, to) == '_') || (Str__get_at(text, to) == '-'))
			domain_name_invalid = TRUE;
	} else {
		for (int j=domain_from, dots_passed=0; j<=to; j++) {
			inchar32_t c = Str__get_at(text, j);
			if (c == '.') dots_passed++;
			if ((c == '_') && (dots_passed >= dot_count - 2)) domain_name_invalid = TRUE;
		}
	}

}
#line 480 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
		if (domain_name_invalid == FALSE) {
			
{
#line 574 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int domain_to = to;
	if (email_address == FALSE) {
		while ((Str__get_at(text, to+1) != 0) && (Str__get_at(text, to+1) != '<') &&
			(Characters__is_Unicode_whitespace(Str__get_at(text, to+1)) == FALSE)) to++;
		while (MDInlineParser__extended_autolink_trailing_punctuation_char(Str__get_at(text, to))) to--;
	} else if (xmpp) {
		if (Str__get_at(text, to+1) == '/') {
			to++;
			while (MDInlineParser__extended_autolink_xmpp_resource_char(Str__get_at(text, to+1))) to++;
		}
	}
	while (TRUE) {
		int initial_to = to;
		if (Str__get_at(text, to) == ')') {
			int bl = 0;
			for (int j=domain_to+1; j<=to; j++) {
				if (Str__get_at(text, j) == '(') bl++;
				if (Str__get_at(text, j) == ')') bl--;
				if (bl < 0) { to = j-1; break; }
			}
		} else if (Str__get_at(text, to) == ';') {
			int b = to-1;
			while (Characters__isalnum(Str__get_at(text, b))) b--;
			if (Str__get_at(text, b) == '#') b--;
			if (Str__get_at(text, b) == '&') to = b-1;
		}
		if (to == initial_to) break;
	}

}
#line 482 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
			
{
#line 604 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (i-1 >= from) {
		markdown_item *md = Markdown__new_slice(PLAIN_MIT, text, from, i-1);
		Markdown__add_to(md, owner);
	}
	int link_from = domain_from, link_to = to;
	i = link_to; from = link_to+1;
	int type = URI_AUTOLINK_MIT;
	if (email_address) type = EMAIL_AUTOLINK_MIT;
	if (xmpp) type = XMPP_AUTOLINK_MIT;
	markdown_item *md = Markdown__new_slice(type,
		text, link_from, link_to);
	Markdown__set_add_protocol_state(md, add_protocol);
	Markdown__add_to(md, owner);
	if (tracing_Markdown_parser) {
		PRINT("Found extended autolink ");
		for (int j=domain_from; j<=to; j++) PUT_TO(STDOUT, Str__get_at(text, j));
		PRINT("\n");
	}
	goto ContinueOuter;

}
#line 483 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
		}
	}

}
#line 324 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
	}

}
#line 90 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
				
{
#line 662 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (MarkdownVariations__supports(variation, INLINE_HTML_MARKDOWNFEATURE)) {
		int filter = NOT_APPLICABLE;
		if (Str__get_at(text, i) == '<') {
			switch (Str__get_at(text, i+1)) {
				case '?': 
{
#line 688 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	for (int j = i+3; j<Str__len(text); j++)
		if ((Str__get_at(text, j) == '?') && (Str__get_at(text, j+1) == '>')) {
			int tag_from = i, tag_to = j+1;
			
{
#line 830 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (i-1 >= from) {
		markdown_item *md = Markdown__new_slice(PLAIN_MIT, text, from, i-1);
		Markdown__add_to(md, owner);
	}
	markdown_item *md = Markdown__new_slice(INLINE_HTML_MIT, text, tag_from, tag_to);
	if (filter == TRUE) Markdown__set_filtered_state(md, TRUE);
	Markdown__add_to(md, owner);
	i = tag_to; from = tag_to + 1;
	if (tracing_Markdown_parser) PRINT("Found raw HTML\n");
	goto ContinueOuter;

}
#line 691 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
		}

}
#line 666 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
; break;
				case '!':
					if ((Str__get_at(text, i+2) == '-') && (Str__get_at(text, i+3) == '-'))
						
{
#line 697 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int bad_start = FALSE;
	if (Str__get_at(text, i+4) == '>') bad_start = TRUE;
	if ((Str__get_at(text, i+4) == '-') && (Str__get_at(text, i+5) == '>')) bad_start = TRUE;
	if (bad_start == FALSE)
		for (int j = i+4; j<Str__len(text); j++)
			if ((Str__get_at(text, j) == '-') && (Str__get_at(text, j+1) == '-')) {
				if (Str__get_at(text, j+2) == '>') {
					int tag_from = i, tag_to = j+2;
					
{
#line 830 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (i-1 >= from) {
		markdown_item *md = Markdown__new_slice(PLAIN_MIT, text, from, i-1);
		Markdown__add_to(md, owner);
	}
	markdown_item *md = Markdown__new_slice(INLINE_HTML_MIT, text, tag_from, tag_to);
	if (filter == TRUE) Markdown__set_filtered_state(md, TRUE);
	Markdown__add_to(md, owner);
	i = tag_to; from = tag_to + 1;
	if (tracing_Markdown_parser) PRINT("Found raw HTML\n");
	goto ContinueOuter;

}
#line 705 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
				}
				break;
			}

}
#line 669 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
					if ((Str__get_at(text, i+2) == '[') && (Str__get_at(text, i+3) == 'C') &&
						(Str__get_at(text, i+4) == 'D') && (Str__get_at(text, i+5) == 'A') &&
						(Str__get_at(text, i+6) == 'T') && (Str__get_at(text, i+7) == 'A') &&
						(Str__get_at(text, i+8) == '['))
						
{
#line 722 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	for (int j = i+10; j<Str__len(text); j++)
		if ((Str__get_at(text, j) == ']') && (Str__get_at(text, j+1) == ']') &&
			(Str__get_at(text, j+2) == '>')) {
			int tag_from = i, tag_to = j+2;
			
{
#line 830 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (i-1 >= from) {
		markdown_item *md = Markdown__new_slice(PLAIN_MIT, text, from, i-1);
		Markdown__add_to(md, owner);
	}
	markdown_item *md = Markdown__new_slice(INLINE_HTML_MIT, text, tag_from, tag_to);
	if (filter == TRUE) Markdown__set_filtered_state(md, TRUE);
	Markdown__add_to(md, owner);
	i = tag_to; from = tag_to + 1;
	if (tracing_Markdown_parser) PRINT("Found raw HTML\n");
	goto ContinueOuter;

}
#line 726 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
		}

}
#line 674 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
					if (Characters__is_ASCII_letter(Str__get_at(text, i+2)))
						
{
#line 713 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	for (int j = i+2; j<Str__len(text); j++)
		if (Str__get_at(text, j) == '>') {
			int tag_from = i, tag_to = j;
			
{
#line 830 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (i-1 >= from) {
		markdown_item *md = Markdown__new_slice(PLAIN_MIT, text, from, i-1);
		Markdown__add_to(md, owner);
	}
	markdown_item *md = Markdown__new_slice(INLINE_HTML_MIT, text, tag_from, tag_to);
	if (filter == TRUE) Markdown__set_filtered_state(md, TRUE);
	Markdown__add_to(md, owner);
	i = tag_to; from = tag_to + 1;
	if (tracing_Markdown_parser) PRINT("Found raw HTML\n");
	goto ContinueOuter;

}
#line 716 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
		}

}
#line 676 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
					break;
				case '/': 
{
#line 742 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int at = i+2;
	
{
#line 751 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	inchar32_t c = Str__get_at(text, at);
	if (Characters__is_ASCII_letter(c) == FALSE) goto NotATag;
	TEMPORARY_TEXT(tag)
	while ((c == '-') || (Characters__is_ASCII_letter(c)) || (Characters__is_ASCII_digit(c))) {
		PUT_TO(tag, c);
		c = Str__get_at(text, ++at);
	}
	if ((filter == FALSE) &&
		(MarkdownVariations__supports(variation, DISALLOWED_RAW_HTML_MARKDOWNFEATURE)) &&
		(Markdown__tag_should_be_filtered(tag))) filter = TRUE;
	DISCARD_TEXT(tag)

}
#line 743 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
	
{
#line 818 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int line_ending_count = 0;
	while (TRUE) {
		inchar32_t c = Str__get_at(text, at++);
		if (c == '\n') {
			line_ending_count++;
			if (line_ending_count == 2) break;
		}
		if ((c != ' ') && (c != '\t') && (c != '\n')) break;
	}
	at--;

}
#line 744 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
	if (Str__get_at(text, at) == '>') {
		int tag_from = i, tag_to = at;
		
{
#line 830 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (i-1 >= from) {
		markdown_item *md = Markdown__new_slice(PLAIN_MIT, text, from, i-1);
		Markdown__add_to(md, owner);
	}
	markdown_item *md = Markdown__new_slice(INLINE_HTML_MIT, text, tag_from, tag_to);
	if (filter == TRUE) Markdown__set_filtered_state(md, TRUE);
	Markdown__add_to(md, owner);
	i = tag_to; from = tag_to + 1;
	if (tracing_Markdown_parser) PRINT("Found raw HTML\n");
	goto ContinueOuter;

}
#line 747 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
	}

}
#line 678 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
; break;
				default: 
{
#line 730 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int at = i+1;
	filter = FALSE;
	
{
#line 751 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	inchar32_t c = Str__get_at(text, at);
	if (Characters__is_ASCII_letter(c) == FALSE) goto NotATag;
	TEMPORARY_TEXT(tag)
	while ((c == '-') || (Characters__is_ASCII_letter(c)) || (Characters__is_ASCII_digit(c))) {
		PUT_TO(tag, c);
		c = Str__get_at(text, ++at);
	}
	if ((filter == FALSE) &&
		(MarkdownVariations__supports(variation, DISALLOWED_RAW_HTML_MARKDOWNFEATURE)) &&
		(Markdown__tag_should_be_filtered(tag))) filter = TRUE;
	DISCARD_TEXT(tag)

}
#line 732 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
	
{
#line 764 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	while (TRUE) {
		int start_at = at;
		
{
#line 818 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int line_ending_count = 0;
	while (TRUE) {
		inchar32_t c = Str__get_at(text, at++);
		if (c == '\n') {
			line_ending_count++;
			if (line_ending_count == 2) break;
		}
		if ((c != ' ') && (c != '\t') && (c != '\n')) break;
	}
	at--;

}
#line 766 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
		if (at == start_at) break;
		inchar32_t c = Str__get_at(text, at);
		if ((c == '_') || (c == ':') || (Characters__is_ASCII_letter(c))) {
			while ((c == '_') || (c == ':') || (c == '.') || (c == '-') ||
				(Characters__is_ASCII_letter(c)) || (Characters__is_ASCII_digit(c)))
				c = Str__get_at(text, ++at);
			int start_value_at = at;
			
{
#line 818 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int line_ending_count = 0;
	while (TRUE) {
		inchar32_t c = Str__get_at(text, at++);
		if (c == '\n') {
			line_ending_count++;
			if (line_ending_count == 2) break;
		}
		if ((c != ' ') && (c != '\t') && (c != '\n')) break;
	}
	at--;

}
#line 774 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
			if (Str__get_at(text, at) != '=') {
				at = start_value_at; goto DoneValueSpecification;
			}
			at++;
			
{
#line 818 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int line_ending_count = 0;
	while (TRUE) {
		inchar32_t c = Str__get_at(text, at++);
		if (c == '\n') {
			line_ending_count++;
			if (line_ending_count == 2) break;
		}
		if ((c != ' ') && (c != '\t') && (c != '\n')) break;
	}
	at--;

}
#line 779 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
			
{
#line 800 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (Str__get_at(text, at) == '\'') {
		int k = at + 1;
		while ((Str__get_at(text, k) != '\'') && (Str__get_at(text, k) != 0))
			k++;
		if (Str__get_at(text, k) == '\'') { at = k+1; goto DoneValueSpecification; }
		at = start_value_at; goto DoneValueSpecification;
	}

}
#line 780 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
			
{
#line 809 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (Str__get_at(text, at) == '"') {
		int k = at + 1;
		while ((Str__get_at(text, k) != '"') && (Str__get_at(text, k) != 0))
			k++;
		if (Str__get_at(text, k) == '"') { at = k+1; goto DoneValueSpecification; }
		at = start_value_at; goto DoneValueSpecification;
	}

}
#line 781 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
			
{
#line 788 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int k = at;
	while (TRUE) {
		inchar32_t c = Str__get_at(text, k);
		if ((c == ' ') || (c == '\t') || (c == '\n') || (c == '"') || (c == '\'') ||
			(c == '=') || (c == '<') || (c == '>') || (c == '`') || (c == 0))
			break;
		k++;
	}
	if (k == at) { at = start_value_at; goto DoneValueSpecification; }
	at = k; goto DoneValueSpecification;

}
#line 782 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
			DoneValueSpecification: ;
		} else { at = start_at; break; }
	}

}
#line 733 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
	
{
#line 818 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int line_ending_count = 0;
	while (TRUE) {
		inchar32_t c = Str__get_at(text, at++);
		if (c == '\n') {
			line_ending_count++;
			if (line_ending_count == 2) break;
		}
		if ((c != ' ') && (c != '\t') && (c != '\n')) break;
	}
	at--;

}
#line 734 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
	if (Str__get_at(text, at) == '/') at++;
	if (Str__get_at(text, at) == '>') {
		int tag_from = i, tag_to = at;
		
{
#line 830 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (i-1 >= from) {
		markdown_item *md = Markdown__new_slice(PLAIN_MIT, text, from, i-1);
		Markdown__add_to(md, owner);
	}
	markdown_item *md = Markdown__new_slice(INLINE_HTML_MIT, text, tag_from, tag_to);
	if (filter == TRUE) Markdown__set_filtered_state(md, TRUE);
	Markdown__add_to(md, owner);
	i = tag_to; from = tag_to + 1;
	if (tracing_Markdown_parser) PRINT("Found raw HTML\n");
	goto ContinueOuter;

}
#line 738 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
	}

}
#line 679 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
; break;
			}
			NotATag: ;
		}
	}

}
#line 91 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
			}
			
{
#line 842 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (Str__get_at(text, i) == '\n') {
		int soak = 0;
		if (Str__get_at(text, i-1) == '\\') soak = 2;
		int preceding_spaces = 0;
		while (Str__get_at(text, i-1-preceding_spaces) == ' ') preceding_spaces++;
		if (preceding_spaces >= 2) soak = preceding_spaces+1;
		if (soak > 0) {
			if (i-soak >= from) {
				markdown_item *md = Markdown__new_slice(PLAIN_MIT, text, from, i-soak);
				Markdown__add_to(md, owner);
			}
			markdown_item *md = Markdown__new_slice(LINE_BREAK_MIT, TL_IS_2437, 0, 1);
			Markdown__add_to(md, owner);
		} else {
			if (i-preceding_spaces-1 >= from) {
				markdown_item *md = Markdown__new_slice(PLAIN_MIT, text, from, i-preceding_spaces-1);
				Markdown__add_to(md, owner);
			}
			markdown_item *md = Markdown__new_slice(SOFT_BREAK_MIT, TL_IS_2438, 0, 0);
			Markdown__add_to(md, owner);
		}
		i++;
		while (Str__get_at(text, i) == ' ') i++;
		from = i;
		i--;
		if (tracing_Markdown_parser) PRINT("Found line break\n");
		goto ContinueOuter;
	}

}
#line 93 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
			ContinueOuter: ;
			escaped = FALSE;
		}
	}
	if (from <= Str__len(text)-1) {
		int to = Str__len(text)-1;
		while (Str__get_at(text, to) == ' ') to--;
		if (to >= from) {
			markdown_item *md = Markdown__new_slice(PLAIN_MIT, text, from, to);
			Markdown__add_to(md, owner);
		}
	}
	return owner;
}

#line 115 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int MDInlineParser__backtick_string(text_stream *text, int at, inchar32_t btc) {
	int count = 0;
	while (Str__get_at(text, at + count) == btc) count++;
	if (count == 0) return 0;
	if ((at > 0) && (Str__get_at(text, at - 1) == btc)) return 0;
	return count;
}

#line 629 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int MDInlineParser__extended_autolink_domain_char(inchar32_t c) {
	if ((Characters__isalnum(c)) || (c == '_') || (c == '-')) return TRUE;
	return FALSE;
}

#line 638 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int MDInlineParser__extended_autolink_email_char(inchar32_t c) {
	if ((Characters__isalnum(c)) || (c == '_') || (c == '-')) return TRUE;
	return FALSE;
}

#line 646 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int MDInlineParser__extended_autolink_xmpp_resource_char(inchar32_t c) {
	if ((Characters__isalnum(c)) || (c == '@') || (c == '.')) return TRUE;
	return FALSE;
}

#line 655 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int MDInlineParser__extended_autolink_trailing_punctuation_char(inchar32_t c) {
	if ((c == '?') || (c == '!') || (c == ',') || (c == '.') ||
		(c == ':') || (c == '*') || (c == '_') || (c == '~')) return TRUE;
	return FALSE;
}

#line 893 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
void MDInlineParser__links_and_images(markdown_variation *variation,
	md_links_dictionary *link_refs, markdown_item *owner, int images_only) {
	if (owner == NULL) return;
	if ((MarkdownVariations__supports(variation, LINKS_MARKDOWNFEATURE) == FALSE) &&
		(MarkdownVariations__supports(variation, IMAGES_MARKDOWNFEATURE) == FALSE) &&
		(MarkdownVariations__supports(variation, FOOTNOTES_MARKDOWNFEATURE) == FALSE))
		return;
	if (tracing_Markdown_parser) {
		PRINT("Beginning link/image pass:\n");
		Markdown__debug_subtree(STDOUT, owner);
	}
	md_charpos leftmost_pos = Markdown__left_edge_of(owner->down);
	while (TRUE) {
		if (tracing_Markdown_parser) {
			if (Markdown__somewhere(leftmost_pos)) {
				PRINT("Link/image notation scan from %c\n",
					Markdown__get(leftmost_pos));
				Markdown__debug_subtree(STDOUT, leftmost_pos.md);
			} else {
				PRINT("Link/image notation scan from start\n");
			}
		}
		md_link_parse found = MDInlineParser__first_valid_link(variation,
			link_refs, leftmost_pos, Markdown__nowhere(), images_only, FALSE);
		if (found.is_link == NOT_APPLICABLE) break;
		md_link_dictionary_entry *ref = found.link_reference;
		if (tracing_Markdown_parser) {
			PRINT("Link matter: ");
			if (found.link_text_empty) PRINT("EMPTY\n");
			else Markdown__debug_interval(STDOUT, found.link_text_from, found.link_text_to);
			if (ref) {
				PRINT("Link destination (reference): %S\n", ref->destination);
				PRINT("Link title (reference): %S\n", ref->title);
			} if (found.footnote_link != 0) {
				PRINT("Link is footnote cue %d\n", found.footnote_link);
			} else {
				PRINT("Link destination: ");
				if (found.link_destination_empty) PRINT("EMPTY\n");
				else Markdown__debug_interval(STDOUT, found.link_destination_from, found.link_destination_to);
				PRINT("Link title: ");
				if (found.link_title_empty) PRINT("EMPTY\n");
				else Markdown__debug_interval(STDOUT, found.link_title_from, found.link_title_to);
			}
		}
		
{
#line 970 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	markdown_item *chain = owner->down, *found_text = NULL, *remainder = NULL;
	Markdown__cut_interval(chain, found.first, found.last, &chain, &found_text, &remainder);

	markdown_item *link_text = NULL;
	markdown_item *link_destination = NULL;
	markdown_item *link_title = NULL;
	if (found.link_text_empty == FALSE)
		Markdown__cut_interval(found_text, found.link_text_from, found.link_text_to,
			NULL, &link_text, &found_text);
	if ((Markdown__somewhere(found.link_destination_from)) &&
		(found.link_destination_empty == FALSE))
		Markdown__cut_interval(found_text, found.link_destination_from, found.link_destination_to,
			NULL, &link_destination, &found_text);
	if ((Markdown__somewhere(found.link_title_from)) && (found.link_title_empty == FALSE))
		Markdown__cut_interval(found_text, found.link_title_from, found.link_title_to,
			NULL, &link_title, &found_text);
	markdown_item *link_item = Markdown__new_item((found.is_link == TRUE)?LINK_MIT:IMAGE_MIT);
	markdown_item *matter = Markdown__new_item(MATERIAL_MIT);
	if (found.link_text_empty == FALSE) matter->down = link_text;
	Markdown__add_to(matter, link_item);
	if (found.is_link == TRUE) MDInlineParser__links_and_images(variation, link_refs, matter, TRUE);
	else MDInlineParser__links_and_images(variation, link_refs, matter, FALSE);
	if (ref) {
		if (Str__len(ref->destination) > 0) {
			markdown_item *dest_item = Markdown__new_item(LINK_DEST_MIT);
			dest_item->down = Markdown__new_slice(PLAIN_MIT, ref->destination, 0, Str__len(ref->destination)-1);
			Markdown__add_to(dest_item, link_item);
		}
		if (Str__len(ref->title) > 0) {
			markdown_item *title_item = Markdown__new_item(LINK_TITLE_MIT);
			title_item->down = Markdown__new_slice(PLAIN_MIT, ref->title, 0, Str__len(ref->title)-1);
			Markdown__add_to(title_item, link_item);
		}
	} else if (found.footnote_link > 0) {
		link_item->details = found.footnote_link;
	} else {
		if (link_destination) {
			markdown_item *dest_item = Markdown__new_item(LINK_DEST_MIT);
			if (found.link_destination_empty == FALSE) dest_item->down = link_destination;
			Markdown__add_to(dest_item, link_item);
		}
		if (link_title) {
			markdown_item *title_item = Markdown__new_item(LINK_TITLE_MIT);
			if (found.link_title_empty == FALSE) title_item->down = link_title;
			Markdown__add_to(title_item, link_item);
		}
	}
	if (chain) {
		owner->down = chain;
		while (chain->next) chain = chain->next; chain->next = link_item;
	} else {
		owner->down = link_item;
	}
	link_item->next = remainder;
	if (tracing_Markdown_parser) {
		PRINT("After link surgery:\n");
		Markdown__debug_subtree(STDOUT, owner);
	}
	leftmost_pos = Markdown__left_edge_of(remainder);

}
#line 937 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
	}
}

#line 1035 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
md_link_parse MDInlineParser__first_valid_link(markdown_variation *variation,
	md_links_dictionary *link_refs, md_charpos from, md_charpos to,
	int images_only, int links_only) {
	md_link_parse result;
	
{
#line 1073 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	result.is_link = NOT_APPLICABLE;
	result.first = Markdown__nowhere();
	result.link_text_from = Markdown__nowhere();
	result.link_text_to = Markdown__nowhere();
	result.link_text_empty = NOT_APPLICABLE;
	result.link_destination_from = Markdown__nowhere();
	result.link_destination_to = Markdown__nowhere();
	result.link_destination_empty = NOT_APPLICABLE;
	result.link_title_from = Markdown__nowhere();
	result.link_title_to = Markdown__nowhere();
	result.link_title_empty = NOT_APPLICABLE;
	result.link_reference = FALSE;
	result.footnote_link = 0;
	result.last = Markdown__nowhere();

}
#line 1039 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
	inchar32_t prev_c = 0;
	md_charpos prev_pos = Markdown__nowhere();
	int escaped = FALSE;
	while ((Markdown__somewhere(from)) && (Markdown__plainish(from.md) == FALSE))
		from = Markdown__advance_up_to(from, to);
	for (md_charpos pos = from; Markdown__somewhere(pos); pos = Markdown__advance_up_to(pos, to)) {
		inchar32_t c = Markdown__get(pos);
		if ((c == '\\') && (escaped == FALSE)) escaped = TRUE;
		else {
			if ((c == '[') && (escaped == FALSE)) {
				md_charpos pass_pos = pos;
				for (int pass=1; pass<=2; pass++) {
					if (tracing_Markdown_parser) {
						PRINT("Pass %d: at ", pass);
						Markdown__debug_pos(STDOUT, pos);
						PRINT("\n");
					}
					if (pass == 2) pos = pass_pos;
					
{
#line 1095 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (((links_only == FALSE) || (prev_c != '!')) &&
		((images_only == FALSE) || (prev_c == '!'))) {
		int link_rather_than_image = TRUE, uses = LINKS_MARKDOWNFEATURE;
		result.first = pos;
		if ((prev_c == '!') && (links_only == FALSE)) {
			link_rather_than_image = FALSE;
			uses = IMAGES_MARKDOWNFEATURE;
			result.first = prev_pos;
		}
		if ((MarkdownVariations__supports(variation, uses)) ||
			((uses == LINKS_MARKDOWNFEATURE) &&
				(MarkdownVariations__supports(variation, FOOTNOTES_MARKDOWNFEATURE)))) {
			if (link_rather_than_image) {
				if (tracing_Markdown_parser) PRINT("Potential link found\n");
			} else {
				if (tracing_Markdown_parser) PRINT("Potential image found\n");
			}
			md_charpos abandon_at = pos;
			
{
#line 1166 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	inchar32_t c = Markdown__get(pos);
	md_charpos prev_pos = pos;
	result.link_text_from = Markdown__advance_up_to(pos, to);
	inchar32_t prev_c = 0;
	int bl = 0, count = 0, escaped = FALSE;
	while (c != 0) {
		if ((c == '\\') && (escaped == FALSE)) {
			escaped = TRUE;
		} else {
			count++;
			if ((c == '[') && (escaped == FALSE)) bl++;
			if ((c == ']') && (escaped == FALSE)) { bl--; if (bl == 0) break; }
			escaped = FALSE;
		}
			prev_pos = pos;
			prev_c = c;
			pos = Markdown__advance_up_to(pos, to);
			c = Markdown__get(pos);
	}
	if (c == 0) { pos = abandon_at; ABANDON_LINK("no end to linked matter"); }
	result.link_text_empty = (count<=2)?TRUE:FALSE;
	result.link_text_to = prev_pos;
	if (link_rather_than_image) {
		md_link_parse nested =
			MDInlineParser__first_valid_link(variation, link_refs,
				result.link_text_from, result.link_text_to, FALSE, TRUE);
		if (nested.is_link != NOT_APPLICABLE) return nested;
	}
	pos = Markdown__advance_up_to_plainish_only(pos, to);

}
#line 1113 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
			if (Markdown__get(pos) == '[') {
				
{
#line 1197 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	md_charpos prev_pos = pos;
	pos = Markdown__advance_up_to_plainish_only(pos, to);
	result.link_destination_from = pos;
	inchar32_t prev_c = 0;
	int bl = 1, escaping = FALSE;
	TEMPORARY_TEXT(label)
	inchar32_t c = Markdown__get(pos);
	while (c != 0) {
		if ((c == '\\') && (escaping == FALSE)) {
			escaping = TRUE;
		} else {
			if (escaping) {
				if ((c != '[') && (c != ']') && (c != '\\')) PUT_TO(label, '\\');
			} else {
				if (c == '[') bl++;
				if (c == ']') { bl--; if (bl == 0) break; }
			}
			PUT_TO(label, c);
			escaping = FALSE;
		}
		prev_pos = pos;
		prev_c = c;
		pos = Markdown__advance_up_to_plainish_only(pos, to);
		c = Markdown__get(pos);
	}
	if (c == 0) { pos = abandon_at; ABANDON_LINK("no end to reference"); }
	if (Str__len(label) == 0) {
		for (md_charpos pos = result.link_text_from; Markdown__somewhere(pos);
			pos = Markdown__advance(pos)) {
			PUT_TO(label, Markdown__get(pos));
			if (Markdown__pos_eq(pos, result.link_text_to)) break;
		}
	}
	md_link_dictionary_entry *ref = Markdown__look_up(link_refs, label);
	if (ref == NULL) ABANDON_LINK("unknown reference");
	result.link_reference = ref;
	#ifdef SUPERVISOR_MODULE
	DocumentationCompiler__notify_image_use(ref->destination);
	#endif

}
#line 1115 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
			} else {
				if ((Markdown__get(pos) != '(') || (pass == 2)) {
					TEMPORARY_TEXT(label)
					for (md_charpos pos = result.link_text_from; Markdown__somewhere(pos);
						pos = Markdown__advance(pos)) {
						PUT_TO(label, Markdown__get(pos));
						if (Markdown__pos_eq(pos, result.link_text_to)) break;
					}
					
{
#line 1241 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	TEMPORARY_TEXT(to)
	for (int i=0; i<Str__len(label); i++) {
		if ((Str__get_at(label, i) == '\\') &&
			((Str__get_at(label, i+1) == '[') ||
				(Str__get_at(label, i+1) == '\\') ||
				(Str__get_at(label, i+1) == ']')))
			i++;
		PUT_TO(to, Str__get_at(label, i));
	}
	Str__clear(label); WRITE_TO(label, "%S", to);
	DISCARD_TEXT(to)

}
#line 1124 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;

					int valid = TRUE;
					if (MarkdownVariations__supports(variation, FOOTNOTES_MARKDOWNFEATURE)) {
						if (Str__get_at(label, 0) == '0') valid = FALSE;
						if ((Str__len(label) < 1) || (Str__len(label) > 9)) valid = FALSE;
						for (int i=0; i<Str__len(label); i++)
							if (Characters__isdigit(Str__get_at(label, i)) == FALSE)
								valid = FALSE;
						if (valid) result.footnote_link = Str__atoi(label, 0);
					}
					if (result.footnote_link == 0) {
						if (MarkdownVariations__supports(variation, uses) == FALSE)
							ABANDON_LINK("not a valid footnote number");
						md_link_dictionary_entry *ref = Markdown__look_up(link_refs, label);
						if (ref == NULL) ABANDON_LINK("no '(' and not a valid reference");
						#ifdef SUPERVISOR_MODULE
						DocumentationCompiler__notify_image_use(ref->destination);
						#endif
						result.link_reference = ref;
					}
					pos = result.link_text_to;
					pos = Markdown__advance_up_to(pos, to);
					DISCARD_TEXT(label)
				} else {
					pos = Markdown__advance_up_to_quasi_plainish_only(pos, to);
					
{
#line 1355 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int line_endings = 0;
	inchar32_t c = Markdown__get(pos);
	while ((c == ' ') || (c == '\t') || (c == '\n')) {
		if (c == '\n') { line_endings++; if (line_endings >= 2) break; }
		pos = Markdown__advance_up_to_quasi_plainish_only(pos, to);
		c = Markdown__get(pos);
	}

}
#line 1150 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
					if (Markdown__get(pos) != ')') 
{
#line 1254 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (Markdown__get(pos) == '<') {
		pos = Markdown__advance_up_to_quasi_plainish_only(pos, to);
		result.link_destination_from = pos;
		int empty = TRUE;
		inchar32_t prev_c = 0;
		while ((Markdown__get(pos) != '>') || (prev_c == '\\')) {
			if (Markdown__get(pos) == 0) ABANDON_LINK("no end to destination in angles");
			if (Markdown__get(pos) == '<') ABANDON_LINK("'<' in destination in angles");
			if (Markdown__get(pos) == '\n') ABANDON_LINK("reference includes line end");
			prev_pos = pos; prev_c = Markdown__get(pos);
			pos = Markdown__advance_up_to_quasi_plainish_only(pos, to); empty = FALSE;
		}
		result.link_destination_empty = empty;
		result.link_destination_to = prev_pos;
		pos = Markdown__advance_up_to_quasi_plainish_only(pos, to);
		if ((Markdown__get(pos) == '"') || (Markdown__get(pos) == '\'') ||
			(Markdown__get(pos) == '(')) ABANDON_LINK("no gap between destination and title");
	} else {
		result.link_destination_from = pos;
		int bl = 1;
		inchar32_t prev_c = 0;
		md_charpos prev_pos = pos;
		int empty = TRUE;
		while ((Markdown__get(pos) != ' ') && (Markdown__get(pos) != '\n') &&
			(Markdown__get(pos) != '\t')) {
			inchar32_t c = Markdown__get(pos);
			if ((c == '(') && (prev_c != '\\')) bl++;
			if ((c == ')') && (prev_c != '\\')) { bl--; if (bl == 0) break; }
			if (c == 0) ABANDON_LINK("no end to destination");
			if (Characters__is_control_character(c)) ABANDON_LINK("control character in destination");
			prev_pos = pos;
			prev_c = c;
			pos = Markdown__advance_up_to_quasi_plainish_only(pos, to); empty = FALSE;
		}
		result.link_destination_empty = empty;
		result.link_destination_to = prev_pos;
		if ((Markdown__get(pos) == '"') || (Markdown__get(pos) == '\'') ||
			(Markdown__get(pos) == '(')) ABANDON_LINK("no gap between destination and title");
	}

}
#line 1151 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
					
{
#line 1355 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int line_endings = 0;
	inchar32_t c = Markdown__get(pos);
	while ((c == ' ') || (c == '\t') || (c == '\n')) {
		if (c == '\n') { line_endings++; if (line_endings >= 2) break; }
		pos = Markdown__advance_up_to_quasi_plainish_only(pos, to);
		c = Markdown__get(pos);
	}

}
#line 1152 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
					if (Markdown__get(pos) != ')') 
{
#line 1295 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (Markdown__get(pos) == '"') {
		pos = Markdown__advance_up_to_plainish_only(pos, to);
		result.link_title_from = pos;
		inchar32_t prev_c = 0;
		md_charpos prev_pos = pos;
		int empty = TRUE;
		inchar32_t c = Markdown__get(pos);
		while (c != 0) {
			inchar32_t c = Markdown__get(pos);
			if ((c == '"') && (prev_c != '\\')) break;
			prev_pos = pos;
			prev_c = c;
			pos = Markdown__advance_up_to_plainish_only(pos, to); empty = FALSE;
		}
		if (c == 0) ABANDON_LINK("no end to title");
		result.link_title_empty = empty;
		result.link_title_to = prev_pos;
		pos = Markdown__advance_up_to_plainish_only(pos, to);
	}
	else if (Markdown__get(pos) == '\'') {
		pos = Markdown__advance_up_to_plainish_only(pos, to);
		result.link_title_from = pos;
		inchar32_t prev_c = 0;
		md_charpos prev_pos = pos;
		int empty = TRUE;
		inchar32_t c = Markdown__get(pos);
		while (c != 0) {
			inchar32_t c = Markdown__get(pos);
			if ((c == '\'') && (prev_c != '\\')) break;
			prev_pos = pos;
			prev_c = c;
			pos = Markdown__advance_up_to_plainish_only(pos, to); empty = FALSE;
		}
		if (c == 0) ABANDON_LINK("no end to title");
		result.link_title_empty = empty;
		result.link_title_to = prev_pos;
		pos = Markdown__advance_up_to_plainish_only(pos, to);
	}
	else if (Markdown__get(pos) == '(') {
		pos = Markdown__advance_up_to(pos, to);
		result.link_title_from = pos;
		inchar32_t prev_c = 0;
		md_charpos prev_pos = pos;
		int empty = TRUE;
		inchar32_t c = Markdown__get(pos);
		while (c != 0) {
			inchar32_t c = Markdown__get(pos);
			if ((c == '(') && (prev_c != '\\')) ABANDON_LINK("unescaped '(' in title");
			if ((c == ')') && (prev_c != '\\')) break;
			prev_pos = pos;
			prev_c = c;
			pos = Markdown__advance_up_to(pos, to); empty = FALSE;
		}
		if (c == 0) ABANDON_LINK("no end to title");
		result.link_title_empty = empty;
		result.link_title_to = prev_pos;
		pos = Markdown__advance_up_to_plainish_only(pos, to);
	}

}
#line 1153 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
					
{
#line 1355 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int line_endings = 0;
	inchar32_t c = Markdown__get(pos);
	while ((c == ' ') || (c == '\t') || (c == '\n')) {
		if (c == '\n') { line_endings++; if (line_endings >= 2) break; }
		pos = Markdown__advance_up_to_quasi_plainish_only(pos, to);
		c = Markdown__get(pos);
	}

}
#line 1154 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
					if (Markdown__get(pos) != ')') ABANDON_LINK("no ')'");
				}
			}
			result.last = pos;
			result.is_link = link_rather_than_image;
			if (tracing_Markdown_parser) PRINT("Confirmed\n");
			return result;
		}
	}

}
#line 1058 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
					AbandonHope: ;
				}
			}
			if (escaped == FALSE) {
				prev_c = c;
				prev_pos = pos;
			}
			escaped = FALSE;
		}
	}
	return result;
}

#line 1376 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
void MDInlineParser__emphasis(markdown_variation *variation, markdown_item *owner,
	int mask) {
	for (markdown_item *md = owner->down; md; md = md->next)
		if ((md->type == LINK_MIT) || (md->type == IMAGE_MIT))
			MDInlineParser__emphasis(variation, md->down, mask);
	text_stream *OUT = STDOUT;
	if (tracing_Markdown_parser) {
		WRITE("Seeking emphasis (%d) in:\n", mask);
		INDENT;
		Markdown__debug_subtree(STDOUT, owner);
	}
	
{
#line 1506 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int no_delimiters = 0;
	md_emphasis_delimiter delimiters[MAX_MD_EMPHASIS_DELIMITERS];
	
{
#line 1560 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int open_count[3] = { 0, 0, 0 }, close_count[3] = { 0, 0, 0 }, both_count[3] = { 0, 0, 0 };
	md_charpos from = Markdown__left_edge_of(owner->down);
	while ((Markdown__somewhere(from)) && (Markdown__plainish(from.md) == FALSE))
		from = Markdown__advance(from);
	for (md_charpos pos = from; Markdown__somewhere(pos); pos = Markdown__advance(pos)) {
		int run = MDInlineParser__delimiter_run(pos, mask);
		if (run != 0) {
			if (no_delimiters >= MAX_MD_EMPHASIS_DELIMITERS) break;
			int run_combined = run;
			if (run > 10000000) run_combined = run % 10000000;
			int can_open = MDInlineParser__can_open_emphasis(pos, run_combined);
			int can_close = MDInlineParser__can_close_emphasis(pos, run_combined);
			if ((no_delimiters == 0) && (can_open == FALSE)) continue;
			if ((can_open == FALSE) && (can_close == FALSE)) continue;
			md_emphasis_delimiter *P = &(delimiters[no_delimiters++]);
			P->pos = pos;
			P->width = (run_combined>0)?run_combined:(-run_combined);
			P->type = (run_combined>0)?1:-1;
			switch (run/10000000) {
				case 1: P->type = 0; break;
				case 2: P->type = 2; break;
				case 3: P->type = 3; break;
				case 4: P->type = 4; break;
			}
			P->can_open = can_open;
			P->can_close = can_close;
			if (tracing_Markdown_parser) {
				WRITE("DR%d at ", no_delimiters);
				Markdown__debug_pos(OUT, pos);
				WRITE(" width %d type %d", P->width, P->type);
				if (MDInlineParser__left_flanking(pos, run_combined)) WRITE(", left-flanking");
				if (MDInlineParser__right_flanking(pos, run_combined)) WRITE(", right-flanking");
				if (P->can_open) WRITE(", can-open");
				if (P->can_close) WRITE(", can-close");
				WRITE(", preceded by ");
				Markdown__debug_char(OUT, Markdown__get_unescaped(P->pos, -1));
				WRITE(", followed by ");
				Markdown__debug_char(OUT, Markdown__get_unescaped(P->pos, P->width));
				WRITE("\n");
			}
			int x = (P->type>0)?0:1;
			if (P->type == 0) x = 2;
			if ((can_open) && (can_close == FALSE)) open_count[x] += P->width;
			if ((can_open == FALSE) && (can_close)) close_count[x] += P->width;
			if ((can_open) && (can_close)) both_count[x] += P->width;
			if ((both_count[0] == 0) && (open_count[0] == close_count[0]) &&
				(both_count[1] == 0) && (open_count[1] == close_count[1]) &&
				(both_count[2] == 0) && (open_count[2] == close_count[2])) break;
		}
	}

}
#line 1508 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;

	markdown_item *options[MAX_MD_EMPHASIS_DELIMITERS];
	int no_options = 0;
	for (int open_i = 0; open_i < no_delimiters; open_i++) {
		md_emphasis_delimiter *OD = &(delimiters[open_i]);
		if (OD->can_open == FALSE) continue;
		for (int close_i = open_i+1; close_i < no_delimiters; close_i++) {
			md_emphasis_delimiter *CD = &(delimiters[close_i]);
			if (CD->can_close == FALSE) continue;
			
{
#line 1623 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (CD->type != OD->type) continue;
	if ((CD->can_open) || (OD->can_close)) {
		int sum = OD->width + CD->width;
		if (sum % 3 == 0) {
			if (OD->width % 3 != 0) continue;
			if (CD->width % 3 != 0) continue;
		}
	}

}
#line 1518 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
			if (tracing_Markdown_parser) {
				WRITE("Option %d is to pair D%d with D%d\n", no_options, open_i, close_i);
			}
			
{
#line 1642 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	markdown_item *option = Markdown__deep_copy(owner);
	options[no_options++] = option;
	markdown_item *OI = NULL, *CI = NULL;
	for (markdown_item *md = option->down; md; md = md->next) {
		if (md->copied_from == OD->pos.md) OI = md;
		if (md->copied_from == CD->pos.md) CI = md;
	}
	if ((OI == NULL) || (CI == NULL)) internal_error("copy accident");

	int width; 
	md_charpos first_trimmed_char_left;
	md_charpos last_trimmed_char_left;
	md_charpos first_trimmed_char_right;
	md_charpos last_trimmed_char_right;
	
{
#line 1685 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int O_start = OD->pos.at, O_width = OD->width;
	if (O_start < OI->from) { O_width -= (OI->from - O_start); O_start = OI->from; }

	int C_start = CD->pos.at, C_width = CD->width;
	if (C_start + C_width - 1 > CI->to) { C_width = CI->to - C_start + 1; }

	width = O_width; if (width > C_width) width = C_width;

	first_trimmed_char_left = Markdown__pos(OI, O_start + O_width - width);
	last_trimmed_char_left = Markdown__pos(OI, O_start + O_width - 1);
	first_trimmed_char_right = Markdown__pos(CI, C_start);
	last_trimmed_char_right = Markdown__pos(CI, C_start + width - 1);

	if (tracing_Markdown_parser) {
		WRITE(" first left = "); Markdown__debug_pos(OUT, first_trimmed_char_left);
		WRITE("\n  last left = "); Markdown__debug_pos(OUT, last_trimmed_char_left);
		WRITE("\nfirst right = "); Markdown__debug_pos(OUT, first_trimmed_char_right);
		WRITE("\n last right = "); Markdown__debug_pos(OUT, last_trimmed_char_right);
		WRITE("\n");
	}

}
#line 1656 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;

	
{
#line 1707 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	for (int w=0; w<width; w++) {
		Markdown__put_offset(first_trimmed_char_left, w, ':');
		Markdown__put_offset(first_trimmed_char_right, w, ':');
	}

}
#line 1658 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;

	markdown_item *em_top, *em_bottom;
	
{
#line 1727 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	if (OD->type == 0) {
		em_top = Markdown__new_item(STRIKETHROUGH_MIT);
		em_bottom = em_top;
	} else if (OD->type == 2) {
		em_top = Markdown__new_item(TEX_MIT);
		em_bottom = em_top;
	} else if (OD->type == 3) {
		em_top = Markdown__new_item(DISPLAYED_TEX_MIT);
		em_bottom = em_top;
	} else if (OD->type == 4) {
		em_top = Markdown__new_item(INWEB_LINK_MIT);
		em_bottom = em_top;
	} else {
		em_top = Markdown__new_item(((width%2) == 1)?EMPHASIS_MIT:STRONG_MIT);
		if ((width%2) == 1) width -= 1; else width -= 2;
		em_bottom = em_top;
		while (width > 0) {
			markdown_item *g = Markdown__new_item(STRONG_MIT); width -= 2;
			em_bottom->down = g; em_bottom = g;
		}
	}

}
#line 1661 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
	
{
#line 1750 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	markdown_item *chain = option->down;
	if (tracing_Markdown_parser) {
		Markdown__debug_chain_label(OUT, chain, TL_IS_2439);
	}
	markdown_item *before_emphasis = NULL, *emphasis = NULL, *after_emphasis = NULL;
	Markdown__cut_to_just_before(chain, first_trimmed_char_left,
		&before_emphasis, &emphasis);
	Markdown__cut_to_just_at(emphasis, last_trimmed_char_left,
		NULL, &emphasis);
	Markdown__cut_to_just_before(emphasis, first_trimmed_char_right,
		&emphasis, &after_emphasis);
	Markdown__cut_to_just_at(after_emphasis, last_trimmed_char_right,
		NULL, &after_emphasis);

	if (tracing_Markdown_parser) {
		Markdown__debug_chain_label(OUT, before_emphasis, TL_IS_2440);
		Markdown__debug_chain_label(OUT, emphasis, TL_IS_2441);
		Markdown__debug_chain_label(OUT, after_emphasis, TL_IS_2442);
	}

	option->down = before_emphasis;
	if (option->down) {
		chain = option->down;
		while ((chain) && (chain->next)) chain = chain->next;
		chain->next = em_top;
	} else {
		option->down = em_top;
	}
	em_top->next = after_emphasis;
	em_bottom->down = emphasis;

}
#line 1662 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;

	MDInlineParser__emphasis(variation, em_bottom, mask);
	MDInlineParser__emphasis(variation, option, mask);

	if (tracing_Markdown_parser) {
		WRITE("Option %d is to fragment thus:\n", no_options);
		Markdown__debug_subtree(STDOUT, option);
		WRITE("Resulting in: ");
		Markdown__render_extended(STDOUT, option, variation);
		WRITE("\nWhich scores %d penalty points\n", MDInlineParser__penalty(option));
	}

}
#line 1522 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
		}
	}
	if (no_options > 0) 
{
#line 1782 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
	int best_is = 1, best_score = 100000000;
	for (int pair_i = 0; pair_i < no_options; pair_i++) {
		int score = MDInlineParser__penalty(options[pair_i]);
		if (score < best_score) { best_score = score; best_is = pair_i; }
	}
	if (tracing_Markdown_parser) {
		WRITE("Selected option %d with penalty %d\n", best_is, best_score);
	}
	owner->down = options[best_is]->down;

}
#line 1525 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;

}
#line 1387 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
;
	if (tracing_Markdown_parser) {
		OUTDENT;
		WRITE("Emphasis search complete\n");
	}
}

#line 1406 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int MDInlineParser__delimiter_run(md_charpos pos, int mask) {
	int count = 0;
	if (mask & ASTERISK_EMPHASIS_BIT) {
		count = Markdown__unescaped_run(pos, '*');
		if ((count > 0) && (Markdown__get_unescaped(pos, -1) != '*')) return count;
	}
	if (mask & UNDERSCORE_EMPHASIS_BIT) {
		count = Markdown__unescaped_run(pos, '_');
		if ((count > 0) && (Markdown__get_unescaped(pos, -1) != '_')) return -count;
	}
	if (mask & TILDE_STRIKETHROUGH_BIT) {
		count = Markdown__unescaped_run(pos, '~');
		if ((count >= 1) && (count <= 2) && (Markdown__get_unescaped(pos, -1) != '~'))
			return 10000000 + count;
	}
	if (mask & DOLLAR_TEX_BIT) {
		count = Markdown__unescaped_run(pos, '$');
		if ((count == 1) && (Markdown__get_unescaped(pos, -1) != '$'))
			return 20000000 + count;
		if ((count == 2) && (Markdown__get_unescaped(pos, -1) != '$'))
			return 30000000 + count;
	}
	if (mask & SLASHSLASH_LINK_BIT) {
		count = Markdown__unescaped_run(pos, '/');
		if ((count == 2) && (Markdown__get_unescaped(pos, -1) != '/'))
			return 40000000 + count;
	}
	return 0;
}

#line 1449 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int MDInlineParser__left_flanking(md_charpos pos, int count) {
	if (count == 0) return FALSE;
	if (count < 0) count = -count;
	inchar32_t followed_by = Markdown__get_unescaped(pos, count);
	if ((followed_by == 0) || (Characters__is_Unicode_whitespace(followed_by))) return FALSE;
	if (Characters__is_Unicode_punctuation(followed_by) == FALSE) return TRUE;
	inchar32_t preceded_by = Markdown__get_unescaped(pos, -1);
	if ((preceded_by == 0) || (Characters__is_Unicode_whitespace(preceded_by)) ||
		(Characters__is_Unicode_punctuation(preceded_by))) return TRUE;
	return FALSE;
}

#line 1461 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int MDInlineParser__right_flanking(md_charpos pos, int count) {
	if (count == 0) return FALSE;
	if (count < 0) count = -count;
	inchar32_t preceded_by = Markdown__get_unescaped(pos, -1);
	if ((preceded_by == 0) || (Characters__is_Unicode_whitespace(preceded_by))) return FALSE;
	if (Characters__is_Unicode_punctuation(preceded_by) == FALSE) return TRUE;
	inchar32_t followed_by = Markdown__get_unescaped(pos, count);
	if ((followed_by == 0) || (Characters__is_Unicode_whitespace(followed_by)) ||
		(Characters__is_Unicode_punctuation(followed_by))) return TRUE;
	return FALSE;
}

#line 1476 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int MDInlineParser__can_open_emphasis(md_charpos pos, int count) {
	if (MDInlineParser__left_flanking(pos, count) == FALSE) return FALSE;
	if (count > 0) return TRUE;
	if (MDInlineParser__right_flanking(pos, count) == FALSE) return TRUE;
	inchar32_t preceded_by = Markdown__get_unescaped(pos, -1);
	if (Characters__is_Unicode_punctuation(preceded_by)) return TRUE;
	return FALSE;
}

#line 1485 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int MDInlineParser__can_close_emphasis(md_charpos pos, int count) {
	if (MDInlineParser__right_flanking(pos, count) == FALSE) return FALSE;
	if (count > 0) return TRUE;
	if (MDInlineParser__left_flanking(pos, count) == FALSE) return TRUE;
	inchar32_t followed_by = Markdown__get_unescaped(pos, -count); 
	if (Characters__is_Unicode_punctuation(followed_by)) return TRUE;
	return FALSE;
}

#line 1806 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int MDInlineParser__penalty(markdown_item *md) {
	if (md) {
		int penalty = 0;
		if (md->type == PLAIN_MIT) {
			for (int i=md->from; i<=md->to; i++) {
				md_charpos pos = Markdown__pos(md, i);
				inchar32_t c = Markdown__get_unescaped(pos, 0);
				if ((c == '*') || (c == '_')) penalty += 100000;
			}
		}
		if ((md->type == EMPHASIS_MIT) || (md->type == STRONG_MIT))
			penalty += Markdown__width(md->down);
		for (markdown_item *c = md->down; c; c = c->next)
			penalty += MDInlineParser__penalty(c);
		return penalty;
	}
	return 0;
}

#line 27 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
void MDRenderer__render_extended(OUTPUT_STREAM, void *state, markdown_item *md,
	markdown_variation *variation, int extra_modes) {
	int default_mode = TAGS_MDRMODE | ESCAPES_MDRMODE | extra_modes;
	if (MarkdownVariations__supports(variation, ENTITIES_MARKDOWNFEATURE))
		default_mode = default_mode | ENTITIES_MDRMODE;
	MDRenderer__recurse(OUT, state, md, default_mode, variation);
}

#line 35 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
void MDRenderer__recurse(OUTPUT_STREAM, void *state, markdown_item *md, int mode,
	markdown_variation *variation) {
	if (md == NULL) return;
	if (MarkdownVariations__intervene_in_rendering(variation, OUT, md, mode)) return;
	int old_mode = mode;
	switch (md->type) {
		case ORDERED_LIST_MIT:          
{
#line 121 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	if (mode & TAGS_MDRMODE) {
		int start = Markdown__get_item_number(md->down);
		if (start != 1) {
			HTML_OPEN_WITH("ol", "start=\"%d\"", start);
		} else {
			HTML_OPEN("ol");
		}
	}
	WRITE("\n");
	
{
#line 152 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	mode = mode & (~LOOSE_MDRMODE);
	for (markdown_item *ch = md->down; ch; ch = ch->next) {
		if ((ch->next) && (ch->whitespace_follows))
			mode = mode | LOOSE_MDRMODE;
		for (markdown_item *gch = ch->down; gch; gch = gch->next)
			if ((gch->next) && (gch->whitespace_follows))
				mode = mode | LOOSE_MDRMODE;
	}
	
{
#line 585 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	int m = mode;
	for (markdown_item *c = md->down; c; c = c->next) {
		MDRenderer__recurse(OUT, state, c, m, variation);
		m = m & (~EXISTING_PAR_MDRMODE);
	}

}
#line 160 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
;

}
#line 130 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
;
	if (mode & TAGS_MDRMODE) HTML_CLOSE("ol");
	WRITE("\n");

}
#line 41 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;
		case ORDERED_LIST_ITEM_MIT:     
{
#line 163 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	if (mode & TAGS_MDRMODE) HTML_OPEN("li");
	int nl_issued = FALSE;
	for (markdown_item *ch = md->down; ch; ch = ch->next)
		if (((mode & LOOSE_MDRMODE) == 0) && (ch->type == PARAGRAPH_MIT)) {
			for (markdown_item *gch = ch->down; gch; gch = gch->next)
				MDRenderer__recurse(OUT, state, gch, mode, variation);
		} else {
			if (nl_issued == FALSE) { nl_issued = TRUE; WRITE("\n"); }
			MDRenderer__recurse(OUT, state, ch, mode, variation);
		}
	if (mode & TAGS_MDRMODE) HTML_CLOSE("li");
	WRITE("\n");

}
#line 42 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;
		case UNORDERED_LIST_MIT:        
{
#line 135 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	int skip_ul_rendering = FALSE;
	if (MarkdownVariations__supports(variation, TEXT_AS_IMAGES_MARKDOWNFEATURE)) {
		#ifdef LITERATE_MODULE
		skip_ul_rendering = HTMLWeaving__render_ul_as_carousel(OUT, mode,
			(weave_order *) state, md, variation);
		#endif
	}

	if (skip_ul_rendering == FALSE) {
		if (mode & TAGS_MDRMODE) HTML_OPEN("ul");
		WRITE("\n");
		
{
#line 152 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	mode = mode & (~LOOSE_MDRMODE);
	for (markdown_item *ch = md->down; ch; ch = ch->next) {
		if ((ch->next) && (ch->whitespace_follows))
			mode = mode | LOOSE_MDRMODE;
		for (markdown_item *gch = ch->down; gch; gch = gch->next)
			if ((gch->next) && (gch->whitespace_follows))
				mode = mode | LOOSE_MDRMODE;
	}
	
{
#line 585 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	int m = mode;
	for (markdown_item *c = md->down; c; c = c->next) {
		MDRenderer__recurse(OUT, state, c, m, variation);
		m = m & (~EXISTING_PAR_MDRMODE);
	}

}
#line 160 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
;

}
#line 146 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
;
		if (mode & TAGS_MDRMODE) HTML_CLOSE("ul");
		WRITE("\n");
	}

}
#line 43 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;
		case UNORDERED_LIST_ITEM_MIT:   
{
#line 163 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	if (mode & TAGS_MDRMODE) HTML_OPEN("li");
	int nl_issued = FALSE;
	for (markdown_item *ch = md->down; ch; ch = ch->next)
		if (((mode & LOOSE_MDRMODE) == 0) && (ch->type == PARAGRAPH_MIT)) {
			for (markdown_item *gch = ch->down; gch; gch = gch->next)
				MDRenderer__recurse(OUT, state, gch, mode, variation);
		} else {
			if (nl_issued == FALSE) { nl_issued = TRUE; WRITE("\n"); }
			MDRenderer__recurse(OUT, state, ch, mode, variation);
		}
	if (mode & TAGS_MDRMODE) HTML_CLOSE("li");
	WRITE("\n");

}
#line 44 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;

		case BLOCK_QUOTE_MIT:           if (mode & TAGS_MDRMODE) HTML_OPEN("blockquote");
									    WRITE("\n");
									    
{
#line 585 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	int m = mode;
	for (markdown_item *c = md->down; c; c = c->next) {
		MDRenderer__recurse(OUT, state, c, m, variation);
		m = m & (~EXISTING_PAR_MDRMODE);
	}

}
#line 48 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
;
									    if (mode & TAGS_MDRMODE) HTML_CLOSE("blockquote");
								        break;
		case ALERT_MIT:                 
{
#line 177 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	int type = Markdown__get_alert_type(md);
	if (mode & TAGS_MDRMODE) {
		switch (type) {
			case NOTE_GHALERTFORM:      HTML_OPEN_WITH("blockquote", "class=\"alertnote\""); break;
			case TIP_GHALERTFORM:       HTML_OPEN_WITH("blockquote", "class=\"alerttip\""); break;
			case IMPORTANT_GHALERTFORM: HTML_OPEN_WITH("blockquote", "class=\"alertimportant\""); break;
			case WARNING_GHALERTFORM:   HTML_OPEN_WITH("blockquote", "class=\"alertwarning\""); break;
			case CAUTION_GHALERTFORM:   HTML_OPEN_WITH("blockquote", "class=\"alertcaution\""); break;
		}
	}
	WRITE("\n");
	if (mode & TAGS_MDRMODE) HTML_OPEN_WITH("p", "class=\"alertheading\"");
	switch (type) {
		case NOTE_GHALERTFORM:      WRITE("%c Note", 0x24D8); break;
		case TIP_GHALERTFORM:       WRITE("%c Tip", 0x2602); break;
		case IMPORTANT_GHALERTFORM: WRITE("%c Important", 0x261E); break;
		case WARNING_GHALERTFORM:   WRITE("%c Warning", 0x26A0); break;
		case CAUTION_GHALERTFORM:   WRITE("%c Caution", 0x26A0); break;
	}
	if (mode & TAGS_MDRMODE) HTML_CLOSE("p");

	
{
#line 585 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	int m = mode;
	for (markdown_item *c = md->down; c; c = c->next) {
		MDRenderer__recurse(OUT, state, c, m, variation);
		m = m & (~EXISTING_PAR_MDRMODE);
	}

}
#line 198 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
;
	if (mode & TAGS_MDRMODE) HTML_CLOSE("blockquote");
	break;

}
#line 51 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;

		case PARAGRAPH_MIT:             if ((mode & TAGS_MDRMODE) && ((mode & EXISTING_PAR_MDRMODE) == 0)) HTML_OPEN("p");
										mode = mode & (~EXISTING_PAR_MDRMODE);
								        
{
#line 585 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	int m = mode;
	for (markdown_item *c = md->down; c; c = c->next) {
		MDRenderer__recurse(OUT, state, c, m, variation);
		m = m & (~EXISTING_PAR_MDRMODE);
	}

}
#line 55 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
;
								        if (mode & TAGS_MDRMODE) HTML_CLOSE("p");
								        break;
		case TICKBOX_MIT:               
{
#line 203 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	if (mode & TAGS_MDRMODE) {
		if (Markdown__get_tick_state(md)) {
			WRITE("<input checked=\"\" disabled=\"\" type=\"checkbox\"> ");
		} else {
			WRITE("<input disabled=\"\" type=\"checkbox\"> ");
		}
	}

}
#line 58 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;
		case HEADING_MIT:               
{
#line 212 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	char *h = "p";
	switch (Markdown__get_heading_level(md)) {
		case 1: h = "h1"; break;
		case 2: h = "h2"; break;
		case 3: h = "h3"; break;
		case 4: h = "h4"; break;
		case 5: h = "h5"; break;
		case 6: h = "h6"; break;
	}
	if (mode & TAGS_MDRMODE) HTML_OPEN(h);
	TEMPORARY_TEXT(anchor)
	text_stream *url = MarkdownVariations__URL_for_heading(md);
	for (int i=0; i<Str__len(url); i++)
		if (Str__get_at(url, i) == '#')
			for (i++; i<Str__len(url); i++)
				PUT_TO(anchor, Str__get_at(url, i));
	if (Str__len(anchor) > 0) {
		HTML_OPEN_WITH("span", "id=%S", anchor);
	}
	
{
#line 585 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	int m = mode;
	for (markdown_item *c = md->down; c; c = c->next) {
		MDRenderer__recurse(OUT, state, c, m, variation);
		m = m & (~EXISTING_PAR_MDRMODE);
	}

}
#line 231 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
;
	if (Str__len(anchor) > 0) {
		HTML_CLOSE("span");
	}
	DISCARD_TEXT(anchor)
	if (mode & TAGS_MDRMODE) HTML_CLOSE(h);
	WRITE("\n");

}
#line 59 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;
		case CODE_BLOCK_MIT:            
{
#line 247 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	mode = mode & (~ESCAPES_MDRMODE) & (~ENTITIES_MDRMODE);
	TEMPORARY_TEXT(language)
	for (int i=0; i<Str__len(md->info_string); i++) {
		inchar32_t c = Str__get_at(md->info_string, i);
		if ((c == ' ') || (c == '\t')) break;
		PUT_TO(language, c);
	}
	TEMPORARY_TEXT(language_rendered)
	if (Str__len(language) > 0) {
		md->sliced_from = language;
		md->from = 0; md->to = Str__len(language) - 1;
		if (MarkdownVariations__supports(variation, ENTITIES_MARKDOWNFEATURE))
			MDRenderer__slice(language_rendered, md, mode | ENTITIES_MDRMODE);
		else
			MDRenderer__slice(language_rendered, md, mode);
	}
	DISCARD_TEXT(language)

	if (MarkdownVariations__supports(variation, INWEB_SYNTAX_COLOURING_MARKDOWNFEATURE)) {
		#ifdef LITERATE_MODULE
		HTMLWeaving__render_code_block(OUT, mode, (weave_order *) state, md->stashed, language_rendered);
		#endif

		#ifndef LITERATE_MODULE
		
{
#line 280 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	if (mode & TAGS_MDRMODE) HTML_OPEN("pre");
	if (Str__len(language_rendered) > 0) {
		if (mode & TAGS_MDRMODE)
			HTML_OPEN_WITH("code", "class=\"language-%S\"", language_rendered);
	} else {
		if (mode & TAGS_MDRMODE) HTML_OPEN("code");
	}
	md->sliced_from = md->stashed;
	md->from = 0; md->to = Str__len(md->sliced_from) - 1;
	MDRenderer__slice(OUT, md, mode);
	if (mode & TAGS_MDRMODE) HTML_CLOSE("code");
	if (mode & TAGS_MDRMODE) HTML_CLOSE("pre");
	WRITE("\n");

}
#line 271 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
;
		#endif
	} else {
		
{
#line 280 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	if (mode & TAGS_MDRMODE) HTML_OPEN("pre");
	if (Str__len(language_rendered) > 0) {
		if (mode & TAGS_MDRMODE)
			HTML_OPEN_WITH("code", "class=\"language-%S\"", language_rendered);
	} else {
		if (mode & TAGS_MDRMODE) HTML_OPEN("code");
	}
	md->sliced_from = md->stashed;
	md->from = 0; md->to = Str__len(md->sliced_from) - 1;
	MDRenderer__slice(OUT, md, mode);
	if (mode & TAGS_MDRMODE) HTML_CLOSE("code");
	if (mode & TAGS_MDRMODE) HTML_CLOSE("pre");
	WRITE("\n");

}
#line 274 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
;
	}

	DISCARD_TEXT(language_rendered)

}
#line 60 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;
		case HTML_MIT:                  
{
#line 295 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	if (MarkdownVariations__supports(variation, DISALLOWED_RAW_HTML_MARKDOWNFEATURE)) {
		for (int i=0; i<Str__len(md->stashed); i++)
			if (Str__get_at(md->stashed, i) == '<') {
				TEMPORARY_TEXT(tag)
				for (int j=i+1; j<Str__len(md->stashed); j++)
					if (Characters__is_ASCII_letter(Str__get_at(md->stashed, j)))
						PUT_TO(tag, Str__get_at(md->stashed, j));
					else
						break;
				if (Markdown__tag_should_be_filtered(tag)) WRITE("&lt;");
				else PUT('<');
				DISCARD_TEXT(tag)
			} else {
				PUT(Str__get_at(md->stashed, i));
			}
	} else {
		WRITE("%S", md->stashed);
	}

}
#line 61 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;
		case THEMATIC_MIT:              if (mode & TAGS_MDRMODE) WRITE("<hr />\n");
		                                break;
		case TABLE_MIT:					
{
#line 315 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	markdown_item *alignment_markers = md->down;
	if (alignment_markers) {
		int row_count = 0;
		for (markdown_item *md = alignment_markers->next; md; md = md->next) row_count++;
		if (row_count > 0) {
			WRITE("<table>\n");
			WRITE("<thead>\n");
			markdown_item *row = alignment_markers->next;
			WRITE("<tr>\n");
			for (markdown_item *md = row->down, *top = alignment_markers->down;
				md; md = md->next, top = top->next) {
				switch (Markdown__get_alignment(top)) {
					case 0: WRITE("<th>"); break;
					case 1: WRITE("<th align=\"left\">"); break;
					case 2: WRITE("<th align=\"right\">"); break;
					case 3: WRITE("<th align=\"center\">"); break;
				}
				if (md->down) MDRenderer__recurse(OUT, state, md->down, mode, variation);
				WRITE("</th>\n");
			}
			WRITE("</tr>\n");
			row = row->next;
			WRITE("</thead>\n");
			if (row_count > 1) {
				WRITE("<tbody>\n");
				while (row) {
					WRITE("<tr>\n");
					for (markdown_item *md = row->down, *top = alignment_markers->down;
						md; md = md->next, top = top->next) {
						switch (Markdown__get_alignment(top)) {
							case 0: WRITE("<td>"); break;
							case 1: WRITE("<td align=\"left\">"); break;
							case 2: WRITE("<td align=\"right\">"); break;
							case 3: WRITE("<td align=\"center\">"); break;
						}
						if (md->down) MDRenderer__recurse(OUT, state, md->down, mode, variation);
						WRITE("</td>\n");
					}
					WRITE("</tr>\n");
					row = row->next;
				}
				WRITE("</tbody>\n");
			}
			WRITE("</table>\n");
		}
	}

}
#line 64 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;
		case EMPTY_MIT:                 break;

		case PLAIN_MIT:    	            MDRenderer__slice(OUT, md, mode);
								        break;
		case LINE_BREAK_MIT:            if (mode & TAGS_MDRMODE) WRITE("<br />\n");
								        break;
		case SOFT_BREAK_MIT:            MDRenderer__char(OUT, '\n', mode);
								        break;
		case EMPHASIS_MIT: 	            if (mode & TAGS_MDRMODE) HTML_OPEN("em");
								        
{
#line 585 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	int m = mode;
	for (markdown_item *c = md->down; c; c = c->next) {
		MDRenderer__recurse(OUT, state, c, m, variation);
		m = m & (~EXISTING_PAR_MDRMODE);
	}

}
#line 74 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
;
								        if (mode & TAGS_MDRMODE) HTML_CLOSE("em");
								        break;
		case STRONG_MIT:   	            if (mode & TAGS_MDRMODE) HTML_OPEN("strong");
								        
{
#line 585 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	int m = mode;
	for (markdown_item *c = md->down; c; c = c->next) {
		MDRenderer__recurse(OUT, state, c, m, variation);
		m = m & (~EXISTING_PAR_MDRMODE);
	}

}
#line 78 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
;
								        if (mode & TAGS_MDRMODE) HTML_CLOSE("strong");
								        break;
		case STRIKETHROUGH_MIT:   	    if (mode & TAGS_MDRMODE) HTML_OPEN("del");
								        
{
#line 585 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	int m = mode;
	for (markdown_item *c = md->down; c; c = c->next) {
		MDRenderer__recurse(OUT, state, c, m, variation);
		m = m & (~EXISTING_PAR_MDRMODE);
	}

}
#line 82 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
;
								        if (mode & TAGS_MDRMODE) HTML_CLOSE("del");
								        break;
		case TEX_MIT:   	            
{
#line 521 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	TEMPORARY_TEXT(TEX)
	if (MarkdownVariations__supports(variation, ALT_TEX_MARKDOWNFEATURE)) {
		int m = RAW_MDRMODE;
		for (markdown_item *c = md->down; c; c = c->next) {
			MDRenderer__recurse(TEX, state, c, m, variation);
			m = m & (~EXISTING_PAR_MDRMODE);
		}
	} else {
		for (int i=md->from; i<=md->to; i++) {
			inchar32_t c = Markdown__get_at(md, i);
			PUT_TO(TEX, c);
		}
	}
	#ifdef LITERATE_MODULE
	HTMLWeaving__render_maths(OUT, (weave_order *) state, TEX, FALSE,
		(md->type == DISPLAYED_TEX_MIT)?TRUE:FALSE);
	#endif
	DISCARD_TEXT(TEX)

}
#line 85 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;
		case DISPLAYED_TEX_MIT:   	    
{
#line 521 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	TEMPORARY_TEXT(TEX)
	if (MarkdownVariations__supports(variation, ALT_TEX_MARKDOWNFEATURE)) {
		int m = RAW_MDRMODE;
		for (markdown_item *c = md->down; c; c = c->next) {
			MDRenderer__recurse(TEX, state, c, m, variation);
			m = m & (~EXISTING_PAR_MDRMODE);
		}
	} else {
		for (int i=md->from; i<=md->to; i++) {
			inchar32_t c = Markdown__get_at(md, i);
			PUT_TO(TEX, c);
		}
	}
	#ifdef LITERATE_MODULE
	HTMLWeaving__render_maths(OUT, (weave_order *) state, TEX, FALSE,
		(md->type == DISPLAYED_TEX_MIT)?TRUE:FALSE);
	#endif
	DISCARD_TEXT(TEX)

}
#line 86 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;
		case INWEB_LINK_MIT:   	    	
{
#line 414 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	#ifdef LITERATE_MODULE
	TEMPORARY_TEXT(address)
	MDRenderer__recurse(address, state, md->down, RAW_MDRMODE, variation);
	TEMPORARY_TEXT(url)
	TEMPORARY_TEXT(title)
	int ext = FALSE;
	if (Colonies__resolve_reference_in_weave_order((weave_order *) state,
		url, title, address, &ext)) {
		HTML__begin_link_with_class(OUT, (ext)?TL_IS_2446:TL_IS_2447, url);
		WRITE("%S", title);
		HTML__end_link(OUT);
	} else {
		HTML_OPEN("b");
		WRITE("[Unresolved link: %S]", address);
		HTML_CLOSE("b");
	}
	DISCARD_TEXT(url)
	DISCARD_TEXT(title)
	DISCARD_TEXT(address)
	#endif

}
#line 87 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;
		case CODE_MIT:                  if (mode & TAGS_MDRMODE) HTML_OPEN("code");
								       	mode = mode & (~ESCAPES_MDRMODE);
								       	mode = mode & (~ENTITIES_MDRMODE);
								        MDRenderer__slice(OUT, md, mode);
								        if (mode & TAGS_MDRMODE) HTML_CLOSE("code");
								        break;

		case EMAIL_AUTOLINK_MIT:        
{
#line 363 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	text_stream *supplied_scheme = NULL;
	if (Markdown__get_add_protocol_state(md)) {
		supplied_scheme = TL_IS_2443;
		if (md->type == XMPP_AUTOLINK_MIT) supplied_scheme = TL_IS_2444;
	}
	
{
#line 376 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	TEMPORARY_TEXT(address)
	MDRenderer__slice(address, md, (mode & (~ESCAPES_MDRMODE)) | URI_MDRMODE);
	if (mode & TAGS_MDRMODE) HTML_OPEN_WITH("a", "href=\"%S%S\"", supplied_scheme, address);
	MDRenderer__slice(OUT, md, mode & (~ESCAPES_MDRMODE));
	if (mode & TAGS_MDRMODE) HTML_CLOSE("a");
	DISCARD_TEXT(address)

}
#line 368 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
;

}
#line 95 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;
		case XMPP_AUTOLINK_MIT:         
{
#line 363 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	text_stream *supplied_scheme = NULL;
	if (Markdown__get_add_protocol_state(md)) {
		supplied_scheme = TL_IS_2443;
		if (md->type == XMPP_AUTOLINK_MIT) supplied_scheme = TL_IS_2444;
	}
	
{
#line 376 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	TEMPORARY_TEXT(address)
	MDRenderer__slice(address, md, (mode & (~ESCAPES_MDRMODE)) | URI_MDRMODE);
	if (mode & TAGS_MDRMODE) HTML_OPEN_WITH("a", "href=\"%S%S\"", supplied_scheme, address);
	MDRenderer__slice(OUT, md, mode & (~ESCAPES_MDRMODE));
	if (mode & TAGS_MDRMODE) HTML_CLOSE("a");
	DISCARD_TEXT(address)

}
#line 368 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
;

}
#line 96 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;
		case URI_AUTOLINK_MIT:          
{
#line 371 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	text_stream *supplied_scheme = NULL;
	if (Markdown__get_add_protocol_state(md)) supplied_scheme = TL_IS_2445;
	
{
#line 376 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	TEMPORARY_TEXT(address)
	MDRenderer__slice(address, md, (mode & (~ESCAPES_MDRMODE)) | URI_MDRMODE);
	if (mode & TAGS_MDRMODE) HTML_OPEN_WITH("a", "href=\"%S%S\"", supplied_scheme, address);
	MDRenderer__slice(OUT, md, mode & (~ESCAPES_MDRMODE));
	if (mode & TAGS_MDRMODE) HTML_CLOSE("a");
	DISCARD_TEXT(address)

}
#line 373 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
;

}
#line 97 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;
		case INLINE_HTML_MIT:           mode = mode | RAW_MDRMODE;
										if (Markdown__get_filtered_state(md))
											mode = mode | FILTERED_MDRMODE;
								       	mode = mode & (~ESCAPES_MDRMODE);
								       	mode = mode & (~ENTITIES_MDRMODE);
								       	MDRenderer__slice(OUT, md, mode);
		                            	break;

		case LINK_MIT:                  
{
#line 384 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	TEMPORARY_TEXT(URI)
	TEMPORARY_TEXT(title)
	if (md->details > 0) {
		WRITE_TO(URI, "#fn:%d", md->details);
	} else if (md->down->next) {
		if (md->down->next->type == LINK_DEST_MIT) {
			MDRenderer__recurse(URI, state, md->down->next, mode, variation);
			if ((md->down->next->next) && (md->down->next->next->type == LINK_TITLE_MIT))
				MDRenderer__recurse(title, state, md->down->next->next, mode, variation);
		} else if (md->down->next->type == LINK_TITLE_MIT) {
			MDRenderer__recurse(title, state, md->down->next, mode, variation);
		}
	}
	if (md->details > 0) {
		if (mode & TAGS_MDRMODE) HTML_OPEN_WITH("sup", "id=\"fnred:%d\"", md->details);
		if (mode & TAGS_MDRMODE) HTML_OPEN_WITH("a", "href=\"%S\" rel=\"footnote\"", URI);
	} else if (Str__len(title) > 0) {
		if (mode & TAGS_MDRMODE) HTML_OPEN_WITH("a", "href=\"%S\" title=\"%S\"", URI, title);
	} else {
		if (mode & TAGS_MDRMODE) HTML_OPEN_WITH("a", "href=\"%S\"", URI);
	}
	MDRenderer__recurse(OUT, state, md->down, mode, variation);
	if (mode & TAGS_MDRMODE) HTML_CLOSE("a");
	if (md->details > 0) {
		if (mode & TAGS_MDRMODE) HTML_CLOSE("sup");
	}
	DISCARD_TEXT(URI)
	DISCARD_TEXT(title)

}
#line 106 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;
		case IMAGE_MIT:                 
{
#line 436 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	TEMPORARY_TEXT(URI)
	TEMPORARY_TEXT(title)
	TEMPORARY_TEXT(alt)
	if (md->down->next) {
		if (md->down->next->type == LINK_DEST_MIT) {
			MDRenderer__recurse(URI, state, md->down->next, mode, variation);
			if ((md->down->next->next) && (md->down->next->next->type == LINK_TITLE_MIT))
				MDRenderer__recurse(title, state, md->down->next->next, mode, variation);
		} else if (md->down->next->type == LINK_TITLE_MIT) {
			MDRenderer__recurse(title, state, md->down->next, mode, variation);
		}
	}
	MDRenderer__recurse(alt, state, md->down, mode & (~TAGS_MDRMODE), variation);
	int skip_image_rendering = FALSE;
	if (MarkdownVariations__supports(variation, TEXT_AS_IMAGES_MARKDOWNFEATURE)) {
		#ifdef LITERATE_MODULE
		skip_image_rendering = HTMLWeaving__render_text_as_image(OUT, mode, (weave_order *) state, alt, URI);
		#endif
	}

	if (skip_image_rendering == FALSE) {
		int w = -1, h = -1;
		if (state) {
			int j = 0;
			for (int i=1; i<Str__len(URI)-1; i++)
				if (Str__get_at(URI, i) == '@')
					j = i;
			if (j > 0) {
				int x = 0;
				for (int i=j+1; i<Str__len(URI); i++)
					if (Str__get_at(URI, i) == 'x')
						x = i;
				int bad = FALSE;
				for (int i=j+1; i<Str__len(URI); i++)
					if ((i != x) && (Characters__isdigit(Str__get_at(URI, i)) == FALSE))
						bad = TRUE;
				if (bad == FALSE) {
					if (x > 0) {
						if (x > j+1) w = Str__atoi(URI, j+1);
						if (x < Str__len(URI) - 1) h = Str__atoi(URI, x+1);
					} else {
						w = Str__atoi(URI, j+1);
					}
					Str__truncate(URI, j);
				}
			}
			#ifdef LITERATE_MODULE
			HTMLWeaving__notify_image((weave_order *) state, URI);
			#endif
		}
		if (Str__len(title) > 0) {
			if (mode & TAGS_MDRMODE) {
				if ((w > 0) && (h > 0)) {
					HTML_TAG_WITH("img", "src=\"%S\" alt=\"%S\" title=\"%S\" width=\"%d\" height=\"%d\" /", URI, alt, title, w, h);
				} else if (w > 0) {
					HTML_TAG_WITH("img", "src=\"%S\" alt=\"%S\" title=\"%S\" width=\"%d\" /", URI, alt, title, w);
				} else if (h > 0) {
					HTML_TAG_WITH("img", "src=\"%S\" alt=\"%S\" title=\"%S\" height=\"%d\" /", URI, alt, title, h);
				} else {
					HTML_TAG_WITH("img", "src=\"%S\" alt=\"%S\" title=\"%S\" /", URI, alt, title);
				}
			} else {
				WRITE("%S", alt);
			}
		} else {
			if (mode & TAGS_MDRMODE) {
				if ((w > 0) && (h > 0)) {
					HTML_TAG_WITH("img", "src=\"%S\" alt=\"%S\" width=\"%d\" height=\"%d\" /", URI, alt, w, h);
				} else if (w > 0) {
					HTML_TAG_WITH("img", "src=\"%S\" alt=\"%S\" width=\"%d\" /", URI, alt, w);
				} else if (h > 0) {
					HTML_TAG_WITH("img", "src=\"%S\" alt=\"%S\" height=\"%d\" /", URI, alt, h);
				} else {
					HTML_TAG_WITH("img", "src=\"%S\" alt=\"%S\" /", URI, alt);
				}
			} else {
				WRITE("%S", alt);
			}
		}
	}
	DISCARD_TEXT(URI)
	DISCARD_TEXT(title)
	DISCARD_TEXT(alt)

}
#line 107 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;
		case LINK_DEST_MIT:             mode = mode | URI_MDRMODE;
								       	MDRenderer__slice(OUT, md->down, mode);
								       	break;
		case LINK_TITLE_MIT:            
{
#line 585 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	int m = mode;
	for (markdown_item *c = md->down; c; c = c->next) {
		MDRenderer__recurse(OUT, state, c, m, variation);
		m = m & (~EXISTING_PAR_MDRMODE);
	}

}
#line 111 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;

		case FOOTNOTE_BODY_MIT:         
{
#line 541 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	int displayed_number = md->details;
	if (displayed_number == 1) {
		HTML_OPEN_WITH("ul", "class=\"inwebfootnotetexts\"");
	}
	if (mode & TAGS_MDRMODE) HTML_OPEN_WITH("li", "class=\"footnote\" id=\"fn:%d\"", md->details);
	if (mode & TAGS_MDRMODE) HTML_OPEN_WITH("p", "class=\"inwebfootnote\"");
	if (mode & TAGS_MDRMODE) HTML_OPEN_WITH("sup", "id=\"fnref:%d\"", md->details);
	if (mode & TAGS_MDRMODE) HTML_OPEN_WITH("a", "href=\"#fn:%d\" rel=\"footnote\"", md->details);
	WRITE("%d", displayed_number);
	if (mode & TAGS_MDRMODE) HTML_CLOSE("a");
	if (mode & TAGS_MDRMODE) HTML_CLOSE("sup");
	WRITE("\n");
	markdown_item *r_from = md->down;
	int reopen_for_return_marker = FALSE;
	if ((r_from) && (r_from->type == PARAGRAPH_MIT)) {
		MDRenderer__recurse(OUT, state, r_from->down, mode, variation);
		r_from = r_from->next;
		if (r_from) {
			if (mode & TAGS_MDRMODE) HTML_CLOSE("p");
			reopen_for_return_marker = TRUE;
		}
	}
	int m = mode;
	for (markdown_item *c = r_from; c; c = c->next) {
		MDRenderer__recurse(OUT, state, c, m, variation);
		m = m & (~EXISTING_PAR_MDRMODE);
	}
	if (reopen_for_return_marker) {
		if (mode & TAGS_MDRMODE) HTML_CLOSE("p");
	}
	if (mode & TAGS_MDRMODE) HTML_OPEN_WITH("a", "href=\"#fnref:%d\" title=\"return to text\"", md->details);
	WRITE(" &#x21A9;");
	if (mode & TAGS_MDRMODE) HTML_CLOSE("a");
	if (mode & TAGS_MDRMODE) HTML_CLOSE("p");
	if (mode & TAGS_MDRMODE) HTML_CLOSE("li");
	if ((md->next == NULL) || (md->next->type != FOOTNOTE_BODY_MIT)) {
		if (mode & TAGS_MDRMODE) HTML_CLOSE("ul");
	}
	WRITE("\n");
	break;

}
#line 113 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;

		default:                        
{
#line 585 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
	int m = mode;
	for (markdown_item *c = md->down; c; c = c->next) {
		MDRenderer__recurse(OUT, state, c, m, variation);
		m = m & (~EXISTING_PAR_MDRMODE);
	}

}
#line 115 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
; break;
	}
	mode = old_mode;
}

#line 599 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
void MDRenderer__slice(OUTPUT_STREAM, markdown_item *md, int mode) {
	if (md) {
		int angles = 0;
		for (int i=md->from; i<=md->to; i++) {
			inchar32_t c = Markdown__get_at(md, i);
			if ((mode & ESCAPES_MDRMODE) && (c == '\\') && (i<md->to) &&
				(Characters__is_ASCII_punctuation(Markdown__get_at(md, i+1))))
				c = Markdown__get_at(md, ++i);
			else if ((mode & ENTITIES_MDRMODE) && (c == '&') && (i+2<=md->to)) {
				int at = i;
				TEMPORARY_TEXT(entity)
				inchar32_t d = c;
				while ((d != 0) && (d != ';')) {
					if (at > md->to) break;
					d = Markdown__get_at(md, at++);
					PUT_TO(entity, d);
				}
				if (d == ';') {
					inchar32_t A = 0, B = 0;
					int valid = HTMLEntities__parse(entity, &A, &B);
					DISCARD_TEXT(entity)
					if (valid) {
						if (A == 0) A = 0xFFFD;
						MDRenderer__char(OUT, A, mode);
						if (B) MDRenderer__char(OUT, B, mode);
						i = at - 1;
						continue;
					}
				}
			}
			if ((c == '<') && (angles++ == 0) && (mode & FILTERED_MDRMODE))
				MDRenderer__char(OUT, c, 0);
			else
				MDRenderer__char(OUT, c, mode);
		}
	}
}

#line 640 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
void MDRenderer__stream(OUTPUT_STREAM, text_stream *stream, int mode) {
	for (int i=0; i<Str__len(stream); i++)
		MDRenderer__char(OUT, Str__get_at(stream, i), mode);
}

#line 649 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
void MDRenderer__char(OUTPUT_STREAM, inchar32_t c, int mode) {
	if (mode & TOLOWER_MDRMODE) c = Characters__tolower(c);
	if (mode & RAW_MDRMODE) {
		PUT(c);
	} else if (mode & URI_MDRMODE) {
		if (c >= 0x10000) {
			MARKDOWN_URI_HEX(0xF0 + (unsigned char) (c >> 18));
			MARKDOWN_URI_HEX(0x80 + (unsigned char) ((c >> 12) & 0x3f));
			MARKDOWN_URI_HEX( 0x80 + (unsigned char) ((c >> 6) & 0x3f));
			MARKDOWN_URI_HEX(0x80 + (unsigned char) (c & 0x3f));
		} else if (c >= 0x800) {
			MARKDOWN_URI_HEX(0xE0 + (unsigned char) (c >> 12));
			MARKDOWN_URI_HEX(0x80 + (unsigned char) ((c >> 6) & 0x3f));
			MARKDOWN_URI_HEX(0x80 + (unsigned char) (c & 0x3f));
		} else if (c >= 0x80) {
			MARKDOWN_URI_HEX(0xC0 + (unsigned char) (c >> 6));
			MARKDOWN_URI_HEX(0x80 + (unsigned char) (c & 0x3f));
		} else {
			switch (c) {
				case '<': WRITE("&lt;"); break;
				case '&': WRITE("&amp;"); break;
				case '>': WRITE("&gt;"); break;
				case '[': MARKDOWN_URI_HEX((unsigned char) c); break;
				case '\\':MARKDOWN_URI_HEX((unsigned char) c); break;
				case '\"':MARKDOWN_URI_HEX((unsigned char) c); break;
				case ']': MARKDOWN_URI_HEX((unsigned char) c); break;
				case '`': MARKDOWN_URI_HEX((unsigned char) c); break;
				case ' ': MARKDOWN_URI_HEX((unsigned char) c); break;
				default: PUT(c); break;
			}
		}
	} else {
		switch (c) {
			case '<': WRITE("&lt;"); break;
			case '&': WRITE("&amp;"); break;
			case '>': WRITE("&gt;"); break;
			case '"': WRITE("&quot;"); break;
			default: PUT(c); break;
		}
	}
}

#line 703 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
void MDRenderer__hex_digit(OUTPUT_STREAM, unsigned int x) {
	x = x%16;
	if (x<10) PUT('0'+x);
	else PUT('A'+(x-10));
}

#line 13 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_feature *markdown_feature_registry[MAX_MARKDOWNFEATURES];

#line 15 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void MarkdownVariations__start(void) {
	Markdown__create_item_types();
	for (int i=0; i<MAX_MARKDOWNFEATURES; i++) markdown_feature_registry[i] = NULL;
	MarkdownVariations__define_CommonMark();
	MarkdownVariations__define_GFM();
	MarkdownVariations__define_IWFM();
}

#line 23 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_variation *CommonMark_variation = NULL;
markdown_variation *GitHub_flavored_Markdown_variation = NULL;
markdown_variation *Inweb_flavoured_Markdown_variation = NULL;
markdown_variation *simplified_Inweb_flavoured_Markdown_variation = NULL;
markdown_variation *TeX_flavoured_Markdown_variation = NULL;

#line 29 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_variation *MarkdownVariations__CommonMark(void) {
	return CommonMark_variation;
}

#line 33 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_variation *MarkdownVariations__GitHub_flavored_Markdown(void) {
	return GitHub_flavored_Markdown_variation;
}

#line 37 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_variation *MarkdownVariations__Inweb_flavoured_Markdown(void) {
	return Inweb_flavoured_Markdown_variation;
}

#line 41 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_variation *MarkdownVariations__simplified_Inweb_flavoured_Markdown(void) {
	return simplified_Inweb_flavoured_Markdown_variation;
}

#line 45 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_variation *MarkdownVariations__TeX_flavoured_Markdown(void) {
	return TeX_flavoured_Markdown_variation;
}

#line 64 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_variation *MarkdownVariations__new(text_stream *name) {
	markdown_variation *variation = CREATE(markdown_variation);
	variation->name = Str__duplicate(name);
	variation->methods = Methods__new_set();
	for (int i=0; i<NO_DEFINED_MARKDOWNFEATURE_VALUES; i++)
		variation->active_built_in_features[i] = FALSE;
	MarkdownVariations__make_baseline_features_active(variation);
	return variation;
}

#line 74 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void MarkdownVariations__add_feature(markdown_variation *variation, int feature_id) {
	variation->active_built_in_features[feature_id] = TRUE;
}

#line 78 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void MarkdownVariations__remove_feature(markdown_variation *variation, int feature_id) {
	variation->active_built_in_features[feature_id] = FALSE;
}

#line 82 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void MarkdownVariations__copy_features_of(markdown_variation *to, markdown_variation *from) {
	for (int i=0; i<NO_DEFINED_MARKDOWNFEATURE_VALUES; i++)
		to->active_built_in_features[i] = from->active_built_in_features[i];
}

#line 97 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_feature *MarkdownVariations__new_feature(text_stream *name, int id) {
	markdown_feature *feature = CREATE(markdown_feature);
	if (id >= MAX_MARKDOWNFEATURES) internal_error("too many Markdown features");
	feature->name = Str__duplicate(name);
	feature->feature_ID = id;
	feature->methods = Methods__new_set();
	if (markdown_feature_registry[id]) internal_error("Markdown feature ID clash");
	markdown_feature_registry[id] = feature;
	return feature;
}

#line 112 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
int MarkdownVariations__supports(markdown_variation *variation, int feature_id) {
	return variation->active_built_in_features[feature_id];
}

#line 141 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_feature *block_quotes_Markdown_feature = NULL;
markdown_feature *ordered_lists_Markdown_feature = NULL;
markdown_feature *unordered_lists_Markdown_feature = NULL;
markdown_feature *indented_code_blocks_Markdown_feature = NULL;
markdown_feature *fenced_code_blocks_Markdown_feature = NULL;
markdown_feature *HTML_blocks_Markdown_feature = NULL;
markdown_feature *thematic_markers_Markdown_feature = NULL;
markdown_feature *ATX_headings_Markdown_feature = NULL;
markdown_feature *setext_headings_Markdown_feature = NULL;

#line 151 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_feature *web_autolinks_Markdown_feature = NULL;
markdown_feature *email_autolinks_Markdown_feature = NULL;
markdown_feature *inline_HTML_Markdown_feature = NULL;
markdown_feature *backticked_code_Markdown_feature = NULL;
markdown_feature *links_Markdown_feature = NULL;
markdown_feature *images_Markdown_feature = NULL;
markdown_feature *asterisk_emphasis_Markdown_feature = NULL;
markdown_feature *underscore_emphasis_Markdown_feature = NULL;

#line 160 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_feature *entities_Markdown_feature = NULL;

#line 162 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void MarkdownVariations__define_CommonMark(void) {
	block_quotes_Markdown_feature =         MarkdownVariations__new_feature(TL_IS_2448,         BLOCK_QUOTES_MARKDOWNFEATURE);
	ordered_lists_Markdown_feature =        MarkdownVariations__new_feature(TL_IS_2449,        ORDERED_LISTS_MARKDOWNFEATURE);
	unordered_lists_Markdown_feature =      MarkdownVariations__new_feature(TL_IS_2450,      UNORDERED_LISTS_MARKDOWNFEATURE);
	indented_code_blocks_Markdown_feature = MarkdownVariations__new_feature(TL_IS_2451, INDENTED_CODE_BLOCKS_MARKDOWNFEATURE);
	fenced_code_blocks_Markdown_feature =   MarkdownVariations__new_feature(TL_IS_2452,   FENCED_CODE_BLOCKS_MARKDOWNFEATURE);
	HTML_blocks_Markdown_feature =          MarkdownVariations__new_feature(TL_IS_2453,          HTML_BLOCKS_MARKDOWNFEATURE);
	thematic_markers_Markdown_feature =     MarkdownVariations__new_feature(TL_IS_2454,     THEMATIC_MARKERS_MARKDOWNFEATURE);
	ATX_headings_Markdown_feature =         MarkdownVariations__new_feature(TL_IS_2455,         ATX_HEADINGS_MARKDOWNFEATURE);
	setext_headings_Markdown_feature =      MarkdownVariations__new_feature(TL_IS_2456,      SETEXT_HEADINGS_MARKDOWNFEATURE);

	web_autolinks_Markdown_feature =        MarkdownVariations__new_feature(TL_IS_2457,        WEB_AUTOLINKS_MARKDOWNFEATURE);
	email_autolinks_Markdown_feature =      MarkdownVariations__new_feature(TL_IS_2458,      EMAIL_AUTOLINKS_MARKDOWNFEATURE);
	inline_HTML_Markdown_feature =          MarkdownVariations__new_feature(TL_IS_2459,          INLINE_HTML_MARKDOWNFEATURE);
	backticked_code_Markdown_feature =      MarkdownVariations__new_feature(TL_IS_2460,      BACKTICKED_CODE_MARKDOWNFEATURE);
	links_Markdown_feature =                MarkdownVariations__new_feature(TL_IS_2461,                LINKS_MARKDOWNFEATURE);
	images_Markdown_feature =               MarkdownVariations__new_feature(TL_IS_2462,               IMAGES_MARKDOWNFEATURE);
	asterisk_emphasis_Markdown_feature =    MarkdownVariations__new_feature(TL_IS_2463,             ASTERISK_EMPHASIS_MARKDOWNFEATURE);
	underscore_emphasis_Markdown_feature =  MarkdownVariations__new_feature(TL_IS_2464,             UNDERSCORE_EMPHASIS_MARKDOWNFEATURE);

	entities_Markdown_feature =             MarkdownVariations__new_feature(TL_IS_2465,             ENTITIES_MARKDOWNFEATURE);

	CommonMark_variation = MarkdownVariations__new(TL_IS_2466);
}

#line 187 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void MarkdownVariations__make_baseline_features_active(markdown_variation *variation) {
	MarkdownVariations__add_feature(variation, BLOCK_QUOTES_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, ORDERED_LISTS_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, UNORDERED_LISTS_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, INDENTED_CODE_BLOCKS_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, FENCED_CODE_BLOCKS_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, HTML_BLOCKS_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, THEMATIC_MARKERS_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, ATX_HEADINGS_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, SETEXT_HEADINGS_MARKDOWNFEATURE);

	MarkdownVariations__add_feature(variation, WEB_AUTOLINKS_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, EMAIL_AUTOLINKS_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, INLINE_HTML_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, BACKTICKED_CODE_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, LINKS_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, IMAGES_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, ASTERISK_EMPHASIS_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, UNDERSCORE_EMPHASIS_MARKDOWNFEATURE);

	MarkdownVariations__add_feature(variation, ENTITIES_MARKDOWNFEATURE);
}

#line 223 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_feature *strikethrough_Markdown_feature = NULL;
markdown_feature *tables_Markdown_feature = NULL;
markdown_feature *task_list_items_Markdown_feature = NULL;
markdown_feature *extended_autolinks_Markdown_feature = NULL;
markdown_feature *disallowed_raw_HTML_Markdown_feature = NULL;
markdown_feature *alerts_Markdown_feature = NULL;

#line 230 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void MarkdownVariations__define_GFM(void) {
	strikethrough_Markdown_feature =       MarkdownVariations__new_feature(TL_IS_2467,       STRIKETHROUGH_MARKDOWNFEATURE);
	tables_Markdown_feature =              MarkdownVariations__new_feature(TL_IS_2468,              TABLES_MARKDOWNFEATURE);
	task_list_items_Markdown_feature =     MarkdownVariations__new_feature(TL_IS_2469,     TASK_LIST_ITEMS_MARKDOWNFEATURE);
	extended_autolinks_Markdown_feature =  MarkdownVariations__new_feature(TL_IS_2470,  EXTENDED_AUTOLINKS_MARKDOWNFEATURE);
	disallowed_raw_HTML_Markdown_feature = MarkdownVariations__new_feature(TL_IS_2471, DISALLOWED_RAW_HTML_MARKDOWNFEATURE);
	alerts_Markdown_feature =              MarkdownVariations__new_feature(TL_IS_2472,              ALERTS_MARKDOWNFEATURE);

	GitHub_flavored_Markdown_variation = MarkdownVariations__new(TL_IS_2473);
	MarkdownVariations__make_GitHub_features_active(GitHub_flavored_Markdown_variation);
}

#line 242 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void MarkdownVariations__make_GitHub_features_active(markdown_variation *variation) {
	MarkdownVariations__add_feature(variation, STRIKETHROUGH_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, TABLES_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, TASK_LIST_ITEMS_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, EXTENDED_AUTOLINKS_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, DISALLOWED_RAW_HTML_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, ALERTS_MARKDOWNFEATURE);
	METHOD_ADD(alerts_Markdown_feature, POST_PHASE_I_MARKDOWN_MTID,
		MarkdownVariations__GH_intervene_after_Phase_I);
}

#line 254 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void MarkdownVariations__GH_intervene_after_Phase_I(markdown_feature *feature,
	markdown_item *md, md_links_dictionary *link_references) {
	MarkdownVariations__find_alerts_r(md);
}

#line 259 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void MarkdownVariations__find_alerts_r(markdown_item *md) {
	for (markdown_item *ch = md->down; ch; ch=ch->next) {
		if ((ch->type == BLOCK_QUOTE_MIT) && (ch->down->type == PARAGRAPH_MIT)) {
			TEMPORARY_TEXT(opener)
			text_stream *t = ch->down->stashed;
			int i = 0, phase = 1, succeeded = TRUE;
			for (; i<Str__len(t); i++) {
				inchar32_t c = Str__get_at(t, i);
				if (c == '\n') {
					if (phase == 1) succeeded = FALSE;
					i++; break;
				}
				if (Characters__is_whitespace(c)) {
					if (phase == 2) phase = 3;
				} else {
					if (phase == 1) { phase = 2; PUT_TO(opener, c); }
					else if (phase == 2) PUT_TO(opener, c);
					else { succeeded = FALSE; break; }
				}
			}
			if (succeeded) {
				int form = -1;
				if (Str__eq(opener, TL_IS_2474))      form = NOTE_GHALERTFORM;
				if (Str__eq(opener, TL_IS_2475))       form = TIP_GHALERTFORM;
				if (Str__eq(opener, TL_IS_2476)) form = IMPORTANT_GHALERTFORM;
				if (Str__eq(opener, TL_IS_2477))   form = WARNING_GHALERTFORM;
				if (Str__eq(opener, TL_IS_2478))   form = CAUTION_GHALERTFORM;
				if (form != -1) {
					ch->type = ALERT_MIT;
					Markdown__set_alert_type(ch, form);
					if (i<Str__len(t)) {
						for (int j=0; i+j <= Str__len(t); j++)
							Str__put_at(ch->down->stashed, j, Str__get_at(ch->down->stashed, i+j));
					} else {
						ch->down = ch->down->next;
					}
				}
			}
			DISCARD_TEXT(opener)
		}
		MarkdownVariations__find_alerts_r(ch);
	}
}

#line 316 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_feature *TeX_Markdown_feature = NULL;
markdown_feature *alt_TeX_Markdown_feature = NULL;
markdown_feature *inweb_links_Markdown_feature = NULL;
markdown_feature *alt_inweb_links_Markdown_feature = NULL;
markdown_feature *inweb_syntax_colouring_Markdown_feature = NULL;
markdown_feature *text_as_images_Markdown_feature;
markdown_feature *footnotes_Markdown_feature = NULL;
markdown_feature *stroked_code_Markdown_feature = NULL;

#line 325 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void MarkdownVariations__define_IWFM(void) {
	TeX_Markdown_feature =             MarkdownVariations__new_feature(TL_IS_2479,             TEX_MARKDOWNFEATURE);
	alt_TeX_Markdown_feature =         MarkdownVariations__new_feature(TL_IS_2480,         ALT_TEX_MARKDOWNFEATURE);
	inweb_links_Markdown_feature =     MarkdownVariations__new_feature(TL_IS_2481,     INWEB_LINKS_MARKDOWNFEATURE);
	alt_inweb_links_Markdown_feature = MarkdownVariations__new_feature(TL_IS_2482, ALT_INWEB_LINKS_MARKDOWNFEATURE);
	inweb_syntax_colouring_Markdown_feature = MarkdownVariations__new_feature(TL_IS_2483, INWEB_SYNTAX_COLOURING_MARKDOWNFEATURE);
	text_as_images_Markdown_feature =  MarkdownVariations__new_feature(TL_IS_2484, TEXT_AS_IMAGES_MARKDOWNFEATURE);
	footnotes_Markdown_feature =       MarkdownVariations__new_feature(TL_IS_2485, FOOTNOTES_MARKDOWNFEATURE);
	stroked_code_Markdown_feature =    MarkdownVariations__new_feature(TL_IS_2486,    STROKED_CODE_MARKDOWNFEATURE);

	Inweb_flavoured_Markdown_variation = MarkdownVariations__new(TL_IS_2487);
	MarkdownVariations__make_GitHub_features_active(Inweb_flavoured_Markdown_variation);
	MarkdownVariations__make_Inweb_features_active(Inweb_flavoured_Markdown_variation);

	simplified_Inweb_flavoured_Markdown_variation = MarkdownVariations__new(TL_IS_2488);
	MarkdownVariations__make_simplified_Inweb_features_active(simplified_Inweb_flavoured_Markdown_variation);

	TeX_flavoured_Markdown_variation = MarkdownVariations__new(TL_IS_2489);
	MarkdownVariations__make_TeX_flavoured_Markdown_features_active(TeX_flavoured_Markdown_variation);
}

#line 346 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void MarkdownVariations__make_Inweb_features_active(markdown_variation *variation) {
	MarkdownVariations__add_feature(variation, TEX_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, INWEB_LINKS_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, FOOTNOTES_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, INWEB_SYNTAX_COLOURING_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, TEXT_AS_IMAGES_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, EXTENDED_AUTOLINKS_MARKDOWNFEATURE);
}

#line 355 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void MarkdownVariations__make_simplified_Inweb_features_active(markdown_variation *variation) {
	MarkdownVariations__remove_feature(variation, BLOCK_QUOTES_MARKDOWNFEATURE);


	MarkdownVariations__remove_feature(variation, INDENTED_CODE_BLOCKS_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, FENCED_CODE_BLOCKS_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, HTML_BLOCKS_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, THEMATIC_MARKERS_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, ATX_HEADINGS_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, SETEXT_HEADINGS_MARKDOWNFEATURE);

	MarkdownVariations__remove_feature(variation, WEB_AUTOLINKS_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, EMAIL_AUTOLINKS_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, INLINE_HTML_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, BACKTICKED_CODE_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, LINKS_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, IMAGES_MARKDOWNFEATURE);

	MarkdownVariations__add_feature(variation, TEX_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, INWEB_LINKS_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, FOOTNOTES_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, STROKED_CODE_MARKDOWNFEATURE);
}

#line 379 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void MarkdownVariations__make_TeX_flavoured_Markdown_features_active(markdown_variation *variation) {
	MarkdownVariations__remove_feature(variation, BLOCK_QUOTES_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, ORDERED_LISTS_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, UNORDERED_LISTS_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, INDENTED_CODE_BLOCKS_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, FENCED_CODE_BLOCKS_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, HTML_BLOCKS_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, THEMATIC_MARKERS_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, ATX_HEADINGS_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, SETEXT_HEADINGS_MARKDOWNFEATURE);

	MarkdownVariations__remove_feature(variation, WEB_AUTOLINKS_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, EMAIL_AUTOLINKS_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, INLINE_HTML_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, BACKTICKED_CODE_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, LINKS_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, IMAGES_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, ASTERISK_EMPHASIS_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(variation, UNDERSCORE_EMPHASIS_MARKDOWNFEATURE);

	MarkdownVariations__add_feature(variation, TEX_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(variation, STROKED_CODE_MARKDOWNFEATURE);


}

#line 416 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
int MarkdownVariations__intervene_in_rendering(markdown_variation *variation,
	text_stream *OUT, markdown_item *md, int mode) {
	markdown_feature *feature;
	LOOP_OVER(feature, markdown_feature) {
		if (MarkdownVariations__supports(variation, feature->feature_ID)) {
			int rv = FALSE;
			INT_METHOD_CALL(rv, feature, RENDER_MARKDOWN_MTID, OUT, md, mode);
			if (rv) return TRUE;
		}
	}
	return FALSE;
}

#line 440 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void MarkdownVariations__intervene_after_Phase_I(markdown_variation *variation,
	markdown_item *tree, md_links_dictionary *link_references) {
	markdown_feature *feature;
	LOOP_OVER(feature, markdown_feature) {
		if (MarkdownVariations__supports(variation, feature->feature_ID)) {
			VOID_METHOD_CALL(feature, POST_PHASE_I_MARKDOWN_MTID, tree, link_references);
		}
	}
}
void MarkdownVariations__intervene_after_Phase_II(markdown_variation *variation,
	markdown_item *tree, md_links_dictionary *link_references) {
	markdown_feature *feature;
	LOOP_OVER(feature, markdown_feature) {
		if (MarkdownVariations__supports(variation, feature->feature_ID)) {
			VOID_METHOD_CALL(feature, POST_PHASE_II_MARKDOWN_MTID, tree, link_references);
		}
	}
}

#line 469 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
int MarkdownVariations__multifile_mode(markdown_variation *variation,
	markdown_item *tree, md_links_dictionary *link_references) {
	if (tree->down) {
		markdown_feature *feature;
		LOOP_OVER(feature, markdown_feature) {
			if (MarkdownVariations__supports(variation, feature->feature_ID)) {
				int rv = FALSE;
				INT_METHOD_CALL(rv, feature, MULTIFILE_MARKDOWN_MTID, tree, link_references);
				if (rv) {
					MarkdownVariations__assign_URLs_to_headings(tree, link_references);
					return TRUE;
				}
			}
		}
	}
	return FALSE;
}

#line 487 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void MarkdownVariations__assign_URLs_to_headings(markdown_item *tree,
	md_links_dictionary *link_references) {
	if (tree->down->type != VOLUME_MIT) {
		markdown_item *index = Markdown__new_volume_marker(TL_IS_2490);
		index->next = tree->down; tree->down = index;
	}
	for (markdown_item *md = tree->down; md; md = md->next) {
		if (md->type == VOLUME_MIT) {
			md->down = md->next; md->next = NULL;
			markdown_item *ch = md->down, *prev_ch = NULL;
			while ((ch) && (ch->type != VOLUME_MIT)) { prev_ch = ch, ch = ch->next; }
			if (ch) { prev_ch->next = NULL; md->next = ch; }
		}
	}
	for (markdown_item *vol = tree->down; vol; vol = vol->next) {
		if (vol->type == VOLUME_MIT) {
			if ((vol->down) && (vol->down->type != FILE_MIT)) {
				#ifdef SUPERVISOR_MODULE
				text_stream *home_URL = DocumentationCompiler__home_URL_at_volume_item(vol);
				#endif
				#ifndef SUPERVISOR_MODULE
				text_stream *home_URL = TL_IS_2491;
				#endif
				markdown_item *index = Markdown__new_file_marker(Filenames__from_text(home_URL));
				index->next = vol->down; vol->down = index;
			}
			for (markdown_item *md = vol->down; md; md = md->next) {
				if (md->type == FILE_MIT) {
					md->down = md->next; md->next = NULL;
					markdown_item *ch = md->down, *prev_ch = NULL;
					while ((ch) && (ch->type != FILE_MIT) && (ch->type != VOLUME_MIT)) { prev_ch = ch, ch = ch->next; }
					if (ch) { prev_ch->next = NULL; md->next = ch; }
				}
			}
		}
	}

	markdown_item *headings[7] = { NULL, NULL, NULL, NULL, NULL, NULL, NULL };
	MarkdownVariations__multifile_r(tree->down, link_references, headings, NULL);
}

#line 531 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void MarkdownVariations__multifile_r(markdown_item *md, md_links_dictionary *link_references,
	markdown_item *headings[7], markdown_item *file_item) {
	int non_heading_found = FALSE;
	for (; md; md = md->next) {
		if (md->type == HEADING_MIT) {
			int L = Markdown__get_heading_level(md);
			headings[L] = md;
			for (int i=L+1; i<=6; i++) headings[i] = NULL;
			text_stream *URL = Str__new();
			if (file_item) {
				WRITE_TO(URL, "%f", Markdown__get_filename(file_item));
			}
			TEMPORARY_TEXT(xref)
			TEMPORARY_TEXT(anchor)
			match_results mr = Regexp__create_mr();
			if (Regexp__match(&mr, md->stashed, U"Chapter (%d+): *(%c*)")) {
				WRITE_TO(xref, "%S", mr.exp[1]);
				WRITE_TO(anchor, "chapter%S", mr.exp[0]);
			} else if (Regexp__match(&mr, md->stashed, U"Chapter (%d+)")) {
				WRITE_TO(xref, "%S", md->stashed);
				WRITE_TO(anchor, "chapter%S", mr.exp[0]);
			} else if (Regexp__match(&mr, md->stashed, U"Section (%d+).(%d+): *(%c*)")) {
				WRITE_TO(xref, "%S", mr.exp[2]);
				WRITE_TO(anchor, "c%Ss%S", mr.exp[0], mr.exp[1]);
			} else if (Regexp__match(&mr, md->stashed, U"Section (%d+).(%d+)")) {
				WRITE_TO(xref, "%S", md->stashed);
				WRITE_TO(anchor, "c%Ss%S", mr.exp[0], mr.exp[1]);
			} else if (Regexp__match(&mr, md->stashed, U"Section (%d+): *(%c*)")) {
				WRITE_TO(xref, "%S", mr.exp[1]);
				WRITE_TO(anchor, "s%S", mr.exp[0]);
			} else if (Regexp__match(&mr, md->stashed, U"Section (%d+)")) {
				WRITE_TO(xref, "%S", md->stashed);
				WRITE_TO(anchor, "s%S", mr.exp[0]);
			} else {
				WRITE_TO(xref, "%S", md->stashed);
				WRITE_TO(anchor, "heading%d", md->id);
			}
			Regexp__dispose_of(&mr);
			if (non_heading_found) {
				WRITE_TO(URL, "#%S", anchor);
			}
			md->user_state = STORE_POINTER_text_stream(URL);
			Markdown__create(link_references, xref, URL, md->stashed);
			DISCARD_TEXT(xref)
			DISCARD_TEXT(anchor)
		} else {
			non_heading_found = TRUE;
		}
		MarkdownVariations__multifile_r(md->down, link_references, headings, (md->type == FILE_MIT)?md:NULL);
	}
}

#line 583 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
text_stream *MarkdownVariations__URL_for_heading(markdown_item *md) {
	if ((md) && (md->type == HEADING_MIT) && (Markdown__get_heading_level(md) <= 2))
		if (GENERAL_POINTER_IS_NULL(md->user_state) == FALSE)
			return RETRIEVE_POINTER_text_stream(md->user_state);
	return NULL;
}

#line 10 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
markdown_variation *Inform_flavoured_Markdown = NULL;

#line 12 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
markdown_variation *InformFlavouredMarkdown__variation(void) {
	if (Inform_flavoured_Markdown) return Inform_flavoured_Markdown;
	Inform_flavoured_Markdown = MarkdownVariations__new(TL_IS_2492);

	MarkdownVariations__copy_features_of(Inform_flavoured_Markdown,
		MarkdownVariations__GitHub_flavored_Markdown());

	MarkdownVariations__remove_feature(Inform_flavoured_Markdown, HTML_BLOCKS_MARKDOWNFEATURE);
	MarkdownVariations__remove_feature(Inform_flavoured_Markdown, INLINE_HTML_MARKDOWNFEATURE);

	
{
#line 44 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	markdown_feature *fe = MarkdownVariations__new_feature(TL_IS_2493,
		FORMATTING_ERRORS_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(Inform_flavoured_Markdown,
		FORMATTING_ERRORS_MARKDOWNFEATURE);
	METHOD_ADD(fe, RENDER_MARKDOWN_MTID, InformFlavouredMarkdown__render_errors);
	Markdown__new_leaf_block_type(INFORM_ERROR_MARKER_MIT, TL_IS_2494);

}
#line 22 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
	
{
#line 87 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	markdown_feature *he = MarkdownVariations__new_feature(TL_IS_2496,
		OLD_INDOC_HEADINGS_MARKDOWNFEATURE);
	METHOD_ADD(he, POST_PHASE_I_MARKDOWN_MTID,
		InformFlavouredMarkdown__OIH_intervene_after_Phase_I);
	MarkdownVariations__add_feature(Inform_flavoured_Markdown,
		OLD_INDOC_HEADINGS_MARKDOWNFEATURE);

}
#line 23 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
	
{
#line 137 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	markdown_feature *he = MarkdownVariations__new_feature(TL_IS_2497,
		DESCRIPTIVE_INFORM_HEADINGS_MARKDOWNFEATURE);
	METHOD_ADD(he, POST_PHASE_I_MARKDOWN_MTID,
		InformFlavouredMarkdown__Inform_headings_intervene_after_Phase_I);
	METHOD_ADD(he, RENDER_MARKDOWN_MTID, InformFlavouredMarkdown__render_descriptive_headings);
	MarkdownVariations__add_feature(Inform_flavoured_Markdown,
		DESCRIPTIVE_INFORM_HEADINGS_MARKDOWNFEATURE);

}
#line 24 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
	
{
#line 311 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	markdown_feature *ee =
		MarkdownVariations__new_feature(TL_IS_2498, EMBEDDED_EXAMPLES_MARKDOWNFEATURE);
	METHOD_ADD(ee, POST_PHASE_I_MARKDOWN_MTID, InformFlavouredMarkdown__EE_intervene_after_Phase_I);
	METHOD_ADD(ee, RENDER_MARKDOWN_MTID, InformFlavouredMarkdown__EE_render);
	MarkdownVariations__add_feature(Inform_flavoured_Markdown, EMBEDDED_EXAMPLES_MARKDOWNFEATURE);
	Markdown__new_container_block_type(INFORM_EXAMPLE_HEADING_MIT, TL_IS_2499);

}
#line 25 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
	
{
#line 575 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	markdown_feature *pi = MarkdownVariations__new_feature(TL_IS_2508,
		PASTE_BUTTONS_MARKDOWNFEATURE);
	METHOD_ADD(pi, POST_PHASE_I_MARKDOWN_MTID,
		InformFlavouredMarkdown__paste_buttons_intervene_after_Phase_I);
	MarkdownVariations__add_feature(Inform_flavoured_Markdown, PASTE_BUTTONS_MARKDOWNFEATURE);

}
#line 26 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
	
{
#line 634 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	markdown_feature *pd = MarkdownVariations__new_feature(TL_IS_2511,
		PHRASE_DEFN_BOXES_MARKDOWNFEATURE);
	METHOD_ADD(pd, POST_PHASE_I_MARKDOWN_MTID,
		InformFlavouredMarkdown__PD_intervene_after_Phase_I);
	METHOD_ADD(pd, RENDER_MARKDOWN_MTID, InformFlavouredMarkdown__PD_render);
	MarkdownVariations__add_feature(Inform_flavoured_Markdown, PHRASE_DEFN_BOXES_MARKDOWNFEATURE);
	Markdown__new_leaf_block_type(PHRASE_HEADER_MIT, TL_IS_2512);

}
#line 27 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
	
{
#line 740 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	MarkdownVariations__new_feature(TL_IS_2520, INDEXING_MARKS_MARKDOWNFEATURE);
	MarkdownVariations__add_feature(Inform_flavoured_Markdown,
		INDEXING_MARKS_MARKDOWNFEATURE);
	Markdown__new_quasiplainish_inline_type(INDEX_MARKER_MIT, TL_IS_2521);

}
#line 28 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
	
{
#line 754 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	markdown_feature *he = MarkdownVariations__new_feature(TL_IS_2522,
		HEADING_MARKERS_MARKDOWNFEATURE);
	METHOD_ADD(he, POST_PHASE_I_MARKDOWN_MTID,
		InformFlavouredMarkdown__HM_intervene_after_Phase_I);
	MarkdownVariations__add_feature(Inform_flavoured_Markdown,
		HEADING_MARKERS_MARKDOWNFEATURE);
	Markdown__new_leaf_block_type(HEADING_MARKER_MIT, TL_IS_2523);

}
#line 29 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
	
{
#line 790 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	markdown_feature *pg = MarkdownVariations__new_feature(TL_IS_2524,
		PARAGRAPH_GATING_MARKDOWNFEATURE);
	METHOD_ADD(pg, POST_PHASE_I_MARKDOWN_MTID,
		InformFlavouredMarkdown__PG_intervene_after_Phase_I);
	MarkdownVariations__add_feature(Inform_flavoured_Markdown,
		PARAGRAPH_GATING_MARKDOWNFEATURE);
	METHOD_ADD(pg, RENDER_MARKDOWN_MTID, InformFlavouredMarkdown__PG_render);
	Markdown__new_container_block_type(GATE_MIT, TL_IS_2525);

}
#line 30 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
	
{
#line 865 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	markdown_feature *sc =
		MarkdownVariations__new_feature(TL_IS_2526,
			INFORM_SYNTAX_COLOURING_MARKDOWNFEATURE);
	METHOD_ADD(sc, RENDER_MARKDOWN_MTID, InformFlavouredMarkdown__SC_render);
	MarkdownVariations__add_feature(Inform_flavoured_Markdown,
		INFORM_SYNTAX_COLOURING_MARKDOWNFEATURE);

}
#line 31 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;

	return Inform_flavoured_Markdown;
}

#line 52 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
markdown_item *InformFlavouredMarkdown__error_item(text_stream *text) {
	markdown_item *E = Markdown__new_item(INFORM_ERROR_MARKER_MIT);
	E->stashed = Str__duplicate(text);
	return E;
}

#line 58 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
int InformFlavouredMarkdown__render_errors(markdown_feature *feature, text_stream *OUT,
	markdown_item *md, int mode) {
	if (md->type == INFORM_ERROR_MARKER_MIT) {
		HTML_OPEN_WITH("p", "class=\"documentationerrorbox\"");
		HTML__begin_span(OUT, TL_IS_2495);
		WRITE("Error: %S", md->stashed);
		HTML_CLOSE("span");
		HTML_CLOSE("p");
		return TRUE;
	}
	return FALSE;
}

#line 95 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__OIH_intervene_after_Phase_I(markdown_feature *feature,
	markdown_item *md, md_links_dictionary *link_references) {
	if (md->type == PARAGRAPH_MIT) {
		text_stream *line = md->stashed;
		match_results mr = Regexp__create_mr();
		if (Regexp__match(&mr, line, U"%[x%] *(%c+?)")) {
			MDBlockParser__change_type(NULL, md, HEADING_MIT);
			Markdown__set_heading_level(md, 2);
			Str__clear(line);
			WRITE_TO(line, "%S", mr.exp[0]);
		} else if (Regexp__match(&mr, line, U"%[Chapter: *(%c+)%] *(%c+?)")) {
			MDBlockParser__change_type(NULL, md, HEADING_MIT);
			Markdown__set_heading_level(md, 1);
			Str__clear(line);
			WRITE_TO(line, "%S", mr.exp[0]);
			markdown_item *sect = Markdown__new_item(HEADING_MIT);
			Markdown__set_heading_level(sect, 2);
			sect->stashed = Str__duplicate(mr.exp[1]);
			sect->next = md->next; md->next = sect;
		}
		Regexp__dispose_of(&mr);
	}
	for (markdown_item *ch = md->down; ch; ch=ch->next) {
		InformFlavouredMarkdown__OIH_intervene_after_Phase_I(feature, ch, link_references);
	}
}

#line 146 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__Inform_headings_intervene_after_Phase_I(markdown_feature *feature,
	markdown_item *tree, md_links_dictionary *link_references) {
	InformFlavouredMarkdown__Inform_headings_r(tree);
}

#line 151 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__Inform_headings_r(markdown_item *md) {
	if (md->type == PARAGRAPH_MIT) {
		text_stream *line = md->stashed;
		match_results mr = Regexp__create_mr();
		if ((Regexp__match(&mr, line, U"Section *: *(%c+?)")) ||
			(Regexp__match(&mr, line, U"Section *- *(%c+?)"))) {
			MDBlockParser__change_type(NULL, md, HEADING_MIT);
			Markdown__set_heading_level(md, 2);
			Str__clear(line);
			WRITE_TO(line, "%S", mr.exp[0]);
		} else if ((Regexp__match(&mr, line, U"Chapter *: *(%c+?)")) ||
			(Regexp__match(&mr, line, U"Chapter *- *(%c+?)"))) {
			MDBlockParser__change_type(NULL, md, HEADING_MIT);
			Markdown__set_heading_level(md, 1);
			Str__clear(line);
			WRITE_TO(line, "%S", mr.exp[0]);
		}
		Regexp__dispose_of(&mr);
	}
	for (markdown_item *ch = md->down; ch; ch=ch->next) {
		InformFlavouredMarkdown__Inform_headings_r(ch);
	}
}

#line 180 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__number_headings(markdown_item *tree) {
	int section_number = 0, chapter_number = 0;
	TEMPORARY_TEXT(latest)
	InformFlavouredMarkdown__number_headings_r(tree, &section_number, &chapter_number, latest, 0);
	DISCARD_TEXT(latest)
}

#line 187 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__number_headings_r(markdown_item *md,
	int *section_number, int *chapter_number, text_stream *latest, int level) {
	if (md->type == VOLUME_MIT) {
		*section_number = 0;
		*chapter_number = 0;
	}
	if (md->type == HEADING_MIT) {
		switch (Markdown__get_heading_level(md)) {
			case 1: {
				if (level > 1) {
					MDBlockParser__change_type(NULL, md, PARAGRAPH_MIT);
				} else {
					md->user_state = STORE_POINTER_text_stream(md->stashed);
					(*chapter_number)++;
					(*section_number) = 0;
					Str__clear(latest);
					WRITE_TO(latest, "Chapter %d: %S", *chapter_number, md->stashed);
					md->stashed = Str__duplicate(latest);
				}
				break;
			}
			case 2: {
				if (level > 1) {
					MDBlockParser__change_type(NULL, md, PARAGRAPH_MIT);
				} else {
					md->user_state = STORE_POINTER_text_stream(md->stashed);
					(*section_number)++;
					Str__clear(latest);
					WRITE_TO(latest, "Section ");
					if (*chapter_number > 0) WRITE_TO(latest, "%d.", *chapter_number);
					WRITE_TO(latest, "%d: %S", *section_number, md->stashed);
					md->stashed = Str__duplicate(latest);
				}
				break;
			}
		}
	}
	for (markdown_item *ch = md->down; ch; ch=ch->next) {
		InformFlavouredMarkdown__number_headings_r(ch, section_number, chapter_number,
			latest, level + 1);
	}
}

#line 231 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
markdown_item *InformFlavouredMarkdown__find_section(markdown_item *md, text_stream *name) {
	if (Str__len(name) == 0) return NULL;
	markdown_item *result = NULL;
	if (md) InformFlavouredMarkdown__find_s(md, name, &result);
	return result;
}

#line 238 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__find_s(markdown_item *md, text_stream *name, markdown_item **result) {
	if (md->type == HEADING_MIT) {
		switch (Markdown__get_heading_level(md)) {
			case 1:
			case 2: {
				int i=0;
				for (; i<Str__len(md->stashed); i++)
					if (Str__get_at(md->stashed, i) == ':') { i+=2; break; }
				if (i + Str__len(name) == Str__len(md->stashed)) {
					int fail = FALSE;
					for (int j=0; j<Str__len(name); j++, i++)
						if (Str__get_at(name, j) != Str__get_at(md->stashed, i)) { fail = TRUE; break; }
					if ((fail == FALSE) && (*result == NULL)) *result = md;
				}
				break;
			}
		}
	}
	for (markdown_item *ch = md->down; ch; ch=ch->next) {
		InformFlavouredMarkdown__find_s(ch, name, result);
	}
}

#line 262 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
int InformFlavouredMarkdown__render_descriptive_headings(markdown_feature *feature,
	text_stream *OUT, markdown_item *md, int mode) {
	if (md->type == HEADING_MIT) {
		int L = Markdown__get_heading_level(md);
		switch (L) {
			case 1: HTML_OPEN("h2"); break;
			case 2: HTML_OPEN("h3"); break;
			case 3: HTML_OPEN("h4"); break;
			case 4: HTML_OPEN("h5"); break;
			default: HTML_OPEN("h6"); break;
		}
		TEMPORARY_TEXT(anchor)
		text_stream *url = MarkdownVariations__URL_for_heading(md);
		for (int i=0; i<Str__len(url); i++)
			if (Str__get_at(url, i) == '#')
				for (i++; i<Str__len(url); i++)
					PUT_TO(anchor, Str__get_at(url, i));
		if (Str__len(anchor) > 0) {
			HTML_OPEN_WITH("span", "id=%S", anchor);
		} else {
			HTML_OPEN("span");
		}
		DISCARD_TEXT(anchor)
		for (markdown_item *ch = md->down; ch; ch = ch->next)
			Markdown__render_extended(OUT, ch, InformFlavouredMarkdown__variation());
		HTML_CLOSE("span");
		switch (L) {
			case 1: HTML_CLOSE("h2"); break;
			case 2: HTML_CLOSE("h3"); break;
			case 3: HTML_CLOSE("h4"); break;
			case 4: HTML_CLOSE("h5"); break;
			default: HTML_CLOSE("h6"); break;
		}
		WRITE("\n");
		return TRUE;
	}
	return FALSE;
}

#line 327 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__EE_intervene_after_Phase_I(markdown_feature *feature,
	markdown_item *tree, md_links_dictionary *link_references) {
	int example_number = 0;
	InformFlavouredMarkdown__detect_embedded_examples_r(tree, &example_number);
	InformFlavouredMarkdown__regroup_examples_r(tree, &example_number);
}

#line 334 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__detect_embedded_examples_r(markdown_item *md, int *example_number) {
	if (md->type == PARAGRAPH_MIT) {
		text_stream *line = md->stashed;
		match_results mr = Regexp__create_mr();
		if ((Regexp__match(&mr, line, U"Example *: *(%**) *(%c+?)")) ||
			(Regexp__match(&mr, line, U"Example *- *(%**) *(%c+?)"))) {
			MDBlockParser__change_type(NULL, md, INFORM_EXAMPLE_HEADING_MIT);
			int star_count = Str__len(mr.exp[0]);
			IFM_example *new_eg = InformFlavouredMarkdown__new_example(mr.exp[1], NULL,
				star_count, ++(*example_number));
			new_eg->cue = NULL;
			new_eg->secondary_cue = NULL;
			new_eg->header = md;
			if (star_count == 0) {
				markdown_item *E = InformFlavouredMarkdown__error_item(
					TL_IS_2500);
				E->next = md->next; md->next = E;
			}
			if (star_count > 4) {
				markdown_item *E = InformFlavouredMarkdown__error_item(
					TL_IS_2501);
				E->next = md->next; md->next = E;
			}
			md->user_state = STORE_POINTER_IFM_example(new_eg);
		}
		Regexp__dispose_of(&mr);
	}
	for (markdown_item *ch = md->down; ch; ch=ch->next) {
		InformFlavouredMarkdown__detect_embedded_examples_r(ch, example_number);
	}
}

#line 372 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__regroup_examples_r(markdown_item *md, int *example_number) {
	if (md->type == INFORM_EXAMPLE_HEADING_MIT) {
		if (md->down == NULL) {
			markdown_item *run_from = md->next;
			if (run_from) {
				markdown_item *run_to = run_from, *prev = NULL;
				while (run_to) {
					if (run_to->type == INFORM_EXAMPLE_HEADING_MIT) break;
					if ((run_to->type == HEADING_MIT) &&
						(Markdown__get_heading_level(run_to) <= 2)) break;
					prev = run_to;
					run_to = run_to->next;
				}
				if (prev) {
					md->down = run_from; md->next = run_to; prev->next = NULL;
				}
			}
		}
	}
	for (markdown_item *ch = md->down; ch; ch=ch->next) {
		InformFlavouredMarkdown__regroup_examples_r(ch, example_number);
	}
}

#line 399 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
markdown_item *InformFlavouredMarkdown__find_example(markdown_item *tree, int eg) {
	if (eg <= 0) return NULL;
	markdown_item *result = NULL;
	int counter = 0;
	InformFlavouredMarkdown__find_e(tree, eg, &result, &counter);
	return result;
}

#line 407 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__find_e(markdown_item *md, int eg, markdown_item **result,
	int *counter) {
	if (md->type == INFORM_EXAMPLE_HEADING_MIT) {
		(*counter)++;
		if (*counter == eg) *result = md;
	}
	for (markdown_item *ch = md->down; ch; ch=ch->next) {
		InformFlavouredMarkdown__find_e(ch, eg, result, counter);
	}
}

#line 439 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
IFM_example *InformFlavouredMarkdown__new_example(text_stream *title, text_stream *desc,
	int star_count, int ecount) {
	IFM_example *E = CREATE(IFM_example);
	E->name = Str__duplicate(title);
	E->description = Str__duplicate(desc);
	E->header = NULL;
	E->secondary_header = NULL;
	E->cue = NULL;
	E->secondary_cue = NULL;
	E->primary_label = NULL;
	E->secondary_label = NULL;
	E->star_count = star_count;
	E->number = ecount;
	E->insignia = Str__new();
	E->URL = Str__new(); WRITE_TO(E->URL, "eg_%d.html", ecount);
	E->ex_index = Str__new();
	E->ex_subtitle = Str__new();
	WRITE_TO(E->insignia, "e%d", ecount);
	return E;
}

#line 465 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
int InformFlavouredMarkdown__EE_render(markdown_feature *feature,
	text_stream *OUT, markdown_item *md, int mode) {
	if (md->type == INFORM_EXAMPLE_HEADING_MIT) {
		IFM_example *E = RETRIEVE_POINTER_IFM_example(md->user_state);
		InformFlavouredMarkdown__render_example_heading(OUT, E, md);
		if (mode & EXAMPLE_BODIES_MDRMODE)
			for (markdown_item *ch=md->down; ch; ch = ch->next)
				MDRenderer__recurse(OUT, NULL, ch, mode, InformFlavouredMarkdown__variation());
		return TRUE;
	}
	return FALSE;
}

#line 478 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__render_example_heading(OUTPUT_STREAM, IFM_example *E,
	markdown_item *md) {
	HTML_OPEN_WITH("div", "class=\"examplebox\"");

	TEMPORARY_TEXT(link)
	TEMPORARY_TEXT(linkl)
	TEMPORARY_TEXT(linkr)
	text_stream *label = E->secondary_label;
	if (md == NULL) {
		if (E->cue) {
			WRITE_TO(linkl, "style=\"text-decoration: none\" href=\"%S\"",
				MarkdownVariations__URL_for_heading(E->cue));
		}
		if (E->secondary_cue) {
			WRITE_TO(linkr, "style=\"text-decoration: none\" href=\"%S\"",
				MarkdownVariations__URL_for_heading(E->secondary_cue));
		}
	} else {
		WRITE_TO(link, "style=\"text-decoration: none\" href=\"%S\"",
			E->URL);
		if ((md == E->header) && (E->secondary_cue)) {
			WRITE_TO(linkl, "%S", link);
			WRITE_TO(linkr, "style=\"text-decoration: none\" href=\"%S\"",
				MarkdownVariations__URL_for_heading(E->secondary_cue));
			label = E->secondary_label;
		}
		if ((md == E->secondary_header) && (E->cue)) {
			WRITE_TO(linkl, "%S", link);
			WRITE_TO(linkr, "style=\"text-decoration: none\" href=\"%S\"",
				MarkdownVariations__URL_for_heading(E->cue));
			label = E->primary_label;
		}
	}

	
	HTML_OPEN_WITH("div", "class=\"exampleleft\"");
	HTML_OPEN_WITH("span", "id=eg%S", E->insignia); 
	if (Str__len(linkl) > 0) HTML_OPEN_WITH("a", "%S", linkl);
	HTML__begin_span(OUT, TL_IS_2502);
	WRITE("%S", E->insignia);
	HTML__end_span(OUT);
	if (Str__len(linkl) > 0) HTML_CLOSE("a");
	HTML_CLOSE("span"); 
	HTML_CLOSE("div");

	
	HTML_OPEN_WITH("div", "class=\"examplemiddle\"");
	if (Str__len(link) > 0) HTML_OPEN_WITH("a", "%S", link);
	HTML__begin_span(OUT, TL_IS_2503);
	for (int asterisk = 0; asterisk < E->star_count; asterisk++)
		PUT(0x2605); 
	
	
	HTML__end_span(OUT);
	WRITE("&nbsp; ");
	HTML_OPEN("b");
	HTML__begin_span(OUT, TL_IS_2504);
	WRITE("&nbsp;Example&nbsp;");
	HTML__end_span(OUT);
	HTML__begin_span(OUT, TL_IS_2505);
	InformFlavouredMarkdown__render_text(OUT, E->name);
	HTML__end_span(OUT);
	HTML_CLOSE("b");
	HTML_TAG("br");
	HTML__begin_span(OUT, TL_IS_2506);
	InformFlavouredMarkdown__render_text(OUT, E->description);
	HTML__end_span(OUT);
	if (Str__len(link) > 0) HTML_CLOSE("a");
	HTML_CLOSE("div");

	if (Str__len(linkr) > 0) {
		
		HTML_OPEN_WITH("div", "class=\"exampleright\"");
		HTML_OPEN_WITH("span", "id=eg%S", E->insignia); 
		HTML_OPEN_WITH("a", "%S", linkr);
		HTML__begin_span(OUT, TL_IS_2507);
		WRITE("%S", label);
		HTML__end_span(OUT);
		if (Str__len(linkr) > 0) HTML_CLOSE("a");
		HTML_CLOSE("span"); 
		HTML_CLOSE("div");
	}

	HTML_CLOSE("div");
	DISCARD_TEXT(link)
	DISCARD_TEXT(linkl)
	DISCARD_TEXT(linkr)
}

#line 582 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__paste_buttons_intervene_after_Phase_I(markdown_feature *feature,
	markdown_item *tree, md_links_dictionary *link_references) {
	InformFlavouredMarkdown__pbiapi_r(tree);
}

#line 587 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__pbiapi_r(markdown_item *md) {
	markdown_item *current_sample = NULL;
	for (markdown_item *ch = md->down; ch; ch=ch->next) {
		if ((ch->type == CODE_BLOCK_MIT) && (Str__prefix_eq(ch->stashed, TL_IS_2509, 3))) {
			ch->user_state = STORE_POINTER_markdown_item(ch);
			current_sample = ch;
			Str__delete_first_character(ch->stashed);
			Str__delete_first_character(ch->stashed);
			Str__delete_first_character(ch->stashed);
		} else if ((ch->type == CODE_BLOCK_MIT) &&
			(Str__prefix_eq(ch->stashed, TL_IS_2510, 3)) && (current_sample)) {
			ch->user_state = STORE_POINTER_markdown_item(current_sample);
			Str__delete_first_character(ch->stashed);
			Str__delete_first_character(ch->stashed);
			Str__delete_first_character(ch->stashed);
			Str__delete_first_character(ch->stashed);
		}
		InformFlavouredMarkdown__pbiapi_r(ch);
		if (ch->type == CODE_BLOCK_MIT) {
			TEMPORARY_TEXT(detabbed)
			for (int i=0, margin=0; i<Str__len(ch->stashed); i++) {
				inchar32_t c = Str__get_at(ch->stashed, i);
				if (c == '\t') {
					PUT_TO(detabbed, ' '); margin++;
					while (margin % 4 != 0) { PUT_TO(detabbed, ' '); margin++; }
				} else if ((c == ' ') || (c == '\n')) {
					PUT_TO(detabbed, c); margin++;
					if (c == '\n') margin = 0;
				} else {
					PUT_TO(detabbed, c);
					for (i++; i<Str__len(ch->stashed); i++)
						PUT_TO(detabbed, Str__get_at(ch->stashed, i));
				}
			}
			Str__clear(ch->stashed);
			WRITE_TO(ch->stashed, "%S", detabbed);
			DISCARD_TEXT(detabbed);
		}
	}
}

#line 643 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__PD_intervene_after_Phase_I(markdown_feature *feature,
	markdown_item *md, md_links_dictionary *link_references) {
	markdown_item *last_section = NULL;
	InformFlavouredMarkdown__PD_r(md, &last_section);
}

#line 649 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__PD_r(markdown_item *md, markdown_item **last_section) {
	if ((md->type == HEADING_MIT) && (Markdown__get_heading_level(md) == 2))
		*last_section = md;
	if (md->type == BLOCK_QUOTE_MIT) {
		if ((md->down) && (md->down->type == PARAGRAPH_MIT)) {
			match_results mr = Regexp__create_mr();
			if ((Regexp__match(&mr, md->down->stashed, U"phrase: *%{(%c*?)%} *(%c+?)")) ||
				(Regexp__match(&mr, md->down->stashed, U"(phrase): *(%c+?)"))) {
				markdown_item *join_to = NULL;
				TEMPORARY_TEXT(phrase)
				for (int i=0; i<Str__len(mr.exp[1]); i++) {
					if (Str__get_at(mr.exp[1], i) == '&') {
						
{
#line 683 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	Str__trim_white_space(phrase);
	if (Str__len(phrase) > 0) {
		markdown_item *ph = Markdown__new_item(PHRASE_HEADER_MIT);
		ph->stashed = Str__duplicate(phrase);
		if (join_to == NULL) { ph->next = md->down->next; md->down = ph; }
		else { ph->next = join_to->next; join_to->next = ph; }
		join_to = ph;

		markdown_item *im = Markdown__new_item(INDEX_MARKER_MIT);
		im->stashed = Str__new();
		text_stream *category = TL_IS_2514;
		if (Str__begins_with(phrase, TL_IS_2515)) category = TL_IS_2516;
		if (Str__begins_with(phrase, TL_IS_2517)) category = TL_IS_2518;
		WRITE_TO(im->stashed, "%S%S", category, phrase);
		if (Str__get_last_char(im->stashed) == ':')
			Str__delete_last_character(im->stashed);
		im->details = 1;
		im->next = join_to->next; join_to->next = im;
		join_to = im;
	}

}
#line 661 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
						Str__clear(phrase);
					} else {
						PUT_TO(phrase, Str__get_at(mr.exp[1], i));
					}
				}
				
{
#line 683 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	Str__trim_white_space(phrase);
	if (Str__len(phrase) > 0) {
		markdown_item *ph = Markdown__new_item(PHRASE_HEADER_MIT);
		ph->stashed = Str__duplicate(phrase);
		if (join_to == NULL) { ph->next = md->down->next; md->down = ph; }
		else { ph->next = join_to->next; join_to->next = ph; }
		join_to = ph;

		markdown_item *im = Markdown__new_item(INDEX_MARKER_MIT);
		im->stashed = Str__new();
		text_stream *category = TL_IS_2514;
		if (Str__begins_with(phrase, TL_IS_2515)) category = TL_IS_2516;
		if (Str__begins_with(phrase, TL_IS_2517)) category = TL_IS_2518;
		WRITE_TO(im->stashed, "%S%S", category, phrase);
		if (Str__get_last_char(im->stashed) == ':')
			Str__delete_last_character(im->stashed);
		im->details = 1;
		im->next = join_to->next; join_to->next = im;
		join_to = im;
	}

}
#line 667 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
				DISCARD_TEXT(phrase)
				if ((Str__ne(mr.exp[0], TL_IS_2513)) && (*last_section)) {
					markdown_item *hm_item = Markdown__new_item(HEADING_MARKER_MIT);
					hm_item->stashed = Str__duplicate(mr.exp[0]);
					Markdown__add_to(hm_item, *last_section);
				}
			}
		}
	}
	for (markdown_item *ch = md->down; ch; ch=ch->next) {
		InformFlavouredMarkdown__PD_r(ch, last_section);
	}
}

#line 707 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
int unique_defn_anchor_count = 0;
int InformFlavouredMarkdown__PD_render(markdown_feature *feature, text_stream *OUT,
	markdown_item *md, int mode) {
	if ((md->type == BLOCK_QUOTE_MIT) && (md->down) && (md->down->type == PHRASE_HEADER_MIT)) {
		HTML_OPEN_WITH("div", "class=\"definition\"");
		for (markdown_item *ch = md->down; ch; ch = ch->next)
			Markdown__render_extended(OUT, ch, InformFlavouredMarkdown__variation());
		HTML_CLOSE("div");
		return TRUE;
	}
	if (md->type == PHRASE_HEADER_MIT) {
		unique_defn_anchor_count++;
		TEMPORARY_TEXT(eg_comment)
		WRITE_TO(eg_comment, "START PHRASE \"defn%d\"", unique_defn_anchor_count);
		HTML__comment(OUT, eg_comment);
		DISCARD_TEXT(eg_comment)
		HTML_OPEN_WITH("p", "class=\"defnprototype\"");
		HTML_OPEN_WITH("a", "id=\"defn%d\"", unique_defn_anchor_count);
		HTML_CLOSE("a");
		MDRenderer__stream(OUT, md->stashed, mode);
		HTML_CLOSE("p");
		HTML__comment(OUT, TL_IS_2519);
		return TRUE;
	}
	return FALSE;
}

#line 763 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__HM_intervene_after_Phase_I(markdown_feature *feature,
	markdown_item *md, md_links_dictionary *link_references) {
	if ((md->type == HEADING_MIT) && (Markdown__get_heading_level(md) <= 2)) {
		text_stream *line = md->stashed;
		match_results mr = Regexp__create_mr();
		while (Regexp__match(&mr, line, U"(%c*) %{(%C+)%} *")) {
			markdown_item *hm_item = Markdown__new_item(HEADING_MARKER_MIT);
			hm_item->stashed = Str__duplicate(mr.exp[1]);
			Str__clear(line); Str__copy(line, mr.exp[0]);
			Markdown__add_to(hm_item, md);
		}
		Regexp__dispose_of(&mr);
		Str__trim_white_space(line);
	}
	for (markdown_item *ch = md->down; ch; ch=ch->next) {
		InformFlavouredMarkdown__HM_intervene_after_Phase_I(feature, ch, link_references);
	}
}

#line 800 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__PG_intervene_after_Phase_I(markdown_feature *feature,
	markdown_item *md, md_links_dictionary *link_references) {
	if (md->type == PARAGRAPH_MIT) {
		text_stream *line = md->stashed;
		match_results mr = Regexp__create_mr();
		if (Regexp__match(&mr, line, U"%{(%C+?):%} *(%c*)")) {
			MDBlockParser__change_type(NULL, md, GATE_MIT);
			md->details = TRUE;
			Str__clear(line); Str__copy(line, mr.exp[0]);
			markdown_item *gated_item = Markdown__new_item(PARAGRAPH_MIT);
			gated_item->stashed = Str__duplicate(mr.exp[1]);
			gated_item->down = md->down;
			md->down = gated_item;
			InformFlavouredMarkdown__expand_gate(md);
		}
		Regexp__dispose_of(&mr);
	}
	for (markdown_item *ch = md->down; ch; ch=ch->next) {
		InformFlavouredMarkdown__PG_intervene_after_Phase_I(feature, ch, link_references);
	}
}

#line 822 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__expand_gate(markdown_item *md) {
	if (Str__get_at(md->stashed, 0) == '^') {
		md->details = FALSE;
		Str__delete_first_character(md->stashed);
	}
	for (int i=0; i<Str__len(md->stashed); i++)
		if (Str__get_at(md->stashed, i) == ',') {
			markdown_item *subgate_item = Markdown__new_item(GATE_MIT);
			subgate_item->stashed = Str__new();
			for (int j=i+1; j<Str__len(md->stashed); j++)
				PUT_TO(subgate_item->stashed, Str__get_at(md->stashed, j));
			subgate_item->details = TRUE;
			Str__truncate(md->stashed, i);
			subgate_item->down = md->down; md->down = subgate_item;
			InformFlavouredMarkdown__expand_gate(subgate_item);
			break;
		}
}

#line 841 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
int (*IFM_gatekeeper)(text_stream *) = NULL;

#line 843 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__set_gatekeeper_function(int (gatekeeper)(text_stream *)) {
	IFM_gatekeeper = gatekeeper;
}

#line 847 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
int InformFlavouredMarkdown__PG_render(markdown_feature *feature, text_stream *OUT,
	markdown_item *md, int mode) {
	if (md->type == GATE_MIT) {
		int decision = FALSE;
		if (IFM_gatekeeper) decision = IFM_gatekeeper(md->stashed);
		if (md->details == FALSE) decision = (decision)?FALSE:TRUE;
		if (decision)
			Markdown__render_extended(OUT, md->down, InformFlavouredMarkdown__variation());
		return TRUE;
	}
	return FALSE;
}

#line 873 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
int unique_i7_code_anchor_count = 0;
int InformFlavouredMarkdown__SC_render(markdown_feature *feature, text_stream *OUT,
	markdown_item *md, int mode) {
	switch (md->type) {
		case CODE_MIT:       
{
#line 888 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	if (mode & TAGS_MDRMODE) {
		if (Markdown__get_backtick_count(md) == 1) {
			HTML_OPEN_WITH("code", "class=\"inlinesourcetext\"");
		} else if (Markdown__get_backtick_count(md) == 2) {
			int lc = FALSE;
			for (int i=md->from; i<=md->to; i++) {
				inchar32_t c = Markdown__get_at(md, i);
				if (Characters__islower(c)) lc = TRUE;
			}
			if (lc) {
				HTML_OPEN_WITH("code", "class=\"inlinetranscript\"");
			} else {
				HTML_OPEN_WITH("code", "class=\"inlinetranscriptcommand\"");
				mode = mode | TOLOWER_MDRMODE;
			}
		} else {
			HTML_OPEN_WITH("code", "class=\"inlinecode\"");
		}
	}
	mode = mode & (~ESCAPES_MDRMODE);
	mode = mode & (~ENTITIES_MDRMODE);
	MDRenderer__slice(OUT, md, mode);
	if (mode & TAGS_MDRMODE) HTML_CLOSE("code");

}
#line 877 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
; return TRUE;
		case CODE_BLOCK_MIT: 
{
#line 916 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	TEMPORARY_TEXT(language_text)
	TEMPORARY_TEXT(language)
	for (int i=0; i<Str__len(md->info_string); i++) {
		inchar32_t c = Str__get_at(md->info_string, i);
		if ((c == ' ') || (c == '\t')) break;
		PUT_TO(language_text, c);
	}
	if (Str__len(language_text) > 0) {
		md->sliced_from = language_text;
		md->from = 0; md->to = Str__len(language_text) - 1;
		MDRenderer__slice(language, md, mode | ENTITIES_MDRMODE);
	}
	
{
#line 946 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	if (Str__len(language) == 0) {
		for (int i=0; i<Str__len(md->stashed); i++)
			if ((Str__get_at(md->stashed, i) == '>') &&
				((i==0) || (Str__get_at(md->stashed, i-1) == '\n'))) {
				Str__clear(language);
				WRITE_TO(language, "transcript");
			}
		if (Str__len(language) == 0) WRITE_TO(language, "inform");
	}

}
#line 928 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
	#ifdef LITERATE_MODULE
	if ((Str__eq_insensitive(language, TL_IS_2527)) ||
		(Str__eq_insensitive(language, TL_IS_2528))) {
		
{
#line 957 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	unique_i7_code_anchor_count++;
	TEMPORARY_TEXT(code_comment)
	WRITE_TO(code_comment, "START CODE \"code%d\"", unique_i7_code_anchor_count);
	HTML__comment(OUT, code_comment);
	DISCARD_TEXT(code_comment)
	HTML_OPEN_WITH("blockquote", "class=\"extract-inform7\"");
	HTML_OPEN_WITH("a", "id=\"code%d\"", unique_i7_code_anchor_count);
	HTML_CLOSE("a");
	if (GENERAL_POINTER_IS_NULL(md->user_state) == FALSE) {
		markdown_item *first = RETRIEVE_POINTER_markdown_item(md->user_state);
		if (first == md) {
			TEMPORARY_TEXT(accumulated)
			for (markdown_item *ch = first; ch; ch = ch->next) {
				if (ch->type == CODE_BLOCK_MIT) {
					if (GENERAL_POINTER_IS_NULL(ch->user_state) == FALSE) {
						markdown_item *latest = RETRIEVE_POINTER_markdown_item(ch->user_state);
						if (first == latest) {
							if (ch != first) WRITE_TO(accumulated, "\n");
							WRITE_TO(accumulated, "%S", ch->stashed);
						}
					}
				}
			}
			#ifdef HTML_MODULE
			PasteButtons__paste_text_new_style(OUT, accumulated);
			#endif
			DISCARD_TEXT(accumulated)
		}
	}
	TEMPORARY_TEXT(colouring)
	programming_language *default_language = Languages__find_without_context(TL_IS_2530);

	programming_language *pl = default_language;
	if (pl) {
		Painter__reset_syntax_colouring(pl);
		Painter__syntax_colour(pl, NULL, md->stashed, colouring, FALSE, TRUE);
		if (Str__eq(pl->language_name, TL_IS_2531)) {
			int ts = FALSE;
			for (int i=0; i<Str__len(colouring); i++) {
				if (Str__get_at(colouring, i) == STRING_COLOUR) {
					inchar32_t c = Str__get_at(md->stashed, i);
					if (c == '[') ts = TRUE;
					if (ts) Str__put_at(colouring, i, EXTRACT_COLOUR);
					if (c == ']') ts = FALSE;
				} else ts = FALSE;
			}
		}
	}

	HTML__begin_span(OUT, TL_IS_2532);
	int tabulating = FALSE, tabular = FALSE, line_count = 0;
	TEMPORARY_TEXT(line)
	TEMPORARY_TEXT(line_colouring)
	for (int k=0; k<Str__len(md->stashed); k++) {
		if (Str__get_at(md->stashed, k) == '\n') {
			
{
#line 1029 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	line_count++;
	if (Str__is_whitespace(line)) tabular = FALSE;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, line, U"Table %c*")) tabular = TRUE;
	Regexp__dispose_of(&mr);
	if (tabular) {
		if (tabulating) {
			
{
#line 1101 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	HTML__first_html_column(OUT, 0);

}
#line 1036 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
			int cell_from = 0, cell_to = 0, i = 0;
			
{
#line 1097 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	cell_from = i; cell_to = cell_from;
	HTML__begin_span(OUT, TL_IS_2534);

}
#line 1038 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
			for (; i<Str__len(line); i++) {
				if (Str__get_at(line, i) == '\t') {
					
{
#line 1085 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	InformFlavouredMarkdown__syntax_coloured_code(OUT, pl, line, line_colouring,
		cell_from, cell_to, mode);
	HTML__end_span(OUT);
	HTML__next_html_column(OUT, 0);

}
#line 1041 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
					while (Str__get_at(line, i) == '\t') i++;
					
{
#line 1097 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	cell_from = i; cell_to = cell_from;
	HTML__begin_span(OUT, TL_IS_2534);

}
#line 1043 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
					i--;
				} else {
					cell_to++;
				}
			}
			
{
#line 1091 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	InformFlavouredMarkdown__syntax_coloured_code(OUT, pl, line, line_colouring,
		cell_from, cell_to, mode);
	HTML__end_span(OUT);
	HTML__end_html_row(OUT);

}
#line 1049 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
		} else {
			
{
#line 1061 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	if (line_count > 1) HTML_TAG("br");
	if (tabulating) {
		
{
#line 1104 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	HTML__end_html_table(OUT);
	HTML__begin_span(OUT, TL_IS_2535);

}
#line 1063 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
		tabulating = FALSE;
	}
	int indentation = 0;
	int z=0, spaces = 0;
	for (; z<Str__len(line); z++)
		if (Str__get_at(line, z) == ' ') { spaces++; if (spaces == 4) { indentation++; spaces = 0; } }
		else if (Str__get_at(line, z) == '\t') { indentation++; spaces = 0; }
		else break;
	for (int n=0; n<indentation; n++) WRITE("&nbsp;&nbsp;&nbsp;&nbsp;");
	InformFlavouredMarkdown__syntax_coloured_code(OUT, pl, line, line_colouring,
		z, Str__len(line), mode);

}
#line 1051 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
			
{
#line 1080 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	HTML__end_span(OUT);
	HTML_TAG("br");
	HTML__begin_plain_html_table(OUT);

}
#line 1052 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
			tabulating = TRUE;
		}
	} else {
		
{
#line 1061 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	if (line_count > 1) HTML_TAG("br");
	if (tabulating) {
		
{
#line 1104 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	HTML__end_html_table(OUT);
	HTML__begin_span(OUT, TL_IS_2535);

}
#line 1063 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
		tabulating = FALSE;
	}
	int indentation = 0;
	int z=0, spaces = 0;
	for (; z<Str__len(line); z++)
		if (Str__get_at(line, z) == ' ') { spaces++; if (spaces == 4) { indentation++; spaces = 0; } }
		else if (Str__get_at(line, z) == '\t') { indentation++; spaces = 0; }
		else break;
	for (int n=0; n<indentation; n++) WRITE("&nbsp;&nbsp;&nbsp;&nbsp;");
	InformFlavouredMarkdown__syntax_coloured_code(OUT, pl, line, line_colouring,
		z, Str__len(line), mode);

}
#line 1056 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
	}
	WRITE("\n");

}
#line 1012 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
			Str__clear(line);
			Str__clear(line_colouring);
		} else {
			PUT_TO(line, Str__get_at(md->stashed, k));
			PUT_TO(line_colouring, Str__get_at(colouring, k));
		}
		if ((k == Str__len(md->stashed) - 1) && (Str__len(line) > 0)) 
{
#line 1029 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	line_count++;
	if (Str__is_whitespace(line)) tabular = FALSE;
	match_results mr = Regexp__create_mr();
	if (Regexp__match(&mr, line, U"Table %c*")) tabular = TRUE;
	Regexp__dispose_of(&mr);
	if (tabular) {
		if (tabulating) {
			
{
#line 1101 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	HTML__first_html_column(OUT, 0);

}
#line 1036 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
			int cell_from = 0, cell_to = 0, i = 0;
			
{
#line 1097 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	cell_from = i; cell_to = cell_from;
	HTML__begin_span(OUT, TL_IS_2534);

}
#line 1038 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
			for (; i<Str__len(line); i++) {
				if (Str__get_at(line, i) == '\t') {
					
{
#line 1085 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	InformFlavouredMarkdown__syntax_coloured_code(OUT, pl, line, line_colouring,
		cell_from, cell_to, mode);
	HTML__end_span(OUT);
	HTML__next_html_column(OUT, 0);

}
#line 1041 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
					while (Str__get_at(line, i) == '\t') i++;
					
{
#line 1097 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	cell_from = i; cell_to = cell_from;
	HTML__begin_span(OUT, TL_IS_2534);

}
#line 1043 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
					i--;
				} else {
					cell_to++;
				}
			}
			
{
#line 1091 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	InformFlavouredMarkdown__syntax_coloured_code(OUT, pl, line, line_colouring,
		cell_from, cell_to, mode);
	HTML__end_span(OUT);
	HTML__end_html_row(OUT);

}
#line 1049 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
		} else {
			
{
#line 1061 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	if (line_count > 1) HTML_TAG("br");
	if (tabulating) {
		
{
#line 1104 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	HTML__end_html_table(OUT);
	HTML__begin_span(OUT, TL_IS_2535);

}
#line 1063 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
		tabulating = FALSE;
	}
	int indentation = 0;
	int z=0, spaces = 0;
	for (; z<Str__len(line); z++)
		if (Str__get_at(line, z) == ' ') { spaces++; if (spaces == 4) { indentation++; spaces = 0; } }
		else if (Str__get_at(line, z) == '\t') { indentation++; spaces = 0; }
		else break;
	for (int n=0; n<indentation; n++) WRITE("&nbsp;&nbsp;&nbsp;&nbsp;");
	InformFlavouredMarkdown__syntax_coloured_code(OUT, pl, line, line_colouring,
		z, Str__len(line), mode);

}
#line 1051 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
			
{
#line 1080 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	HTML__end_span(OUT);
	HTML_TAG("br");
	HTML__begin_plain_html_table(OUT);

}
#line 1052 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
			tabulating = TRUE;
		}
	} else {
		
{
#line 1061 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	if (line_count > 1) HTML_TAG("br");
	if (tabulating) {
		
{
#line 1104 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	HTML__end_html_table(OUT);
	HTML__begin_span(OUT, TL_IS_2535);

}
#line 1063 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
		tabulating = FALSE;
	}
	int indentation = 0;
	int z=0, spaces = 0;
	for (; z<Str__len(line); z++)
		if (Str__get_at(line, z) == ' ') { spaces++; if (spaces == 4) { indentation++; spaces = 0; } }
		else if (Str__get_at(line, z) == '\t') { indentation++; spaces = 0; }
		else break;
	for (int n=0; n<indentation; n++) WRITE("&nbsp;&nbsp;&nbsp;&nbsp;");
	InformFlavouredMarkdown__syntax_coloured_code(OUT, pl, line, line_colouring,
		z, Str__len(line), mode);

}
#line 1056 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
	}
	WRITE("\n");

}
#line 1019 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
	}
	if (tabulating) 
{
#line 1104 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	HTML__end_html_table(OUT);
	HTML__begin_span(OUT, TL_IS_2535);

}
#line 1021 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
	HTML_CLOSE("span");
	HTML_CLOSE("blockquote");
	HTML__comment(OUT, TL_IS_2533);
	DISCARD_TEXT(line)
	DISCARD_TEXT(line_colouring)

}
#line 932 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
	} else if (Str__eq_insensitive(language, TL_IS_2529)) {
		
{
#line 1108 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	if (mode & TAGS_MDRMODE)
		HTML_OPEN_WITH("div", "class=\"extract-problems\"");
	if (mode & TAGS_MDRMODE) HTML_OPEN("blockquote");
	for (int k=0; k<Str__len(md->stashed); k++)
		MDRenderer__char(OUT, Str__get_at(md->stashed, k), mode);
	if (mode & TAGS_MDRMODE) HTML_CLOSE("blockquote");
	if (mode & TAGS_MDRMODE) HTML_CLOSE("div");

}
#line 934 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
	} else {
		
{
#line 1117 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	programming_language *pl = NULL;
	if (Str__len(language) > 0) {
		if (mode & TAGS_MDRMODE)
			HTML_OPEN_WITH("div", "class=\"extract-%S\"", language);
	}
	if (mode & TAGS_MDRMODE) HTML_OPEN("pre");
	if (Str__len(language) > 0) {
		if (mode & TAGS_MDRMODE)
			HTML_OPEN_WITH("code", "class=\"language-%S\"", language);
		pl = Languages__find(NULL, language);
		if (pl == NULL) LOG("Unable to find language <%S>\n", language);
	} else {
		if (mode & TAGS_MDRMODE) HTML_OPEN("code");
	}

	Painter__reset_syntax_colouring(pl);
	TEMPORARY_TEXT(line)
	TEMPORARY_TEXT(line_colouring)
	for (int k=0; k<Str__len(md->stashed); k++) {
		if (Str__get_at(md->stashed, k) == '\n') {
			
{
#line 1157 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	if (pl) Painter__syntax_colour(pl, NULL, line, line_colouring, FALSE, TRUE);
	InformFlavouredMarkdown__syntax_coloured_code(OUT, pl, line, line_colouring,
		0, Str__len(line), mode);
	if (mode & TAGS_MDRMODE) WRITE("<br>"); else WRITE(" ");


}
#line 1137 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
			Str__clear(line);
			Str__clear(line_colouring);
		} else {
			inchar32_t c = Str__get_at(md->stashed, k);
			if (c == '\t') WRITE_TO(line, "    ");
			else PUT_TO(line, c);
		}
		if ((k == Str__len(md->stashed) - 1) && (Str__len(line) > 0))
			
{
#line 1157 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
	if (pl) Painter__syntax_colour(pl, NULL, line, line_colouring, FALSE, TRUE);
	InformFlavouredMarkdown__syntax_coloured_code(OUT, pl, line, line_colouring,
		0, Str__len(line), mode);
	if (mode & TAGS_MDRMODE) WRITE("<br>"); else WRITE(" ");


}
#line 1146 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
	}
	DISCARD_TEXT(line)
	DISCARD_TEXT(line_colouring)
	if (mode & TAGS_MDRMODE) HTML_CLOSE("code");
	if (mode & TAGS_MDRMODE) HTML_CLOSE("pre");
	if (Str__len(language) > 0) {
		if (mode & TAGS_MDRMODE) HTML_CLOSE("div");
	}

}
#line 936 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;
	}
	#endif
	DISCARD_TEXT(language_text)
	DISCARD_TEXT(language)

}
#line 878 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
;   return TRUE;
	}
	return FALSE;
}

#if defined(LITERATE_MODULE)
#line 1165 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__syntax_coloured_code(OUTPUT_STREAM,
	programming_language *pl, text_stream *text, text_stream *colouring,
	int from, int to, int mode) {
	inchar32_t current_col = 0;
	for (int i=from; i<to; i++) {
		inchar32_t c = Str__get_at(text, i);
		inchar32_t col = Str__get_at(colouring, i);
		if (col != current_col) {
			if (current_col) HTML_CLOSE("span");
			text_stream *span_class = NULL;
			#ifdef LITERATE_MODULE
			span_class = Painter__colour_classname(pl, col);
			#endif
			HTML_OPEN_WITH("span", "class=\"%S\"", span_class);
			current_col = col;
		}
		MDRenderer__char(OUT, c, mode);
	}
	if (current_col) HTML_CLOSE("span");
}
#endif

#line 1191 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void InformFlavouredMarkdown__render_text(OUTPUT_STREAM, text_stream *text) {
	markdown_item *md = Markdown__parse_inline(text);
	HTML_OPEN_WITH("span", "class=\"markdowncontent\"");
	Markdown__render_extended(OUT, md, InformFlavouredMarkdown__variation());
	HTML_CLOSE("span");
}

#line 99 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
ebook *Epub__new(text_stream *title, char *prefix) {
	ebook *B = CREATE(ebook);
	B->metadata_list = NEW_LINKED_LIST(ebook_datum);
	B->OEBPS_path = NULL;
	B->ebook_page_list = NEW_LINKED_LIST(ebook_page);
	B->ebook_image_list = NEW_LINKED_LIST(ebook_image);
	B->ebook_volume_list = NEW_LINKED_LIST(ebook_volume);
	B->current_volume = NULL;
	B->ebook_chapter_list = NEW_LINKED_LIST(ebook_chapter);
	B->current_chapter = NULL;
	B->eventual_epub = NULL;
	B->prefix = prefix;
	Epub__attach_metadata(B, U"title", title);
	return B;
}

#line 115 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
void Epub__use_CSS_throughout(ebook *B, filename *F) {
	B->CSS_file_throughout = F;
}

#line 119 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
void Epub__use_CSS(ebook_volume *V, filename *F) {
	V->CSS_file = F;
}

#line 123 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
text_stream *Epub__attach_metadata(ebook *B, inchar32_t *K, text_stream *V) {
	ebook_datum *D = NULL;
	LOOP_OVER_LINKED_LIST(D, ebook_datum, B->metadata_list)
		if (Str__eq_wide_string(D->key, K)) {
			Str__copy(D->value, V);
			return D->value;
		}
	D = CREATE(ebook_datum);
	D->key = Str__new_from_wide_string(K);
	D->value = Str__duplicate(V);
	ADD_TO_LINKED_LIST(D, ebook_datum, B->metadata_list);
	return D->value;
}

#line 137 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
text_stream *Epub__get_metadata(ebook *B, inchar32_t *K) {
	ebook_datum *D = NULL;
	LOOP_OVER_LINKED_LIST(D, ebook_datum, B->metadata_list)
		if (Str__eq_wide_string(D->key, K))
			return D->value;
	return NULL;
}

#line 145 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
text_stream *Epub__ensure_metadata(ebook *B, inchar32_t *K) {
	text_stream *S = Epub__get_metadata(B, K);
	if (S == NULL) S = Epub__attach_metadata(B, K, NULL);
	return S;
}

#line 151 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
ebook_page *Epub__note_page(ebook *B, filename *F, text_stream *title, text_stream *type) {
	ebook_page *P = CREATE(ebook_page);
	P->relative_URL = F;
	P->nav_entry_written = FALSE;
	P->in_volume = B->current_volume;
	P->in_chapter = B->current_chapter;
	P->page_title = Str__duplicate(title);
	P->page_type = Str__duplicate(type);

	P->page_ID = Str__new();
	WRITE_TO(P->page_ID, B->prefix);
	Filenames__write_unextended_leafname(P->page_ID, F);
	LOOP_THROUGH_TEXT(pos, P->page_ID) {
		inchar32_t c = Str__get(pos);
		if ((c == '-') || (c == ' ')) Str__put(pos, '_');
	}
	ADD_TO_LINKED_LIST(P, ebook_page, B->ebook_page_list);
	return P;
}

#line 171 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
void Epub__note_image(ebook *B, filename *F) {
	ebook_image *I = CREATE(ebook_image);
	I->relative_URL = F;
	I->image_ID = Str__new();
	Filenames__write_unextended_leafname(I->image_ID, F);
	ADD_TO_LINKED_LIST(I, ebook_image, B->ebook_image_list);
}

#line 179 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
ebook_volume *Epub__starts_volume(ebook *B, ebook_page *P, text_stream *title) {
	ebook_volume *V = CREATE(ebook_volume);
	V->volume_starts = P;
	P->in_volume = V;
	V->volume_title = Str__duplicate(title);
	B->current_volume = V;
	V->CSS_file = NULL;
	ADD_TO_LINKED_LIST(V, ebook_volume, B->ebook_volume_list);
	return V;
}

#line 190 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
ebook_chapter *Epub__starts_chapter(ebook *B, ebook_page *P, text_stream *title, text_stream *URL) {
	ebook_chapter *C = CREATE(ebook_chapter);
	C->chapter_starts = P;
	C->in_volume = B->current_volume;
	C->chapter_title = Str__duplicate(title);
	C->start_URL = Str__duplicate(URL);
	C->ebook_mark_list = NEW_LINKED_LIST(ebook_mark);
	ADD_TO_LINKED_LIST(C, ebook_chapter, B->ebook_chapter_list);
	B->current_chapter = C;
	P->in_chapter = C;
	return C;
}

#line 203 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
void Epub__set_mark_in_chapter(ebook_chapter *C, text_stream *text, text_stream *URL) {
	ebook_mark *M = CREATE(ebook_mark);
	M->mark_text = Str__duplicate(text);
	M->mark_URL = Str__duplicate(URL);
	ADD_TO_LINKED_LIST(M, ebook_mark, C->ebook_mark_list);
}

#line 216 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
pathname *Epub__begin_construction(ebook *B, pathname *P, filename *cover_image) {
	if (Pathnames__create_in_file_system(P) == FALSE) return NULL;

	TEMPORARY_TEXT(TEMP)
	WRITE_TO(TEMP, "%S.epub", Epub__get_metadata(B, U"title"));
	B->eventual_epub = Filenames__in(P, TEMP);
	DISCARD_TEXT(TEMP)

	pathname *Holder = Pathnames__down(P, TL_IS_2536);
	if (Pathnames__create_in_file_system(Holder) == FALSE) return NULL;
	B->holder = Holder;

	
{
#line 238 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	filename *Mimetype = Filenames__in(Holder, TL_IS_2538);
	text_stream EM_struct; text_stream *OUT = &EM_struct;
	if (STREAM_OPEN_TO_FILE(OUT, Mimetype, ISO_ENC) == FALSE)
		Errors__fatal_with_file("unable to open mimetype file for output: %f",
			Mimetype);
	WRITE("application/epub+zip"); 
	STREAM_CLOSE(OUT);

}
#line 228 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
	
{
#line 247 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	pathname *META_INF = Pathnames__down(Holder, TL_IS_2539);
	if (Pathnames__create_in_file_system(META_INF) == FALSE) return NULL;
	filename *container = Filenames__in(META_INF, TL_IS_2540);
	text_stream C_struct; text_stream *OUT = &C_struct;
	if (STREAM_OPEN_TO_FILE(OUT, container, ISO_ENC) == FALSE)
		Errors__fatal_with_file("unable to open container file for output: %f",
			container);
	WRITE("<?xml version=\"1.0\"?>\n");
	WRITE("<container version=\"1.0\" xmlns=\"urn:oasis:names:tc:opendocument:xmlns:container\">\n");
	INDENT;
	WRITE("<rootfiles>\n");
	INDENT;
	WRITE("<rootfile full-path=\"OEBPS/content.opf\" media-type=\"application/oebps-package+xml\" />\n");
	OUTDENT;
	WRITE("</rootfiles>\n");
	OUTDENT;
	WRITE("</container>\n");
	STREAM_CLOSE(OUT);

}
#line 229 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
	pathname *OEBPS = Pathnames__down(Holder, TL_IS_2537);
	if (Pathnames__create_in_file_system(OEBPS) == FALSE) return NULL;
	if (cover_image) 
{
#line 273 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	filename *cover = Filenames__in(OEBPS, TL_IS_2541);
	text_stream C_struct; text_stream *OUT = &C_struct;
	if (STREAM_OPEN_TO_FILE(OUT, cover, ISO_ENC) == FALSE)
		Errors__fatal_with_file("unable to open cover file for output: %f",
			cover);

	Epub__note_page(B, cover, TL_IS_2542, TL_IS_2543);

	HTML__declare_as_HTML(OUT, TRUE);
	HTML__begin_head(OUT, NULL);
	HTML_OPEN("title");
	WRITE("Cover");
	HTML_CLOSE("title");
	HTML_OPEN_WITH("style", "type=\"text/css\"");
	WRITE("img { max-width: 100%%; }\n");
	HTML_CLOSE("style");
	HTML__end_head(OUT);
	HTML__begin_body(OUT, NULL);
	HTML_OPEN_WITH("div", "id=\"cover-image\"");
	HTML_TAG_WITH("img", "src=\"%/f\" alt=\"%S\"", cover_image, Epub__get_metadata(B, U"title"));
	WRITE("\n");
	HTML_CLOSE("div");
	HTML__end_body(OUT);
	HTML__completed(OUT);
	STREAM_CLOSE(OUT);

}
#line 232 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
	B->OEBPS_path = OEBPS;
	return OEBPS;
}

#line 300 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
void Epub__end_construction(ebook *B) {
	
{
#line 308 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	text_stream *datestamp = Epub__ensure_metadata(B, U"date");
	if (Str__len(datestamp) == 0) {
		WRITE_TO(datestamp, "%04d-%02d-%02d", the_present->tm_year + 1900,
			(the_present->tm_mon)+1, the_present->tm_mday);
	}

	TEMPORARY_TEXT(TEMP)
	WRITE_TO(TEMP, "urn:www.inform7.com:");
	text_stream *identifier = Epub__ensure_metadata(B, U"identifier");
	if (Str__len(identifier) == 0)
		WRITE_TO(TEMP, "%S", Epub__get_metadata(B, U"title"));
	else
		WRITE_TO(TEMP, "%S", identifier);
	Str__copy(identifier, TEMP);
	DISCARD_TEXT(TEMP)

	text_stream *lang = Epub__ensure_metadata(B, U"language");
	if (Str__len(lang) == 0) WRITE_TO(lang, "en-UK");

}
#line 301 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
	
{
#line 328 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	filename *content = Filenames__in(B->OEBPS_path, TL_IS_2544);
	text_stream C_struct; text_stream *OUT = &C_struct;
	if (STREAM_OPEN_TO_FILE(OUT, content, UTF8_ENC) == FALSE)
		Errors__fatal_with_file("unable to open content file for output: %f",
			content);

	WRITE("<?xml version='1.0' encoding='utf-8'?>\n");
	WRITE("<package xmlns=\"http://www.idpf.org/2007/opf\"\n");
	WRITE("xmlns:dc=\"http://purl.org/dc/elements/1.1/\"\n");
	WRITE("unique-identifier=\"bookid\" version=\"2.0\">\n"); INDENT;
	
{
#line 350 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	WRITE("<metadata>\n"); INDENT;
	ebook_datum *D = NULL;
	LOOP_OVER_LINKED_LIST(D, ebook_datum, B->metadata_list) {
		WRITE("<dc:%S", D->key);
		if (Str__eq_wide_string(D->key, U"identifier")) WRITE(" id=\"bookid\"");
		WRITE(">");
		WRITE("%S</dc:%S>\n", D->value, D->key);
	}
	WRITE("<meta name=\"cover\" content=\"cover-image\" />\n");
	OUTDENT; WRITE("</metadata>\n");

}
#line 338 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
	
{
#line 362 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	WRITE("<manifest>\n"); INDENT;
	WRITE("<item id=\"ncx\" href=\"toc.ncx\" media-type=\"application/x-dtbncx+xml\"/>\n");
	
{
#line 370 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	int cssc = 1;
	if (B->CSS_file_throughout)
		WRITE("<item id=\"css%d\" href=\"%S\" media-type=\"text/css\"/>\n",
				cssc++, Filenames__get_leafname(B->CSS_file_throughout));
	ebook_volume *V;
	LOOP_OVER_LINKED_LIST(V, ebook_volume, B->ebook_volume_list)
		if (V->CSS_file)
			WRITE("<item id=\"css%d\" href=\"%S\" media-type=\"text/css\"/>\n",
				cssc++, Filenames__get_leafname(V->CSS_file));

}
#line 364 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
	
{
#line 381 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	ebook_page *P;
	LOOP_OVER_LINKED_LIST(P, ebook_page, B->ebook_page_list)
		WRITE("<item id=\"%S\" href=\"%S\" media-type=\"application/xhtml+xml\"/>\n",
			P->page_ID, Filenames__get_leafname(P->relative_URL));

}
#line 365 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
	
{
#line 387 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	ebook_image *I;
	LOOP_OVER_LINKED_LIST(I, ebook_image, B->ebook_image_list) {
		char *image_type = "";
		switch (Filenames__guess_format(I->relative_URL)) {
			case FORMAT_PERHAPS_PNG: image_type = "png"; break;
			case FORMAT_PERHAPS_JPEG: image_type = "jpeg"; break;
			case FORMAT_PERHAPS_SVG: image_type = "svg"; break;
			case FORMAT_PERHAPS_GIF: image_type = "gif"; break;
			default: Errors__nowhere("image not .gif, .png, .jpg or .svg"); break;
		}
		WRITE("<item id=\"%S\" href=\"%/f\" media-type=\"image/%s\"/>\n",
			I->image_ID, I->relative_URL, image_type);
	}

}
#line 366 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
	OUTDENT; WRITE("</manifest>\n");

}
#line 339 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
	
{
#line 402 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	WRITE("<spine toc=\"ncx\">\n"); INDENT;
	ebook_page *P;
	LOOP_OVER_LINKED_LIST(P, ebook_page, B->ebook_page_list) {
		WRITE("<itemref idref=\"%S\"", P->page_ID);
		if (Str__len(P->page_type) > 0) WRITE(" linear=\"no\"");
		WRITE("/>\n");
	}
	OUTDENT; WRITE("</spine>\n");

}
#line 340 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
	
{
#line 412 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	WRITE("<guide>\n"); INDENT;
	ebook_page *P;
	LOOP_OVER_LINKED_LIST(P, ebook_page, B->ebook_page_list) {
		if (Str__len(P->page_type) > 0) {
			WRITE("<reference href=\"%S\" type=\"%S\" title=\"%S\"/>\n",
				Filenames__get_leafname(P->relative_URL), P->page_type, P->page_title);
		}
	}
	OUTDENT; WRITE("</guide>\n");

}
#line 341 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
	OUTDENT; WRITE("</package>\n");

	STREAM_CLOSE(OUT);

}
#line 302 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
	
{
#line 427 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	filename *toc = Filenames__in(B->OEBPS_path, TL_IS_2545);
	text_stream C_struct; text_stream *OUT = &C_struct;
	if (STREAM_OPEN_TO_FILE(OUT, toc, UTF8_ENC) == FALSE)
		Errors__fatal_with_file("unable to open ncx file for output: %f",
			toc);

	WRITE("<?xml version='1.0' encoding='utf-8'?>\n");
	WRITE("<!DOCTYPE ncx PUBLIC \"-//NISO//DTD ncx 2005-1//EN\"\n");
	WRITE("	\"http://www.daisy.org/z3986/2005/ncx-2005-1.dtd\">\n");
	WRITE("<ncx xmlns=\"http://www.daisy.org/z3986/2005/ncx/\" version=\"2005-1\">\n");

	int depth = 1; 
	if (LinkedLists__len(B->ebook_chapter_list) > 0) depth = 2;
	if (LinkedLists__len(B->ebook_volume_list) > 0) depth = 3;

	
{
#line 449 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	WRITE("<head>\n"); INDENT;
	WRITE("<meta name=\"dtb:uid\" content=\"%S\"/>\n", Epub__get_metadata(B, U"identifier"));
	WRITE("<meta name=\"dtb:depth\" content=\"%d\"/>\n", depth);
	WRITE("<meta name=\"dtb:totalPageCount\" content=\"0\"/>\n");
	WRITE("<meta name=\"dtb:maxPageNumber\" content=\"0\"/>\n");
	OUTDENT; WRITE("</head>\n");
	WRITE("<docTitle>\n"); INDENT;
	WRITE("<text>%S</text>\n", Epub__get_metadata(B, U"title"));
	OUTDENT; WRITE("</docTitle>\n");

}
#line 442 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
	
{
#line 460 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	WRITE("<navMap>\n"); INDENT;
	int navpoint_count = 1;
	int navmap_depth = 1;
	int phase = 0;
	
{
#line 479 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	ebook_page *P;
	LOOP_OVER_LINKED_LIST(P, ebook_page, B->ebook_page_list) {
		int in_phase = 1;
		if ((Str__eq_wide_string(P->page_ID, U"cover")) ||
			(Str__eq_wide_string(P->page_ID, U"index")))
			in_phase = 0;
		if ((in_phase == phase) && (P->nav_entry_written == FALSE)) {
			
{
#line 533 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	WRITE("<navPoint id=\"navpoint-%d\" playOrder=\"%d\">\n",
		navpoint_count, navpoint_count);
	navpoint_count++;
	navmap_depth++; INDENT;

}
#line 486 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
			WRITE("<navLabel><text>%S</text></navLabel> <content src=\"%S\"/>\n",
				P->page_title, Filenames__get_leafname(P->relative_URL));
			
{
#line 539 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	navmap_depth--;
	if (navmap_depth < 1) internal_error("navMap numbering awry");
	OUTDENT; WRITE("</navPoint>\n");

}
#line 489 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
		}
	}

}
#line 464 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
	ebook_volume *V = NULL;
	LOOP_OVER_LINKED_LIST(V, ebook_volume, B->ebook_volume_list) {
		
{
#line 533 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	WRITE("<navPoint id=\"navpoint-%d\" playOrder=\"%d\">\n",
		navpoint_count, navpoint_count);
	navpoint_count++;
	navmap_depth++; INDENT;

}
#line 467 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
		WRITE("<navLabel><text>%S</text></navLabel>", V->volume_title);
		WRITE("<content src=\"%S\"/>\n", Filenames__get_leafname(V->volume_starts->relative_URL));
		
{
#line 494 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	ebook_chapter *C = NULL;
	LOOP_OVER_LINKED_LIST(C, ebook_chapter, B->ebook_chapter_list)
		if (C->in_volume == V) {
			
{
#line 533 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	WRITE("<navPoint id=\"navpoint-%d\" playOrder=\"%d\">\n",
		navpoint_count, navpoint_count);
	navpoint_count++;
	navmap_depth++; INDENT;

}
#line 497 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
			WRITE("<navLabel><text>%S</text></navLabel>", C->chapter_title);
			WRITE("<content src=\"%S\"/>\n", C->start_URL);
			if (C->ebook_mark_list)
				
{
#line 524 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	ebook_mark *M;
	LOOP_OVER_LINKED_LIST(M, ebook_mark, C->ebook_mark_list) {
		
{
#line 533 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	WRITE("<navPoint id=\"navpoint-%d\" playOrder=\"%d\">\n",
		navpoint_count, navpoint_count);
	navpoint_count++;
	navmap_depth++; INDENT;

}
#line 526 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
		WRITE("<navLabel><text>%S</text></navLabel>", M->mark_text);
		WRITE("<content src=\"%S\"/>\n", M->mark_URL);
		
{
#line 539 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	navmap_depth--;
	if (navmap_depth < 1) internal_error("navMap numbering awry");
	OUTDENT; WRITE("</navPoint>\n");

}
#line 529 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
	}

}
#line 501 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"

			else
				
{
#line 512 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	ebook_page *P;
	LOOP_OVER_LINKED_LIST(P, ebook_page, B->ebook_page_list) {
		if ((P->in_chapter == C) && (P->nav_entry_written == FALSE)) {
			
{
#line 533 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	WRITE("<navPoint id=\"navpoint-%d\" playOrder=\"%d\">\n",
		navpoint_count, navpoint_count);
	navpoint_count++;
	navmap_depth++; INDENT;

}
#line 515 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
			WRITE("<navLabel><text>%S</text></navLabel>", P->page_title);
			WRITE("<content src=\"%S\"/>\n", Filenames__get_leafname(P->relative_URL));
			
{
#line 539 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	navmap_depth--;
	if (navmap_depth < 1) internal_error("navMap numbering awry");
	OUTDENT; WRITE("</navPoint>\n");

}
#line 518 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
			P->nav_entry_written = TRUE;
		}
	}

}
#line 503 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
			ebook_page *P;
			LOOP_OVER_LINKED_LIST(P, ebook_page, B->ebook_page_list)
				if (P->in_chapter == C)
					P->nav_entry_written = TRUE;
			
{
#line 539 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	navmap_depth--;
	if (navmap_depth < 1) internal_error("navMap numbering awry");
	OUTDENT; WRITE("</navPoint>\n");

}
#line 508 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
		}

}
#line 470 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
		
{
#line 539 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	navmap_depth--;
	if (navmap_depth < 1) internal_error("navMap numbering awry");
	OUTDENT; WRITE("</navPoint>\n");

}
#line 471 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
	}
	phase = 1;
	
{
#line 479 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	ebook_page *P;
	LOOP_OVER_LINKED_LIST(P, ebook_page, B->ebook_page_list) {
		int in_phase = 1;
		if ((Str__eq_wide_string(P->page_ID, U"cover")) ||
			(Str__eq_wide_string(P->page_ID, U"index")))
			in_phase = 0;
		if ((in_phase == phase) && (P->nav_entry_written == FALSE)) {
			
{
#line 533 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	WRITE("<navPoint id=\"navpoint-%d\" playOrder=\"%d\">\n",
		navpoint_count, navpoint_count);
	navpoint_count++;
	navmap_depth++; INDENT;

}
#line 486 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
			WRITE("<navLabel><text>%S</text></navLabel> <content src=\"%S\"/>\n",
				P->page_title, Filenames__get_leafname(P->relative_URL));
			
{
#line 539 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	navmap_depth--;
	if (navmap_depth < 1) internal_error("navMap numbering awry");
	OUTDENT; WRITE("</navPoint>\n");

}
#line 489 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
		}
	}

}
#line 474 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
	OUTDENT; WRITE("</navMap>\n");
	if (navmap_depth != 1) internal_error("navMap numbering unbalanced");

}
#line 443 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
	WRITE("</ncx>\n");

	STREAM_CLOSE(OUT);

}
#line 303 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
	
{
#line 544 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	pathname *up = Pathnames__from_text(TL_IS_2546);
	filename *ePub_relative =
		Filenames__in(up, Filenames__get_leafname(B->eventual_epub));
	
{
#line 551 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	TEMPORARY_TEXT(COMMAND)
	Shell__plain(COMMAND, "cd ");
	Shell__quote_path(COMMAND, B->holder);
	Shell__plain(COMMAND, "; zip -0Xq ");
	Shell__quote_file(COMMAND, ePub_relative);
	Shell__plain(COMMAND, " mimetype");
	Shell__run(COMMAND);
	DISCARD_TEXT(COMMAND)

}
#line 547 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
	
{
#line 561 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
	TEMPORARY_TEXT(COMMAND)
	Shell__plain(COMMAND, "cd ");
	Shell__quote_path(COMMAND, B->holder);
	Shell__plain(COMMAND, "; zip -Xr9Dq ");
	Shell__quote_file(COMMAND, ePub_relative);
	Shell__plain(COMMAND, " *");
	Shell__run(COMMAND);
	DISCARD_TEXT(COMMAND)

}
#line 548 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;

}
#line 304 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
;
}

#line 10 "inweb/foundation-module/Chapter 6/Binary Files.w"
int BinaryFiles__read_int8(FILE *binary_file, unsigned int *result) {
    int c1 = getc(binary_file);
    if (c1 == EOF) return FALSE;

    *result = (unsigned int) c1;
    return TRUE;
}

#line 18 "inweb/foundation-module/Chapter 6/Binary Files.w"
int BinaryFiles__read_int16(FILE *binary_file, unsigned int *result) {
    int c1, c2;

    c1 = getc(binary_file);
    c2 = getc(binary_file);
    if (c1 == EOF || c2 == EOF) return FALSE;

    *result = (((unsigned int) c1) << 8) + ((unsigned int) c2);
    return TRUE;
}

#line 29 "inweb/foundation-module/Chapter 6/Binary Files.w"
int BinaryFiles__read_int32(FILE *binary_file, unsigned int *result) {
    int c1, c2, c3, c4;

    c1 = getc(binary_file);
    c2 = getc(binary_file);
    c3 = getc(binary_file);
    c4 = getc(binary_file);
    if (c1 == EOF || c2 == EOF || c3 == EOF || c4 == EOF) return FALSE;

    *result = (((unsigned int) c1) << 24) +
    			(((unsigned int) c2) << 16) +
    			(((unsigned int) c3) << 8) + ((unsigned int) c4);
    return TRUE;
}

#line 44 "inweb/foundation-module/Chapter 6/Binary Files.w"
int BinaryFiles__read_int64(FILE *binary_file, unsigned long long *result) {
    int c1, c2, c3, c4, c5, c6, c7, c8;

    c1 = getc(binary_file);
    c2 = getc(binary_file);
    c3 = getc(binary_file);
    c4 = getc(binary_file);
    c5 = getc(binary_file);
    c6 = getc(binary_file);
    c7 = getc(binary_file);
    c8 = getc(binary_file);
    if (c1 == EOF || c2 == EOF || c3 == EOF || c4 == EOF || c5 == EOF
    	|| c6 == EOF || c7 == EOF || c8 == EOF) return FALSE;

    *result = (((unsigned long long) c1) << 56) +
               (((unsigned long long) c2) << 48) +
               (((unsigned long long) c3) << 40) +
               (((unsigned long long) c4) << 32) +
               (((unsigned long long) c5) << 24) +
               (((unsigned long long) c6) << 16) +
               (((unsigned long long) c7) << 8) +
                ((unsigned long long) c8);
    return TRUE;
}

#line 70 "inweb/foundation-module/Chapter 6/Binary Files.w"
int BinaryFiles__write_int32(FILE *binary_file, unsigned int val) {
    int c1 = (int) ((val >> 24) & 0xFF);
    int c2 = (int) ((val >> 16) & 0xFF);
    int c3 = (int) ((val >> 8) & 0xFF);
    int c4 = (int) (val & 0xFF);
	if (putc(c1, binary_file) == EOF) return FALSE;
	if (putc(c2, binary_file) == EOF) return FALSE;
	if (putc(c3, binary_file) == EOF) return FALSE;
	if (putc(c4, binary_file) == EOF) return FALSE;

    return TRUE;
}

#line 87 "inweb/foundation-module/Chapter 6/Binary Files.w"
void BinaryFiles__swap_bytes32(unsigned int *value) {
    unsigned int result = (((*value & 0xff) << 24) +
                            ((*value & 0xff00) << 8) +
                            ((*value & 0xff0000) >> 8) +
                            ((*value & 0xff000000) >> 24 ) );
    *value = result;
}

#line 95 "inweb/foundation-module/Chapter 6/Binary Files.w"
void BinaryFiles__swap_bytes64(unsigned long long *value) {
    unsigned long long result = (((*value & 0xff) << 56) +
                                  ((*value & 0xff00) << 40) +
                                  ((*value & 0xff0000) << 24) +
                                  ((*value & 0xff000000) << 8) +
                                  ((*value >> 8)  & 0xff000000) +
                                  ((*value >> 24) & 0xff0000) +
                                  ((*value >> 40) & 0xff00) +
                                  ((*value >> 56) & 0xff) );
    *value = result;
}

#line 113 "inweb/foundation-module/Chapter 6/Binary Files.w"
int BinaryFiles__read_variable_length_integer(FILE *binary_file, unsigned int *result) {
    int c;

    *result = 0;
    do {
        c = getc(binary_file);
        if (c == EOF) return FALSE;
        *result = (*result << 7) + (((unsigned char) c) & 0x7F);
    } while  (((unsigned char) c) & 0x80);

    return TRUE;
}

#line 130 "inweb/foundation-module/Chapter 6/Binary Files.w"
int BinaryFiles__read_float80(FILE *binary_file, unsigned int *result) {
    int c1, c2, exp;
    unsigned int prev = 0, mantissa;

    c1 = getc(binary_file);
    c2 = getc(binary_file);
    if (c1 == EOF || c2 == EOF) return FALSE;
    if (!BinaryFiles__read_int32(binary_file, &mantissa)) return FALSE;

    exp = 30 - c2;
    while  (exp--) {
        prev = mantissa;
        mantissa >>= 1;
    }
    if (prev & 1) mantissa++;

    *result = (unsigned int) mantissa;
    return TRUE;
}

#line 155 "inweb/foundation-module/Chapter 6/Binary Files.w"
int BinaryFiles__read_string(FILE *binary_file, char *string, unsigned int length) {
    if (length > 0) {
        if (fread(string, 1, length, binary_file) != length) return FALSE;
    }
    string[length] = 0;

    return TRUE;
}

#line 167 "inweb/foundation-module/Chapter 6/Binary Files.w"
long int BinaryFiles__size(filename *F) {
	FILE *TEST_FILE = BinaryFiles__try_to_open_for_reading(F);
	if (TEST_FILE) {
		if (fseek(TEST_FILE, 0, SEEK_END) == 0) {
			long int file_size = ftell(TEST_FILE);
			if (file_size == -1L) Errors__fatal_with_file("ftell failed on linked file", F);
			BinaryFiles__close(TEST_FILE);
			return file_size;
		} else Errors__fatal_with_file("fseek failed on linked file", F);
		BinaryFiles__close(TEST_FILE);
	}
	return -1L;
}

#line 184 "inweb/foundation-module/Chapter 6/Binary Files.w"
FILE *BinaryFiles__open_for_reading(filename *F) {
	FILE *handle = Filenames__fopen(F, "rb");
	if (handle == NULL) Errors__fatal_with_file("unable to read file", F);
	return handle;
}

#line 190 "inweb/foundation-module/Chapter 6/Binary Files.w"
FILE *BinaryFiles__try_to_open_for_reading(filename *F) {
	return Filenames__fopen(F, "rb");
}

#line 194 "inweb/foundation-module/Chapter 6/Binary Files.w"
FILE *BinaryFiles__open_for_writing(filename *F) {
	FILE *handle = Filenames__fopen(F, "wb");
	if (handle == NULL) Errors__fatal_with_file("unable to write file", F);
	return handle;
}

#line 200 "inweb/foundation-module/Chapter 6/Binary Files.w"
FILE *BinaryFiles__try_to_open_for_writing(filename *F) {
	return Filenames__fopen(F, "wb");
}

#line 204 "inweb/foundation-module/Chapter 6/Binary Files.w"
void BinaryFiles__close(FILE *handle) {
	fclose(handle);
}

#line 213 "inweb/foundation-module/Chapter 6/Binary Files.w"
int BinaryFiles__copy(filename *from, filename *to, int suppress_error) {
	if ((from == NULL) || (to == NULL))
		Errors__fatal("files confused in copier");

	FILE *FROM = BinaryFiles__try_to_open_for_reading(from);
	if (FROM == NULL) {
		if (suppress_error == FALSE) Errors__fatal_with_file("unable to read file", from);
		return -1;
	}
	FILE *TO = BinaryFiles__try_to_open_for_writing(to);
	if (TO == NULL) {
		if (suppress_error == FALSE) Errors__fatal_with_file("unable to write to file", to);
		return -1;
	}

	int size = 0;
	while (TRUE) {
		int c = fgetc(FROM);
		if (c == EOF) break;
		size++;
		putc(c, TO);
	}

	BinaryFiles__close(FROM); BinaryFiles__close(TO);
	return size;
}

#line 243 "inweb/foundation-module/Chapter 6/Binary Files.w"
int BinaryFiles__delete(filename *victim) {
	char transcoded_pathname[4*MAX_FILENAME_LENGTH];
	TEMPORARY_TEXT(pn)
	WRITE_TO(pn, "%f", victim);
	Str__copy_to_locale_string(transcoded_pathname, pn, 4*MAX_FILENAME_LENGTH);
	DISCARD_TEXT(pn)
	return Platform__delete_file(transcoded_pathname);
}

#line 271 "inweb/foundation-module/Chapter 6/Binary Files.w"
void BinaryFiles__md5(OUTPUT_STREAM, filename *F, int (*mask)(uint64_t)) {
	uint32_t s[64] = {
		7, 12, 17, 22,  7, 12, 17, 22,  7, 12, 17, 22,  7, 12, 17, 22,
		5,  9, 14, 20,  5,  9, 14, 20,  5,  9, 14, 20,  5,  9, 14, 20,
		4, 11, 16, 23,  4, 11, 16, 23,  4, 11, 16, 23,  4, 11, 16, 23,
		6, 10, 15, 21,  6, 10, 15, 21,  6, 10, 15, 21,  6, 10, 15, 21 };
	uint32_t K[64] = {
		0xd76aa478, 0xe8c7b756, 0x242070db, 0xc1bdceee,
		0xf57c0faf, 0x4787c62a, 0xa8304613, 0xfd469501,
		0x698098d8, 0x8b44f7af, 0xffff5bb1, 0x895cd7be,
		0x6b901122, 0xfd987193, 0xa679438e, 0x49b40821,
		0xf61e2562, 0xc040b340, 0x265e5a51, 0xe9b6c7aa,
		0xd62f105d, 0x02441453, 0xd8a1e681, 0xe7d3fbc8,
		0x21e1cde6, 0xc33707d6, 0xf4d50d87, 0x455a14ed,
		0xa9e3e905, 0xfcefa3f8, 0x676f02d9, 0x8d2a4c8a,
		0xfffa3942, 0x8771f681, 0x6d9d6122, 0xfde5380c,
		0xa4beea44, 0x4bdecfa9, 0xf6bb4b60, 0xbebfbc70,
		0x289b7ec6, 0xeaa127fa, 0xd4ef3085, 0x04881d05,
		0xd9d4d039, 0xe6db99e5, 0x1fa27cf8, 0xc4ac5665,
		0xf4292244, 0x432aff97, 0xab9423a7, 0xfc93a039,
		0x655b59c3, 0x8f0ccc92, 0xffeff47d, 0x85845dd1,
		0x6fa87e4f, 0xfe2ce6e0, 0xa3014314, 0x4e0811a1,
		0xf7537e82, 0xbd3af235, 0x2ad7d2bb, 0xeb86d391 };

	uint32_t a0 = 0x67452301;
	uint32_t b0 = 0xefcdab89;
	uint32_t c0 = 0x98badcfe;
	uint32_t d0 = 0x10325476;

	unsigned int buffer[64];
	int bc = 0;

	FILE *bin = BinaryFiles__open_for_reading(F);
	if (bin == NULL) Errors__fatal_with_file("unable to open binary file", F);
	unsigned int b = 0;
	uint64_t L = 0;
	while (BinaryFiles__read_int8(bin, &b)) {
		if ((mask) && (mask(L))) b = 0;
		
{
#line 353 "inweb/foundation-module/Chapter 6/Binary Files.w"
	buffer[bc++] = (b % 0x100);
	if (bc == 64) {
		bc = 0;
		uint32_t M[16];
		for (uint32_t i=0; i<16; i++)
			M[i] = buffer[i*4+3]*0x1000000 + buffer[i*4+2]*0x10000 +
					buffer[i*4+1]*0x100 + buffer[i*4+0];
		uint32_t A = a0;
		uint32_t B = b0;
		uint32_t C = c0;
		uint32_t D = d0;
		for (uint32_t i=0; i<64; i++) {
       		uint32_t F, g;
			if (i < 16) {
				F = (B & C) | ((~ B) & D);
				g = i;
			} else if (i < 32) {
				F = (D & B) | ((~ D) & C);
				g = (5*i + 1) % 16;
			} else if (i < 48) {
				F = B ^ C ^ D;
				g = (3*i + 5) % 16;
			} else {
				F = C ^ (B | (~ D));
				g = (7*i) % 16;
			}
			F += A + K[i] + M[g];
			A = D;
			D = C;
			C = B;
			B = B + BinaryFiles__rotate(F, s[i]);
		}
   		a0 += A;
    	b0 += B;
    	c0 += C;
    	d0 += D;
	}

}
#line 309 "inweb/foundation-module/Chapter 6/Binary Files.w"
;
		L++;
	}
	uint64_t original_length = L*8;

	b = 0x80;
	
{
#line 353 "inweb/foundation-module/Chapter 6/Binary Files.w"
	buffer[bc++] = (b % 0x100);
	if (bc == 64) {
		bc = 0;
		uint32_t M[16];
		for (uint32_t i=0; i<16; i++)
			M[i] = buffer[i*4+3]*0x1000000 + buffer[i*4+2]*0x10000 +
					buffer[i*4+1]*0x100 + buffer[i*4+0];
		uint32_t A = a0;
		uint32_t B = b0;
		uint32_t C = c0;
		uint32_t D = d0;
		for (uint32_t i=0; i<64; i++) {
       		uint32_t F, g;
			if (i < 16) {
				F = (B & C) | ((~ B) & D);
				g = i;
			} else if (i < 32) {
				F = (D & B) | ((~ D) & C);
				g = (5*i + 1) % 16;
			} else if (i < 48) {
				F = B ^ C ^ D;
				g = (3*i + 5) % 16;
			} else {
				F = C ^ (B | (~ D));
				g = (7*i) % 16;
			}
			F += A + K[i] + M[g];
			A = D;
			D = C;
			C = B;
			B = B + BinaryFiles__rotate(F, s[i]);
		}
   		a0 += A;
    	b0 += B;
    	c0 += C;
    	d0 += D;
	}

}
#line 315 "inweb/foundation-module/Chapter 6/Binary Files.w"
;
	L++;
	while (L % 64 != 56) {
		b = 0;
		
{
#line 353 "inweb/foundation-module/Chapter 6/Binary Files.w"
	buffer[bc++] = (b % 0x100);
	if (bc == 64) {
		bc = 0;
		uint32_t M[16];
		for (uint32_t i=0; i<16; i++)
			M[i] = buffer[i*4+3]*0x1000000 + buffer[i*4+2]*0x10000 +
					buffer[i*4+1]*0x100 + buffer[i*4+0];
		uint32_t A = a0;
		uint32_t B = b0;
		uint32_t C = c0;
		uint32_t D = d0;
		for (uint32_t i=0; i<64; i++) {
       		uint32_t F, g;
			if (i < 16) {
				F = (B & C) | ((~ B) & D);
				g = i;
			} else if (i < 32) {
				F = (D & B) | ((~ D) & C);
				g = (5*i + 1) % 16;
			} else if (i < 48) {
				F = B ^ C ^ D;
				g = (3*i + 5) % 16;
			} else {
				F = C ^ (B | (~ D));
				g = (7*i) % 16;
			}
			F += A + K[i] + M[g];
			A = D;
			D = C;
			C = B;
			B = B + BinaryFiles__rotate(F, s[i]);
		}
   		a0 += A;
    	b0 += B;
    	c0 += C;
    	d0 += D;
	}

}
#line 319 "inweb/foundation-module/Chapter 6/Binary Files.w"
;
		L++;
	}

	b = (original_length & 0x00000000000000FF) >> 0;
	
{
#line 353 "inweb/foundation-module/Chapter 6/Binary Files.w"
	buffer[bc++] = (b % 0x100);
	if (bc == 64) {
		bc = 0;
		uint32_t M[16];
		for (uint32_t i=0; i<16; i++)
			M[i] = buffer[i*4+3]*0x1000000 + buffer[i*4+2]*0x10000 +
					buffer[i*4+1]*0x100 + buffer[i*4+0];
		uint32_t A = a0;
		uint32_t B = b0;
		uint32_t C = c0;
		uint32_t D = d0;
		for (uint32_t i=0; i<64; i++) {
       		uint32_t F, g;
			if (i < 16) {
				F = (B & C) | ((~ B) & D);
				g = i;
			} else if (i < 32) {
				F = (D & B) | ((~ D) & C);
				g = (5*i + 1) % 16;
			} else if (i < 48) {
				F = B ^ C ^ D;
				g = (3*i + 5) % 16;
			} else {
				F = C ^ (B | (~ D));
				g = (7*i) % 16;
			}
			F += A + K[i] + M[g];
			A = D;
			D = C;
			C = B;
			B = B + BinaryFiles__rotate(F, s[i]);
		}
   		a0 += A;
    	b0 += B;
    	c0 += C;
    	d0 += D;
	}

}
#line 324 "inweb/foundation-module/Chapter 6/Binary Files.w"
;
	b = (original_length & 0x000000000000FF00) >> 8;
	
{
#line 353 "inweb/foundation-module/Chapter 6/Binary Files.w"
	buffer[bc++] = (b % 0x100);
	if (bc == 64) {
		bc = 0;
		uint32_t M[16];
		for (uint32_t i=0; i<16; i++)
			M[i] = buffer[i*4+3]*0x1000000 + buffer[i*4+2]*0x10000 +
					buffer[i*4+1]*0x100 + buffer[i*4+0];
		uint32_t A = a0;
		uint32_t B = b0;
		uint32_t C = c0;
		uint32_t D = d0;
		for (uint32_t i=0; i<64; i++) {
       		uint32_t F, g;
			if (i < 16) {
				F = (B & C) | ((~ B) & D);
				g = i;
			} else if (i < 32) {
				F = (D & B) | ((~ D) & C);
				g = (5*i + 1) % 16;
			} else if (i < 48) {
				F = B ^ C ^ D;
				g = (3*i + 5) % 16;
			} else {
				F = C ^ (B | (~ D));
				g = (7*i) % 16;
			}
			F += A + K[i] + M[g];
			A = D;
			D = C;
			C = B;
			B = B + BinaryFiles__rotate(F, s[i]);
		}
   		a0 += A;
    	b0 += B;
    	c0 += C;
    	d0 += D;
	}

}
#line 326 "inweb/foundation-module/Chapter 6/Binary Files.w"
;
	b = (original_length & 0x0000000000FF0000) >> 16;
	
{
#line 353 "inweb/foundation-module/Chapter 6/Binary Files.w"
	buffer[bc++] = (b % 0x100);
	if (bc == 64) {
		bc = 0;
		uint32_t M[16];
		for (uint32_t i=0; i<16; i++)
			M[i] = buffer[i*4+3]*0x1000000 + buffer[i*4+2]*0x10000 +
					buffer[i*4+1]*0x100 + buffer[i*4+0];
		uint32_t A = a0;
		uint32_t B = b0;
		uint32_t C = c0;
		uint32_t D = d0;
		for (uint32_t i=0; i<64; i++) {
       		uint32_t F, g;
			if (i < 16) {
				F = (B & C) | ((~ B) & D);
				g = i;
			} else if (i < 32) {
				F = (D & B) | ((~ D) & C);
				g = (5*i + 1) % 16;
			} else if (i < 48) {
				F = B ^ C ^ D;
				g = (3*i + 5) % 16;
			} else {
				F = C ^ (B | (~ D));
				g = (7*i) % 16;
			}
			F += A + K[i] + M[g];
			A = D;
			D = C;
			C = B;
			B = B + BinaryFiles__rotate(F, s[i]);
		}
   		a0 += A;
    	b0 += B;
    	c0 += C;
    	d0 += D;
	}

}
#line 328 "inweb/foundation-module/Chapter 6/Binary Files.w"
;
	b = (original_length & 0x00000000FF000000) >> 24;
	
{
#line 353 "inweb/foundation-module/Chapter 6/Binary Files.w"
	buffer[bc++] = (b % 0x100);
	if (bc == 64) {
		bc = 0;
		uint32_t M[16];
		for (uint32_t i=0; i<16; i++)
			M[i] = buffer[i*4+3]*0x1000000 + buffer[i*4+2]*0x10000 +
					buffer[i*4+1]*0x100 + buffer[i*4+0];
		uint32_t A = a0;
		uint32_t B = b0;
		uint32_t C = c0;
		uint32_t D = d0;
		for (uint32_t i=0; i<64; i++) {
       		uint32_t F, g;
			if (i < 16) {
				F = (B & C) | ((~ B) & D);
				g = i;
			} else if (i < 32) {
				F = (D & B) | ((~ D) & C);
				g = (5*i + 1) % 16;
			} else if (i < 48) {
				F = B ^ C ^ D;
				g = (3*i + 5) % 16;
			} else {
				F = C ^ (B | (~ D));
				g = (7*i) % 16;
			}
			F += A + K[i] + M[g];
			A = D;
			D = C;
			C = B;
			B = B + BinaryFiles__rotate(F, s[i]);
		}
   		a0 += A;
    	b0 += B;
    	c0 += C;
    	d0 += D;
	}

}
#line 330 "inweb/foundation-module/Chapter 6/Binary Files.w"
;
	b = (original_length & 0x000000FF00000000) >> 32;
	
{
#line 353 "inweb/foundation-module/Chapter 6/Binary Files.w"
	buffer[bc++] = (b % 0x100);
	if (bc == 64) {
		bc = 0;
		uint32_t M[16];
		for (uint32_t i=0; i<16; i++)
			M[i] = buffer[i*4+3]*0x1000000 + buffer[i*4+2]*0x10000 +
					buffer[i*4+1]*0x100 + buffer[i*4+0];
		uint32_t A = a0;
		uint32_t B = b0;
		uint32_t C = c0;
		uint32_t D = d0;
		for (uint32_t i=0; i<64; i++) {
       		uint32_t F, g;
			if (i < 16) {
				F = (B & C) | ((~ B) & D);
				g = i;
			} else if (i < 32) {
				F = (D & B) | ((~ D) & C);
				g = (5*i + 1) % 16;
			} else if (i < 48) {
				F = B ^ C ^ D;
				g = (3*i + 5) % 16;
			} else {
				F = C ^ (B | (~ D));
				g = (7*i) % 16;
			}
			F += A + K[i] + M[g];
			A = D;
			D = C;
			C = B;
			B = B + BinaryFiles__rotate(F, s[i]);
		}
   		a0 += A;
    	b0 += B;
    	c0 += C;
    	d0 += D;
	}

}
#line 332 "inweb/foundation-module/Chapter 6/Binary Files.w"
;
	b = (original_length & 0x0000FF0000000000) >> 40;
	
{
#line 353 "inweb/foundation-module/Chapter 6/Binary Files.w"
	buffer[bc++] = (b % 0x100);
	if (bc == 64) {
		bc = 0;
		uint32_t M[16];
		for (uint32_t i=0; i<16; i++)
			M[i] = buffer[i*4+3]*0x1000000 + buffer[i*4+2]*0x10000 +
					buffer[i*4+1]*0x100 + buffer[i*4+0];
		uint32_t A = a0;
		uint32_t B = b0;
		uint32_t C = c0;
		uint32_t D = d0;
		for (uint32_t i=0; i<64; i++) {
       		uint32_t F, g;
			if (i < 16) {
				F = (B & C) | ((~ B) & D);
				g = i;
			} else if (i < 32) {
				F = (D & B) | ((~ D) & C);
				g = (5*i + 1) % 16;
			} else if (i < 48) {
				F = B ^ C ^ D;
				g = (3*i + 5) % 16;
			} else {
				F = C ^ (B | (~ D));
				g = (7*i) % 16;
			}
			F += A + K[i] + M[g];
			A = D;
			D = C;
			C = B;
			B = B + BinaryFiles__rotate(F, s[i]);
		}
   		a0 += A;
    	b0 += B;
    	c0 += C;
    	d0 += D;
	}

}
#line 334 "inweb/foundation-module/Chapter 6/Binary Files.w"
;
	b = (original_length & 0x00FF000000000000) >> 48;
	
{
#line 353 "inweb/foundation-module/Chapter 6/Binary Files.w"
	buffer[bc++] = (b % 0x100);
	if (bc == 64) {
		bc = 0;
		uint32_t M[16];
		for (uint32_t i=0; i<16; i++)
			M[i] = buffer[i*4+3]*0x1000000 + buffer[i*4+2]*0x10000 +
					buffer[i*4+1]*0x100 + buffer[i*4+0];
		uint32_t A = a0;
		uint32_t B = b0;
		uint32_t C = c0;
		uint32_t D = d0;
		for (uint32_t i=0; i<64; i++) {
       		uint32_t F, g;
			if (i < 16) {
				F = (B & C) | ((~ B) & D);
				g = i;
			} else if (i < 32) {
				F = (D & B) | ((~ D) & C);
				g = (5*i + 1) % 16;
			} else if (i < 48) {
				F = B ^ C ^ D;
				g = (3*i + 5) % 16;
			} else {
				F = C ^ (B | (~ D));
				g = (7*i) % 16;
			}
			F += A + K[i] + M[g];
			A = D;
			D = C;
			C = B;
			B = B + BinaryFiles__rotate(F, s[i]);
		}
   		a0 += A;
    	b0 += B;
    	c0 += C;
    	d0 += D;
	}

}
#line 336 "inweb/foundation-module/Chapter 6/Binary Files.w"
;
	b = (original_length & 0xFF00000000000000) >> 56;
	
{
#line 353 "inweb/foundation-module/Chapter 6/Binary Files.w"
	buffer[bc++] = (b % 0x100);
	if (bc == 64) {
		bc = 0;
		uint32_t M[16];
		for (uint32_t i=0; i<16; i++)
			M[i] = buffer[i*4+3]*0x1000000 + buffer[i*4+2]*0x10000 +
					buffer[i*4+1]*0x100 + buffer[i*4+0];
		uint32_t A = a0;
		uint32_t B = b0;
		uint32_t C = c0;
		uint32_t D = d0;
		for (uint32_t i=0; i<64; i++) {
       		uint32_t F, g;
			if (i < 16) {
				F = (B & C) | ((~ B) & D);
				g = i;
			} else if (i < 32) {
				F = (D & B) | ((~ D) & C);
				g = (5*i + 1) % 16;
			} else if (i < 48) {
				F = B ^ C ^ D;
				g = (3*i + 5) % 16;
			} else {
				F = C ^ (B | (~ D));
				g = (7*i) % 16;
			}
			F += A + K[i] + M[g];
			A = D;
			D = C;
			C = B;
			B = B + BinaryFiles__rotate(F, s[i]);
		}
   		a0 += A;
    	b0 += B;
    	c0 += C;
    	d0 += D;
	}

}
#line 338 "inweb/foundation-module/Chapter 6/Binary Files.w"
;

	WRITE("%02x%02x%02x%02x",
		a0 % 0x100, (a0 >> 8) % 0x100, (a0 >> 16) % 0x100, (a0 >> 24) % 0x100);
	WRITE("%02x%02x%02x%02x",
		b0 % 0x100, (b0 >> 8) % 0x100, (b0 >> 16) % 0x100, (b0 >> 24) % 0x100);
	WRITE("%02x%02x%02x%02x",
		c0 % 0x100, (c0 >> 8) % 0x100, (c0 >> 16) % 0x100, (c0 >> 24) % 0x100);
	WRITE("%02x%02x%02x%02x",
		d0 % 0x100, (d0 >> 8) % 0x100, (d0 >> 16) % 0x100, (d0 >> 24) % 0x100);

	BinaryFiles__close(bin);
}

#line 395 "inweb/foundation-module/Chapter 6/Binary Files.w"
uint32_t BinaryFiles__rotate(uint32_t value, uint32_t shift) {
    if ((shift &= sizeof(value)*8 - 1) == 0) return value;
    return (value << shift) | (value >> (sizeof(value)*8 - shift));
}

#line 24 "inweb/foundation-module/Chapter 6/Image Dimensions.w"
int ImageFiles__get_JPEG_dimensions(FILE *JPEG_file, unsigned int *width, unsigned int *height) {
    unsigned int sig, length;
    int marker;

    if (!BinaryFiles__read_int16(JPEG_file, &sig)) return FALSE;
    if (sig != 0xFFD8) return FALSE; 

    do {
        do {
            marker = getc(JPEG_file);
            if (marker == EOF) return FALSE;
        } while (marker != 0xff); 

        do {
            marker = getc(JPEG_file);
        } while (marker == 0xff); 

        if (!BinaryFiles__read_int16(JPEG_file, &length)) return FALSE; 

        switch(marker) {
        	
            case 0xc0:
            case 0xc1: case 0xc2: case 0xc3:
            case 0xc5: case 0xc6: case 0xc7:
            case 0xc9: case 0xca: case 0xcb:
            case 0xcd: case 0xce: case 0xcf: {

 				
                if (getc(JPEG_file) == EOF) return FALSE; 

                if (!BinaryFiles__read_int16(JPEG_file, height)) return FALSE;
                if (!BinaryFiles__read_int16(JPEG_file, width)) return FALSE;

                return TRUE;
            }
            default:
                if (fseek(JPEG_file, (long) (length - 2), SEEK_CUR) != 0) return FALSE; 
        }
    }
    while (marker != EOF);

    return FALSE;
}

#line 77 "inweb/foundation-module/Chapter 6/Image Dimensions.w"
int ImageFiles__get_PNG_dimensions(FILE *PNG_file, unsigned int *width, unsigned int *height) {
    unsigned int sig1, sig2, length, type;

    
    if (!BinaryFiles__read_int32(PNG_file, &sig1)) return FALSE;
    if (!BinaryFiles__read_int32(PNG_file, &sig2)) return FALSE;
    if ((sig1 != 0x89504e47) || (sig2 != 0x0d0a1a0a)) return FALSE;

    
    if (!BinaryFiles__read_int32(PNG_file, &length)) return FALSE;
    if (!BinaryFiles__read_int32(PNG_file, &type)) return FALSE;

    
    if (type != 0x49484452) return FALSE;

    
    if (!BinaryFiles__read_int32(PNG_file, width)) return FALSE;
    if (!BinaryFiles__read_int32(PNG_file, height)) return FALSE;
    return TRUE;
}

#line 12 "inweb/foundation-module/Chapter 6/Sound Durations.w"
int SoundFiles__get_AIFF_duration(FILE *pFile, unsigned int *pDuration,
	unsigned int *pBitsPerSecond, unsigned int *pChannels, unsigned int *pSampleRate) {
    unsigned int sig;
    unsigned int chunkID;
    unsigned int chunkLength;
    unsigned int numSampleFrames;
    unsigned int sampleSize;

    if (!BinaryFiles__read_int32(pFile, &sig)) return FALSE;
    if (sig != 0x464F524D) return FALSE; 

    if (!BinaryFiles__read_int32(pFile, &sig)) return FALSE;

    if (!BinaryFiles__read_int32(pFile, &sig)) return FALSE;
    if (sig != 0x41494646) return FALSE; 

    
    while (TRUE) {
        if (!BinaryFiles__read_int32(pFile, &chunkID)) return FALSE;
        if (!BinaryFiles__read_int32(pFile, &chunkLength)) return FALSE;

        if (chunkID == 0x434F4D4D) { 
            if (chunkLength < 18) return FALSE; 

            if (!BinaryFiles__read_int16(pFile, pChannels))          return FALSE;
            if (!BinaryFiles__read_int32(pFile, &numSampleFrames))  return FALSE;
            if (!BinaryFiles__read_int16(pFile, &sampleSize))       return FALSE;
            if (!BinaryFiles__read_float80(pFile, pSampleRate))      return FALSE;

            if (*pSampleRate == 0) return FALSE; 

            
            *pDuration = (unsigned int) (((unsigned long long) numSampleFrames * 100) / *pSampleRate);
            *pBitsPerSecond = *pSampleRate * *pChannels * sampleSize;
            break;
        } else {
            
            if (fseek(pFile, (long) chunkLength, SEEK_CUR) != 0) return FALSE;
        }
    }

	return TRUE;
}

#line 59 "inweb/foundation-module/Chapter 6/Sound Durations.w"
int SoundFiles__get_OggVorbis_duration(FILE *pFile, unsigned int *pDuration,
	unsigned int *pBitsPerSecond, unsigned int *pChannels, unsigned int *pSampleRate) {
    unsigned int sig;
    unsigned int version;
    unsigned int numSegments;
    unsigned int packetType;
    unsigned int vorbisSig1;
    unsigned int vorbisSig2;
    unsigned int seekPos;
    unsigned int fileLength, bytesToRead, lastSig, index;
    unsigned long long granulePosition;
    unsigned char buffer[256];

    if (!BinaryFiles__read_int32(pFile, &sig)) return FALSE;
    if (sig != 0x4F676753) return FALSE; 

    
    if (!BinaryFiles__read_int8(pFile, &version)) return FALSE;
    if (version != 0) return FALSE;

    
    if (fseek(pFile, 21, SEEK_CUR) != 0) return FALSE;

    
    if (!BinaryFiles__read_int8(pFile, &numSegments)) return FALSE;

    
    if (fseek(pFile, (long) numSegments, SEEK_CUR) != 0) return FALSE;

    
    if (!BinaryFiles__read_int8(pFile, &packetType)) return FALSE;
    if (packetType != 1) return FALSE;

    if (!BinaryFiles__read_int32(pFile, &vorbisSig1)) return FALSE;
    if (vorbisSig1 != 0x766F7262) return FALSE;   

    if (!BinaryFiles__read_int16(pFile, &vorbisSig2)) return FALSE;
    if (vorbisSig2 != 0x6973) return FALSE;   

    
    if (!BinaryFiles__read_int32(pFile, &version)) return FALSE;
    if (version != 0) return FALSE;

    
    if (!BinaryFiles__read_int8(pFile, pChannels)) return FALSE;

    
    if (!BinaryFiles__read_int32(pFile, pSampleRate)) return FALSE;
    BinaryFiles__swap_bytes32(pSampleRate);  

    
    if (fseek(pFile, 4, SEEK_CUR) != 0) return FALSE;

    
    if (!BinaryFiles__read_int32(pFile, pBitsPerSecond)) return FALSE;
    BinaryFiles__swap_bytes32(pBitsPerSecond);  

    
    if (pBitsPerSecond == 0) return FALSE;

    
    
    if (fseek(pFile, 0, SEEK_END) != 0) return FALSE;
    fileLength = (unsigned int) ftell(pFile);
    if (fileLength < 4096) seekPos = 0;
    else seekPos = fileLength - 4096;

    lastSig = 0xFFFFFFFF;
    while (seekPos < fileLength) {
        if (fseek(pFile, (long) seekPos, SEEK_SET) != 0) return FALSE;
        bytesToRead = fileLength - seekPos;
        if (bytesToRead > 256) bytesToRead = 256;
        if (fread(buffer, 1, bytesToRead, pFile) != bytesToRead) return FALSE;

        for(index = 0; index < bytesToRead; index++) {
            if ((buffer[index] == 0x4F) &&
                (buffer[index + 1] == 0x67) &&
                (buffer[index + 2] == 0x67) &&
                (buffer[index + 3] == 0x53)) {
                lastSig = seekPos + index;
            }
        }

        
        
        seekPos += 256 - 4;
    }

    if (lastSig == 0xFFFFFFFF) return FALSE;

    if (fseek(pFile, (long) lastSig, SEEK_SET) != 0) return FALSE;
    if (!BinaryFiles__read_int32(pFile, &sig)) return FALSE;
    if (sig != 0x4F676753) return FALSE; 

    
    if (!BinaryFiles__read_int8(pFile, &version)) return FALSE;
    if (version != 0) return FALSE;

    
    if (fseek(pFile, 1, SEEK_CUR) != 0) return FALSE;

    if (!BinaryFiles__read_int64(pFile, &granulePosition)) return FALSE;
    BinaryFiles__swap_bytes64(&granulePosition);

    *pDuration = (unsigned int) ((granulePosition * 100) /
			    	(unsigned long long) *pSampleRate);

    return TRUE;
}

#line 181 "inweb/foundation-module/Chapter 6/Sound Durations.w"
int SoundFiles__get_MIDI_information(FILE *pFile, unsigned int *pType,
	unsigned int *pNumTracks) {
    unsigned int sig;
    unsigned int length;
    unsigned int pulses;
    unsigned int frames_per_second;
    unsigned int subframes_per_frame;
    unsigned int clocks_per_second;
    unsigned int start_of_chunk_data;
    unsigned int status;
    unsigned int clocks;
    unsigned int sysex_length;
    unsigned int non_midi_event_length;
    unsigned int start_of_non_midi_data;
    unsigned int non_midi_event;

    if (!BinaryFiles__read_int32(pFile, &sig)) return FALSE;

    
    if (sig == 0x52494646) {
        
        if (fseek(pFile, 8, SEEK_CUR) != 0) return FALSE;

        
        if (!BinaryFiles__read_int32(pFile, &sig)) return FALSE;
    }

    
    if (sig != 0x4D546864) return FALSE;

    
    if (!BinaryFiles__read_int32(pFile, &length)) return FALSE;

    
    if (length < 6) return FALSE;

    
    
    
    
    if (!BinaryFiles__read_int16(pFile, pType)) return FALSE;

    
    if (!BinaryFiles__read_int16(pFile, pNumTracks)) return FALSE;

    
    if (!BinaryFiles__read_int16(pFile, &pulses)) return FALSE;

    
    if (pulses >= 0x8000) {
        
        
        frames_per_second    = (256 - (pulses & 0xff));
        subframes_per_frame  = (pulses >> 8);
        clocks_per_second    = frames_per_second * subframes_per_frame;

        
        pulses = 0;
    } else {
        
        frames_per_second    = 0;
        subframes_per_frame  = 0;
        clocks_per_second    = 0;
    }

    
    if (fseek(pFile, (long) (length - 6), SEEK_CUR) != 0) return FALSE;

    
    do {
        
        if (!BinaryFiles__read_int32(pFile, &sig)) {
            if (feof(pFile)) return TRUE;
            return FALSE;
        }
        if (!BinaryFiles__read_int32(pFile, &length)) return FALSE;

        start_of_chunk_data = (unsigned int) ftell(pFile);

        if (sig == 0x4D54726B) { 
            
            do {
                
                if (!BinaryFiles__read_variable_length_integer(pFile, &clocks))
                	return FALSE;

                
                if (clocks > 0) break;

                
                if (!BinaryFiles__read_int8(pFile, &status)) return FALSE;

                
                if ((status == 0xF0) || (status == 0xF7)) {
                    
                    if (!BinaryFiles__read_variable_length_integer(pFile, &sysex_length)) return FALSE;

                    
                    if (fseek(pFile, (long) sysex_length, SEEK_CUR) != 0) return FALSE;
                } else if (status == 0xFF) { 
                    
                    if (!BinaryFiles__read_int8(pFile, &non_midi_event)) return FALSE;
                    if (!BinaryFiles__read_variable_length_integer(pFile, &non_midi_event_length))
                    	return FALSE;

                    start_of_non_midi_data = (unsigned int) ftell(pFile);

                    switch(non_midi_event) {
                        case 0x01: 
                        case 0x02: 
                        case 0x03: 
                        case 0x04: { 
                            char text[257];
                            if (!BinaryFiles__read_string(pFile, text, non_midi_event_length))
                            	return FALSE;
                            break;
                        }

                        case 0x51: 
                        case 0x58: 
                        case 0x59: 
							break;
                    }

                    
                    if (fseek(pFile,
                    	(long) (start_of_non_midi_data + non_midi_event_length), SEEK_SET) != 0)
                    	return FALSE;
                } else {
                    
                    break;
                }
            }
            while (TRUE);
        }

        
        if (fseek(pFile, (long) (start_of_chunk_data + length), SEEK_SET) != 0) return FALSE;

        
        if (feof(pFile)) return TRUE;

        
        unsigned int position_in_file = (unsigned int) ftell(pFile);
        if (position_in_file < (start_of_chunk_data + length)) return TRUE;
    }
    while (TRUE);

    return TRUE;
}

#line 78 "inweb/foundation-module/Chapter 7/Version Numbers.w"
semantic_version_number VersionNumbers__null(void) {
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wconditional-uninitialized"
	semantic_version_number V;
	for (int i=0; i<SEMVER_NUMBER_DEPTH; i++) V.version_numbers[i] = -1;
	V.prerelease_segments = NULL;
	V.build_metadata = NULL;
	return V;
#pragma clang diagnostic pop
}

#line 89 "inweb/foundation-module/Chapter 7/Version Numbers.w"
int VersionNumbers__is_null(semantic_version_number V) {
	for (int i=0, allow=TRUE; i<SEMVER_NUMBER_DEPTH; i++) {
		if (V.version_numbers[i] < -1) return TRUE; 
		if (V.version_numbers[i] == -1) allow = FALSE;
		else if (allow == FALSE) return TRUE; 
	}
	if (V.version_numbers[0] < 0) return TRUE;
	return FALSE;
}

#line 103 "inweb/foundation-module/Chapter 7/Version Numbers.w"
void VersionNumbers__to_text(OUTPUT_STREAM, semantic_version_number V) {
	if (VersionNumbers__is_null(V)) { WRITE("null"); return; }
	for (int i=0; (i<SEMVER_NUMBER_DEPTH) && (V.version_numbers[i] >= 0); i++) {
		if (i>0) WRITE(".");
		WRITE("%d", V.version_numbers[i]);
	}
	if (V.prerelease_segments) {
		int c = 0;
		text_stream *T;
		LOOP_OVER_LINKED_LIST(T, text_stream, V.prerelease_segments) {
			if (c++ == 0) WRITE("-"); else WRITE(".");
			WRITE("%S", T);
		}
	}
	if (V.build_metadata) WRITE("+%S", V.build_metadata);
}

#line 126 "inweb/foundation-module/Chapter 7/Version Numbers.w"
void VersionNumbers__writer(OUTPUT_STREAM, char *format_string, void *vE) {
	semantic_version_number *V = (semantic_version_number *) vE;
	VersionNumbers__to_text(OUT, *V);
}

#line 144 "inweb/foundation-module/Chapter 7/Version Numbers.w"
semantic_version_number VersionNumbers__from_text(text_stream *T) {
	semantic_version_number V = VersionNumbers__null();
	int component = 0, val = -1, dots_used = 0, slashes_used = 0, count = 0;
	int part = MMP_SEMVERPART;
	TEMPORARY_TEXT(prerelease)
	LOOP_THROUGH_TEXT(pos, T) {
		inchar32_t c = Str__get(pos);
		switch (part) {
			case MMP_SEMVERPART:
				if (c == '.') dots_used++;
				if (c == '/') slashes_used++;
				if ((c == '.') || (c == '/') || (c == '-') || (c == '+')) {
					if (val == -1) return VersionNumbers__null();
					if (component >= SEMVER_NUMBER_DEPTH) return VersionNumbers__null();
					V.version_numbers[component] = val;
					component++; val = -1; count = 0;
					if (c == '-') part = PRE_SEMVERPART;
					if (c == '+') part = BM_SEMVERPART;
				} else if (Characters__isdigit(c)) {
					int digit = (int) (c - '0');
					if ((val == 0) && (slashes_used == 0))
						return VersionNumbers__null();
					if (val < 0) val = digit; else val = 10*val + digit;
					count++;
				} else return VersionNumbers__null();
				break;
			case PRE_SEMVERPART:
				if (c == '.') {
					
{
#line 203 "inweb/foundation-module/Chapter 7/Version Numbers.w"
	if (Str__len(prerelease) == 0) return VersionNumbers__null();
	if (V.prerelease_segments == NULL) V.prerelease_segments = NEW_LINKED_LIST(text_stream);
	ADD_TO_LINKED_LIST(Str__duplicate(prerelease), text_stream, V.prerelease_segments);
	Str__clear(prerelease);

}
#line 172 "inweb/foundation-module/Chapter 7/Version Numbers.w"
;
				} else if (c == '+') {
					
{
#line 203 "inweb/foundation-module/Chapter 7/Version Numbers.w"
	if (Str__len(prerelease) == 0) return VersionNumbers__null();
	if (V.prerelease_segments == NULL) V.prerelease_segments = NEW_LINKED_LIST(text_stream);
	ADD_TO_LINKED_LIST(Str__duplicate(prerelease), text_stream, V.prerelease_segments);
	Str__clear(prerelease);

}
#line 174 "inweb/foundation-module/Chapter 7/Version Numbers.w"
; part = BM_SEMVERPART;
				} else {
					PUT_TO(prerelease, c);
				}
				break;
			case BM_SEMVERPART:
				if (V.build_metadata == NULL) V.build_metadata = Str__new();
				PUT_TO(V.build_metadata, c);
				break;
		}
	}
	if ((part == PRE_SEMVERPART) && (Str__len(prerelease) > 0)) 
{
#line 203 "inweb/foundation-module/Chapter 7/Version Numbers.w"
	if (Str__len(prerelease) == 0) return VersionNumbers__null();
	if (V.prerelease_segments == NULL) V.prerelease_segments = NEW_LINKED_LIST(text_stream);
	ADD_TO_LINKED_LIST(Str__duplicate(prerelease), text_stream, V.prerelease_segments);
	Str__clear(prerelease);

}
#line 185 "inweb/foundation-module/Chapter 7/Version Numbers.w"
;
	DISCARD_TEXT(prerelease)
	if ((dots_used > 0) && (slashes_used > 0)) return VersionNumbers__null();
	if (slashes_used > 0) {
		if (component > 1) return VersionNumbers__null();
		if (count != 6) return VersionNumbers__null();
		V.version_numbers[1] = 0;
		component = 2;
	}
	if (part == MMP_SEMVERPART) {
		if (val == -1) return VersionNumbers__null();
		if (component >= SEMVER_NUMBER_DEPTH) return VersionNumbers__null();
		V.version_numbers[component] = val;
	}
	return V;
}

#line 219 "inweb/foundation-module/Chapter 7/Version Numbers.w"
int VersionNumbers__le(semantic_version_number V1, semantic_version_number V2) {
	for (int i=0; i<SEMVER_NUMBER_DEPTH; i++) {
		int N1 = VersionNumbers__floor(V1.version_numbers[i]);
		int N2 = VersionNumbers__floor(V2.version_numbers[i]);
		if (N1 > N2) return FALSE;
		if (N1 < N2) return TRUE;
	}
	linked_list_item *I1 = (V1.prerelease_segments)?(LinkedLists__first(V1.prerelease_segments)):NULL;
	linked_list_item *I2 = (V2.prerelease_segments)?(LinkedLists__first(V2.prerelease_segments)):NULL;
	if ((I1 == NULL) && (I2)) return FALSE;
	if ((I1) && (I2 == NULL)) return TRUE;
	do {
		text_stream *T1 = (text_stream *) LinkedLists__content(I1);
		text_stream *T2 = (text_stream *) LinkedLists__content(I2);
		int N1 = VersionNumbers__strict_atoi(T1);
		int N2 = VersionNumbers__strict_atoi(T2);
		if ((N1 >= 0) && (N2 >= 0)) {
			if (N1 < N2) return TRUE;
			if (N1 > N2) return FALSE;
		} else {
			if (Str__ne(T1, T2)) {
				int c = Str__cmp(T1, T2);
				if (c < 0) return TRUE;
				if (c > 0) return FALSE;
			}
		}
		I1 = LinkedLists__next(I1);
		I2 = LinkedLists__next(I2);
	} while ((I1) && (I2));
	if ((I1 == NULL) && (I2)) return TRUE;
	if ((I1) && (I2 == NULL)) return FALSE;
	return TRUE;
}

#line 257 "inweb/foundation-module/Chapter 7/Version Numbers.w"
int VersionNumbers__floor(int N) {
	if (N < 0) return 0;
	return N;
}

#line 267 "inweb/foundation-module/Chapter 7/Version Numbers.w"
int VersionNumbers__strict_atoi(text_stream *T) {
	LOOP_THROUGH_TEXT(pos, T)
		if (Characters__isdigit(Str__get(pos)) == FALSE)
			return -1;
	inchar32_t c = Str__get_first_char(T);
	if ((c == '0') && (Str__len(T) > 1)) return -1;
	return Str__atoi(T, 0);
}

#line 283 "inweb/foundation-module/Chapter 7/Version Numbers.w"
int VersionNumbers__eq(semantic_version_number V1, semantic_version_number V2) {
	if ((VersionNumbers__le(V1, V2)) && (VersionNumbers__le(V2, V1)))
		return TRUE;
	return FALSE;
}

#line 289 "inweb/foundation-module/Chapter 7/Version Numbers.w"
int VersionNumbers__ne(semantic_version_number V1, semantic_version_number V2) {
	return (VersionNumbers__eq(V1, V2))?FALSE:TRUE;
}

#line 293 "inweb/foundation-module/Chapter 7/Version Numbers.w"
int VersionNumbers__gt(semantic_version_number V1, semantic_version_number V2) {
	return (VersionNumbers__le(V1, V2))?FALSE:TRUE;
}

#line 297 "inweb/foundation-module/Chapter 7/Version Numbers.w"
int VersionNumbers__ge(semantic_version_number V1, semantic_version_number V2) {
	return VersionNumbers__le(V2, V1);
}

#line 301 "inweb/foundation-module/Chapter 7/Version Numbers.w"
int VersionNumbers__lt(semantic_version_number V1, semantic_version_number V2) {
	return (VersionNumbers__ge(V1, V2))?FALSE:TRUE;
}

#line 308 "inweb/foundation-module/Chapter 7/Version Numbers.w"
int VersionNumbers__cmp(semantic_version_number V1, semantic_version_number V2) {
	if (VersionNumbers__eq(V1, V2)) return 0;
	if (VersionNumbers__gt(V1, V2)) return 1;
	return -1;
}

#line 38 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
void VersionNumberRanges__write_range(OUTPUT_STREAM, semver_range *R) {
	if (R == NULL) internal_error("no range");
	switch(R->lower.end_type) {
		case CLOSED_RANGE_END: WRITE("[%v,", &(R->lower.end_value)); break;
		case OPEN_RANGE_END: WRITE("(%v,", &(R->lower.end_value)); break;
		case INFINITE_RANGE_END: WRITE("(-infty,"); break;
		case EMPTY_RANGE_END: WRITE("empty"); break;
	}
	switch(R->upper.end_type) {
		case CLOSED_RANGE_END: WRITE("%v]", &(R->upper.end_value)); break;
		case OPEN_RANGE_END: WRITE("%v)", &(R->upper.end_value)); break;
		case INFINITE_RANGE_END: WRITE("infty)"); break;
	}
}

#line 57 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
semver_range *VersionNumberRanges__any_range(void) {
	semver_range *R = CREATE(semver_range);
	R->lower.end_type = INFINITE_RANGE_END;
	R->lower.end_value = VersionNumbers__null();
	R->upper.end_type = INFINITE_RANGE_END;
	R->upper.end_value = VersionNumbers__null();
	return R;
}

#line 66 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
int VersionNumberRanges__is_any_range(semver_range *R) {
	if (R == NULL) return TRUE;
	if ((R->lower.end_type == INFINITE_RANGE_END) && (R->upper.end_type == INFINITE_RANGE_END))
		return TRUE;
	return FALSE;
}

#line 86 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
semver_range *VersionNumberRanges__compatibility_range(semantic_version_number V) {
	semver_range *R = VersionNumberRanges__any_range();
	if (VersionNumbers__is_null(V) == FALSE) {
		R->lower.end_type = CLOSED_RANGE_END;
		R->lower.end_value = V;
		R->upper.end_type = OPEN_RANGE_END;
		semantic_version_number W = VersionNumbers__null();
		W.version_numbers[0] = V.version_numbers[0] + 1;
		W.prerelease_segments = NEW_LINKED_LIST(text_stream);
		ADD_TO_LINKED_LIST(TL_IS_2547, text_stream, W.prerelease_segments);
		R->upper.end_value = W;
	}
	return R;
}

#line 105 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
semver_range *VersionNumberRanges__at_least_range(semantic_version_number V) {
	semver_range *R = VersionNumberRanges__any_range();
	R->lower.end_type = CLOSED_RANGE_END;
	R->lower.end_value = V;
	return R;
}

#line 112 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
semver_range *VersionNumberRanges__at_most_range(semantic_version_number V) {
	semver_range *R = VersionNumberRanges__any_range();
	R->upper.end_type = CLOSED_RANGE_END;
	R->upper.end_value = V;
	return R;
}

#line 122 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
int VersionNumberRanges__version_ge_end(semantic_version_number V, range_end E) {
	switch (E.end_type) {
		case CLOSED_RANGE_END:
			if (VersionNumbers__is_null(V)) return FALSE;
			if (VersionNumbers__ge(V, E.end_value)) return TRUE;
			break;
		case OPEN_RANGE_END:
			if (VersionNumbers__is_null(V)) return FALSE;
			if (VersionNumbers__gt(V, E.end_value)) return TRUE;
			break;
		case INFINITE_RANGE_END: return TRUE;
		case EMPTY_RANGE_END: return FALSE;
	}
	return FALSE;
}

#line 138 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
int VersionNumberRanges__version_le_end(semantic_version_number V, range_end E) {
	switch (E.end_type) {
		case CLOSED_RANGE_END:
			if (VersionNumbers__is_null(V)) return FALSE;
			if (VersionNumbers__le(V, E.end_value)) return TRUE;
			break;
		case OPEN_RANGE_END:
			if (VersionNumbers__is_null(V)) return FALSE;
			if (VersionNumbers__lt(V, E.end_value)) return TRUE;
			break;
		case INFINITE_RANGE_END: return TRUE;
		case EMPTY_RANGE_END: return FALSE;
	}
	return FALSE;
}

#line 157 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
int VersionNumberRanges__in_range(semantic_version_number V, semver_range *R) {
	if (R == NULL) return TRUE;
	if ((VersionNumberRanges__version_ge_end(V, R->lower)) &&
		(VersionNumberRanges__version_le_end(V, R->upper))) return TRUE;
	return FALSE;
}

#line 177 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
int VersionNumberRanges__stricter(range_end E1, range_end E2, int lower) {
	if ((E1.end_type == EMPTY_RANGE_END) && (E2.end_type == EMPTY_RANGE_END)) return 0;
	if (E1.end_type == EMPTY_RANGE_END) return 1;
	if (E2.end_type == EMPTY_RANGE_END) return -1;
	if ((E1.end_type == INFINITE_RANGE_END) && (E2.end_type == INFINITE_RANGE_END)) return 0;
	if (E1.end_type == INFINITE_RANGE_END) return -1;
	if (E2.end_type == INFINITE_RANGE_END) return 1;
	int c = VersionNumbers__cmp(E1.end_value, E2.end_value);
	if (c != 0) {
		if (lower) return c; else return -c;
	}
	if (E1.end_type == E2.end_type) return 0;
	if (E1.end_type == CLOSED_RANGE_END) return -1;
	return 1;
}

#line 201 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
int VersionNumberRanges__intersect_range(semver_range *R1, semver_range *R2) {
	int lc = VersionNumberRanges__stricter(R1->lower, R2->lower, TRUE);
	int uc = VersionNumberRanges__stricter(R1->upper, R2->upper, FALSE);
	if ((lc >= 0) && (uc >= 0)) return FALSE;
	if (lc < 0) R1->lower = R2->lower;
	if (uc < 0) R1->upper = R2->upper;
	if (R1->lower.end_type == EMPTY_RANGE_END) R1->upper.end_type = EMPTY_RANGE_END;
	else if (R1->upper.end_type == EMPTY_RANGE_END) R1->lower.end_type = EMPTY_RANGE_END;
	else if ((R1->lower.end_type != INFINITE_RANGE_END) && (R1->upper.end_type != INFINITE_RANGE_END)) {
		int c = VersionNumbers__cmp(R1->lower.end_value, R1->upper.end_value);
		if ((c > 0) ||
			((c == 0) && ((R1->lower.end_type == OPEN_RANGE_END) ||
				(R1->upper.end_type == OPEN_RANGE_END)))) {
			R1->lower.end_type = EMPTY_RANGE_END; R1->upper.end_type = EMPTY_RANGE_END;
		}
	}
	return TRUE;
}

#line 15 "inweb/foundation-module/Chapter 7/Licence Data.w"
dictionary *SPDX_licence_identifiers = NULL;

#line 17 "inweb/foundation-module/Chapter 7/Licence Data.w"
void LicenceData__new_licence(text_stream *id, text_stream *name, int deprecated) {
	open_source_licence *L = CREATE(open_source_licence);
	L->SPDX_id = Str__duplicate(id);
	L->name = Str__duplicate(name);
	L->deprecated = deprecated;
	if (SPDX_licence_identifiers == NULL)
		SPDX_licence_identifiers = Dictionaries__new(256, FALSE);
	Dictionaries__create(SPDX_licence_identifiers, L->SPDX_id);
	Dictionaries__write_value(SPDX_licence_identifiers, L->SPDX_id, L);
}

#line 28 "inweb/foundation-module/Chapter 7/Licence Data.w"
open_source_licence *LicenceData__from_SPDX_id(text_stream *id) {
	if (SPDX_licence_identifiers == NULL) return NULL;
	if (Dictionaries__find(SPDX_licence_identifiers, id) == NULL) return NULL;
	return Dictionaries__read_value(SPDX_licence_identifiers, id);
}

#line 11 "inweb/foundation-module/Chapter 7/SPDX Licences.w"
void SPDXLicences__create(void) {
	LicenceData__new_licence(TL_IS_2548,
		TL_IS_2549, FALSE);
	LicenceData__new_licence(TL_IS_2550,
		TL_IS_2551, FALSE);
	LicenceData__new_licence(TL_IS_2552,
		TL_IS_2553, FALSE);
	LicenceData__new_licence(TL_IS_2554,
		TL_IS_2555, FALSE);
	LicenceData__new_licence(TL_IS_2556,
		TL_IS_2557, FALSE);
	LicenceData__new_licence(TL_IS_2558,
		TL_IS_2559, FALSE);
	LicenceData__new_licence(TL_IS_2560,
		TL_IS_2561, FALSE);
	LicenceData__new_licence(TL_IS_2562,
		TL_IS_2563, FALSE);
	LicenceData__new_licence(TL_IS_2564,
		TL_IS_2565, FALSE);
	LicenceData__new_licence(TL_IS_2566,
		TL_IS_2567, FALSE);
	LicenceData__new_licence(TL_IS_2568,
		TL_IS_2569, FALSE);
	LicenceData__new_licence(TL_IS_2570,
		TL_IS_2571, FALSE);
	LicenceData__new_licence(TL_IS_2572,
		TL_IS_2573, FALSE);
	LicenceData__new_licence(TL_IS_2574,
		TL_IS_2575, FALSE);
	LicenceData__new_licence(TL_IS_2576,
		TL_IS_2577, FALSE);
	LicenceData__new_licence(TL_IS_2578,
		TL_IS_2579, TRUE);
	LicenceData__new_licence(TL_IS_2580,
		TL_IS_2581, FALSE);
	LicenceData__new_licence(TL_IS_2582,
		TL_IS_2583, FALSE);
	LicenceData__new_licence(TL_IS_2584,
		TL_IS_2585, TRUE);
	LicenceData__new_licence(TL_IS_2586,
		TL_IS_2587, FALSE);
	LicenceData__new_licence(TL_IS_2588,
		TL_IS_2589, FALSE);
	LicenceData__new_licence(TL_IS_2590,
		TL_IS_2591, FALSE);
	LicenceData__new_licence(TL_IS_2592,
		TL_IS_2593, FALSE);
	LicenceData__new_licence(TL_IS_2594,
		TL_IS_2595, FALSE);
	LicenceData__new_licence(TL_IS_2596,
		TL_IS_2597, FALSE);
	LicenceData__new_licence(TL_IS_2598,
		TL_IS_2599, FALSE);
	LicenceData__new_licence(TL_IS_2600,
		TL_IS_2601, FALSE);
	LicenceData__new_licence(TL_IS_2602,
		TL_IS_2603, FALSE);
	LicenceData__new_licence(TL_IS_2604,
		TL_IS_2605, FALSE);
	LicenceData__new_licence(TL_IS_2606,
		TL_IS_2607, FALSE);
	LicenceData__new_licence(TL_IS_2608,
		TL_IS_2609, FALSE);
	LicenceData__new_licence(TL_IS_2610,
		TL_IS_2611, FALSE);
	LicenceData__new_licence(TL_IS_2612,
		TL_IS_2613, FALSE);
	LicenceData__new_licence(TL_IS_2614,
		TL_IS_2615, FALSE);
	LicenceData__new_licence(TL_IS_2616,
		TL_IS_2617, FALSE);
	LicenceData__new_licence(TL_IS_2618,
		TL_IS_2619, FALSE);
	LicenceData__new_licence(TL_IS_2620,
		TL_IS_2621, FALSE);
	LicenceData__new_licence(TL_IS_2622,
		TL_IS_2623, FALSE);
	LicenceData__new_licence(TL_IS_2624,
		TL_IS_2625, FALSE);
	LicenceData__new_licence(TL_IS_2626,
		TL_IS_2627, FALSE);
	LicenceData__new_licence(TL_IS_2628,
		TL_IS_2629, FALSE);
	LicenceData__new_licence(TL_IS_2630,
		TL_IS_2631, FALSE);
	LicenceData__new_licence(TL_IS_2632,
		TL_IS_2633, FALSE);
	LicenceData__new_licence(TL_IS_2634,
		TL_IS_2635, FALSE);
	LicenceData__new_licence(TL_IS_2636,
		TL_IS_2637, FALSE);
	LicenceData__new_licence(TL_IS_2638,
		TL_IS_2639, FALSE);
	LicenceData__new_licence(TL_IS_2640,
		TL_IS_2641, FALSE);
	LicenceData__new_licence(TL_IS_2642,
		TL_IS_2643, FALSE);
	LicenceData__new_licence(TL_IS_2644,
		TL_IS_2645, FALSE);
	LicenceData__new_licence(TL_IS_2646,
		TL_IS_2647, FALSE);
	LicenceData__new_licence(TL_IS_2648,
		TL_IS_2649, FALSE);
	LicenceData__new_licence(TL_IS_2650,
		TL_IS_2651, FALSE);
	LicenceData__new_licence(TL_IS_2652,
		TL_IS_2653, FALSE);
	LicenceData__new_licence(TL_IS_2654,
		TL_IS_2655, FALSE);
	LicenceData__new_licence(TL_IS_2656,
		TL_IS_2657, FALSE);
	LicenceData__new_licence(TL_IS_2658,
		TL_IS_2659, FALSE);
	LicenceData__new_licence(TL_IS_2660,
		TL_IS_2661, FALSE);
	LicenceData__new_licence(TL_IS_2662,
		TL_IS_2663, FALSE);
	LicenceData__new_licence(TL_IS_2664,
		TL_IS_2665, FALSE);
	LicenceData__new_licence(TL_IS_2666,
		TL_IS_2667, FALSE);
	LicenceData__new_licence(TL_IS_2668,
		TL_IS_2669, FALSE);
	LicenceData__new_licence(TL_IS_2670,
		TL_IS_2671, FALSE);
	LicenceData__new_licence(TL_IS_2672,
		TL_IS_2673, FALSE);
	LicenceData__new_licence(TL_IS_2674,
		TL_IS_2675, FALSE);
	LicenceData__new_licence(TL_IS_2676,
		TL_IS_2677, FALSE);
	LicenceData__new_licence(TL_IS_2678,
		TL_IS_2679, TRUE);
	LicenceData__new_licence(TL_IS_2680,
		TL_IS_2681, TRUE);
	LicenceData__new_licence(TL_IS_2682,
		TL_IS_2683, FALSE);
	LicenceData__new_licence(TL_IS_2684,
		TL_IS_2685, FALSE);
	LicenceData__new_licence(TL_IS_2686,
		TL_IS_2687, FALSE);
	LicenceData__new_licence(TL_IS_2688,
		TL_IS_2689, FALSE);
	LicenceData__new_licence(TL_IS_2690,
		TL_IS_2691, FALSE);
	LicenceData__new_licence(TL_IS_2692,
		TL_IS_2693, FALSE);
	LicenceData__new_licence(TL_IS_2694,
		TL_IS_2695, FALSE);
	LicenceData__new_licence(TL_IS_2696,
		TL_IS_2697, FALSE);
	LicenceData__new_licence(TL_IS_2698,
		TL_IS_2699, FALSE);
	LicenceData__new_licence(TL_IS_2700,
		TL_IS_2701, FALSE);
	LicenceData__new_licence(TL_IS_2702,
		TL_IS_2703, FALSE);
	LicenceData__new_licence(TL_IS_2704,
		TL_IS_2705, FALSE);
	LicenceData__new_licence(TL_IS_2706,
		TL_IS_2707, FALSE);
	LicenceData__new_licence(TL_IS_2708,
		TL_IS_2709, FALSE);
	LicenceData__new_licence(TL_IS_2710,
		TL_IS_2711, FALSE);
	LicenceData__new_licence(TL_IS_2712,
		TL_IS_2713, FALSE);
	LicenceData__new_licence(TL_IS_2714,
		TL_IS_2715, FALSE);
	LicenceData__new_licence(TL_IS_2716,
		TL_IS_2717, FALSE);
	LicenceData__new_licence(TL_IS_2718,
		TL_IS_2719, FALSE);
	LicenceData__new_licence(TL_IS_2720,
		TL_IS_2721, FALSE);
	LicenceData__new_licence(TL_IS_2722,
		TL_IS_2723, FALSE);
	LicenceData__new_licence(TL_IS_2724,
		TL_IS_2725, FALSE);
	LicenceData__new_licence(TL_IS_2726,
		TL_IS_2727, FALSE);
	LicenceData__new_licence(TL_IS_2728,
		TL_IS_2729, FALSE);
	LicenceData__new_licence(TL_IS_2730,
		TL_IS_2731, FALSE);
	LicenceData__new_licence(TL_IS_2732,
		TL_IS_2733, FALSE);
	LicenceData__new_licence(TL_IS_2734,
		TL_IS_2735, FALSE);
	LicenceData__new_licence(TL_IS_2736,
		TL_IS_2737, FALSE);
	LicenceData__new_licence(TL_IS_2738,
		TL_IS_2739, FALSE);
	LicenceData__new_licence(TL_IS_2740,
		TL_IS_2741, FALSE);
	LicenceData__new_licence(TL_IS_2742,
		TL_IS_2743, FALSE);
	LicenceData__new_licence(TL_IS_2744,
		TL_IS_2745, TRUE);
	LicenceData__new_licence(TL_IS_2746,
		TL_IS_2747, FALSE);
	LicenceData__new_licence(TL_IS_2748,
		TL_IS_2749, FALSE);
	LicenceData__new_licence(TL_IS_2750,
		TL_IS_2751, FALSE);
	LicenceData__new_licence(TL_IS_2752,
		TL_IS_2753, FALSE);
	LicenceData__new_licence(TL_IS_2754,
		TL_IS_2755, FALSE);
	LicenceData__new_licence(TL_IS_2756,
		TL_IS_2757, FALSE);
	LicenceData__new_licence(TL_IS_2758,
		TL_IS_2759, FALSE);
	LicenceData__new_licence(TL_IS_2760,
		TL_IS_2761, FALSE);
	LicenceData__new_licence(TL_IS_2762,
		TL_IS_2763, FALSE);
	LicenceData__new_licence(TL_IS_2764,
		TL_IS_2765, FALSE);
	LicenceData__new_licence(TL_IS_2766,
		TL_IS_2767, FALSE);
	LicenceData__new_licence(TL_IS_2768,
		TL_IS_2769, FALSE);
	LicenceData__new_licence(TL_IS_2770,
		TL_IS_2771, FALSE);
	LicenceData__new_licence(TL_IS_2772,
		TL_IS_2773, FALSE);
	LicenceData__new_licence(TL_IS_2774,
		TL_IS_2775, FALSE);
	LicenceData__new_licence(TL_IS_2776,
		TL_IS_2777, FALSE);
	LicenceData__new_licence(TL_IS_2778,
		TL_IS_2779, FALSE);
	LicenceData__new_licence(TL_IS_2780,
		TL_IS_2781, FALSE);
	LicenceData__new_licence(TL_IS_2782,
		TL_IS_2783, FALSE);
	LicenceData__new_licence(TL_IS_2784,
		TL_IS_2785, FALSE);
	LicenceData__new_licence(TL_IS_2786,
		TL_IS_2787, FALSE);
	LicenceData__new_licence(TL_IS_2788,
		TL_IS_2789, FALSE);
	LicenceData__new_licence(TL_IS_2790,
		TL_IS_2791, FALSE);
	LicenceData__new_licence(TL_IS_2792,
		TL_IS_2793, FALSE);
	LicenceData__new_licence(TL_IS_2794,
		TL_IS_2795, FALSE);
	LicenceData__new_licence(TL_IS_2796,
		TL_IS_2797, FALSE);
	LicenceData__new_licence(TL_IS_2798,
		TL_IS_2799, FALSE);
	LicenceData__new_licence(TL_IS_2800,
		TL_IS_2801, FALSE);
	LicenceData__new_licence(TL_IS_2802,
		TL_IS_2803, FALSE);
	LicenceData__new_licence(TL_IS_2804,
		TL_IS_2805, FALSE);
	LicenceData__new_licence(TL_IS_2806,
		TL_IS_2807, FALSE);
	LicenceData__new_licence(TL_IS_2808,
		TL_IS_2809, FALSE);
	LicenceData__new_licence(TL_IS_2810,
		TL_IS_2811, FALSE);
	LicenceData__new_licence(TL_IS_2812,
		TL_IS_2813, FALSE);
	LicenceData__new_licence(TL_IS_2814,
		TL_IS_2815, FALSE);
	LicenceData__new_licence(TL_IS_2816,
		TL_IS_2817, FALSE);
	LicenceData__new_licence(TL_IS_2818,
		TL_IS_2819, FALSE);
	LicenceData__new_licence(TL_IS_2820,
		TL_IS_2821, FALSE);
	LicenceData__new_licence(TL_IS_2822,
		TL_IS_2823, FALSE);
	LicenceData__new_licence(TL_IS_2824,
		TL_IS_2825, FALSE);
	LicenceData__new_licence(TL_IS_2826,
		TL_IS_2827, FALSE);
	LicenceData__new_licence(TL_IS_2828,
		TL_IS_2829, FALSE);
	LicenceData__new_licence(TL_IS_2830,
		TL_IS_2831, FALSE);
	LicenceData__new_licence(TL_IS_2832,
		TL_IS_2833, FALSE);
	LicenceData__new_licence(TL_IS_2834,
		TL_IS_2835, FALSE);
	LicenceData__new_licence(TL_IS_2836,
		TL_IS_2837, FALSE);
	LicenceData__new_licence(TL_IS_2838,
		TL_IS_2839, FALSE);
	LicenceData__new_licence(TL_IS_2840,
		TL_IS_2841, FALSE);
	LicenceData__new_licence(TL_IS_2842,
		TL_IS_2843, FALSE);
	LicenceData__new_licence(TL_IS_2844,
		TL_IS_2845, FALSE);
	LicenceData__new_licence(TL_IS_2846,
		TL_IS_2847, FALSE);
	LicenceData__new_licence(TL_IS_2848,
		TL_IS_2849, FALSE);
	LicenceData__new_licence(TL_IS_2850,
		TL_IS_2851, FALSE);
	LicenceData__new_licence(TL_IS_2852,
		TL_IS_2853, FALSE);
	LicenceData__new_licence(TL_IS_2854,
		TL_IS_2855, FALSE);
	LicenceData__new_licence(TL_IS_2856,
		TL_IS_2857, FALSE);
	LicenceData__new_licence(TL_IS_2858,
		TL_IS_2859, FALSE);
	LicenceData__new_licence(TL_IS_2860,
		TL_IS_2861, FALSE);
	LicenceData__new_licence(TL_IS_2862,
		TL_IS_2863, FALSE);
	LicenceData__new_licence(TL_IS_2864,
		TL_IS_2865, FALSE);
	LicenceData__new_licence(TL_IS_2866,
		TL_IS_2867, FALSE);
	LicenceData__new_licence(TL_IS_2868,
		TL_IS_2869, FALSE);
	LicenceData__new_licence(TL_IS_2870,
		TL_IS_2871, FALSE);
	LicenceData__new_licence(TL_IS_2872,
		TL_IS_2873, FALSE);
	LicenceData__new_licence(TL_IS_2874,
		TL_IS_2875, FALSE);
	LicenceData__new_licence(TL_IS_2876,
		TL_IS_2877, FALSE);
	LicenceData__new_licence(TL_IS_2878,
		TL_IS_2879, FALSE);
	LicenceData__new_licence(TL_IS_2880,
		TL_IS_2881, FALSE);
	LicenceData__new_licence(TL_IS_2882,
		TL_IS_2883, FALSE);
	LicenceData__new_licence(TL_IS_2884,
		TL_IS_2885, FALSE);
	LicenceData__new_licence(TL_IS_2886,
		TL_IS_2887, FALSE);
	LicenceData__new_licence(TL_IS_2888,
		TL_IS_2889, FALSE);
	LicenceData__new_licence(TL_IS_2890,
		TL_IS_2891, FALSE);
	LicenceData__new_licence(TL_IS_2892,
		TL_IS_2893, FALSE);
	LicenceData__new_licence(TL_IS_2894,
		TL_IS_2895, FALSE);
	LicenceData__new_licence(TL_IS_2896,
		TL_IS_2897, FALSE);
	LicenceData__new_licence(TL_IS_2898,
		TL_IS_2899, FALSE);
	LicenceData__new_licence(TL_IS_2900,
		TL_IS_2901, FALSE);
	LicenceData__new_licence(TL_IS_2902,
		TL_IS_2903, FALSE);
	LicenceData__new_licence(TL_IS_2904,
		TL_IS_2905, FALSE);
	LicenceData__new_licence(TL_IS_2906,
		TL_IS_2907, FALSE);
	LicenceData__new_licence(TL_IS_2908,
		TL_IS_2909, FALSE);
	LicenceData__new_licence(TL_IS_2910,
		TL_IS_2911, FALSE);
	LicenceData__new_licence(TL_IS_2912,
		TL_IS_2913, FALSE);
	LicenceData__new_licence(TL_IS_2914,
		TL_IS_2915, FALSE);
	LicenceData__new_licence(TL_IS_2916,
		TL_IS_2917, FALSE);
	LicenceData__new_licence(TL_IS_2918,
		TL_IS_2919, FALSE);
	LicenceData__new_licence(TL_IS_2920,
		TL_IS_2921, FALSE);
	LicenceData__new_licence(TL_IS_2922,
		TL_IS_2923, FALSE);
	LicenceData__new_licence(TL_IS_2924,
		TL_IS_2925, FALSE);
	LicenceData__new_licence(TL_IS_2926,
		TL_IS_2927, FALSE);
	LicenceData__new_licence(TL_IS_2928,
		TL_IS_2929, FALSE);
	LicenceData__new_licence(TL_IS_2930,
		TL_IS_2931, FALSE);
	LicenceData__new_licence(TL_IS_2932,
		TL_IS_2933, FALSE);
	LicenceData__new_licence(TL_IS_2934,
		TL_IS_2935, FALSE);
	LicenceData__new_licence(TL_IS_2936,
		TL_IS_2937, FALSE);
	LicenceData__new_licence(TL_IS_2938,
		TL_IS_2939, FALSE);
	LicenceData__new_licence(TL_IS_2940,
		TL_IS_2941, FALSE);
	LicenceData__new_licence(TL_IS_2942,
		TL_IS_2943, FALSE);
	LicenceData__new_licence(TL_IS_2944,
		TL_IS_2945, FALSE);
	LicenceData__new_licence(TL_IS_2946,
		TL_IS_2947, FALSE);
	LicenceData__new_licence(TL_IS_2948,
		TL_IS_2949, FALSE);
	LicenceData__new_licence(TL_IS_2950,
		TL_IS_2951, FALSE);
	LicenceData__new_licence(TL_IS_2952,
		TL_IS_2953, FALSE);
	LicenceData__new_licence(TL_IS_2954,
		TL_IS_2955, FALSE);
	LicenceData__new_licence(TL_IS_2956,
		TL_IS_2957, FALSE);
	LicenceData__new_licence(TL_IS_2958,
		TL_IS_2959, FALSE);
	LicenceData__new_licence(TL_IS_2960,
		TL_IS_2961, FALSE);
	LicenceData__new_licence(TL_IS_2962,
		TL_IS_2963, FALSE);
	LicenceData__new_licence(TL_IS_2964,
		TL_IS_2965, FALSE);
	LicenceData__new_licence(TL_IS_2966,
		TL_IS_2967, FALSE);
	LicenceData__new_licence(TL_IS_2968,
		TL_IS_2969, FALSE);
	LicenceData__new_licence(TL_IS_2970,
		TL_IS_2971, FALSE);
	LicenceData__new_licence(TL_IS_2972,
		TL_IS_2973, FALSE);
	LicenceData__new_licence(TL_IS_2974,
		TL_IS_2975, FALSE);
	LicenceData__new_licence(TL_IS_2976,
		TL_IS_2977, FALSE);
	LicenceData__new_licence(TL_IS_2978,
		TL_IS_2979, FALSE);
	LicenceData__new_licence(TL_IS_2980,
		TL_IS_2981, TRUE);
	LicenceData__new_licence(TL_IS_2982,
		TL_IS_2983, FALSE);
	LicenceData__new_licence(TL_IS_2984,
		TL_IS_2985, FALSE);
	LicenceData__new_licence(TL_IS_2986,
		TL_IS_2987, FALSE);
	LicenceData__new_licence(TL_IS_2988,
		TL_IS_2989, FALSE);
	LicenceData__new_licence(TL_IS_2990,
		TL_IS_2991, FALSE);
	LicenceData__new_licence(TL_IS_2992,
		TL_IS_2993, FALSE);
	LicenceData__new_licence(TL_IS_2994,
		TL_IS_2995, FALSE);
	LicenceData__new_licence(TL_IS_2996,
		TL_IS_2997, FALSE);
	LicenceData__new_licence(TL_IS_2998,
		TL_IS_2999, FALSE);
	LicenceData__new_licence(TL_IS_3000,
		TL_IS_3001, FALSE);
	LicenceData__new_licence(TL_IS_3002,
		TL_IS_3003, FALSE);
	LicenceData__new_licence(TL_IS_3004,
		TL_IS_3005, FALSE);
	LicenceData__new_licence(TL_IS_3006,
		TL_IS_3007, FALSE);
	LicenceData__new_licence(TL_IS_3008,
		TL_IS_3009, FALSE);
	LicenceData__new_licence(TL_IS_3010,
		TL_IS_3011, FALSE);
	LicenceData__new_licence(TL_IS_3012,
		TL_IS_3013, FALSE);
	LicenceData__new_licence(TL_IS_3014,
		TL_IS_3015, FALSE);
	LicenceData__new_licence(TL_IS_3016,
		TL_IS_3017, FALSE);
	LicenceData__new_licence(TL_IS_3018,
		TL_IS_3019, FALSE);
	LicenceData__new_licence(TL_IS_3020,
		TL_IS_3021, FALSE);
	LicenceData__new_licence(TL_IS_3022,
		TL_IS_3023, FALSE);
	LicenceData__new_licence(TL_IS_3024,
		TL_IS_3025, FALSE);
	LicenceData__new_licence(TL_IS_3026,
		TL_IS_3027, FALSE);
	LicenceData__new_licence(TL_IS_3028,
		TL_IS_3029, FALSE);
	LicenceData__new_licence(TL_IS_3030,
		TL_IS_3031, FALSE);
	LicenceData__new_licence(TL_IS_3032,
		TL_IS_3033, FALSE);
	LicenceData__new_licence(TL_IS_3034,
		TL_IS_3035, FALSE);
	LicenceData__new_licence(TL_IS_3036,
		TL_IS_3037, FALSE);
	LicenceData__new_licence(TL_IS_3038,
		TL_IS_3039, FALSE);
	LicenceData__new_licence(TL_IS_3040,
		TL_IS_3041, FALSE);
	LicenceData__new_licence(TL_IS_3042,
		TL_IS_3043, FALSE);
	LicenceData__new_licence(TL_IS_3044,
		TL_IS_3045, FALSE);
	LicenceData__new_licence(TL_IS_3046,
		TL_IS_3047, TRUE);
	LicenceData__new_licence(TL_IS_3048,
		TL_IS_3049, FALSE);
	LicenceData__new_licence(TL_IS_3050,
		TL_IS_3051, FALSE);
	LicenceData__new_licence(TL_IS_3052,
		TL_IS_3053, FALSE);
	LicenceData__new_licence(TL_IS_3054,
		TL_IS_3055, FALSE);
	LicenceData__new_licence(TL_IS_3056,
		TL_IS_3057, FALSE);
	LicenceData__new_licence(TL_IS_3058,
		TL_IS_3059, FALSE);
	LicenceData__new_licence(TL_IS_3060,
		TL_IS_3061, TRUE);
	LicenceData__new_licence(TL_IS_3062,
		TL_IS_3063, FALSE);
	LicenceData__new_licence(TL_IS_3064,
		TL_IS_3065, FALSE);
	LicenceData__new_licence(TL_IS_3066,
		TL_IS_3067, FALSE);
	LicenceData__new_licence(TL_IS_3068,
		TL_IS_3069, FALSE);
	LicenceData__new_licence(TL_IS_3070,
		TL_IS_3071, FALSE);
	LicenceData__new_licence(TL_IS_3072,
		TL_IS_3073, FALSE);
	LicenceData__new_licence(TL_IS_3074,
		TL_IS_3075, TRUE);
	LicenceData__new_licence(TL_IS_3076,
		TL_IS_3077, FALSE);
	LicenceData__new_licence(TL_IS_3078,
		TL_IS_3079, FALSE);
	LicenceData__new_licence(TL_IS_3080,
		TL_IS_3081, FALSE);
	LicenceData__new_licence(TL_IS_3082,
		TL_IS_3083, FALSE);
	LicenceData__new_licence(TL_IS_3084,
		TL_IS_3085, FALSE);
	LicenceData__new_licence(TL_IS_3086,
		TL_IS_3087, FALSE);
	LicenceData__new_licence(TL_IS_3088,
		TL_IS_3089, FALSE);
	LicenceData__new_licence(TL_IS_3090,
		TL_IS_3091, FALSE);
	LicenceData__new_licence(TL_IS_3092,
		TL_IS_3093, FALSE);
	LicenceData__new_licence(TL_IS_3094,
		TL_IS_3095, FALSE);
	LicenceData__new_licence(TL_IS_3096,
		TL_IS_3097, FALSE);
	LicenceData__new_licence(TL_IS_3098,
		TL_IS_3099, FALSE);
	LicenceData__new_licence(TL_IS_3100,
		TL_IS_3101, TRUE);
	LicenceData__new_licence(TL_IS_3102,
		TL_IS_3103, TRUE);
	LicenceData__new_licence(TL_IS_3104,
		TL_IS_3105, FALSE);
	LicenceData__new_licence(TL_IS_3106,
		TL_IS_3107, FALSE);
	LicenceData__new_licence(TL_IS_3108,
		TL_IS_3109, TRUE);
	LicenceData__new_licence(TL_IS_3110,
		TL_IS_3111, TRUE);
	LicenceData__new_licence(TL_IS_3112,
		TL_IS_3113, FALSE);
	LicenceData__new_licence(TL_IS_3114,
		TL_IS_3115, FALSE);
	LicenceData__new_licence(TL_IS_3116,
		TL_IS_3117, TRUE);
	LicenceData__new_licence(TL_IS_3118,
		TL_IS_3119, TRUE);
	LicenceData__new_licence(TL_IS_3120,
		TL_IS_3121, TRUE);
	LicenceData__new_licence(TL_IS_3122,
		TL_IS_3123, TRUE);
	LicenceData__new_licence(TL_IS_3124,
		TL_IS_3125, TRUE);
	LicenceData__new_licence(TL_IS_3126,
		TL_IS_3127, TRUE);
	LicenceData__new_licence(TL_IS_3128,
		TL_IS_3129, TRUE);
	LicenceData__new_licence(TL_IS_3130,
		TL_IS_3131, FALSE);
	LicenceData__new_licence(TL_IS_3132,
		TL_IS_3133, FALSE);
	LicenceData__new_licence(TL_IS_3134,
		TL_IS_3135, TRUE);
	LicenceData__new_licence(TL_IS_3136,
		TL_IS_3137, TRUE);
	LicenceData__new_licence(TL_IS_3138,
		TL_IS_3139, FALSE);
	LicenceData__new_licence(TL_IS_3140,
		TL_IS_3141, FALSE);
	LicenceData__new_licence(TL_IS_3142,
		TL_IS_3143, FALSE);
	LicenceData__new_licence(TL_IS_3144,
		TL_IS_3145, FALSE);
	LicenceData__new_licence(TL_IS_3146,
		TL_IS_3147, FALSE);
	LicenceData__new_licence(TL_IS_3148,
		TL_IS_3149, FALSE);
	LicenceData__new_licence(TL_IS_3150,
		TL_IS_3151, FALSE);
	LicenceData__new_licence(TL_IS_3152,
		TL_IS_3153, FALSE);
	LicenceData__new_licence(TL_IS_3154,
		TL_IS_3155, FALSE);
	LicenceData__new_licence(TL_IS_3156,
		TL_IS_3157, FALSE);
	LicenceData__new_licence(TL_IS_3158,
		TL_IS_3159, FALSE);
	LicenceData__new_licence(TL_IS_3160,
		TL_IS_3161, FALSE);
	LicenceData__new_licence(TL_IS_3162,
		TL_IS_3163, FALSE);
	LicenceData__new_licence(TL_IS_3164,
		TL_IS_3165, FALSE);
	LicenceData__new_licence(TL_IS_3166,
		TL_IS_3167, FALSE);
	LicenceData__new_licence(TL_IS_3168,
		TL_IS_3169, FALSE);
	LicenceData__new_licence(TL_IS_3170,
		TL_IS_3171, FALSE);
	LicenceData__new_licence(TL_IS_3172,
		TL_IS_3173, FALSE);
	LicenceData__new_licence(TL_IS_3174,
		TL_IS_3175, FALSE);
	LicenceData__new_licence(TL_IS_3176,
		TL_IS_3177, FALSE);
	LicenceData__new_licence(TL_IS_3178,
		TL_IS_3179, FALSE);
	LicenceData__new_licence(TL_IS_3180,
		TL_IS_3181, FALSE);
	LicenceData__new_licence(TL_IS_3182,
		TL_IS_3183, FALSE);
	LicenceData__new_licence(TL_IS_3184,
		TL_IS_3185, FALSE);
	LicenceData__new_licence(TL_IS_3186,
		TL_IS_3187, FALSE);
	LicenceData__new_licence(TL_IS_3188,
		TL_IS_3189, FALSE);
	LicenceData__new_licence(TL_IS_3190,
		TL_IS_3191, FALSE);
	LicenceData__new_licence(TL_IS_3192,
		TL_IS_3193, FALSE);
	LicenceData__new_licence(TL_IS_3194,
		TL_IS_3195, FALSE);
	LicenceData__new_licence(TL_IS_3196,
		TL_IS_3197, FALSE);
	LicenceData__new_licence(TL_IS_3198,
		TL_IS_3199, FALSE);
	LicenceData__new_licence(TL_IS_3200,
		TL_IS_3201, FALSE);
	LicenceData__new_licence(TL_IS_3202,
		TL_IS_3203, FALSE);
	LicenceData__new_licence(TL_IS_3204,
		TL_IS_3205, FALSE);
	LicenceData__new_licence(TL_IS_3206,
		TL_IS_3207, FALSE);
	LicenceData__new_licence(TL_IS_3208,
		TL_IS_3209, FALSE);
	LicenceData__new_licence(TL_IS_3210,
		TL_IS_3211, FALSE);
	LicenceData__new_licence(TL_IS_3212,
		TL_IS_3213, FALSE);
	LicenceData__new_licence(TL_IS_3214,
		TL_IS_3215, FALSE);
	LicenceData__new_licence(TL_IS_3216,
		TL_IS_3217, FALSE);
	LicenceData__new_licence(TL_IS_3218,
		TL_IS_3219, FALSE);
	LicenceData__new_licence(TL_IS_3220,
		TL_IS_3221, FALSE);
	LicenceData__new_licence(TL_IS_3222,
		TL_IS_3223, FALSE);
	LicenceData__new_licence(TL_IS_3224,
		TL_IS_3225, FALSE);
	LicenceData__new_licence(TL_IS_3226,
		TL_IS_3227, FALSE);
	LicenceData__new_licence(TL_IS_3228,
		TL_IS_3229, FALSE);
	LicenceData__new_licence(TL_IS_3230,
		TL_IS_3231, FALSE);
	LicenceData__new_licence(TL_IS_3232,
		TL_IS_3233, FALSE);
	LicenceData__new_licence(TL_IS_3234,
		TL_IS_3235, FALSE);
	LicenceData__new_licence(TL_IS_3236,
		TL_IS_3237, FALSE);
	LicenceData__new_licence(TL_IS_3238,
		TL_IS_3239, FALSE);
	LicenceData__new_licence(TL_IS_3240,
		TL_IS_3241, FALSE);
	LicenceData__new_licence(TL_IS_3242,
		TL_IS_3243, FALSE);
	LicenceData__new_licence(TL_IS_3244,
		TL_IS_3245, FALSE);
	LicenceData__new_licence(TL_IS_3246,
		TL_IS_3247, FALSE);
	LicenceData__new_licence(TL_IS_3248,
		TL_IS_3249, FALSE);
	LicenceData__new_licence(TL_IS_3250,
		TL_IS_3251, FALSE);
	LicenceData__new_licence(TL_IS_3252,
		TL_IS_3253, TRUE);
	LicenceData__new_licence(TL_IS_3254,
		TL_IS_3255, TRUE);
	LicenceData__new_licence(TL_IS_3256,
		TL_IS_3257, FALSE);
	LicenceData__new_licence(TL_IS_3258,
		TL_IS_3259, FALSE);
	LicenceData__new_licence(TL_IS_3260,
		TL_IS_3261, TRUE);
	LicenceData__new_licence(TL_IS_3262,
		TL_IS_3263, TRUE);
	LicenceData__new_licence(TL_IS_3264,
		TL_IS_3265, FALSE);
	LicenceData__new_licence(TL_IS_3266,
		TL_IS_3267, FALSE);
	LicenceData__new_licence(TL_IS_3268,
		TL_IS_3269, TRUE);
	LicenceData__new_licence(TL_IS_3270,
		TL_IS_3271, TRUE);
	LicenceData__new_licence(TL_IS_3272,
		TL_IS_3273, FALSE);
	LicenceData__new_licence(TL_IS_3274,
		TL_IS_3275, FALSE);
	LicenceData__new_licence(TL_IS_3276,
		TL_IS_3277, FALSE);
	LicenceData__new_licence(TL_IS_3278,
		TL_IS_3279, FALSE);
	LicenceData__new_licence(TL_IS_3280,
		TL_IS_3281, FALSE);
	LicenceData__new_licence(TL_IS_3282,
		TL_IS_3283, FALSE);
	LicenceData__new_licence(TL_IS_3284,
		TL_IS_3285, FALSE);
	LicenceData__new_licence(TL_IS_3286,
		TL_IS_3287, FALSE);
	LicenceData__new_licence(TL_IS_3288,
		TL_IS_3289, FALSE);
	LicenceData__new_licence(TL_IS_3290,
		TL_IS_3291, FALSE);
	LicenceData__new_licence(TL_IS_3292,
		TL_IS_3293, FALSE);
	LicenceData__new_licence(TL_IS_3294,
		TL_IS_3295, FALSE);
	LicenceData__new_licence(TL_IS_3296,
		TL_IS_3297, FALSE);
	LicenceData__new_licence(TL_IS_3298,
		TL_IS_3299, FALSE);
	LicenceData__new_licence(TL_IS_3300,
		TL_IS_3301, FALSE);
	LicenceData__new_licence(TL_IS_3302,
		TL_IS_3303, FALSE);
	LicenceData__new_licence(TL_IS_3304,
		TL_IS_3305, FALSE);
	LicenceData__new_licence(TL_IS_3306,
		TL_IS_3307, FALSE);
	LicenceData__new_licence(TL_IS_3308,
		TL_IS_3309, FALSE);
	LicenceData__new_licence(TL_IS_3310,
		TL_IS_3311, FALSE);
	LicenceData__new_licence(TL_IS_3312,
		TL_IS_3313, FALSE);
	LicenceData__new_licence(TL_IS_3314,
		TL_IS_3315, FALSE);
	LicenceData__new_licence(TL_IS_3316,
		TL_IS_3317, FALSE);
	LicenceData__new_licence(TL_IS_3318,
		TL_IS_3319, FALSE);
	LicenceData__new_licence(TL_IS_3320,
		TL_IS_3321, FALSE);
	LicenceData__new_licence(TL_IS_3322,
		TL_IS_3323, FALSE);
	LicenceData__new_licence(TL_IS_3324,
		TL_IS_3325, FALSE);
	LicenceData__new_licence(TL_IS_3326,
		TL_IS_3327, FALSE);
	LicenceData__new_licence(TL_IS_3328,
		TL_IS_3329, FALSE);
	LicenceData__new_licence(TL_IS_3330,
		TL_IS_3331, FALSE);
	LicenceData__new_licence(TL_IS_3332,
		TL_IS_3333, FALSE);
	LicenceData__new_licence(TL_IS_3334,
		TL_IS_3335, FALSE);
	LicenceData__new_licence(TL_IS_3336,
		TL_IS_3337, FALSE);
	LicenceData__new_licence(TL_IS_3338,
		TL_IS_3339, FALSE);
	LicenceData__new_licence(TL_IS_3340,
		TL_IS_3341, FALSE);
	LicenceData__new_licence(TL_IS_3342,
		TL_IS_3343, FALSE);
	LicenceData__new_licence(TL_IS_3344,
		TL_IS_3345, FALSE);
	LicenceData__new_licence(TL_IS_3346,
		TL_IS_3347, FALSE);
	LicenceData__new_licence(TL_IS_3348,
		TL_IS_3349, FALSE);
	LicenceData__new_licence(TL_IS_3350,
		TL_IS_3351, FALSE);
	LicenceData__new_licence(TL_IS_3352,
		TL_IS_3353, FALSE);
	LicenceData__new_licence(TL_IS_3354,
		TL_IS_3355, FALSE);
	LicenceData__new_licence(TL_IS_3356,
		TL_IS_3357, FALSE);
	LicenceData__new_licence(TL_IS_3358,
		TL_IS_3359, FALSE);
	LicenceData__new_licence(TL_IS_3360,
		TL_IS_3361, FALSE);
	LicenceData__new_licence(TL_IS_3362,
		TL_IS_3363, FALSE);
	LicenceData__new_licence(TL_IS_3364,
		TL_IS_3365, FALSE);
	LicenceData__new_licence(TL_IS_3366,
		TL_IS_3367, FALSE);
	LicenceData__new_licence(TL_IS_3368,
		TL_IS_3369, FALSE);
	LicenceData__new_licence(TL_IS_3370,
		TL_IS_3371, FALSE);
	LicenceData__new_licence(TL_IS_3372,
		TL_IS_3373, FALSE);
	LicenceData__new_licence(TL_IS_3374,
		TL_IS_3375, FALSE);
	LicenceData__new_licence(TL_IS_3376,
		TL_IS_3377, FALSE);
	LicenceData__new_licence(TL_IS_3378,
		TL_IS_3379, FALSE);
	LicenceData__new_licence(TL_IS_3380,
		TL_IS_3381, FALSE);
	LicenceData__new_licence(TL_IS_3382,
		TL_IS_3383, FALSE);
	LicenceData__new_licence(TL_IS_3384,
		TL_IS_3385, FALSE);
	LicenceData__new_licence(TL_IS_3386,
		TL_IS_3387, FALSE);
	LicenceData__new_licence(TL_IS_3388,
		TL_IS_3389, FALSE);
	LicenceData__new_licence(TL_IS_3390,
		TL_IS_3391, FALSE);
	LicenceData__new_licence(TL_IS_3392,
		TL_IS_3393, FALSE);
	LicenceData__new_licence(TL_IS_3394,
		TL_IS_3395, FALSE);
	LicenceData__new_licence(TL_IS_3396,
		TL_IS_3397, FALSE);
	LicenceData__new_licence(TL_IS_3398,
		TL_IS_3399, FALSE);
	LicenceData__new_licence(TL_IS_3400,
		TL_IS_3401, FALSE);
	LicenceData__new_licence(TL_IS_3402,
		TL_IS_3403, FALSE);
	LicenceData__new_licence(TL_IS_3404,
		TL_IS_3405, FALSE);
	LicenceData__new_licence(TL_IS_3406,
		TL_IS_3407, FALSE);
	LicenceData__new_licence(TL_IS_3408,
		TL_IS_3409, FALSE);
	LicenceData__new_licence(TL_IS_3410,
		TL_IS_3411, FALSE);
	LicenceData__new_licence(TL_IS_3412,
		TL_IS_3413, FALSE);
	LicenceData__new_licence(TL_IS_3414,
		TL_IS_3415, FALSE);
	LicenceData__new_licence(TL_IS_3416,
		TL_IS_3417, FALSE);
	LicenceData__new_licence(TL_IS_3418,
		TL_IS_3419, FALSE);
	LicenceData__new_licence(TL_IS_3420,
		TL_IS_3421, FALSE);
	LicenceData__new_licence(TL_IS_3422,
		TL_IS_3423, FALSE);
	LicenceData__new_licence(TL_IS_3424,
		TL_IS_3425, FALSE);
	LicenceData__new_licence(TL_IS_3426,
		TL_IS_3427, FALSE);
	LicenceData__new_licence(TL_IS_3428,
		TL_IS_3429, FALSE);
	LicenceData__new_licence(TL_IS_3430,
		TL_IS_3431, FALSE);
	LicenceData__new_licence(TL_IS_3432,
		TL_IS_3433, FALSE);
	LicenceData__new_licence(TL_IS_3434,
		TL_IS_3435, FALSE);
	LicenceData__new_licence(TL_IS_3436,
		TL_IS_3437, FALSE);
	LicenceData__new_licence(TL_IS_3438,
		TL_IS_3439, FALSE);
	LicenceData__new_licence(TL_IS_3440,
		TL_IS_3441, FALSE);
	LicenceData__new_licence(TL_IS_3442,
		TL_IS_3443, FALSE);
	LicenceData__new_licence(TL_IS_3444,
		TL_IS_3445, FALSE);
	LicenceData__new_licence(TL_IS_3446,
		TL_IS_3447, FALSE);
	LicenceData__new_licence(TL_IS_3448,
		TL_IS_3449, FALSE);
	LicenceData__new_licence(TL_IS_3450,
		TL_IS_3451, FALSE);
	LicenceData__new_licence(TL_IS_3452,
		TL_IS_3453, FALSE);
	LicenceData__new_licence(TL_IS_3454,
		TL_IS_3455, FALSE);
	LicenceData__new_licence(TL_IS_3456,
		TL_IS_3457, FALSE);
	LicenceData__new_licence(TL_IS_3458,
		TL_IS_3459, FALSE);
	LicenceData__new_licence(TL_IS_3460,
		TL_IS_3461, FALSE);
	LicenceData__new_licence(TL_IS_3462,
		TL_IS_3463, FALSE);
	LicenceData__new_licence(TL_IS_3464,
		TL_IS_3465, FALSE);
	LicenceData__new_licence(TL_IS_3466,
		TL_IS_3467, TRUE);
	LicenceData__new_licence(TL_IS_3468,
		TL_IS_3469, FALSE);
	LicenceData__new_licence(TL_IS_3470,
		TL_IS_3471, FALSE);
	LicenceData__new_licence(TL_IS_3472,
		TL_IS_3473, FALSE);
	LicenceData__new_licence(TL_IS_3474,
		TL_IS_3475, FALSE);
	LicenceData__new_licence(TL_IS_3476,
		TL_IS_3477, FALSE);
	LicenceData__new_licence(TL_IS_3478,
		TL_IS_3479, FALSE);
	LicenceData__new_licence(TL_IS_3480,
		TL_IS_3481, FALSE);
	LicenceData__new_licence(TL_IS_3482,
		TL_IS_3483, FALSE);
	LicenceData__new_licence(TL_IS_3484,
		TL_IS_3485, FALSE);
	LicenceData__new_licence(TL_IS_3486,
		TL_IS_3487, FALSE);
	LicenceData__new_licence(TL_IS_3488,
		TL_IS_3489, FALSE);
	LicenceData__new_licence(TL_IS_3490,
		TL_IS_3491, FALSE);
	LicenceData__new_licence(TL_IS_3492,
		TL_IS_3493, FALSE);
	LicenceData__new_licence(TL_IS_3494,
		TL_IS_3495, FALSE);
	LicenceData__new_licence(TL_IS_3496,
		TL_IS_3497, FALSE);
	LicenceData__new_licence(TL_IS_3498,
		TL_IS_3499, FALSE);
	LicenceData__new_licence(TL_IS_3500,
		TL_IS_3501, FALSE);
	LicenceData__new_licence(TL_IS_3502,
		TL_IS_3503, FALSE);
	LicenceData__new_licence(TL_IS_3504,
		TL_IS_3505, FALSE);
	LicenceData__new_licence(TL_IS_3506,
		TL_IS_3507, FALSE);
	LicenceData__new_licence(TL_IS_3508,
		TL_IS_3509, FALSE);
	LicenceData__new_licence(TL_IS_3510,
		TL_IS_3511, FALSE);
	LicenceData__new_licence(TL_IS_3512,
		TL_IS_3513, FALSE);
	LicenceData__new_licence(TL_IS_3514,
		TL_IS_3515, FALSE);
	LicenceData__new_licence(TL_IS_3516,
		TL_IS_3517, FALSE);
	LicenceData__new_licence(TL_IS_3518,
		TL_IS_3519, FALSE);
	LicenceData__new_licence(TL_IS_3520,
		TL_IS_3521, FALSE);
	LicenceData__new_licence(TL_IS_3522,
		TL_IS_3523, FALSE);
	LicenceData__new_licence(TL_IS_3524,
		TL_IS_3525, FALSE);
	LicenceData__new_licence(TL_IS_3526,
		TL_IS_3527, FALSE);
	LicenceData__new_licence(TL_IS_3528,
		TL_IS_3529, FALSE);
	LicenceData__new_licence(TL_IS_3530,
		TL_IS_3531, FALSE);
	LicenceData__new_licence(TL_IS_3532,
		TL_IS_3533, FALSE);
	LicenceData__new_licence(TL_IS_3534,
		TL_IS_3535, FALSE);
	LicenceData__new_licence(TL_IS_3536,
		TL_IS_3537, FALSE);
	LicenceData__new_licence(TL_IS_3538,
		TL_IS_3539, FALSE);
	LicenceData__new_licence(TL_IS_3540,
		TL_IS_3541, FALSE);
	LicenceData__new_licence(TL_IS_3542,
		TL_IS_3543, FALSE);
	LicenceData__new_licence(TL_IS_3544,
		TL_IS_3545, FALSE);
	LicenceData__new_licence(TL_IS_3546,
		TL_IS_3547, FALSE);
	LicenceData__new_licence(TL_IS_3548,
		TL_IS_3549, FALSE);
	LicenceData__new_licence(TL_IS_3550,
		TL_IS_3551, FALSE);
	LicenceData__new_licence(TL_IS_3552,
		TL_IS_3553, FALSE);
	LicenceData__new_licence(TL_IS_3554,
		TL_IS_3555, FALSE);
	LicenceData__new_licence(TL_IS_3556,
		TL_IS_3557, FALSE);
	LicenceData__new_licence(TL_IS_3558,
		TL_IS_3559, FALSE);
	LicenceData__new_licence(TL_IS_3560,
		TL_IS_3561, FALSE);
	LicenceData__new_licence(TL_IS_3562,
		TL_IS_3563, FALSE);
	LicenceData__new_licence(TL_IS_3564,
		TL_IS_3565, FALSE);
	LicenceData__new_licence(TL_IS_3566,
		TL_IS_3567, FALSE);
	LicenceData__new_licence(TL_IS_3568,
		TL_IS_3569, FALSE);
	LicenceData__new_licence(TL_IS_3570,
		TL_IS_3571, FALSE);
	LicenceData__new_licence(TL_IS_3572,
		TL_IS_3573, FALSE);
	LicenceData__new_licence(TL_IS_3574,
		TL_IS_3575, FALSE);
	LicenceData__new_licence(TL_IS_3576,
		TL_IS_3577, FALSE);
	LicenceData__new_licence(TL_IS_3578,
		TL_IS_3579, FALSE);
	LicenceData__new_licence(TL_IS_3580,
		TL_IS_3581, FALSE);
	LicenceData__new_licence(TL_IS_3582,
		TL_IS_3583, FALSE);
	LicenceData__new_licence(TL_IS_3584,
		TL_IS_3585, FALSE);
	LicenceData__new_licence(TL_IS_3586,
		TL_IS_3587, FALSE);
	LicenceData__new_licence(TL_IS_3588,
		TL_IS_3589, FALSE);
	LicenceData__new_licence(TL_IS_3590,
		TL_IS_3591, FALSE);
	LicenceData__new_licence(TL_IS_3592,
		TL_IS_3593, FALSE);
	LicenceData__new_licence(TL_IS_3594,
		TL_IS_3595, FALSE);
	LicenceData__new_licence(TL_IS_3596,
		TL_IS_3597, FALSE);
	LicenceData__new_licence(TL_IS_3598,
		TL_IS_3599, FALSE);
	LicenceData__new_licence(TL_IS_3600,
		TL_IS_3601, FALSE);
	LicenceData__new_licence(TL_IS_3602,
		TL_IS_3603, FALSE);
	LicenceData__new_licence(TL_IS_3604,
		TL_IS_3605, FALSE);
	LicenceData__new_licence(TL_IS_3606,
		TL_IS_3607, FALSE);
	LicenceData__new_licence(TL_IS_3608,
		TL_IS_3609, FALSE);
	LicenceData__new_licence(TL_IS_3610,
		TL_IS_3611, FALSE);
	LicenceData__new_licence(TL_IS_3612,
		TL_IS_3613, FALSE);
	LicenceData__new_licence(TL_IS_3614,
		TL_IS_3615, FALSE);
	LicenceData__new_licence(TL_IS_3616,
		TL_IS_3617, FALSE);
	LicenceData__new_licence(TL_IS_3618,
		TL_IS_3619, FALSE);
	LicenceData__new_licence(TL_IS_3620,
		TL_IS_3621, FALSE);
	LicenceData__new_licence(TL_IS_3622,
		TL_IS_3623, FALSE);
	LicenceData__new_licence(TL_IS_3624,
		TL_IS_3625, FALSE);
	LicenceData__new_licence(TL_IS_3626,
		TL_IS_3627, FALSE);
	LicenceData__new_licence(TL_IS_3628,
		TL_IS_3629, FALSE);
	LicenceData__new_licence(TL_IS_3630,
		TL_IS_3631, FALSE);
	LicenceData__new_licence(TL_IS_3632,
		TL_IS_3633, FALSE);
	LicenceData__new_licence(TL_IS_3634,
		TL_IS_3635, FALSE);
	LicenceData__new_licence(TL_IS_3636,
		TL_IS_3637, FALSE);
	LicenceData__new_licence(TL_IS_3638,
		TL_IS_3639, FALSE);
	LicenceData__new_licence(TL_IS_3640,
		TL_IS_3641, FALSE);
	LicenceData__new_licence(TL_IS_3642,
		TL_IS_3643, FALSE);
	LicenceData__new_licence(TL_IS_3644,
		TL_IS_3645, FALSE);
	LicenceData__new_licence(TL_IS_3646,
		TL_IS_3647, FALSE);
	LicenceData__new_licence(TL_IS_3648,
		TL_IS_3649, FALSE);
	LicenceData__new_licence(TL_IS_3650,
		TL_IS_3651, FALSE);
	LicenceData__new_licence(TL_IS_3652,
		TL_IS_3653, FALSE);
	LicenceData__new_licence(TL_IS_3654,
		TL_IS_3655, FALSE);
	LicenceData__new_licence(TL_IS_3656,
		TL_IS_3657, FALSE);
	LicenceData__new_licence(TL_IS_3658,
		TL_IS_3659, FALSE);
	LicenceData__new_licence(TL_IS_3660,
		TL_IS_3661, FALSE);
	LicenceData__new_licence(TL_IS_3662,
		TL_IS_3663, FALSE);
	LicenceData__new_licence(TL_IS_3664,
		TL_IS_3665, FALSE);
	LicenceData__new_licence(TL_IS_3666,
		TL_IS_3667, FALSE);
	LicenceData__new_licence(TL_IS_3668,
		TL_IS_3669, FALSE);
	LicenceData__new_licence(TL_IS_3670,
		TL_IS_3671, FALSE);
	LicenceData__new_licence(TL_IS_3672,
		TL_IS_3673, FALSE);
	LicenceData__new_licence(TL_IS_3674,
		TL_IS_3675, FALSE);
	LicenceData__new_licence(TL_IS_3676,
		TL_IS_3677, FALSE);
	LicenceData__new_licence(TL_IS_3678,
		TL_IS_3679, FALSE);
	LicenceData__new_licence(TL_IS_3680,
		TL_IS_3681, FALSE);
	LicenceData__new_licence(TL_IS_3682,
		TL_IS_3683, FALSE);
	LicenceData__new_licence(TL_IS_3684,
		TL_IS_3685, FALSE);
	LicenceData__new_licence(TL_IS_3686,
		TL_IS_3687, FALSE);
	LicenceData__new_licence(TL_IS_3688,
		TL_IS_3689, FALSE);
	LicenceData__new_licence(TL_IS_3690,
		TL_IS_3691, FALSE);
	LicenceData__new_licence(TL_IS_3692,
		TL_IS_3693, FALSE);
	LicenceData__new_licence(TL_IS_3694,
		TL_IS_3695, FALSE);
	LicenceData__new_licence(TL_IS_3696,
		TL_IS_3697, FALSE);
	LicenceData__new_licence(TL_IS_3698,
		TL_IS_3699, FALSE);
	LicenceData__new_licence(TL_IS_3700,
		TL_IS_3701, TRUE);
	LicenceData__new_licence(TL_IS_3702,
		TL_IS_3703, FALSE);
	LicenceData__new_licence(TL_IS_3704,
		TL_IS_3705, FALSE);
	LicenceData__new_licence(TL_IS_3706,
		TL_IS_3707, FALSE);
	LicenceData__new_licence(TL_IS_3708,
		TL_IS_3709, FALSE);
	LicenceData__new_licence(TL_IS_3710,
		TL_IS_3711, FALSE);
	LicenceData__new_licence(TL_IS_3712,
		TL_IS_3713, FALSE);
	LicenceData__new_licence(TL_IS_3714,
		TL_IS_3715, FALSE);
	LicenceData__new_licence(TL_IS_3716,
		TL_IS_3717, FALSE);
	LicenceData__new_licence(TL_IS_3718,
		TL_IS_3719, FALSE);
	LicenceData__new_licence(TL_IS_3720,
		TL_IS_3721, FALSE);
	LicenceData__new_licence(TL_IS_3722,
		TL_IS_3723, FALSE);
	LicenceData__new_licence(TL_IS_3724,
		TL_IS_3725, FALSE);
	LicenceData__new_licence(TL_IS_3726,
		TL_IS_3727, FALSE);
	LicenceData__new_licence(TL_IS_3728,
		TL_IS_3729, FALSE);
	LicenceData__new_licence(TL_IS_3730,
		TL_IS_3731, FALSE);
	LicenceData__new_licence(TL_IS_3732,
		TL_IS_3733, FALSE);
	LicenceData__new_licence(TL_IS_3734,
		TL_IS_3735, FALSE);
	LicenceData__new_licence(TL_IS_3736,
		TL_IS_3737, FALSE);
	LicenceData__new_licence(TL_IS_3738,
		TL_IS_3739, FALSE);
	LicenceData__new_licence(TL_IS_3740,
		TL_IS_3741, FALSE);
	LicenceData__new_licence(TL_IS_3742,
		TL_IS_3743, FALSE);
	LicenceData__new_licence(TL_IS_3744,
		TL_IS_3745, FALSE);
	LicenceData__new_licence(TL_IS_3746,
		TL_IS_3747, FALSE);
	LicenceData__new_licence(TL_IS_3748,
		TL_IS_3749, FALSE);
	LicenceData__new_licence(TL_IS_3750,
		TL_IS_3751, FALSE);
	LicenceData__new_licence(TL_IS_3752,
		TL_IS_3753, FALSE);
	LicenceData__new_licence(TL_IS_3754,
		TL_IS_3755, FALSE);
	LicenceData__new_licence(TL_IS_3756,
		TL_IS_3757, FALSE);
	LicenceData__new_licence(TL_IS_3758,
		TL_IS_3759, FALSE);
	LicenceData__new_licence(TL_IS_3760,
		TL_IS_3761, FALSE);
	LicenceData__new_licence(TL_IS_3762,
		TL_IS_3763, FALSE);
	LicenceData__new_licence(TL_IS_3764,
		TL_IS_3765, FALSE);
	LicenceData__new_licence(TL_IS_3766,
		TL_IS_3767, FALSE);
	LicenceData__new_licence(TL_IS_3768,
		TL_IS_3769, FALSE);
	LicenceData__new_licence(TL_IS_3770,
		TL_IS_3771, FALSE);
	LicenceData__new_licence(TL_IS_3772,
		TL_IS_3773, FALSE);
	LicenceData__new_licence(TL_IS_3774,
		TL_IS_3775, FALSE);
	LicenceData__new_licence(TL_IS_3776,
		TL_IS_3777, FALSE);
	LicenceData__new_licence(TL_IS_3778,
		TL_IS_3779, FALSE);
	LicenceData__new_licence(TL_IS_3780,
		TL_IS_3781, FALSE);
	LicenceData__new_licence(TL_IS_3782,
		TL_IS_3783, FALSE);
	LicenceData__new_licence(TL_IS_3784,
		TL_IS_3785, FALSE);
	LicenceData__new_licence(TL_IS_3786,
		TL_IS_3787, FALSE);
	LicenceData__new_licence(TL_IS_3788,
		TL_IS_3789, FALSE);
	LicenceData__new_licence(TL_IS_3790,
		TL_IS_3791, FALSE);
	LicenceData__new_licence(TL_IS_3792,
		TL_IS_3793, TRUE);
	LicenceData__new_licence(TL_IS_3794,
		TL_IS_3795, FALSE);
	LicenceData__new_licence(TL_IS_3796,
		TL_IS_3797, FALSE);
	LicenceData__new_licence(TL_IS_3798,
		TL_IS_3799, FALSE);
	LicenceData__new_licence(TL_IS_3800,
		TL_IS_3801, FALSE);
	LicenceData__new_licence(TL_IS_3802,
		TL_IS_3803, FALSE);
	LicenceData__new_licence(TL_IS_3804,
		TL_IS_3805, FALSE);
	LicenceData__new_licence(TL_IS_3806,
		TL_IS_3807, FALSE);
	LicenceData__new_licence(TL_IS_3808,
		TL_IS_3809, FALSE);
	LicenceData__new_licence(TL_IS_3810,
		TL_IS_3811, FALSE);
	LicenceData__new_licence(TL_IS_3812,
		TL_IS_3813, FALSE);
	LicenceData__new_licence(TL_IS_3814,
		TL_IS_3815, FALSE);
	LicenceData__new_licence(TL_IS_3816,
		TL_IS_3817, FALSE);
	LicenceData__new_licence(TL_IS_3818,
		TL_IS_3819, FALSE);
	LicenceData__new_licence(TL_IS_3820,
		TL_IS_3821, FALSE);
	LicenceData__new_licence(TL_IS_3822,
		TL_IS_3823, FALSE);
	LicenceData__new_licence(TL_IS_3824,
		TL_IS_3825, FALSE);
	LicenceData__new_licence(TL_IS_3826,
		TL_IS_3827, FALSE);
	LicenceData__new_licence(TL_IS_3828,
		TL_IS_3829, FALSE);
	LicenceData__new_licence(TL_IS_3830,
		TL_IS_3831, FALSE);
	LicenceData__new_licence(TL_IS_3832,
		TL_IS_3833, FALSE);
	LicenceData__new_licence(TL_IS_3834,
		TL_IS_3835, FALSE);
	LicenceData__new_licence(TL_IS_3836,
		TL_IS_3837, FALSE);
	LicenceData__new_licence(TL_IS_3838,
		TL_IS_3839, FALSE);
	LicenceData__new_licence(TL_IS_3840,
		TL_IS_3841, FALSE);
	LicenceData__new_licence(TL_IS_3842,
		TL_IS_3843, FALSE);
}
