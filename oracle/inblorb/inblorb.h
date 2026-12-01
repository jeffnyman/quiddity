/* Split from upstream/src/inblorb/inblorb.c by oracle/split.cs. */
#ifndef QUIDDITY_ORACLE_INBLORB_H
#define QUIDDITY_ORACLE_INBLORB_H
#define QUIDDITY_DECLARE_REFERENCE_ROUTINES(T) \
    general_pointer STORE_POINTER_##T(T *data); \
    T *RETRIEVE_POINTER_##T(general_pointer gp); \
    general_pointer PASS_POINTER_##T(general_pointer gp); \
    int VALID_POINTER_##T(general_pointer gp);
#define QUIDDITY_DECLARE_CLASS(T) \
    QUIDDITY_DECLARE_REFERENCE_ROUTINES(T) \
    T *allocate_##T(void); \
    void deallocate_##T(T *kill_me); \
    T *allocate_##T##_before(T *existing); \
    void copy_##T(T *to, T *from);
#define QUIDDITY_DECLARE_CLASS_ALLOCATED_IN_ARRAYS(T) \
    QUIDDITY_DECLARE_REFERENCE_ROUTINES(T) \
    struct T *allocate_##T(void);
#define QUIDDITY_DECLARE_WRITER(t, f) void f##_writer(text_stream *format, void *obj);
#define QUIDDITY_DECLARE_WRITER_I(t, f) void f##_writer(text_stream *format, int I);
#ifndef PLATFORM_WINDOWS
#define PLATFORM_POSIX
#endif
#line 37 "inweb/foundation-module/Chapter 1/Foundation Module.w"
#include <ctype.h>

#line 38 "inweb/foundation-module/Chapter 1/Foundation Module.w"
#include <stdarg.h>

#line 40 "inweb/foundation-module/Chapter 1/Foundation Module.w"
#include <stdio.h>

#line 41 "inweb/foundation-module/Chapter 1/Foundation Module.w"
#include <stdlib.h>

#line 42 "inweb/foundation-module/Chapter 1/Foundation Module.w"
#include <string.h>

#line 43 "inweb/foundation-module/Chapter 1/Foundation Module.w"
#include <time.h>

#line 44 "inweb/foundation-module/Chapter 1/Foundation Module.w"
#include <math.h>

#ifdef PLATFORM_POSIX
#line 27 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
#include <errno.h>

#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 30 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
#include <limits.h>

#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_WINDOWS
#line 19 "inweb/foundation-module/Chapter 1/Windows Platform.w"
#include <errno.h>

#endif /* PLATFORM_WINDOWS */


#line 39 "inweb/foundation-module/Chapter 1/Foundation Module.w"
#include <stdint.h>





#line 45 "inweb/foundation-module/Chapter 1/Foundation Module.w"

typedef uint32_t inchar32_t;

#ifdef PLATFORM_POSIX
#line 25 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
#include <sys/stat.h>
#include <sys/types.h>

#line 28 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
#include <dirent.h>
#include <pthread.h>

#line 31 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
#include <unistd.h>
#ifdef PLATFORM_UNIX
#ifdef PLATFORM_POSIX
#line 49 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
#include <strings.h>
#endif /* PLATFORM_UNIX */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_LINUX
#ifdef PLATFORM_POSIX
#line 61 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
#include <strings.h>
#endif /* PLATFORM_LINUX */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_ANDROID
#ifdef PLATFORM_POSIX
#line 71 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
#include <strings.h>
#endif /* PLATFORM_ANDROID */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_MACOS
#ifdef PLATFORM_POSIX
#line 143 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
 int _NSGetExecutablePath(char* buf, uint32_t* bufsize);

#line 163 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
#endif /* PLATFORM_MACOS */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 415 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
typedef pthread_t foundation_thread;
typedef pthread_attr_t foundation_thread_attributes;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_LINUX
#ifdef PLATFORM_POSIX
#line 450 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
#include <sys/sysinfo.h>
#endif /* PLATFORM_LINUX */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_MACOS
#ifdef PLATFORM_POSIX
#line 464 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
#include <sys/sysctl.h>
#endif /* PLATFORM_MACOS */
#endif /* PLATFORM_POSIX */

#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_WINDOWS
#line 18 "inweb/foundation-module/Chapter 1/Windows Platform.w"
#include <dirent.h>

#line 20 "inweb/foundation-module/Chapter 1/Windows Platform.w"
#include <io.h>
#include <sys/stat.h>

#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <shellapi.h>
#include <shlobj.h>
#undef IN
#undef OUT
#ifdef PLATFORM_WINDOWS
#line 61 "inweb/foundation-module/Chapter 1/Windows Platform.w"
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 99 "inweb/foundation-module/Chapter 1/Windows Platform.w"

int Platform__Win32_is_unix_cmd(const char* cmd);
#line 115 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#line 166 "inweb/foundation-module/Chapter 1/Windows Platform.w"
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 413 "inweb/foundation-module/Chapter 1/Windows Platform.w"
typedef HANDLE foundation_thread;
typedef struct Win32_Thread_Attrs
{
	SIZE_T StackSize;
}
extern foundation_thread_attributes;
#line 419 "inweb/foundation-module/Chapter 1/Windows Platform.w"

struct Win32_Thread_Start { void *(*fn)(void *); void* arg; };
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 519 "inweb/foundation-module/Chapter 1/Windows Platform.w"
struct Win32_Mutex { INIT_ONCE init; CRITICAL_SECTION crit; };
#endif /* PLATFORM_WINDOWS */

#endif /* PLATFORM_WINDOWS */
#line 53 "inweb/foundation-module/Chapter 1/Foundation Module.w"
    #define TRUE 1

    
#line 54 "inweb/foundation-module/Chapter 1/Foundation Module.w"
    #define FALSE 0

    
#line 55 "inweb/foundation-module/Chapter 1/Foundation Module.w"
    #define NOT_APPLICABLE 2

    
#line 59 "inweb/foundation-module/Chapter 1/Foundation Module.w"
    #define UTF8_ENC 1 

    
#line 60 "inweb/foundation-module/Chapter 1/Foundation Module.w"
    #define ISO_ENC 2 

    
#line 72 "inweb/foundation-module/Chapter 1/Foundation Module.w"
    #define MAX_FILENAME_LENGTH 1025

    
#line 144 "inweb/foundation-module/Chapter 1/Foundation Module.w"
    #define LOG_CLSW 0

    
#line 145 "inweb/foundation-module/Chapter 1/Foundation Module.w"
    #define VERSION_CLSW 1

    
#line 146 "inweb/foundation-module/Chapter 1/Foundation Module.w"
    #define CRASH_CLSW 2

    
#line 147 "inweb/foundation-module/Chapter 1/Foundation Module.w"
    #define HELP_CLSW 3

    
#line 148 "inweb/foundation-module/Chapter 1/Foundation Module.w"
    #define FIXTIME_CLSW 4

    
#line 149 "inweb/foundation-module/Chapter 1/Foundation Module.w"
    #define AT_CLSW 5

    
#line 150 "inweb/foundation-module/Chapter 1/Foundation Module.w"
    #define LOCALE_CLSW 6

    
#ifdef PLATFORM_POSIX
#line 21 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
    #define FOLDER_SEPARATOR '/'

    
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 22 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
    #define SHELL_QUOTE_CHARACTER '\''

    
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_MACOS
#ifdef PLATFORM_POSIX
#line 35 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
    #define PLATFORM_STRING "macos"

    
#endif /* PLATFORM_MACOS */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_MACOS
#ifdef PLATFORM_POSIX
#line 36 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
    #define SHELL_QUOTE_CHARACTER '\''

    
#endif /* PLATFORM_MACOS */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_MACOS
#ifdef PLATFORM_POSIX
#line 37 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
    #define INFORM_FOLDER_RELATIVE_TO_HOME "Library"

    
#endif /* PLATFORM_MACOS */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_UNIX
#ifdef PLATFORM_POSIX
#line 45 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
    #define PLATFORM_STRING "unix"

    
#endif /* PLATFORM_UNIX */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_UNIX
#ifdef PLATFORM_POSIX
#line 46 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
    #define INFORM_FOLDER_RELATIVE_TO_HOME ""

    
#endif /* PLATFORM_UNIX */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_LINUX
#ifdef PLATFORM_POSIX
#line 57 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
    #define PLATFORM_STRING "linux"

    
#endif /* PLATFORM_LINUX */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_LINUX
#ifdef PLATFORM_POSIX
#line 58 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
    #define INFORM_FOLDER_RELATIVE_TO_HOME ""

    
#endif /* PLATFORM_LINUX */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_ANDROID
#ifdef PLATFORM_POSIX
#line 66 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
    #define PLATFORM_STRING "android"

    
#endif /* PLATFORM_ANDROID */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_ANDROID
#ifdef PLATFORM_POSIX
#line 67 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
    #define SUPPRESS_MAIN 

    
#endif /* PLATFORM_ANDROID */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_ANDROID
#ifdef PLATFORM_POSIX
#line 68 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
    #define INFORM_FOLDER_RELATIVE_TO_HOME ""

    
#endif /* PLATFORM_ANDROID */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 486 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
    #define CREATE_MUTEX(name) \
    	static pthread_mutex_t name = PTHREAD_MUTEX_INITIALIZER;

    
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 488 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
    #define LOCK_MUTEX(name) pthread_mutex_lock(&name);

    
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 489 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
    #define UNLOCK_MUTEX(name) pthread_mutex_unlock(&name);

    
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_WINDOWS
#line 11 "inweb/foundation-module/Chapter 1/Windows Platform.w"
    #define PLATFORM_STRING "windows"

    
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 12 "inweb/foundation-module/Chapter 1/Windows Platform.w"
    #define LOCALE_IS_ISO 

    
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 13 "inweb/foundation-module/Chapter 1/Windows Platform.w"
    #define FOLDER_SEPARATOR '\\'

    
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 14 "inweb/foundation-module/Chapter 1/Windows Platform.w"
    #define SHELL_QUOTE_CHARACTER '\"'

    
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 15 "inweb/foundation-module/Chapter 1/Windows Platform.w"
    #define INFORM_FOLDER_RELATIVE_TO_HOME ""

    
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 503 "inweb/foundation-module/Chapter 1/Windows Platform.w"
    #define CREATE_MUTEX(name) \
    	static struct Win32_Mutex name = { INIT_ONCE_STATIC_INIT, { 0 }};

    
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 505 "inweb/foundation-module/Chapter 1/Windows Platform.w"
    #define LOCK_MUTEX(name) {\
    	BOOL pending;\
    	InitOnceBeginInitialize(&(name.init), 0, &pending, 0);\
    	if (pending) {\
    		InitializeCriticalSection(&(name.crit));\
    		InitOnceComplete(&(name.init), 0, 0);\
    	}\
    	EnterCriticalSection(&(name.crit));\
    }

    
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 514 "inweb/foundation-module/Chapter 1/Windows Platform.w"
    #define UNLOCK_MUTEX(name) {\
    	LeaveCriticalSection(&(name.crit));\
    }

    
#endif /* PLATFORM_WINDOWS */
#line 29 "inweb/foundation-module/Chapter 2/Debugging Log.w"
    #define LOG_INDENT STREAM_INDENT(DL)

    
#line 30 "inweb/foundation-module/Chapter 2/Debugging Log.w"
    #define LOG_OUTDENT STREAM_OUTDENT(DL)

    
#line 56 "inweb/foundation-module/Chapter 2/Debugging Log.w"
    #define DEBUGGING_LOG_INCLUSIONS_DA 0

    
#line 57 "inweb/foundation-module/Chapter 2/Debugging Log.w"
    #define SHELL_USAGE_DA 1

    
#line 58 "inweb/foundation-module/Chapter 2/Debugging Log.w"
    #define MEMORY_USAGE_DA 2

    
#line 59 "inweb/foundation-module/Chapter 2/Debugging Log.w"
    #define TEXT_FILES_DA 3

    
#line 36 "inweb/foundation-module/Chapter 2/Memory.w"
    #define CLASS_DEFINITION \
    	int allocation_id; \
    	void *next_structure; \
    	void *prev_structure; 

    
#line 50 "inweb/foundation-module/Chapter 2/Memory.w"
    #define unused_class_value_CLASS 0

    
#line 117 "inweb/foundation-module/Chapter 2/Memory.w"
    #define SAFETY_MARGIN 128

    
#line 118 "inweb/foundation-module/Chapter 2/Memory.w"
    #define BLANK_END_SIZE 256

    
#line 127 "inweb/foundation-module/Chapter 2/Memory.w"
    #define MEMORY_GRANULARITY 100*1024*8 

    
#line 217 "inweb/foundation-module/Chapter 2/Memory.w"
    #define INTEGRITY_NUMBER 0x12345678 

    
#line 339 "inweb/foundation-module/Chapter 2/Memory.w"
    #define CREATE(type_name) (allocate_##type_name())

    
#line 340 "inweb/foundation-module/Chapter 2/Memory.w"
    #define COPY(to, from, type_name) (copy_##type_name(to, from))

    
#line 341 "inweb/foundation-module/Chapter 2/Memory.w"
    #define CREATE_BEFORE(existing, type_name) (allocate_##type_name##_before(existing))

    
#line 342 "inweb/foundation-module/Chapter 2/Memory.w"
    #define DESTROY(this, type_name) (deallocate_##type_name(this))

    
#line 343 "inweb/foundation-module/Chapter 2/Memory.w"
    #define FIRST_OBJECT(type_name) ((type_name *) alloc_status[type_name##_CLASS].first_in_memory)

    
#line 344 "inweb/foundation-module/Chapter 2/Memory.w"
    #define LAST_OBJECT(type_name) ((type_name *) alloc_status[type_name##_CLASS].last_in_memory)

    
#line 345 "inweb/foundation-module/Chapter 2/Memory.w"
    #define NEXT_OBJECT(this, type_name) ((type_name *) (this->next_structure))

    
#line 346 "inweb/foundation-module/Chapter 2/Memory.w"
    #define PREV_OBJECT(this, type_name) ((type_name *) (this->prev_structure))

    
#line 347 "inweb/foundation-module/Chapter 2/Memory.w"
    #define NUMBER_CREATED(type_name) (alloc_status[type_name##_CLASS].objects_count)

    
#line 353 "inweb/foundation-module/Chapter 2/Memory.w"
    #define LOOP_OVER(var, type_name)\
    	for (var=FIRST_OBJECT(type_name); var != NULL; var = NEXT_OBJECT(var, type_name))

    
#line 355 "inweb/foundation-module/Chapter 2/Memory.w"
    #define LOOP_BACKWARDS_OVER(var, type_name)\
    	for (var=LAST_OBJECT(type_name); var != NULL; var = PREV_OBJECT(var, type_name))

    
#line 367 "inweb/foundation-module/Chapter 2/Memory.w"
    #define NEW_OBJECT(type_name) ((type_name *) Memory__allocate(type_name##_CLASS, sizeof(type_name)))

    
#line 369 "inweb/foundation-module/Chapter 2/Memory.w"
    #define DECLARE_CLASS(type_name) DECLARE_CLASS_WITH_ID(type_name, type_name##_CLASS)

    
#line 371 "inweb/foundation-module/Chapter 2/Memory.w"
    #define DECLARE_CLASS_WITH_ID(type_name, id_name)\
    MAKE_REFERENCE_ROUTINES(type_name, id_name)\
    type_name *allocate_##type_name(void) {\
    	LOCK_MUTEX(memory_single_allocation_mutex);\
    	alloc_status[id_name].name_of_type = #type_name;\
    	type_name *prev_obj = LAST_OBJECT(type_name);\
    	type_name *new_obj = Memory__allocate(type_name##_CLASS, sizeof(type_name));\
    	new_obj->allocation_id = alloc_status[id_name].objects_allocated-1;\
    	new_obj->next_structure = NULL;\
    	if (prev_obj != NULL)\
    		prev_obj->next_structure = (void *) new_obj;\
    	new_obj->prev_structure = prev_obj;\
    	alloc_status[id_name].objects_count++;\
    	UNLOCK_MUTEX(memory_single_allocation_mutex);\
    	return new_obj;\
    }\
    void deallocate_##type_name(type_name *kill_me) {\
    	LOCK_MUTEX(memory_single_allocation_mutex);\
    	type_name *prev_obj = PREV_OBJECT(kill_me, type_name);\
    	type_name *next_obj = NEXT_OBJECT(kill_me, type_name);\
    	if (prev_obj == NULL) {\
    		alloc_status[id_name].first_in_memory = next_obj;\
    	} else {\
    		prev_obj->next_structure = next_obj;\
    	}\
    	if (next_obj == NULL) {\
    		alloc_status[id_name].last_in_memory = prev_obj;\
    	} else {\
    		next_obj->prev_structure = prev_obj;\
    	}\
    	alloc_status[id_name].objects_count--;\
    	UNLOCK_MUTEX(memory_single_allocation_mutex);\
    }\
    type_name *allocate_##type_name##_before(type_name *existing) {\
    	LOCK_MUTEX(memory_single_allocation_mutex);\
    	type_name *new_obj = allocate_##type_name();\
    	deallocate_##type_name(new_obj);\
    	new_obj->prev_structure = existing->prev_structure;\
    	if (existing->prev_structure != NULL)\
    		((type_name *) existing->prev_structure)->next_structure = new_obj;\
    	else alloc_status[id_name].first_in_memory = (void *) new_obj;\
    	new_obj->next_structure = existing;\
    	existing->prev_structure = new_obj;\
    	alloc_status[id_name].objects_count++;\
    	UNLOCK_MUTEX(memory_single_allocation_mutex);\
    	return new_obj;\
    }\
    void copy_##type_name(type_name *to, type_name *from) {\
    	LOCK_MUTEX(memory_single_allocation_mutex);\
    	type_name *prev_obj = to->prev_structure;\
    	type_name *next_obj = to->next_structure;\
    	int aid = to->allocation_id;\
    	*to = *from;\
    	to->allocation_id = aid;\
    	to->next_structure = next_obj;\
    	to->prev_structure = prev_obj;\
    	UNLOCK_MUTEX(memory_single_allocation_mutex);\
    }

    
#line 437 "inweb/foundation-module/Chapter 2/Memory.w"
    #define DECLARE_CLASS_ALLOCATED_IN_ARRAYS(type_name, NO_TO_ALLOCATE_TOGETHER)\
    MAKE_REFERENCE_ROUTINES(type_name, type_name##_CLASS)\
    typedef struct type_name##_array {\
    	int used;\
    	struct type_name array[NO_TO_ALLOCATE_TOGETHER];\
    	CLASS_DEFINITION\
    } type_name##_array;\
    int type_name##_array_CLASS = type_name##_CLASS; \
    DECLARE_CLASS_WITH_ID(type_name##_array, type_name##_CLASS)\
    type_name##_array *next_##type_name##_array = NULL;\
    struct type_name *allocate_##type_name(void) {\
    	LOCK_MUTEX(memory_array_allocation_mutex);\
    	if ((next_##type_name##_array == NULL) ||\
    		(next_##type_name##_array->used >= NO_TO_ALLOCATE_TOGETHER)) {\
    		alloc_status[type_name##_array_CLASS].no_allocated_together = NO_TO_ALLOCATE_TOGETHER;\
    		next_##type_name##_array = allocate_##type_name##_array();\
    		next_##type_name##_array->used = 0;\
    	}\
    	type_name *rv = &(next_##type_name##_array->array[next_##type_name##_array->used++]);\
    	UNLOCK_MUTEX(memory_array_allocation_mutex);\
    	return rv;\
    }

    
#line 464 "inweb/foundation-module/Chapter 2/Memory.w"
    #define STREAM_MREASON 0

    
#line 465 "inweb/foundation-module/Chapter 2/Memory.w"
    #define FILENAME_STORAGE_MREASON 1

    
#line 466 "inweb/foundation-module/Chapter 2/Memory.w"
    #define STRING_STORAGE_MREASON 2

    
#line 467 "inweb/foundation-module/Chapter 2/Memory.w"
    #define DICTIONARY_MREASON 3

    
#line 468 "inweb/foundation-module/Chapter 2/Memory.w"
    #define ARRAY_SORTING_MREASON 4

    
#line 740 "inweb/foundation-module/Chapter 2/Memory.w"
    #define NULL_GENERAL_POINTER (Memory__store_gp_null())

    
#line 741 "inweb/foundation-module/Chapter 2/Memory.w"
    #define GENERAL_POINTER_IS_NULL(gp) (Memory__test_gp_null(gp))

    
#line 765 "inweb/foundation-module/Chapter 2/Memory.w"
    #define COMPARE_GENERAL_POINTERS(gp1, gp2)\
    	(gp1.pointer_to_data == gp2.pointer_to_data)

    
#line 768 "inweb/foundation-module/Chapter 2/Memory.w"
    #define GENERAL_POINTER_AS_INT(gp) \
    	((pointer_sized_int) gp.pointer_to_data)

    
#line 777 "inweb/foundation-module/Chapter 2/Memory.w"
    #define MAKE_REFERENCE_ROUTINES(type_name, id_code)\
    general_pointer STORE_POINTER_##type_name(type_name *data) {\
    	general_pointer gp;\
    	gp.pointer_to_data = (void *) data;\
    	gp.run_time_type_code = id_code;\
    	return gp;\
    }\
    type_name *RETRIEVE_POINTER_##type_name(general_pointer gp) {\
    	if (gp.run_time_type_code != id_code) {\
    		LOG("Wanted ID code %d, found %d\n", id_code, gp.run_time_type_code);\
    		WRITE_TO(STDERR, "Wanted ID code %d, found %d\n", id_code, gp.run_time_type_code);\
    		internal_error("attempt to retrieve wrong pointer type as " #type_name);\
    	}\
    	return (type_name *) gp.pointer_to_data;\
    }\
    general_pointer PASS_POINTER_##type_name(general_pointer gp) {\
    	if (gp.run_time_type_code != id_code) {\
    		LOG("Wanted ID code %d, found %d\n", id_code, gp.run_time_type_code);\
    		WRITE_TO(STDERR, "Wanted ID code %d, found %d\n", id_code, gp.run_time_type_code);\
    		internal_error("attempt to pass wrong pointer type as " #type_name);\
    	}\
    	return gp;\
    }\
    int VALID_POINTER_##type_name(general_pointer gp) {\
    	if (gp.run_time_type_code == id_code) return TRUE;\
    	return FALSE;\
    }

    
#line 8 "inweb/foundation-module/Chapter 2/Locales.w"
    #define SHELL_LOCALE 0

    
#line 9 "inweb/foundation-module/Chapter 2/Locales.w"
    #define CONSOLE_LOCALE 1

    
#line 26 "inweb/foundation-module/Chapter 2/Streams.w"
    #define NEWLINE_IN_STRING ((char) 0x7f) 

    
#line 75 "inweb/foundation-module/Chapter 2/Streams.w"
    #define OUTPUT_STREAM text_stream *OUT 

    
#line 89 "inweb/foundation-module/Chapter 2/Streams.w"
    #define STDOUT Streams__get_stdout()

    
#line 90 "inweb/foundation-module/Chapter 2/Streams.w"
    #define STDERR Streams__get_stderr()

    
#line 97 "inweb/foundation-module/Chapter 2/Streams.w"
    #define PUT(c) Streams__putc(c, OUT)

    
#line 99 "inweb/foundation-module/Chapter 2/Streams.w"
    #define PUT_TO(stream, c) Streams__putc(c, stream)

    
#line 105 "inweb/foundation-module/Chapter 2/Streams.w"
    #define INDENT Streams__indent(OUT);

    
#line 106 "inweb/foundation-module/Chapter 2/Streams.w"
    #define STREAM_INDENT(x) Streams__indent(x);

    
#line 107 "inweb/foundation-module/Chapter 2/Streams.w"
    #define OUTDENT Streams__outdent(OUT);

    
#line 108 "inweb/foundation-module/Chapter 2/Streams.w"
    #define STREAM_OUTDENT(x) Streams__outdent(x);

    
#line 109 "inweb/foundation-module/Chapter 2/Streams.w"
    #define SET_INDENT(N) Streams__set_indentation(OUT, N);

    
#line 134 "inweb/foundation-module/Chapter 2/Streams.w"
    #define TEMPORARY_TEXT(T) \
    	inchar32_t T##_dest[2048];\
    	text_stream T##_stream_structure = Streams__new_buffer(2048, T##_dest);\
    	text_stream *T = &T##_stream_structure;

    
#line 139 "inweb/foundation-module/Chapter 2/Streams.w"
    #define DISCARD_TEXT(T) \
    	STREAM_CLOSE(T);

    
#line 152 "inweb/foundation-module/Chapter 2/Streams.w"
    #define STREAM_OPEN_TO_FILE(new, fn, enc) Streams__open_to_file(new, fn, enc)

    
#line 154 "inweb/foundation-module/Chapter 2/Streams.w"
    #define STREAM_OPEN_TO_FILE_APPEND(new, fn, enc) Streams__open_to_file_append(new, fn, enc)

    
#line 156 "inweb/foundation-module/Chapter 2/Streams.w"
    #define STREAM_OPEN_IN_MEMORY(new) Streams__open_to_memory(new, 20480)

    
#line 158 "inweb/foundation-module/Chapter 2/Streams.w"
    #define STREAM_CLOSE(stream) Streams__close(stream)

    
#line 167 "inweb/foundation-module/Chapter 2/Streams.w"
    #define STREAM_FLUSH(stream) Streams__flush(stream)

    
#line 177 "inweb/foundation-module/Chapter 2/Streams.w"
    #define STREAM_EXTENT(x) Streams__get_position(x)

    
#line 185 "inweb/foundation-module/Chapter 2/Streams.w"
    #define STREAM_MUST_BE_IN_MEMORY(x) \
    	if ((x != NULL) && (x->write_to_memory == NULL))\
    		internal_error("text_stream not in memory");

    
#line 191 "inweb/foundation-module/Chapter 2/Streams.w"
    #define STREAM_BACKSPACE(x) Streams__set_position(x, Streams__get_position(x) - 1)

    
#line 193 "inweb/foundation-module/Chapter 2/Streams.w"
    #define STREAM_ERASE_BACK_TO(start_position) Streams__set_position(OUT, start_position)

    
#line 200 "inweb/foundation-module/Chapter 2/Streams.w"
    #define STREAM_MOST_RECENT_CHAR(x) Streams__latest(x)

    
#line 202 "inweb/foundation-module/Chapter 2/Streams.w"
    #define STREAM_COPY(to, from) Streams__copy(to, from)

    
#line 216 "inweb/foundation-module/Chapter 2/Streams.w"
    #define MALLOCED_STRF 0x00000001 

    
#line 217 "inweb/foundation-module/Chapter 2/Streams.w"
    #define USES_XML_ESCAPES_STRF 0x00000002 

    
#line 218 "inweb/foundation-module/Chapter 2/Streams.w"
    #define USES_LOG_ESCAPES_STRF 0x00000004 

    
#line 219 "inweb/foundation-module/Chapter 2/Streams.w"
    #define INDENT_PENDING_STRF 0x00000008 

    
#line 220 "inweb/foundation-module/Chapter 2/Streams.w"
    #define FILE_ENCODING_ISO_STRF 0x00000010 

    
#line 221 "inweb/foundation-module/Chapter 2/Streams.w"
    #define FILE_ENCODING_UTF8_STRF 0x00000020 

    
#line 222 "inweb/foundation-module/Chapter 2/Streams.w"
    #define ECHO_BYTES_STRF 0x00000080 

    
#line 223 "inweb/foundation-module/Chapter 2/Streams.w"
    #define FOR_RE_STRF 0x00000100 

    
#line 224 "inweb/foundation-module/Chapter 2/Streams.w"
    #define FOR_TT_STRF 0x00000200 

    
#line 225 "inweb/foundation-module/Chapter 2/Streams.w"
    #define FOR_CO_STRF 0x00000400 

    
#line 226 "inweb/foundation-module/Chapter 2/Streams.w"
    #define FOR_FI_STRF 0x00000800 

    
#line 227 "inweb/foundation-module/Chapter 2/Streams.w"
    #define FOR_OM_STRF 0x00001000 

    
#line 228 "inweb/foundation-module/Chapter 2/Streams.w"
    #define USES_I6_ESCAPES_STRF 0x00002000 

    
#line 229 "inweb/foundation-module/Chapter 2/Streams.w"
    #define READ_ONLY_STRF 0x00008000

    
#line 231 "inweb/foundation-module/Chapter 2/Streams.w"
    #define INDENTATION_BASE_STRF 0x00010000 

    
#line 232 "inweb/foundation-module/Chapter 2/Streams.w"
    #define INDENTATION_MASK_STRF 0x0FFF0000 

    
#line 248 "inweb/foundation-module/Chapter 2/Streams.w"
    #define STREAM_USES_UTF8(x) ((x)?((x->stream_flags) & FILE_ENCODING_UTF8_STRF):FALSE)

    
#line 255 "inweb/foundation-module/Chapter 2/Streams.w"
    #define SPACE_AT_END_OF_STREAM 6

    
#line 22 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
    #define VACANT_ECAT 0		

    
#line 23 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
    #define POINTER_ECAT 1		

    
#line 24 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
    #define INTSIZED_ECAT 2		

    
#line 25 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
    #define WORDING_ECAT 3		

    
#line 26 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
    #define DIRECT_ECAT 4		

    
#line 275 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
    #define REGISTER_WRITER(c, f) Writers__register_logger(c, &f##_writer);

    
#line 276 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
    #define COMPILE_WRITER(t, f)\
    	void f##_writer(text_stream *format, void *obj) { text_stream *SDL = DL; DL = format; if (DL) f((t) obj); DL = SDL; }

    
#line 279 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
    #define REGISTER_WRITER_I(c, f) Writers__register_logger_I(c, &f##_writer);

    
#line 280 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
    #define COMPILE_WRITER_I(t, f)\
    	void f##_writer(text_stream *format, int I) { text_stream *SDL = DL; DL = format; if (DL) f((t) I); DL = SDL; }

    
#line 41 "inweb/foundation-module/Chapter 2/Methods.w"
    #define UNUSED_METHOD_ID_MTID 1

    
#line 50 "inweb/foundation-module/Chapter 2/Methods.w"
    #define INT_METHOD_TYPE(id, args...)\
    	typedef int (*id##_type)(args);

    
#line 52 "inweb/foundation-module/Chapter 2/Methods.w"
    #define VOID_METHOD_TYPE(id, args...)\
    	typedef void (*id##_type)(args);

    
#line 63 "inweb/foundation-module/Chapter 2/Methods.w"
    #define METHOD_ADD(upon, id, func)\
    	Methods__add(upon->methods, id, (void *) &func);

    
#line 119 "inweb/foundation-module/Chapter 2/Methods.w"
    #define INT_METHOD_CALL(rval, upon, id, args...) {\
    	rval = FALSE;\
    	for (method *M = upon?(upon->methods->first_method):NULL; M; M = M->next_method)\
    		if (M->method_id == id) {\
    			int method_rval_ = (*((id##_type) (M->method_function)))(upon, args);\
    			if (method_rval_) {\
    				rval = method_rval_;\
    				break;\
    			}\
    		}\
    }

    
#line 130 "inweb/foundation-module/Chapter 2/Methods.w"
    #define INT_METHOD_CALL_WITHOUT_ARGUMENTS(rval, upon, id) {\
    	rval = FALSE;\
    	for (method *M = upon?(upon->methods->first_method):NULL; M; M = M->next_method)\
    		if (M->method_id == id) {\
    			int method_rval_ = (*((id##_type) (M->method_function)))(upon);\
    			if (method_rval_) {\
    				rval = method_rval_;\
    				break;\
    			}\
    		}\
    }

    
#line 141 "inweb/foundation-module/Chapter 2/Methods.w"
    #define VOID_METHOD_CALL(upon, id, args...)\
    	for (method *M = upon?(upon->methods->first_method):NULL; M; M = M->next_method)\
    		if (M->method_id == id)\
    			(*((id##_type) (M->method_function)))(upon, args);

    
#line 145 "inweb/foundation-module/Chapter 2/Methods.w"
    #define VOID_METHOD_CALL_WITHOUT_ARGUMENTS(upon, id)\
    	for (method *M = upon?(upon->methods->first_method):NULL; M; M = M->next_method)\
    		if (M->method_id == id)\
    			(*((id##_type) (M->method_function)))(upon);

    
#line 12 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
    #define NO_LL_EARLY_ITEMS 32

    
#line 178 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
    #define NEW_LINKED_LIST(T) \
    	(LinkedLists__new())

    
#line 181 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
    #define FIRST_ITEM_IN_LINKED_LIST(T, L)\
    	(LinkedLists__first(L))

    
#line 184 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
    #define ENTRY_IN_LINKED_LIST(N, T, L)\
    	((T *) (LinkedLists__entry(N, L)))

    
#line 187 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
    #define DELETE_FROM_LINKED_LIST(N, T, L)\
    	((T *) (LinkedLists__delete(N, L)))

    
#line 190 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
    #define LAST_ITEM_IN_LINKED_LIST(T, L)\
    	(LinkedLists__last(L))

    
#line 193 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
    #define NEXT_ITEM_IN_LINKED_LIST(I, T)\
    	(LinkedLists__next(I))

    
#line 196 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
    #define CONTENT_IN_ITEM(I, T)\
    	((T *) (LinkedLists__content(I)))

    
#line 199 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
    #define ADD_TO_LINKED_LIST(I, T, L)\
    	LinkedLists__add(L, (void *) (I), TRUE)

    
#line 202 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
    #define FIRST_IN_LINKED_LIST(T, L)\
    	((T *) (LinkedLists__content(LinkedLists__first(L))))

    
#line 205 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
    #define LAST_IN_LINKED_LIST(T, L)\
    	((T *) (LinkedLists__content(LinkedLists__last(L))))

    
#line 216 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
    #define LOOP_OVER_LINKED_LIST(P, T, L)\
    	for (linked_list_item *P##_item = (P = FIRST_IN_LINKED_LIST(T, L), FIRST_ITEM_IN_LINKED_LIST(T, L));\
    		P##_item;\
    		P##_item = (P = CONTENT_IN_ITEM(NEXT_ITEM_IN_LINKED_LIST(P##_item, T), T), NEXT_ITEM_IN_LINKED_LIST(P##_item, T)))

    
#line 232 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
    #define lifo_stack linked_list

    
#line 236 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
    #define NEW_LIFO_STACK(T) \
    	(LinkedLists__new())

    
#line 239 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
    #define PUSH_TO_LIFO_STACK(I, T, L)\
    	LinkedLists__add((L), (void *) (I), FALSE)

    
#line 242 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
    #define PULL_FROM_LIFO_STACK(T, L)\
    	((T *) LinkedLists__remove_from_front(L))

    
#line 245 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
    #define POP_LIFO_STACK(T, L)\
    	(LinkedLists__remove_from_front(L))

    
#line 248 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
    #define TOP_OF_LIFO_STACK(T, L)\
    	FIRST_IN_LINKED_LIST(T, L)

    
#line 251 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
    #define LIFO_STACK_EMPTY(T, L)\
    	((LinkedLists__len(L) == 0)?TRUE:FALSE)

    
#line 254 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
    #define LOOP_DOWN_LIFO_STACK(P, T, L)\
    	LOOP_OVER_LINKED_LIST(P, T, L)

    
#line 87 "inweb/foundation-module/Chapter 3/Error Messages.w"
    #define internal_error(message) Errors__internal_error_handler(NULL, message, __FILE__, __LINE__)

    
#line 24 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
    #define NO_CLSUB 0

    
#line 25 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
    #define NO_COMMAND_CLSUB 1

    
#line 95 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
    #define ACTION_CLSF 1

    
#line 96 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
    #define BOOLEAN_ON_CLSF 2

    
#line 97 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
    #define BOOLEAN_OFF_CLSF 3

    
#line 98 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
    #define NUMERICAL_CLSF 4

    
#line 99 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
    #define TEXTUAL_CLSF 5

    
#line 104 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
    #define NO_CLSG 0

    
#line 105 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
    #define FOUNDATION_CLSG 1

    
#line 238 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
    #define BOGUS_CLSN -12345678 

    
#line 214 "inweb/foundation-module/Chapter 3/Filenames.w"
    #define FORMAT_PERHAPS_HTML 1

    
#line 215 "inweb/foundation-module/Chapter 3/Filenames.w"
    #define FORMAT_PERHAPS_JPEG 2

    
#line 216 "inweb/foundation-module/Chapter 3/Filenames.w"
    #define FORMAT_PERHAPS_PNG 3

    
#line 217 "inweb/foundation-module/Chapter 3/Filenames.w"
    #define FORMAT_PERHAPS_OGG 4

    
#line 218 "inweb/foundation-module/Chapter 3/Filenames.w"
    #define FORMAT_PERHAPS_AIFF 5

    
#line 219 "inweb/foundation-module/Chapter 3/Filenames.w"
    #define FORMAT_PERHAPS_MIDI 6

    
#line 220 "inweb/foundation-module/Chapter 3/Filenames.w"
    #define FORMAT_PERHAPS_MOD 7

    
#line 221 "inweb/foundation-module/Chapter 3/Filenames.w"
    #define FORMAT_PERHAPS_GLULX 8

    
#line 222 "inweb/foundation-module/Chapter 3/Filenames.w"
    #define FORMAT_PERHAPS_ZCODE 9

    
#line 223 "inweb/foundation-module/Chapter 3/Filenames.w"
    #define FORMAT_PERHAPS_SVG 10

    
#line 224 "inweb/foundation-module/Chapter 3/Filenames.w"
    #define FORMAT_PERHAPS_GIF 11

    
#line 225 "inweb/foundation-module/Chapter 3/Filenames.w"
    #define FORMAT_PERHAPS_MP3 12

    
#line 226 "inweb/foundation-module/Chapter 3/Filenames.w"
    #define FORMAT_UNRECOGNISED 0

    
#line 102 "inweb/foundation-module/Chapter 3/Shell.w"
    #define SPOOL_LENGTH 4*8*MAX_FILENAME_LENGTH

    
#line 97 "inweb/foundation-module/Chapter 3/Time.w"
    #define CHRISTMAS_FEAST 1

    
#line 98 "inweb/foundation-module/Chapter 3/Time.w"
    #define EASTER_FEAST 2

    
#line 99 "inweb/foundation-module/Chapter 3/Time.w"
    #define NON_FEAST 3

    
#line 17 "inweb/foundation-module/Chapter 4/C Strings.w"
    #define MAX_STRING_LENGTH 8*1024

    
#line 214 "inweb/foundation-module/Chapter 4/String Manipulation.w"
    #define LOOP_THROUGH_TEXT(P, ST)\
    	for (string_position P = Str__start(ST); P.index < Str__len(P.S); P.index++)

    
#line 217 "inweb/foundation-module/Chapter 4/String Manipulation.w"
    #define LOOP_BACKWARDS_THROUGH_TEXT(P, ST)\
    	for (string_position P = Str__back(Str__end(ST)); P.index >= 0; P.index--)

    
#line 99 "inweb/foundation-module/Chapter 4/Textual Tables.w"
    #define MAX_TEXTUAL_TABLE_COL_WIDTHS 100

    
#line 134 "inweb/foundation-module/Chapter 4/Text Files.w"
    #define CH32EOF 0xFFFFFFFFU 

    
#line 237 "inweb/foundation-module/Chapter 4/Text Files.w"
    #define NONE_UFBHM 1

    
#line 238 "inweb/foundation-module/Chapter 4/Text Files.w"
    #define ZSCII_UFBHM 2

    
#line 239 "inweb/foundation-module/Chapter 4/Text Files.w"
    #define UNICODE_UFBHM 3

    
#line 25 "inweb/foundation-module/Chapter 4/Preprocessor.w"
    #define PROTECTED_OPEN_BRACE_PPCHAR 0x25A0

    
#line 26 "inweb/foundation-module/Chapter 4/Preprocessor.w"
    #define PROTECTED_CLOSE_BRACE_PPCHAR 0x25A1

    
#line 27 "inweb/foundation-module/Chapter 4/Preprocessor.w"
    #define PROTECTED_BLANK_PPCHAR 0x25A2

    
#line 57 "inweb/foundation-module/Chapter 4/Preprocessor.w"
    #define MAX_PREPROCESSOR_LOOP_DEPTH 8

    
#line 596 "inweb/foundation-module/Chapter 4/Preprocessor.w"
    #define MAX_PP_MACRO_PARAMETERS 8

    
#line 597 "inweb/foundation-module/Chapter 4/Preprocessor.w"
    #define MAX_PP_MACRO_LINES 128

    
#line 32 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
    #define TRIE_START -1 

    
#line 33 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
    #define TRIE_END -2 

    
#line 34 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
    #define TRIE_ANYTHING 10003 

    
#line 35 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
    #define TRIE_ANY_GROUP 10001 

    
#line 36 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
    #define TRIE_NOT_GROUP 10002 

    
#line 37 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
    #define TRIE_STOP -3 

    
#line 39 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
    #define MAX_TRIE_GROUP_SIZE 26 

    
#line 74 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
    #define MAX_TRIE_REWIND 10 

    
#line 48 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
    #define NO_FSMEVENT 0

    
#line 49 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
    #define AGAIN_FSMEVENT 1

    
#line 124 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
    #define MAX_FSM_TRANSITIONS 32

    
#line 104 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
    #define MAX_BRACKETED_SUBEXPRESSIONS 5 

    
#line 123 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
    #define MATCH_TEXT_INITIAL_ALLOCATION 64

    
#line 337 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
    #define ANY_CHARCLASS 1

    
#line 338 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
    #define DIGIT_CHARCLASS 2

    
#line 339 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
    #define WHITESPACE_CHARCLASS 3

    
#line 340 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
    #define NONWHITESPACE_CHARCLASS 4

    
#line 341 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
    #define IDENTIFIER_CHARCLASS 5

    
#line 342 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
    #define PREFORM_CHARCLASS 6

    
#line 343 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
    #define PREFORMC_CHARCLASS 7

    
#line 344 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
    #define LITERAL_CHARCLASS 8

    
#line 345 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
    #define TAB_CHARCLASS 9

    
#line 346 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
    #define QUOTE_CHARCLASS 10

    
#line 347 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
    #define NEWLINE_CHARCLASS 11

    
#line 348 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
    #define BEGIN_CONTENT_CHARCLASS 12

    
#line 349 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
    #define END_CONTENT_CHARCLASS 13

    
#line 433 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
    #define REP_REPEATING 1

    
#line 434 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
    #define REP_ATSTART 2

    
#line 37 "inweb/foundation-module/Chapter 4/JSON.w"
    #define NUMBER_JSONTYPE 1

    
#line 38 "inweb/foundation-module/Chapter 4/JSON.w"
    #define DOUBLE_JSONTYPE 2

    
#line 39 "inweb/foundation-module/Chapter 4/JSON.w"
    #define STRING_JSONTYPE 3

    
#line 40 "inweb/foundation-module/Chapter 4/JSON.w"
    #define BOOLEAN_JSONTYPE 4

    
#line 41 "inweb/foundation-module/Chapter 4/JSON.w"
    #define ARRAY_JSONTYPE 5

    
#line 42 "inweb/foundation-module/Chapter 4/JSON.w"
    #define OBJECT_JSONTYPE 6

    
#line 43 "inweb/foundation-module/Chapter 4/JSON.w"
    #define NULL_JSONTYPE 7

    
#line 44 "inweb/foundation-module/Chapter 4/JSON.w"
    #define ERROR_JSONTYPE 8

    
#line 37 "inweb/foundation-module/Chapter 5/HTML.w"
    #define tag_error(x) {\
    	LOG("Tag error: %s\n", x);\
    	HTML_tag *ht;\
    	int i = 1;\
    	LOG("HTML tag stack:\n");\
    	LOOP_DOWN_LIFO_STACK(ht, HTML_tag, hs->tag_stack) {\
    		LOG("    %d. %s (opened at line %d of '%s')\n", i++,\
    			ht->tag_name, ht->from_line, ht->from_filename);\
    	}\
    	LOG("\n\n");\
    }

    
#line 128 "inweb/foundation-module/Chapter 5/HTML.w"
    #define HTML_TAG(tag) HTML__tag(OUT, tag, NULL);

    
#line 129 "inweb/foundation-module/Chapter 5/HTML.w"
    #define HTML_OPEN(tag) HTML__open(OUT, tag, NULL, __FILE__, __LINE__);

    
#line 130 "inweb/foundation-module/Chapter 5/HTML.w"
    #define HTML_CLOSE(tag) HTML__close(OUT, tag, __FILE__, __LINE__);

    
#line 647 "inweb/foundation-module/Chapter 5/HTML.w"
    #define CORNER_SIZE 8 

    
#line 648 "inweb/foundation-module/Chapter 5/HTML.w"
    #define ROUND_BOX_TOP 1

    
#line 649 "inweb/foundation-module/Chapter 5/HTML.w"
    #define ROUND_BOX_BOTTOM 2

    
#line 909 "inweb/foundation-module/Chapter 5/HTML.w"
    #define SOURCE_REF_CHAR L'\xf0'

    
#line 910 "inweb/foundation-module/Chapter 5/HTML.w"
    #define FORCE_NEW_PARA_CHAR L'\xd0'

    
#line 277 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define DOCUMENT_MIT 1

    
#line 278 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define VOLUME_MIT 2

    
#line 279 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define FILE_MIT 3

    
#line 285 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define BLOCK_QUOTE_MIT 4

    
#line 286 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define ALERT_MIT 5

    
#line 287 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define UNORDERED_LIST_MIT 6

    
#line 288 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define ORDERED_LIST_MIT 7

    
#line 289 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define UNORDERED_LIST_ITEM_MIT 8

    
#line 290 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define ORDERED_LIST_ITEM_MIT 9

    
#line 297 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define PARAGRAPH_MIT 10

    
#line 298 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define THEMATIC_MIT 11

    
#line 299 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define HEADING_MIT 12

    
#line 300 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define CODE_BLOCK_MIT 13

    
#line 301 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define HTML_MIT 14

    
#line 302 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define EMPTY_MIT 15

    
#line 308 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define MATERIAL_MIT 16

    
#line 312 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define PLAIN_MIT 17

    
#line 313 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define LINE_BREAK_MIT 18

    
#line 314 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define SOFT_BREAK_MIT 19

    
#line 316 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define EMPHASIS_MIT 20

    
#line 317 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define STRONG_MIT 21

    
#line 318 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define CODE_MIT 22

    
#line 320 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define URI_AUTOLINK_MIT 23

    
#line 321 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define EMAIL_AUTOLINK_MIT 24

    
#line 322 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define INLINE_HTML_MIT 25

    
#line 324 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define LINK_MIT 26

    
#line 325 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define IMAGE_MIT 27

    
#line 329 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define LINK_DEST_MIT 28

    
#line 330 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define LINK_TITLE_MIT 29

    
#line 334 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define TABLE_MIT 30

    
#line 335 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define TABLE_COLUMN_MIT 31

    
#line 336 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define TABLE_ROW_MIT 32

    
#line 337 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define TICKBOX_MIT 33

    
#line 338 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define STRIKETHROUGH_MIT 34

    
#line 339 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define XMPP_AUTOLINK_MIT 35

    
#line 343 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define TEX_MIT 36

    
#line 344 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define DISPLAYED_TEX_MIT 37

    
#line 345 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define INWEB_LINK_MIT 38

    
#line 346 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define FOOTNOTE_BODY_MIT 39

    
#line 747 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define NOTE_GHALERTFORM 1

    
#line 748 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define TIP_GHALERTFORM 2

    
#line 749 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define IMPORTANT_GHALERTFORM 3

    
#line 750 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define WARNING_GHALERTFORM 4

    
#line 751 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define CAUTION_GHALERTFORM 5

    
#line 50 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define MAX_MARKDOWN_CONTAINER_DEPTH 128 

    
#line 1599 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define NO_MDINTERPRETATIONS 12 

    
#line 1601 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define WHITESPACE_MDINTERPRETATION 1

    
#line 1602 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define THEMATIC_MDINTERPRETATION 2

    
#line 1603 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define ATX_HEADING_MDINTERPRETATION 3

    
#line 1604 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define SETEXT_UNDERLINE_MDINTERPRETATION 4

    
#line 1605 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define HTML_MDINTERPRETATION 5

    
#line 1606 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define CODE_FENCE_OPEN_MDINTERPRETATION 6

    
#line 1607 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define CODE_FENCE_CLOSE_MDINTERPRETATION 7

    
#line 1608 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define CODE_BLOCK_MDINTERPRETATION 8

    
#line 1609 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define FENCED_CODE_BLOCK_MDINTERPRETATION 9

    
#line 1610 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define HTML_CONTINUATION_MDINTERPRETATION 10

    
#line 1611 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define LAZY_CONTINUATION_MDINTERPRETATION 11

    
#line 1781 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define PRE_MDHTMLC 1

    
#line 1782 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define COMMENT_MDHTMLC 2

    
#line 1783 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define QUERY_MDHTMLC 3

    
#line 1784 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define PLING_MDHTMLC 4

    
#line 1785 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define CDATA_MDHTMLC 5

    
#line 1786 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define MISCSINGLE_MDHTMLC 6

    
#line 1787 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define MISCPAIR_MDHTMLC 7

    
#line 1090 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
    #define ABANDON_LINK(reason) \
    	{ if (tracing_Markdown_parser) { PRINT("Link abandoned: %s\n", reason); }\
    	pos = abandon_at; goto AbandonHope; }

    
#line 1369 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
    #define ASTERISK_EMPHASIS_BIT 1

    
#line 1370 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
    #define UNDERSCORE_EMPHASIS_BIT 2

    
#line 1371 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
    #define TILDE_STRIKETHROUGH_BIT 4

    
#line 1372 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
    #define DOLLAR_TEX_BIT 8

    
#line 1373 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
    #define SLASHSLASH_LINK_BIT 16

    
#line 1503 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
    #define MAX_MD_EMPHASIS_PAIRS (MAX_MD_EMPHASIS_DELIMITERS*MAX_MD_EMPHASIS_DELIMITERS)

    
#line 1548 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
    #define MAX_MD_EMPHASIS_DELIMITERS 10

    
#line 15 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
    #define TAGS_MDRMODE 0x0001     

    
#line 16 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
    #define ESCAPES_MDRMODE 0x0002     

    
#line 17 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
    #define URI_MDRMODE 0x0004     

    
#line 18 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
    #define RAW_MDRMODE 0x0008     

    
#line 19 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
    #define LOOSE_MDRMODE 0x0010     

    
#line 20 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
    #define ENTITIES_MDRMODE 0x0020     

    
#line 21 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
    #define FILTERED_MDRMODE 0x0040     

    
#line 22 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
    #define TOLOWER_MDRMODE 0x0080     

    
#line 23 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
    #define EXAMPLE_BODIES_MDRMODE 0x0100  

    
#line 24 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
    #define EXISTING_PAR_MDRMODE 0x200  

    
#line 695 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
    #define MARKDOWN_URI_HEX(x) {\
    		unsigned int z = (unsigned int) x;\
    		PUT('%');\
    		MDRenderer__hex_digit(OUT, z >> 4);\
    		MDRenderer__hex_digit(OUT, z & 0x0f);\
    	}

    
#line 10 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define MAX_MARKDOWNFEATURES 256

    
#line 119 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define BLOCK_QUOTES_MARKDOWNFEATURE 0

    
#line 120 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define ORDERED_LISTS_MARKDOWNFEATURE 1

    
#line 121 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define UNORDERED_LISTS_MARKDOWNFEATURE 2

    
#line 122 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define INDENTED_CODE_BLOCKS_MARKDOWNFEATURE 3

    
#line 123 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define FENCED_CODE_BLOCKS_MARKDOWNFEATURE 4

    
#line 124 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define HTML_BLOCKS_MARKDOWNFEATURE 5

    
#line 125 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define THEMATIC_MARKERS_MARKDOWNFEATURE 6

    
#line 126 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define ATX_HEADINGS_MARKDOWNFEATURE 7

    
#line 127 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define SETEXT_HEADINGS_MARKDOWNFEATURE 8

    
#line 129 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define WEB_AUTOLINKS_MARKDOWNFEATURE 9

    
#line 130 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define EMAIL_AUTOLINKS_MARKDOWNFEATURE 10

    
#line 131 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define INLINE_HTML_MARKDOWNFEATURE 11

    
#line 132 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define BACKTICKED_CODE_MARKDOWNFEATURE 12

    
#line 133 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define LINKS_MARKDOWNFEATURE 13

    
#line 134 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define IMAGES_MARKDOWNFEATURE 14

    
#line 135 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define ASTERISK_EMPHASIS_MARKDOWNFEATURE 15

    
#line 136 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define UNDERSCORE_EMPHASIS_MARKDOWNFEATURE 16

    
#line 138 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define ENTITIES_MARKDOWNFEATURE 17

    
#line 215 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define STRIKETHROUGH_MARKDOWNFEATURE 18

    
#line 216 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define TABLES_MARKDOWNFEATURE 19

    
#line 217 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define TASK_LIST_ITEMS_MARKDOWNFEATURE 20

    
#line 218 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define EXTENDED_AUTOLINKS_MARKDOWNFEATURE 21

    
#line 219 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define DISALLOWED_RAW_HTML_MARKDOWNFEATURE 22

    
#line 220 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define ALERTS_MARKDOWNFEATURE 23

    
#line 306 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define TEX_MARKDOWNFEATURE 24

    
#line 307 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define ALT_TEX_MARKDOWNFEATURE 25

    
#line 308 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define INWEB_LINKS_MARKDOWNFEATURE 26

    
#line 309 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define ALT_INWEB_LINKS_MARKDOWNFEATURE 27

    
#line 310 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define INWEB_SYNTAX_COLOURING_MARKDOWNFEATURE 28

    
#line 311 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define TEXT_AS_IMAGES_MARKDOWNFEATURE 29

    
#line 312 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define FOOTNOTES_MARKDOWNFEATURE 30

    
#line 313 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define STROKED_CODE_MARKDOWNFEATURE 31

    
#line 411 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define RENDER_MARKDOWN_MTID 2

    
#line 432 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define POST_PHASE_I_MARKDOWN_MTID 3

    
#line 433 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define POST_PHASE_II_MARKDOWN_MTID 4

    
#line 464 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define MULTIFILE_MARKDOWN_MTID 5

    
#line 40 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
    #define FORMATTING_ERRORS_MARKDOWNFEATURE 32

    
#line 41 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
    #define INFORM_ERROR_MARKER_MIT 40

    
#line 84 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
    #define OLD_INDOC_HEADINGS_MARKDOWNFEATURE 33

    
#line 134 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
    #define DESCRIPTIVE_INFORM_HEADINGS_MARKDOWNFEATURE 34

    
#line 307 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
    #define EMBEDDED_EXAMPLES_MARKDOWNFEATURE 35

    
#line 308 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
    #define INFORM_EXAMPLE_HEADING_MIT 41

    
#line 572 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
    #define PASTE_BUTTONS_MARKDOWNFEATURE 36

    
#line 630 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
    #define PHRASE_DEFN_BOXES_MARKDOWNFEATURE 37

    
#line 631 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
    #define PHRASE_HEADER_MIT 42

    
#line 736 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
    #define INDEXING_MARKS_MARKDOWNFEATURE 38

    
#line 737 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
    #define INDEX_MARKER_MIT 43

    
#line 750 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
    #define HEADING_MARKERS_MARKDOWNFEATURE 39

    
#line 751 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
    #define HEADING_MARKER_MIT 44

    
#line 786 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
    #define PARAGRAPH_GATING_MARKDOWNFEATURE 40

    
#line 787 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
    #define GATE_MIT 45

    
#line 862 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
    #define INFORM_SYNTAX_COLOURING_MARKDOWNFEATURE 41

    
#line 59 "inweb/foundation-module/Chapter 7/Version Numbers.w"
    #define SEMVER_NUMBER_DEPTH 3 

    
#line 139 "inweb/foundation-module/Chapter 7/Version Numbers.w"
    #define MMP_SEMVERPART 1

    
#line 140 "inweb/foundation-module/Chapter 7/Version Numbers.w"
    #define PRE_SEMVERPART 2

    
#line 141 "inweb/foundation-module/Chapter 7/Version Numbers.w"
    #define BM_SEMVERPART 3

    
#line 18 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
    #define CLOSED_RANGE_END 1

    
#line 19 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
    #define OPEN_RANGE_END 2

    
#line 20 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
    #define INFINITE_RANGE_END 3

    
#line 21 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
    #define EMPTY_RANGE_END 4

    
#line 8 "inblorb/Chapter 1/Main.w"
    #define PROGRAM_NAME "inblorb"

    
#line 59 "inblorb/Chapter 1/Main.w"
    #define RDES_MREASON 5

    
#line 60 "inblorb/Chapter 1/Main.w"
    #define CHUNK_STORAGE_MREASON 6

    
#line 100 "inblorb/Chapter 1/Main.w"
    #define VERBOSE_CLSW 7

    
#line 101 "inblorb/Chapter 1/Main.w"
    #define PROJECT_CLSW 8

    
#line 17 "inblorb/Chapter 1/Blurb Parser.w"
    #define author_COMMAND 0

    
#line 18 "inblorb/Chapter 1/Blurb Parser.w"
    #define auxiliary_COMMAND 1

    
#line 19 "inblorb/Chapter 1/Blurb Parser.w"
    #define base64_COMMAND 2

    
#line 20 "inblorb/Chapter 1/Blurb Parser.w"
    #define copy_pictures_COMMAND 3

    
#line 21 "inblorb/Chapter 1/Blurb Parser.w"
    #define copy_sounds_COMMAND 4

    
#line 22 "inblorb/Chapter 1/Blurb Parser.w"
    #define copyright_COMMAND 5

    
#line 23 "inblorb/Chapter 1/Blurb Parser.w"
    #define cover_COMMAND 6

    
#line 24 "inblorb/Chapter 1/Blurb Parser.w"
    #define css_COMMAND 7

    
#line 25 "inblorb/Chapter 1/Blurb Parser.w"
    #define data_COMMAND 8

    
#line 26 "inblorb/Chapter 1/Blurb Parser.w"
    #define data_text_COMMAND 9

    
#line 27 "inblorb/Chapter 1/Blurb Parser.w"
    #define ifiction_COMMAND 10

    
#line 28 "inblorb/Chapter 1/Blurb Parser.w"
    #define ifiction_public_COMMAND 11

    
#line 29 "inblorb/Chapter 1/Blurb Parser.w"
    #define ifiction_file_COMMAND 12

    
#line 30 "inblorb/Chapter 1/Blurb Parser.w"
    #define interpreter_COMMAND 13

    
#line 31 "inblorb/Chapter 1/Blurb Parser.w"
    #define js_resource_map_COMMAND 14

    
#line 32 "inblorb/Chapter 1/Blurb Parser.w"
    #define palette_COMMAND 15

    
#line 33 "inblorb/Chapter 1/Blurb Parser.w"
    #define palette_16_bit_COMMAND 16

    
#line 34 "inblorb/Chapter 1/Blurb Parser.w"
    #define palette_32_bit_COMMAND 17

    
#line 35 "inblorb/Chapter 1/Blurb Parser.w"
    #define picture_scaled_COMMAND 18

    
#line 36 "inblorb/Chapter 1/Blurb Parser.w"
    #define picture_COMMAND 19

    
#line 37 "inblorb/Chapter 1/Blurb Parser.w"
    #define picture_text_COMMAND 20

    
#line 38 "inblorb/Chapter 1/Blurb Parser.w"
    #define picture_noid_COMMAND 21

    
#line 39 "inblorb/Chapter 1/Blurb Parser.w"
    #define picture_with_alt_text_COMMAND 22

    
#line 40 "inblorb/Chapter 1/Blurb Parser.w"
    #define placeholder_COMMAND 23

    
#line 41 "inblorb/Chapter 1/Blurb Parser.w"
    #define project_folder_COMMAND 24

    
#line 42 "inblorb/Chapter 1/Blurb Parser.w"
    #define release_COMMAND 25

    
#line 43 "inblorb/Chapter 1/Blurb Parser.w"
    #define release_file_COMMAND 26

    
#line 44 "inblorb/Chapter 1/Blurb Parser.w"
    #define release_file_from_COMMAND 27

    
#line 45 "inblorb/Chapter 1/Blurb Parser.w"
    #define release_source_COMMAND 28

    
#line 46 "inblorb/Chapter 1/Blurb Parser.w"
    #define release_to_COMMAND 29

    
#line 47 "inblorb/Chapter 1/Blurb Parser.w"
    #define resolution_max_COMMAND 30

    
#line 48 "inblorb/Chapter 1/Blurb Parser.w"
    #define resolution_min_max_COMMAND 31

    
#line 49 "inblorb/Chapter 1/Blurb Parser.w"
    #define resolution_min_COMMAND 32

    
#line 50 "inblorb/Chapter 1/Blurb Parser.w"
    #define resolution_COMMAND 33

    
#line 51 "inblorb/Chapter 1/Blurb Parser.w"
    #define resource_map_COMMAND 34

    
#line 52 "inblorb/Chapter 1/Blurb Parser.w"
    #define solution_COMMAND 35

    
#line 53 "inblorb/Chapter 1/Blurb Parser.w"
    #define solution_public_COMMAND 36

    
#line 54 "inblorb/Chapter 1/Blurb Parser.w"
    #define sound_music_COMMAND 37

    
#line 55 "inblorb/Chapter 1/Blurb Parser.w"
    #define sound_repeat_COMMAND 38

    
#line 56 "inblorb/Chapter 1/Blurb Parser.w"
    #define sound_forever_COMMAND 39

    
#line 57 "inblorb/Chapter 1/Blurb Parser.w"
    #define sound_song_COMMAND 40

    
#line 58 "inblorb/Chapter 1/Blurb Parser.w"
    #define sound_COMMAND 41

    
#line 59 "inblorb/Chapter 1/Blurb Parser.w"
    #define sound_text_COMMAND 42

    
#line 60 "inblorb/Chapter 1/Blurb Parser.w"
    #define sound_noid_COMMAND 43

    
#line 61 "inblorb/Chapter 1/Blurb Parser.w"
    #define sound_with_alt_text_COMMAND 44

    
#line 62 "inblorb/Chapter 1/Blurb Parser.w"
    #define source_COMMAND 45

    
#line 63 "inblorb/Chapter 1/Blurb Parser.w"
    #define source_public_COMMAND 46

    
#line 64 "inblorb/Chapter 1/Blurb Parser.w"
    #define status_COMMAND 47

    
#line 65 "inblorb/Chapter 1/Blurb Parser.w"
    #define status_alternative_COMMAND 48

    
#line 66 "inblorb/Chapter 1/Blurb Parser.w"
    #define status_instruction_COMMAND 49

    
#line 67 "inblorb/Chapter 1/Blurb Parser.w"
    #define storyfile_include_COMMAND 50

    
#line 68 "inblorb/Chapter 1/Blurb Parser.w"
    #define storyfile_COMMAND 51

    
#line 69 "inblorb/Chapter 1/Blurb Parser.w"
    #define storyfile_leafname_COMMAND 52

    
#line 70 "inblorb/Chapter 1/Blurb Parser.w"
    #define template_path_COMMAND 53

    
#line 71 "inblorb/Chapter 1/Blurb Parser.w"
    #define website_COMMAND 54

    
#line 78 "inblorb/Chapter 1/Blurb Parser.w"
    #define VOID_OPS 1

    
#line 79 "inblorb/Chapter 1/Blurb Parser.w"
    #define N_OPS 2

    
#line 80 "inblorb/Chapter 1/Blurb Parser.w"
    #define NN_OPS 3

    
#line 81 "inblorb/Chapter 1/Blurb Parser.w"
    #define NNN_OPS 4

    
#line 82 "inblorb/Chapter 1/Blurb Parser.w"
    #define NT_OPS 5

    
#line 83 "inblorb/Chapter 1/Blurb Parser.w"
    #define NTN_OPS 6

    
#line 84 "inblorb/Chapter 1/Blurb Parser.w"
    #define NTT_OPS 7

    
#line 85 "inblorb/Chapter 1/Blurb Parser.w"
    #define T_OPS 8

    
#line 86 "inblorb/Chapter 1/Blurb Parser.w"
    #define TT_OPS 9

    
#line 87 "inblorb/Chapter 1/Blurb Parser.w"
    #define TTN_OPS 10

    
#line 88 "inblorb/Chapter 1/Blurb Parser.w"
    #define TTT_OPS 11

    
#line 11 "inblorb/Chapter 3/Releaser.w"
    #define COPY_REQ 0

    
#line 12 "inblorb/Chapter 3/Releaser.w"
    #define IFICTION_REQ 1

    
#line 13 "inblorb/Chapter 3/Releaser.w"
    #define RELEASE_FILE_REQ 2

    
#line 14 "inblorb/Chapter 3/Releaser.w"
    #define RELEASE_SOURCE_REQ 3

    
#line 15 "inblorb/Chapter 3/Releaser.w"
    #define SOLUTION_REQ 4

    
#line 16 "inblorb/Chapter 3/Releaser.w"
    #define SOURCE_REQ 5

    
#line 17 "inblorb/Chapter 3/Releaser.w"
    #define WEBSITE_REQ 6

    
#line 18 "inblorb/Chapter 3/Releaser.w"
    #define INTERPRETER_REQ 7

    
#line 19 "inblorb/Chapter 3/Releaser.w"
    #define BASE64_REQ 8

    
#line 20 "inblorb/Chapter 3/Releaser.w"
    #define INSTRUCTION_REQ 9

    
#line 21 "inblorb/Chapter 3/Releaser.w"
    #define PICTURES_XFER_REQ 10

    
#line 22 "inblorb/Chapter 3/Releaser.w"
    #define SOUNDS_XFER_REQ 11

    
#line 23 "inblorb/Chapter 3/Releaser.w"
    #define RESOURCE_MAP_REQ 12

    
#line 24 "inblorb/Chapter 3/Releaser.w"
    #define JS_RESOURCE_MAP_REQ 13

    
#line 25 "inblorb/Chapter 3/Releaser.w"
    #define ALTERNATIVE_REQ 14

    
#line 377 "inblorb/Chapter 3/Solution Deviser.w"
    #define NORMAL_COMMAND 1

    
#line 378 "inblorb/Chapter 3/Solution Deviser.w"
    #define BRANCH_TO_END_COMMAND 2

    
#line 379 "inblorb/Chapter 3/Solution Deviser.w"
    #define BRANCH_TO_LINE_COMMAND 3

    
#line 12 "inblorb/Chapter 3/Placeholders.w"
    #define SOURCE_RPL 1

    
#line 13 "inblorb/Chapter 3/Placeholders.w"
    #define SOURCENOTES_RPL 2

    
#line 14 "inblorb/Chapter 3/Placeholders.w"
    #define SOURCELINKS_RPL 3

    
#line 15 "inblorb/Chapter 3/Placeholders.w"
    #define COVER_RPL 4

    
#line 16 "inblorb/Chapter 3/Placeholders.w"
    #define DOWNLOAD_RPL 5

    
#line 17 "inblorb/Chapter 3/Placeholders.w"
    #define AUXILIARY_RPL 6

    
#line 18 "inblorb/Chapter 3/Placeholders.w"
    #define PAGENUMBER_RPL 7

    
#line 19 "inblorb/Chapter 3/Placeholders.w"
    #define PAGEEXTENT_RPL 8

    
#line 10 "inblorb/Chapter 3/Website Maker.w"
    #define ABBREVIATED_HEADING_LENGTH 1000

    
#line 319 "inblorb/Chapter 3/Website Maker.w"
    #define MAX_SOURCE_TEXT_LINES 2000000000; 

    
#line 377 "inblorb/Chapter 3/Website Maker.w"
    #define EMPTY_LEVEL -1

    
#line 378 "inblorb/Chapter 3/Website Maker.w"
    #define DULL_LEVEL 0

    
#line 379 "inblorb/Chapter 3/Website Maker.w"
    #define TABLE_LEVEL 1000

    
#line 380 "inblorb/Chapter 3/Website Maker.w"
    #define DOC_LEVEL 1001

    
#line 381 "inblorb/Chapter 3/Website Maker.w"
    #define EXAMPLE_LEVEL 1002

    
#line 382 "inblorb/Chapter 3/Website Maker.w"
    #define DOC_CHAPTER_LEVEL 1003

    
#line 383 "inblorb/Chapter 3/Website Maker.w"
    #define DOC_SECTION_LEVEL 1004

    
#line 101 "inblorb/Chapter 1/Main.w"
    #define NO_DEFINED_CLSW_VALUES 9

    
#line 59 "inweb/foundation-module/Chapter 2/Debugging Log.w"
    #define NO_DEFINED_DA_VALUES 4

    
#line 62 "inblorb/Chapter 3/Website Maker.w"
    #define NO_DEFINED_CLASS_VALUES 70

    
#line 60 "inblorb/Chapter 1/Main.w"
    #define NO_DEFINED_MREASON_VALUES 7

    
#line 9 "inweb/foundation-module/Chapter 2/Locales.w"
    #define NO_DEFINED_LOCALE_VALUES 2

    
#line 464 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
    #define NO_DEFINED_MTID_VALUES 5

    
#line 25 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
    #define NO_DEFINED_CLSUB_VALUES 2

    
#line 99 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
    #define NO_DEFINED_CLSF_VALUES 5

    
#line 105 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
    #define NO_DEFINED_CLSG_VALUES 2

    
#line 239 "inweb/foundation-module/Chapter 4/Text Files.w"
    #define NO_DEFINED_UFBHM_VALUES 3

    
#line 49 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
    #define NO_DEFINED_FSMEVENT_VALUES 2

    
#line 44 "inweb/foundation-module/Chapter 4/JSON.w"
    #define NO_DEFINED_JSONTYPE_VALUES 8

    
#line 787 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
    #define NO_DEFINED_MIT_VALUES 45

    
#line 751 "inweb/foundation-module/Chapter 5/Markdown.w"
    #define NO_DEFINED_GHALERTFORM_VALUES 5

    
#line 1611 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define NO_DEFINED_MDINTERPRETATION_VALUES 11

    
#line 1787 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
    #define NO_DEFINED_MDHTMLC_VALUES 7

    
#line 862 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
    #define NO_DEFINED_MARKDOWNFEATURE_VALUES 42

    
#line 141 "inweb/foundation-module/Chapter 7/Version Numbers.w"
    #define NO_DEFINED_SEMVERPART_VALUES 3

    
#line 21 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
    #define NO_DEFINED_END_VALUES 4

    
#line 71 "inblorb/Chapter 1/Blurb Parser.w"
    #define NO_DEFINED_COMMAND_VALUES 55

    
#line 88 "inblorb/Chapter 1/Blurb Parser.w"
    #define NO_DEFINED_OPS_VALUES 11

    
#line 25 "inblorb/Chapter 3/Releaser.w"
    #define NO_DEFINED_REQ_VALUES 15

    
#define debugging_aspect_CLASS 1
#define text_stream_CLASS 2
#define method_set_CLASS 3
#define method_CLASS 4
#define linked_list_CLASS 5
#define linked_list_item_CLASS 6
#define dictionary_CLASS 7
#define dict_entry_CLASS 8
#define heterogeneous_tree_CLASS 9
#define tree_node_CLASS 10
#define tree_type_CLASS 11
#define tree_node_type_CLASS 12
#define command_line_subcommand_CLASS 13
#define command_line_switch_CLASS 14
#define pathname_CLASS 15
#define filename_CLASS 16
#define scan_directory_CLASS 17
#define stopwatch_timer_CLASS 18
#define string_storage_area_CLASS 19
#define textual_table_CLASS 20
#define textual_table_row_CLASS 21
#define preprocessor_error_CLASS 22
#define preprocessor_variable_CLASS 23
#define preprocessor_variable_set_CLASS 24
#define preprocessor_macro_CLASS 25
#define preprocessor_macro_parameter_CLASS 26
#define match_trie_CLASS 27
#define match_avinue_CLASS 28
#define finite_state_machine_CLASS 29
#define fsm_state_CLASS 30
#define fsm_transition_CLASS 31
#define JSON_value_CLASS 32
#define JSON_requirement_CLASS 33
#define JSON_single_requirement_CLASS 34
#define JSON_type_CLASS 35
#define JSON_pair_requirement_CLASS 36
#define HTML_file_state_CLASS 37
#define HTML_tag_CLASS 38
#define markdown_item_CLASS 39
#define md_links_dictionary_CLASS 40
#define md_link_dictionary_entry_CLASS 41
#define md_doc_state_CLASS 42
#define md_emphasis_delimiter_CLASS 43
#define markdown_variation_CLASS 44
#define markdown_feature_CLASS 45
#define IFM_example_CLASS 46
#define ebook_CLASS 47
#define ebook_datum_CLASS 48
#define ebook_volume_CLASS 49
#define ebook_chapter_CLASS 50
#define ebook_page_CLASS 51
#define ebook_mark_CLASS 52
#define ebook_image_CLASS 53
#define semantic_version_number_holder_CLASS 54
#define semver_range_CLASS 55
#define open_source_licence_CLASS 56
#define chunk_metadata_CLASS 57
#define resource_number_CLASS 58
#define rdes_record_CLASS 59
#define request_CLASS 60
#define resource_map_entry_CLASS 61
#define skein_node_CLASS 62
#define auxiliary_file_CLASS 63
#define placeholder_CLASS 64
#define template_path_CLASS 65
#define template_CLASS 66
#define table_CLASS 67
#define heading_CLASS 68
#define segment_CLASS 69
#line 43 "inweb/foundation-module/Chapter 2/Debugging Log.w"
typedef struct debugging_aspect {
	struct text_stream *hyphenated_name; /* e.g., "memory-usage" */
	struct text_stream *negated_name; /* e.g., "no-memory-usage" */
	struct text_stream *unhyphenated_name; /* e.g., "memory usage" */
	int on_or_off; /* whether or not active when writing to debugging log */
	int alternate; /* whether or not active when writing in trace mode */
	CLASS_DEFINITION
} debugging_aspect;
#line 61 "inweb/foundation-module/Chapter 2/Memory.w"
typedef struct allocation_status_structure {
	/* actually needed for allocation purposes: */
	int objects_allocated; /* total number of objects (or arrays) ever allocated */
	void *first_in_memory; /* head of doubly linked list */
	void *last_in_memory; /* tail of doubly linked list */

	/* used only to provide statistics for the debugging log: */
	char *name_of_type; /* e.g., `"index_lexicon_entry_CLASS"` */
	int bytes_allocated; /* total allocation for this type of object, not counting overhead */
	int objects_count; /* total number currently in existence (i.e., undeleted) */
	int no_allocated_together; /* number of objects in each array of this type of object */
} allocation_status_structure;
#line 139 "inweb/foundation-module/Chapter 2/Memory.w"
typedef struct memblock_header {
	int block_number;
	struct memblock_header *next;
	char *the_memory;
} memblock_header;
#line 220 "inweb/foundation-module/Chapter 2/Memory.w"
typedef struct memory_frame {
	int integrity_check; /* this should always contain the `INTEGRITY_NUMBER` */
	struct memory_frame *next_frame; /* next frame in the list of memory frames */
	int mem_type; /* type of object stored in this frame */
	int allocation_id; /* allocation ID number of object stored in this frame */
} memory_frame;
#line 744 "inweb/foundation-module/Chapter 2/Memory.w"
typedef struct general_pointer {
	void *pointer_to_data;
	int run_time_type_code;
} general_pointer;
#line 235 "inweb/foundation-module/Chapter 2/Streams.w"
typedef struct text_stream {
	int stream_flags; /* bitmap of the `*_STRF` values above */
	FILE *write_to_file; /* for an open stream, exactly one of these is `NULL` */
	struct HTML_file_state *as_HTML; /* relevant only to the `HTML::` section */
	inchar32_t *write_to_memory;
	struct filename *file_written; /* ditto */
	int chars_written; /* number of characters sent, counting `\n` as 1 */
	int chars_capacity; /* maximum number the stream can accept without claiming more resources */
	struct text_stream *stream_continues; /* if one memory stream is extended by another */
} text_stream;
#line 26 "inweb/foundation-module/Chapter 2/Methods.w"
typedef struct method_set {
	struct method *first_method;
	CLASS_DEFINITION
} method_set;
#line 67 "inweb/foundation-module/Chapter 2/Methods.w"
typedef struct method {
	int method_id;
	void *method_function;
	struct method *next_method;
	CLASS_DEFINITION
} method;
#line 23 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
typedef struct linked_list_item {
	void *item_contents;
	struct linked_list_item *next_list_item;
} linked_list_item;
#line 15 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
typedef struct linked_list {
	struct linked_list_item *first_list_item;
	struct linked_list_item *last_list_item;
	int linked_list_length;
	int early_items_used;
	struct linked_list_item early_items[NO_LL_EARLY_ITEMS];
	CLASS_DEFINITION
} linked_list;
#line 13 "inweb/foundation-module/Chapter 2/Dictionaries.w"
typedef struct dictionary {
	int textual; /* values are texts? */
	int no_entries; /* total number of key-value pairs currently stored here */
	int hash_table_size; /* size of array... */
	struct dict_entry *hash_table; /* ...of linked lists of dictionary entries */
	CLASS_DEFINITION
} dictionary;
#line 20 "inweb/foundation-module/Chapter 2/Dictionaries.w"
typedef struct dict_entry {
	int vacant; /* a "vacant" entry is not currently used to store a k-v pair */
	struct text_stream *key; /* for non-vacant entries only: the key text */
	void *value; /* for non-vacant entries only: the value, some kind of pointer */
	struct dict_entry *next_in_entry;
} dict_entry;
#line 11 "inweb/foundation-module/Chapter 2/Trees.w"
typedef struct heterogeneous_tree {
	struct tree_type *type;
	struct tree_node *root;
	CLASS_DEFINITION
} heterogeneous_tree;
#line 25 "inweb/foundation-module/Chapter 2/Trees.w"
typedef struct tree_node {
	struct heterogeneous_tree *owner;
	struct tree_node_type *type;
	struct general_pointer content;
	struct tree_node *next;
	struct tree_node *parent;
	struct tree_node *child;
	CLASS_DEFINITION
} tree_node;
#line 72 "inweb/foundation-module/Chapter 2/Trees.w"
typedef struct tree_type {
	struct text_stream *name;
	int (*verify_root)(struct tree_node *); /* function to vet the root node */
	CLASS_DEFINITION
} tree_type;
#line 89 "inweb/foundation-module/Chapter 2/Trees.w"
typedef struct tree_node_type {
	struct text_stream *node_type_name; /* text such as `I"INVOCATION"` */
	int required_CLASS; /* if any; or negative for no restriction */
	int (*verify_children)(struct tree_node *); /* function to vet the children */
	CLASS_DEFINITION
} tree_node_type;
#line 28 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
typedef struct command_line_subcommand {
	int subcommand_id;
	struct text_stream *command_name; /* e.g., `compile` */
	struct text_stream *heading; /* explanatory text */
	struct dictionary *cls_dictionary;
	struct linked_list *cls_list; /* of `command_line_switch` */
	CLASS_DEFINITION
} command_line_subcommand;
#line 108 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
typedef struct command_line_switch {
	int switch_id;
	struct text_stream *switch_name; /* e.g., `no-verbose` */
	struct text_stream *switch_sort_name; /* e.g., `verbose` */
	struct text_stream *help_text;
	int valency; /* 1 for bare, 2 for one argument follows */
	int form; /* one of the `*_CLSF` values above */
	int switch_group; /* one of the `*_CLSG` valyes above */
	int active_by_default; /* relevant only for booleans */
	struct command_line_switch *negates; /* relevant only for booleans */
	CLASS_DEFINITION
} command_line_switch;
#line 241 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
typedef struct clf_reader_state {
	void *state;
	struct command_line_subcommand *subcommand_selected;
	void (*f)(int, int, text_stream *, void *);
	void (*g)(int, text_stream *, void *);
	int subs;
	int nrt;
	int counter;
} clf_reader_state;
#line 44 "inweb/foundation-module/Chapter 3/Pathnames.w"
typedef struct pathname {
	struct text_stream *intermediate;
	struct pathname *pathname_of_parent;
	int known_to_exist; /* corresponds to a directory in the filing system */
	CLASS_DEFINITION
} pathname;
#line 12 "inweb/foundation-module/Chapter 3/Filenames.w"
typedef struct filename {
	struct pathname *pathname_of_location;
	struct text_stream *leafname;
	CLASS_DEFINITION
} filename;
#line 8 "inweb/foundation-module/Chapter 3/Directories.w"
typedef struct scan_directory {
	void *directory_handle;
	char directory_name_written_out[4*MAX_FILENAME_LENGTH];
	CLASS_DEFINITION
} scan_directory;
#line 129 "inweb/foundation-module/Chapter 3/Time.w"
typedef struct stopwatch_timer {
	int running; /* set if this has been started but not stopped */
	struct text_stream *event;
	clock_t start_time;
	clock_t end_time;
	int time_taken; /* measured in centiseconds of CPU time */
	linked_list *stages_chronological; /* of `stopwatch_timer` */
	linked_list *stages_sorted; /* of `stopwatch_timer` */
	CLASS_DEFINITION
} stopwatch_timer;
#line 122 "inweb/foundation-module/Chapter 4/C Strings.w"
typedef struct string_storage_area {
	char *storage_at;
	int capacity;
	CLASS_DEFINITION
} string_storage_area;
#line 161 "inweb/foundation-module/Chapter 4/String Manipulation.w"
typedef struct string_position {
	struct text_stream *S;
	int index;
} string_position;
#line 17 "inweb/foundation-module/Chapter 4/Tab Stops.w"
typedef struct tabbed_string_iterator {
	struct text_stream *line;
	int read_index;
	int line_position;
	int tab_spacing;
} tabbed_string_iterator;
#line 11 "inweb/foundation-module/Chapter 4/Textual Tables.w"
typedef struct textual_table {
	struct linked_list *rows; /* of `textual_table_row` */
	CLASS_DEFINITION
} textual_table;
#line 15 "inweb/foundation-module/Chapter 4/Textual Tables.w"
typedef struct textual_table_row {
	int positioning;             /* `-1` for header, `0` for most rows, `1` for footer */
	int index;                   /* position in the list, counting 0, 1, 2, ... from the top */
	int sort_column;             /* which column we are sorting on */
	struct linked_list *columns; /* of `text_stream` */
	CLASS_DEFINITION
} textual_table_row;
#line 242 "inweb/foundation-module/Chapter 4/Text Files.w"
typedef struct unicode_file_buffer {
	char unicode_feed_buffer[32]; /* holds a single escape such as "[unicode 3106]" */
	int ufb_counter; /* position in the unicode feed buffer */
	int handling_mode; /* one of the above */
} unicode_file_buffer;
#line 39 "inweb/foundation-module/Chapter 4/Text Files.w"
typedef struct text_file_position {
	struct filename *text_file_filename;
	FILE *handle_when_open;
	struct unicode_file_buffer ufb;
	int line_count; /* counting from 1 */
	int line_position;
	inchar32_t skip_terminator;
	int actively_scanning; /* whether we are still interested in the rest of the file */
} text_file_position;
#line 76 "inweb/foundation-module/Chapter 4/Preprocessor.w"
typedef struct preprocessor_loop {
	struct text_stream *loop_var_name;
	struct linked_list *iterations; /* of `text_stream` */
	int repeat_is_block;
	struct text_stream *repeat_saved_dest;
} preprocessor_loop;
#line 60 "inweb/foundation-module/Chapter 4/Preprocessor.w"
typedef struct preprocessor_state {
	struct text_stream *dest;
	struct preprocessor_macro *defining; /* a "define" body being scanned */
	int repeat_sp;
	int shadow_sp;
	struct preprocessor_loop repeat_data[MAX_PREPROCESSOR_LOOP_DEPTH];
	int suppress_newline; /* at the end of this line */
	int last_line_was_blank; /* used to suppress runs of multiple blank lines */
	struct preprocessor_variable_set *global_variables;
	struct preprocessor_variable_set *stack_frame;
	struct linked_list *known_macros; /* of `preprocessor_macro` */
	struct general_pointer specifics;
	struct linked_list *errors; /* of `preprocessor_error` */
	inchar32_t comment_character;
} preprocessor_state;
#line 474 "inweb/foundation-module/Chapter 4/Preprocessor.w"
typedef struct preprocessor_error {
	struct text_stream *message;
	struct text_file_position at;
	CLASS_DEFINITION
} preprocessor_error;
#line 508 "inweb/foundation-module/Chapter 4/Preprocessor.w"
typedef struct preprocessor_variable {
	struct text_stream *name;
	struct text_stream *value;
	CLASS_DEFINITION
} preprocessor_variable;
#line 527 "inweb/foundation-module/Chapter 4/Preprocessor.w"
typedef struct preprocessor_variable_set {
	struct linked_list *variables; /* of `preprocessor_variable` */
	struct preprocessor_variable_set *outer;
	CLASS_DEFINITION
} preprocessor_variable_set;
#line 600 "inweb/foundation-module/Chapter 4/Preprocessor.w"
typedef struct preprocessor_macro {
	/* syntax */
	struct text_stream *identifier;
	struct preprocessor_macro_parameter *parameters[MAX_PP_MACRO_PARAMETERS];
	int no_parameters;

	/* meaning */
	struct text_stream *lines[MAX_PP_MACRO_LINES];
	int no_lines;
	void (*expander)(struct preprocessor_macro *, struct preprocessor_state *, struct text_stream **, struct preprocessor_loop *, struct text_file_position *);

	/* loop construct if any */
	int begins_loop;               /* `TRUE` for e.g. `repeat-block` or `repeat-span` */
	int ends_loop;                 /* `TRUE` for e.g. `end-repeat-block` */
	struct text_stream *loop_name; /* e.g. `repeat` */
	int span;                      /* `TRUE` for e.g. `end-repeat-span` or `repeat-span` */

	/* textual behaviour */
	int suppress_newline_after_expanding;
	int suppress_whitespace_when_expanding;
	CLASS_DEFINITION
} preprocessor_macro;
#line 622 "inweb/foundation-module/Chapter 4/Preprocessor.w"
typedef struct preprocessor_macro_parameter {
	struct text_stream *name;
	struct text_stream *definition_token;
	int optional;
	CLASS_DEFINITION
} preprocessor_macro_parameter;
#line 42 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
typedef struct match_trie {
	int match_character; /* or one of the special cases above */
	inchar32_t group_characters[MAX_TRIE_GROUP_SIZE+1];
	inchar32_t *match_outcome;
	struct match_trie *on_success;
	struct match_trie *next;
} match_trie;
#line 284 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
typedef struct match_avinue {
	struct match_trie *the_trie;
	struct match_avinue *next;
} match_avinue;
#line 20 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
typedef struct finite_state_machine {
	struct fsm_state *start_at;
	struct fsm_state *current_state;
	int cycles_at_current_state;
	struct linked_list *states; /* of `fsm_state` */
	struct general_pointer last_parameter;
	CLASS_DEFINITION
} finite_state_machine;
#line 127 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
typedef struct fsm_transitions {
	int count;
	struct fsm_transition *first_trans;
} fsm_transitions;
#line 62 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
typedef struct fsm_state {
	struct text_stream *mnemonic;
	struct finite_state_machine *owner;
	struct fsm_state *formed_from;
	struct fsm_transitions exits;
	struct fsm_transitions entries;
	int no_states_formed_from_this;
	CLASS_DEFINITION
} fsm_state;
#line 145 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
typedef struct fsm_transition {
	/* match criteria: */
	inchar32_t on;
	struct fsm_state *to;
	/* result of a match: */
	int first;
	int event;
	int length;
	struct general_pointer parameter;

	struct fsm_transition *next_trans; /* within the list for a bank */
	CLASS_DEFINITION
} fsm_transition;
#line 109 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
typedef struct match_position {
	int tpos; /* position within text being matched */
	int ppos; /* position within pattern */
	int bc; /* count of bracketed subexpressions so far begun */
	int bl; /* bracket indentation level */
	int bracket_nesting[MAX_BRACKETED_SUBEXPRESSIONS];
	/* which subexpression numbers (0, 1, 2, 3) correspond to which nesting */
	int brackets_start[MAX_BRACKETED_SUBEXPRESSIONS], brackets_end[MAX_BRACKETED_SUBEXPRESSIONS];
	/* positions in text being matched, inclusive */
} match_position;
#line 126 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
typedef struct match_result {
	inchar32_t match_text_storage[MATCH_TEXT_INITIAL_ALLOCATION];
	struct text_stream match_text_struct;
} match_result;
#line 130 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
typedef struct match_results {
	int no_matched_texts;
	struct match_result exp_storage[MAX_BRACKETED_SUBEXPRESSIONS];
	struct text_stream *exp[MAX_BRACKETED_SUBEXPRESSIONS];
	int exp_at[MAX_BRACKETED_SUBEXPRESSIONS];
} match_results;
#line 64 "inweb/foundation-module/Chapter 4/JSON.w"
typedef struct JSON_value {
	int JSON_type;
	int if_integer;
	double if_double;
	struct text_stream *if_string;
	int if_boolean;
	struct linked_list *if_list; /* of `JSON_value` */
	struct dictionary *dictionary_if_object; /* to `JSON_value` */
	struct linked_list *list_if_object; /* of `text_stream` */
	struct text_stream *if_error;
	CLASS_DEFINITION
} JSON_value;
#line 609 "inweb/foundation-module/Chapter 4/JSON.w"
typedef struct JSON_requirement {
	struct linked_list *alternatives; /* of `JSON_single_requirement` */
	CLASS_DEFINITION
} JSON_requirement;
#line 632 "inweb/foundation-module/Chapter 4/JSON.w"
typedef struct JSON_single_requirement {
	struct JSON_requirement *this_requirement;
	struct JSON_value *this_value;
	struct JSON_type *this_type;
	CLASS_DEFINITION
} JSON_single_requirement;
#line 669 "inweb/foundation-module/Chapter 4/JSON.w"
typedef struct JSON_type {
	int JSON_type;

	struct linked_list *if_list; /* of `JSON_requirement` */
	struct JSON_requirement *all_if_list;

	struct dictionary *dictionary_if_object; /* to `JSON_pair_requirement` */
	struct linked_list *list_if_object; /* of `text_stream` */

	struct text_stream *if_error;
	CLASS_DEFINITION
} JSON_type;
#line 681 "inweb/foundation-module/Chapter 4/JSON.w"
typedef struct JSON_pair_requirement {
	struct JSON_requirement *req;
	int optional;
	CLASS_DEFINITION
} JSON_pair_requirement;
#line 1355 "inweb/foundation-module/Chapter 4/JSON.w"
typedef struct JSON_rrf_state {
	struct text_stream *name;
	struct text_stream *defn;
	struct dictionary *dict;
	struct text_file_position at;
} JSON_rrf_state;
#line 54 "inweb/foundation-module/Chapter 5/HTML.w"
typedef struct HTML_file_state {
	int XHTML_flag; /* writing strict XHTML for use in epubs */
	struct lifo_stack *tag_stack; /* of `HTML_tag`: those currently open */
	int CSS_included;
	int JS_included;
	CLASS_DEFINITION
} HTML_file_state;
#line 76 "inweb/foundation-module/Chapter 5/HTML.w"
typedef struct HTML_tag {
	char *tag_name;
	int tag_xref;
	char *from_filename;
	int from_line;
} HTML_tag;
#line 696 "inweb/foundation-module/Chapter 5/HTML.w"
typedef struct colour_translation {
	inchar32_t *chip_name;
	inchar32_t *html_colour;
} colour_translation;
#line 353 "inweb/foundation-module/Chapter 5/Markdown.w"
typedef struct markdown_type_metadata {
	struct text_stream *name;
	int is_container;
	int is_block;
	int is_inline;
	int is_plainish;
	int is_quasiplainish;
} markdown_type_metadata;
#line 509 "inweb/foundation-module/Chapter 5/Markdown.w"
typedef struct markdown_item {
	int type; /* one of the `*_MIT` types above */

	/* text storage for inline items */
	struct text_stream *sliced_from;
	int from; /*inline nodes only */
	int to; /*inline nodes only */

	/* text storage for block items */
	struct text_stream *stashed;

	/* relevant for block nodes only */
	int whitespace_follows;
	struct text_stream *info_string;
	int details;
	int invisible;
	int open;

	/* tree position of this item */
	struct markdown_item *next;
	struct markdown_item *down;
	struct markdown_item *copied_from;

	general_pointer user_state; /* for users of this API to annotate the tree */

	int cycle_count; /* used only for tracing the tree when debugging */
	int id;          /* used only for tracing the tree when debugging */
} markdown_item;
#line 876 "inweb/foundation-module/Chapter 5/Markdown.w"
typedef struct md_charpos {
	struct markdown_item *md;
	int at;
} md_charpos;
#line 1101 "inweb/foundation-module/Chapter 5/Markdown.w"
typedef struct md_links_dictionary {
	struct dictionary *dict;
	CLASS_DEFINITION
} md_links_dictionary;
#line 1105 "inweb/foundation-module/Chapter 5/Markdown.w"
typedef struct md_link_dictionary_entry {
	struct text_stream *destination;
	struct text_stream *title;
} md_link_dictionary_entry;
#line 230 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
typedef struct positional_marker {
	int item_type; /* `BLOCK_QUOTE_MIT`, `ORDERED_LIST_ITEM_MIT`, `UNORDERED_LIST_ITEM_MIT` or `FOOTNOTE_BODY_MIT` */
	int indent;                /* minimum required indentation for subsequent lines to continue */
	int at;                    /* character position (not string index) of the start of the marker */
	int width;                 /* for example, 2 for `7) ` or `7. `: the non-whitespace chars only */
	int list_item_value;       /* for example, 7 for `7) ` or `7. ` */
	inchar32_t list_item_flavour; /* for example, `')'` for `7) ` and `'.'` for `7. ` */

	int continues_from_earlier_line;
	int blank_counts;
} positional_marker;
#line 180 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
typedef struct md_fencing_data {
	inchar32_t material; /* character used in the fence syntax */
	int width;
	struct markdown_item *fenced_code;
	int left_margin; /* measured as a position, not a string index */
} md_fencing_data;
#line 53 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
typedef struct md_doc_state {
	struct markdown_variation *variation;
	struct markdown_item *tree_head;
	struct md_links_dictionary *link_references;

	struct markdown_item *containers[MAX_MARKDOWN_CONTAINER_DEPTH];
	int container_sp;

	struct positional_marker markers[MAX_MARKDOWN_CONTAINER_DEPTH];
	int marker_sp;
	int temporary_marker_limit;

	struct markdown_item *receiving_PARAGRAPH;
	struct markdown_item *receiving_CODE_ITEM;
	struct markdown_item *receiving_HTML;
	struct text_stream *blank_matter_after_receiver;

	struct md_fencing_data fencing;

	int HTML_end_condition;
	CLASS_DEFINITION
} md_doc_state;
#line 950 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
typedef struct md_link_parse {
	int is_link; /* `TRUE` for link, `FALSE` for image, `NOT_APPLICABLE` for fail */
	struct md_charpos first;                  /* leftmost character of the whole construct */
	struct md_charpos link_text_from;         /* leftmost character inside the squares */
	struct md_charpos link_text_to;           /* ...and so on */
	int link_text_empty;                      /* `TRUE` or `FALSE` */
	struct md_charpos link_destination_from;
	struct md_charpos link_destination_to;
	int link_destination_empty;
	struct md_charpos link_title_from;
	struct md_charpos link_title_to;
	int link_title_empty;
	struct md_link_dictionary_entry *link_reference; /* or `NULL` if it's not by reference */
	int footnote_link; /* or 0 if it's not a footnote cue */
	struct md_charpos last; /* rightmost character of the whole construct */
} md_link_parse;
#line 1551 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
typedef struct md_emphasis_delimiter {
	struct md_charpos pos; /* first character in the run */
	int width;             /* for example, 7 for a run of seven asterisks */
	int type;              /* 1 for asterisks, -1 for underscores, 0 for tildes */
	int can_open;          /* result of `MDInlineParser::can_open_emphasis` on it */
	int can_close;         /* result of `MDInlineParser::can_close_emphasis` on it */
} md_emphasis_delimiter;
#line 58 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
typedef struct markdown_variation {
	struct text_stream *name;
	int active_built_in_features[NO_DEFINED_MARKDOWNFEATURE_VALUES];
	struct method_set *methods;
	CLASS_DEFINITION
} markdown_variation;
#line 91 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
typedef struct markdown_feature {
	struct text_stream *name;
	int feature_ID;
	struct method_set *methods;
	CLASS_DEFINITION
} markdown_feature;
#line 422 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
typedef struct IFM_example {
	struct text_stream *name;
	struct text_stream *description;
	struct markdown_item *header;
	struct markdown_item *secondary_header;
	struct markdown_item *cue;
	struct markdown_item *secondary_cue;
	struct text_stream *primary_label;
	struct text_stream *secondary_label;
	int star_count;
	int number;
	struct text_stream *insignia;
	struct text_stream *URL;
	struct text_stream *ex_index;
	struct text_stream *ex_subtitle;
	CLASS_DEFINITION
} IFM_example;
#line 23 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
typedef struct ebook {
	struct linked_list *metadata_list; /* of `ebook_datum`: DCMI-standard bibliographic data */
	char *prefix; /* to apply to the page leafnames */
	struct filename *CSS_file_throughout; /* where to find a CSS file to be used for all volumes */

	struct filename *eventual_epub; /* filename of the final `*.epub` to be made */
	struct pathname *holder; /* directory to put the ingredients into */
	struct pathname *OEBPS_path; /* subdirectory which mysteriously has to be called `OEBPS` */

	struct linked_list *ebook_volume_list; /* of `ebook_volume` */
	struct ebook_volume *current_volume; /* the one to which chapters are now being added */

	struct linked_list *ebook_chapter_list; /* of `ebook_chapter` */
	struct ebook_chapter *current_chapter; /* the one to which pages are now being added */

	struct linked_list *ebook_page_list; /* of `book_page` */
	struct linked_list *ebook_image_list; /* of `ebook_image` */
	CLASS_DEFINITION
} ebook;
#line 47 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
typedef struct ebook_datum {
	struct text_stream *key;
	struct text_stream *value;
	CLASS_DEFINITION
} ebook_datum;
#line 55 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
typedef struct ebook_volume {
	struct text_stream *volume_title;
	struct ebook_page *volume_starts; /* on which page the volume starts */
	struct filename *CSS_file; /* where to find the CSS file to be included */
	CLASS_DEFINITION
} ebook_volume;
#line 61 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
typedef struct ebook_chapter {
	struct text_stream *chapter_title;
	struct ebook_volume *in_volume; /* to which volume this chapter belongs */
	struct ebook_page *chapter_starts; /* on which page the chapter starts */
	struct linked_list *ebook_mark_list; /* of `ebook_mark`: for when multiple navigable points exist within this */
	struct text_stream *start_URL;
	CLASS_DEFINITION
} ebook_chapter;
#line 73 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
typedef struct ebook_page {
	struct text_stream *page_title;
	struct text_stream *page_type;
	struct text_stream *page_ID;

	struct filename *relative_URL; /* eventual URL of this page within the ebook */

	struct ebook_volume *in_volume; /* to which volume this page belongs */
	struct ebook_chapter *in_chapter; /* to which chapter this page belongs */

	int nav_entry_written; /* keep track of what we've written to the navigation tree */
	CLASS_DEFINITION
} ebook_page;
#line 86 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
typedef struct ebook_mark {
	struct text_stream *mark_text;
	struct text_stream *mark_URL;
	CLASS_DEFINITION
} ebook_mark;
#line 91 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
typedef struct ebook_image {
	struct text_stream *image_ID;
	struct filename *relative_URL; /* eventual URL of this image within the ebook */
	CLASS_DEFINITION
} ebook_image;
#line 62 "inweb/foundation-module/Chapter 7/Version Numbers.w"
typedef struct semantic_version_number {
	int version_numbers[SEMVER_NUMBER_DEPTH];
	struct linked_list *prerelease_segments; /* of `text_stream` */
	struct text_stream *build_metadata;
} semantic_version_number;
#line 68 "inweb/foundation-module/Chapter 7/Version Numbers.w"
typedef struct semantic_version_number_holder {
	struct semantic_version_number version;
	CLASS_DEFINITION
} semantic_version_number_holder;
#line 24 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
typedef struct range_end {
	int end_type;
	struct semantic_version_number end_value;
} range_end;
#line 29 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
typedef struct semver_range {
	struct range_end lower;
	struct range_end upper;
	CLASS_DEFINITION
} semver_range;
#line 9 "inweb/foundation-module/Chapter 7/Licence Data.w"
typedef struct open_source_licence {
	struct text_stream *SPDX_id;
	struct text_stream *name;
	int deprecated;
	CLASS_DEFINITION
} open_source_licence;
#line 93 "inblorb/Chapter 1/Blurb Parser.w"
typedef struct blurb_command {
	char *explicated; /* plain English form of the command */
	inchar32_t *prototype; /* regular expression prototype */
	int operands; /* one of the above `*_OPS` codes */
	int deprecated;
} blurb_command;
#line 37 "inblorb/Chapter 2/Blorb Writer.w"
typedef struct chunk_metadata {
	struct filename *chunk_file; /* if the content is stored on disc */
	unsigned char *data_in_memory; /* if the content is stored in memory */
	int length_of_data_in_memory; /* in bytes; or $-1$ if the content is stored on disc */
	char *chunk_type; /* pointer to a 4-character string */
	char *index_entry; /* ditto */
	int resource_id; /* meaningful only if this is a chunk which is indexed */
	int byte_offset; /* from the start of the chunks, which is not quite the start of the IFF file */
	int size; /* in bytes */
	CLASS_DEFINITION
} chunk_metadata;
#line 53 "inblorb/Chapter 2/Blorb Writer.w"
typedef struct resource_number {
	int num;
	CLASS_DEFINITION
} resource_number;
#line 65 "inblorb/Chapter 2/Blorb Writer.w"
typedef struct rdes_record {
	int usage;
	int resource_id;
	char *description;
	CLASS_DEFINITION
} rdes_record;
#line 33 "inblorb/Chapter 3/Releaser.w"
typedef struct request {
	int what_is_requested; /* one of the `*_REQ` values above */
	struct text_stream *details1;
	struct text_stream *details2;
	struct text_stream *details3;
	int private; /* is this request private, i.e., not to contribute to a website? */
	int outcome_data; /* e.g. number of bytes copied */
	CLASS_DEFINITION
} request;
#line 6 "inblorb/Chapter 3/Resource Map.w"
typedef struct resource_map_entry {
	int is_picture; /* if not, is a sound */
	int resource_ID;
	struct filename *currently_at;
	struct text_stream *alt_text;
	CLASS_DEFINITION
} resource_map_entry;
#line 24 "inblorb/Chapter 3/Solution Deviser.w"
typedef struct skein_node {
	struct text_stream *id; /* uniquely identifying ID used within the Skein file */
	struct text_stream *command; /* text of the command at this node */
	struct text_stream *annotation; /* text of any annotation added by the user */
	int relevant; /* is this node within one of the "relevant" lines in the skein? */
	struct skein_node *branch_parent; /* the trunk of the branch description, if any, is this way */
	int branch_count; /* the leaf of the branch description, if any, is this number */
	struct skein_node *parent; /* within the Skein tree: `NULL` for the root only */
	struct skein_node *child; /* within the Skein tree: `NULL` if a leaf */
	struct skein_node *sibling; /* within the Skein tree: `NULL` if the final option from its parent */
	CLASS_DEFINITION
} skein_node;
#line 12 "inblorb/Chapter 3/Links and Auxiliary Files.w"
typedef struct auxiliary_file {
	struct filename *full_filename;
	struct text_stream *aux_leafname;
	struct text_stream *aux_subfolder;
	struct text_stream *description;
	struct text_stream *format; /* e.g., "jpg", "pdf" */
	CLASS_DEFINITION
} auxiliary_file;
#line 22 "inblorb/Chapter 3/Placeholders.w"
typedef struct placeholder {
	struct text_stream *pl_name; /* such as "[AUTHOR]" */
	struct text_stream *pl_contents; /* current value */
	int reservation; /* one of the `*_RPL` values above, or 0 for unreserved */
	int locked; /* currently being expanded: locked to prevent mise-en-abyme */
	CLASS_DEFINITION
} placeholder;
#line 9 "inblorb/Chapter 3/Templates.w"
typedef struct template_path {
	struct pathname *template_repository; /* pathname of folder of repository */
	CLASS_DEFINITION
} template_path;
#line 16 "inblorb/Chapter 3/Templates.w"
typedef struct template {
	struct text_stream *template_name; /* e.g., "Standard" */
	struct template_path *template_location;
	struct pathname *template_pathname;
	struct filename *latest_use; /* filename most recently sought from it */
	CLASS_DEFINITION
} template;
#line 13 "inblorb/Chapter 3/Website Maker.w"
typedef struct table {
	int table_line_start; /* line number in the source where the table heading appears */
	int table_line_end; /* line number of the blank line which marks the end of the table body */
	CLASS_DEFINITION
} table;
#line 18 "inblorb/Chapter 3/Website Maker.w"
typedef struct heading {
	int heading_line; /* line number in the source at which the heading appears */
	int heading_level; /* a low number makes this a more significant heading than a high number */
	int heading_has_content; /* is there anything other than white space before the next heading? */
	struct segment *heading_to_segment; /* which segment contains the heading */
	struct text_stream *heading_text;
	CLASS_DEFINITION
} heading;
#line 62 "inblorb/Chapter 3/Website Maker.w"
typedef struct segment {
	int begins_at; /* line number on which the segment begins */
	int ends_at; /* line number of the last line of the segment, or `MAX_SOURCE_TEXT_LINES` if it runs to the end */
	int documentation; /* is this in the documentation of an extension? */
	struct text_file_position start_position_in_file; /* within the source text */
	struct heading *most_recent_heading; /* or `NULL` if there hasn't been one */
	struct table *most_recent_table; /* or `NULL` if there hasn't been one */
	struct text_stream *segment_url;
	struct text_stream *link_home;
	struct text_stream *link_contents;
	struct text_stream *link_previous;
	struct text_stream *link_next;
	int page_number;
	CLASS_DEFINITION
} segment;
typedef uintptr_t pointer_sized_int;
typedef void (*writer_function)(text_stream *, char *, void *);
typedef void (*writer_function_I)(text_stream *, char *, int);
typedef void (*log_function)(text_stream *, void *);
typedef void (*log_function_I)(text_stream *, int);
typedef char string[MAX_STRING_LENGTH+1];
#line 90 "inweb/foundation-module/Chapter 1/Foundation Module.w"
void  Foundation__start(int argc, char **argv) ;
#line 176 "inweb/foundation-module/Chapter 1/Foundation Module.w"
void  Foundation__end(void) ;
#ifdef PLATFORM_POSIX
#line 82 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int  Platform__is_folder_separator(inchar32_t c) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 103 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
char * Platform__getenv(const char *name) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_LINUX
#ifdef PLATFORM_POSIX
#line 116 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void  Platform__where_am_i(inchar32_t *p, size_t length) ;
#endif /* PLATFORM_LINUX */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_UNIX
#ifdef PLATFORM_POSIX
#line 167 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void  Platform__where_am_i(inchar32_t *p, size_t length) ;
#endif /* PLATFORM_UNIX */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_ANDROID
#ifdef PLATFORM_POSIX
#line 174 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void  Platform__where_am_i(inchar32_t *p, size_t length) ;
#endif /* PLATFORM_ANDROID */
#endif /* PLATFORM_POSIX */
#ifndef PLATFORM_MACOS
#ifdef PLATFORM_POSIX
#line 187 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int  Platform__system(const char *cmd) ;
#endif /* PLATFORM_MACOS */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_MACOS
#ifdef PLATFORM_POSIX
#line 217 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int  Platform__system(const char *cmd) ;
#endif /* PLATFORM_MACOS */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 234 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int  Platform__mkdir(char *transcoded_pathname) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 242 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void * Platform__opendir(char *dir_name) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 247 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int  Platform__readdir(void *D, char *dir_name, char *leafname) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 266 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void  Platform__closedir(void *D) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 274 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int  Platform__rename_file(char *old_transcoded_pathname, char *new_transcoded_pathname) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 280 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int  Platform__rename_directory(char *old_transcoded_pathname, char *new_transcoded_pathname) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 289 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int  Platform__delete_file(char *transcoded_pathname) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 299 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void  Platform__copy_file(char *from_transcoded_pathname, char *to_transcoded_pathname) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 316 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
time_t  Platform__never_time(void) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 320 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
time_t  Platform__timestamp(char *transcoded_filename) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 326 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
off_t  Platform__size(char *transcoded_filename) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 340 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int  Platform__rsync(char *transcoded_source, char *transcoded_dest) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 349 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void  Platform__quote_text(char *quoted, char *raw, int terminate) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 365 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void  Platform__sleep(int seconds) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_MACOS
#ifdef PLATFORM_POSIX
#line 381 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void  Platform__notification(text_stream *text, int happy) ;
#endif /* PLATFORM_MACOS */
#endif /* PLATFORM_POSIX */
#ifndef PLATFORM_MACOS
#ifdef PLATFORM_POSIX
#line 394 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void  Platform__notification(text_stream *text, int happy) ;
#endif /* PLATFORM_MACOS */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 407 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void  Platform__configure_terminal(void) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 419 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int  Platform__create_thread(foundation_thread *pt, 	const foundation_thread_attributes *pa, void *(*fn)(void *), void *arg) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 424 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int  Platform__join_thread(foundation_thread pt, void** rv) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 428 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
void  Platform__init_thread(foundation_thread_attributes *pa, size_t size) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 433 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
size_t  Platform__get_thread_stack_size(foundation_thread_attributes *pa) ;
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_LINUX
#ifdef PLATFORM_POSIX
#line 454 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int  Platform__get_core_count(void) ;
#endif /* PLATFORM_LINUX */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_MACOS
#ifdef PLATFORM_POSIX
#line 468 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int  Platform__get_core_count(void) ;
#endif /* PLATFORM_MACOS */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_ANDROID
#ifdef PLATFORM_POSIX
#line 480 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
int  Platform__get_core_count(void) ;
#endif /* PLATFORM_ANDROID */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_WINDOWS
#line 39 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int  Platform__is_folder_separator(inchar32_t c) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 71 "inweb/foundation-module/Chapter 1/Windows Platform.w"
void  Platform__where_am_i(inchar32_t *p, size_t length) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 170 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int  Platform__mkdir(char *transcoded_pathname) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 178 "inweb/foundation-module/Chapter 1/Windows Platform.w"
void * Platform__opendir(char *dir_name) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 183 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int  Platform__readdir(void *D, char *dir_name, 	char *leafname) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 200 "inweb/foundation-module/Chapter 1/Windows Platform.w"
void  Platform__closedir(void *D) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 208 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int  Platform__rename_file(char *old_transcoded_pathname, char *new_transcoded_pathname) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 214 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int  Platform__rename_directory(char *old_transcoded_pathname, char *new_transcoded_pathname) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 223 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int  Platform__delete_file(char *old_transcoded_pathname) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 230 "inweb/foundation-module/Chapter 1/Windows Platform.w"
void  Platform__copy_file(char *from_transcoded_pathname, char *to_transcoded_pathname) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 237 "inweb/foundation-module/Chapter 1/Windows Platform.w"
void  Platform__path_add(const char* base, const char* add, char* path) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 247 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int  Platform__rsync(char *transcoded_source, char *transcoded_dest) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 351 "inweb/foundation-module/Chapter 1/Windows Platform.w"
void  Platform__sleep(int seconds) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 358 "inweb/foundation-module/Chapter 1/Windows Platform.w"
void  Platform__notification(text_stream *text, int happy) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 376 "inweb/foundation-module/Chapter 1/Windows Platform.w"
void  Platform__Win32_ResetConsole(void) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 385 "inweb/foundation-module/Chapter 1/Windows Platform.w"
void  Platform__configure_terminal(void) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 431 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int  Platform__create_thread(foundation_thread *pt, const foundation_thread_attributes *pa, 	void *(*fn)(void *), void *arg) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 446 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int  Platform__join_thread(foundation_thread pt, void** rv) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 450 "inweb/foundation-module/Chapter 1/Windows Platform.w"
void  Platform__init_thread(foundation_thread_attributes* pa, size_t size) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 454 "inweb/foundation-module/Chapter 1/Windows Platform.w"
size_t  Platform__get_thread_stack_size(foundation_thread_attributes* pa) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 464 "inweb/foundation-module/Chapter 1/Windows Platform.w"
int  Platform__get_core_count(void) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 485 "inweb/foundation-module/Chapter 1/Windows Platform.w"
time_t  Platform__never_time(void) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 489 "inweb/foundation-module/Chapter 1/Windows Platform.w"
time_t  Platform__timestamp(char *transcoded_filename) ;
#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 495 "inweb/foundation-module/Chapter 1/Windows Platform.w"
off_t  Platform__size(char *transcoded_filename) ;
#endif /* PLATFORM_WINDOWS */
#line 65 "inweb/foundation-module/Chapter 2/Debugging Log.w"
void  Log__declare_aspect(int a, inchar32_t *name, int def, int alt) ;
#line 112 "inweb/foundation-module/Chapter 2/Debugging Log.w"
filename * Log__get_debug_log_filename(void) ;
#line 116 "inweb/foundation-module/Chapter 2/Debugging Log.w"
void  Log__set_debug_log_filename(filename *F) ;
#line 120 "inweb/foundation-module/Chapter 2/Debugging Log.w"
int  Log__open(void) ;
#line 132 "inweb/foundation-module/Chapter 2/Debugging Log.w"
int  Log__open_alternative(filename *F, text_stream *at) ;
#line 141 "inweb/foundation-module/Chapter 2/Debugging Log.w"
void  Log__close(void) ;
#line 156 "inweb/foundation-module/Chapter 2/Debugging Log.w"
void  Log__new_phase(char *p, text_stream *q) ;
#line 165 "inweb/foundation-module/Chapter 2/Debugging Log.w"
void  Log__new_stage(text_stream *p) ;
#line 179 "inweb/foundation-module/Chapter 2/Debugging Log.w"
int  Log__aspect_switched_on(int aspect) ;
#line 186 "inweb/foundation-module/Chapter 2/Debugging Log.w"
void  Log__set_aspect(int aspect, int state) ;
#line 193 "inweb/foundation-module/Chapter 2/Debugging Log.w"
void  Log__set_all_aspects(int new_state) ;
#line 211 "inweb/foundation-module/Chapter 2/Debugging Log.w"
int  Log__set_aspect_from_command_line(text_stream *name, int give_error) ;
#line 242 "inweb/foundation-module/Chapter 2/Debugging Log.w"
void  Log__tracing_on(int starred, text_stream *heading) ;
#line 262 "inweb/foundation-module/Chapter 2/Debugging Log.w"
void  Log__show_debugging_settings_with_state(int state) ;
#line 275 "inweb/foundation-module/Chapter 2/Debugging Log.w"
void  Log__show_debugging_contents(void) ;
#line 81 "inweb/foundation-module/Chapter 2/Memory.w"
void  Memory__start(void) ;
#line 159 "inweb/foundation-module/Chapter 2/Memory.w"
void  Memory__allocate_another_block(void) ;
#line 199 "inweb/foundation-module/Chapter 2/Memory.w"
void  Memory__free(void) ;
#line 244 "inweb/foundation-module/Chapter 2/Memory.w"
void  Memory__check_memory_integrity(void) ;
#line 255 "inweb/foundation-module/Chapter 2/Memory.w"
void  Memory__debug_memory_frames(int from, int to) ;
#line 272 "inweb/foundation-module/Chapter 2/Memory.w"
void * Memory__allocate(int mem_type, int extent) ;
#line 471 "inweb/foundation-module/Chapter 2/Memory.w"
void  Memory__name_fundamental_reasons(void) ;
#line 484 "inweb/foundation-module/Chapter 2/Memory.w"
void  Memory__reason_name(int r, char *reason) ;
#line 489 "inweb/foundation-module/Chapter 2/Memory.w"
char * Memory__description_of_reason(int r) ;
#line 514 "inweb/foundation-module/Chapter 2/Memory.w"
void * Memory__calloc(int how_many, int size_in_bytes, int reason) ;
#line 517 "inweb/foundation-module/Chapter 2/Memory.w"
void * Memory__malloc(int size_in_bytes, int reason) ;
#line 524 "inweb/foundation-module/Chapter 2/Memory.w"
void * Memory__alloc_inner(int N, int S, int R) ;
#line 575 "inweb/foundation-module/Chapter 2/Memory.w"
void  Memory__I7_free(void *pointer, int R, int bytes_freed) ;
#line 584 "inweb/foundation-module/Chapter 2/Memory.w"
void  Memory__I7_array_free(void *pointer, int R, int num_cells, size_t cell_size) ;
#line 592 "inweb/foundation-module/Chapter 2/Memory.w"
void  Memory__log_statistics(void) ;
#line 674 "inweb/foundation-module/Chapter 2/Memory.w"
int  Memory__log_usage(int total) ;
#line 694 "inweb/foundation-module/Chapter 2/Memory.w"
int  Memory__compare_usage(const void *ent1, const void *ent2) ;
#line 704 "inweb/foundation-module/Chapter 2/Memory.w"
void  Memory__log_percentage(int bytes, int total) ;
#line 717 "inweb/foundation-module/Chapter 2/Memory.w"
void * Memory__paranoid_calloc(size_t N, size_t S) ;
#line 749 "inweb/foundation-module/Chapter 2/Memory.w"
general_pointer  Memory__store_gp_null(void) ;
#line 755 "inweb/foundation-module/Chapter 2/Memory.w"
int  Memory__test_gp_null(general_pointer gp) ;
#line 12 "inweb/foundation-module/Chapter 2/Locales.w"
char * Locales__name(int L) ;
#line 20 "inweb/foundation-module/Chapter 2/Locales.w"
int  Locales__parse_locale(char *name) ;
#line 35 "inweb/foundation-module/Chapter 2/Locales.w"
int  Locales__get(int L) ;
#line 42 "inweb/foundation-module/Chapter 2/Locales.w"
void  Locales__set(int L, int E) ;
#line 60 "inweb/foundation-module/Chapter 2/Locales.w"
int  Locales__parse_encoding(char *name) ;
#line 72 "inweb/foundation-module/Chapter 2/Locales.w"
void  Locales__write_locales(OUTPUT_STREAM) ;
#line 82 "inweb/foundation-module/Chapter 2/Locales.w"
void  Locales__write_locale(OUTPUT_STREAM, int L) ;
#line 98 "inweb/foundation-module/Chapter 2/Locales.w"
int  Locales__platform_locale(void) ;
#line 118 "inweb/foundation-module/Chapter 2/Locales.w"
int  Locales__set_locales(char *text) ;
#line 274 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__initialise(text_stream *stream, int from) ;
#line 292 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__enable_XML_escapes(text_stream *stream) ;
#line 296 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__disable_XML_escapes(text_stream *stream) ;
#line 302 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__enable_I6_escapes(text_stream *stream) ;
#line 307 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__disable_I6_escapes(text_stream *stream) ;
#line 313 "inweb/foundation-module/Chapter 2/Streams.w"
int  Streams__I6_escapes_enabled(text_stream *stream) ;
#line 317 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__enable_debugging(text_stream *stream) ;
#line 321 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__disable_debugging(text_stream *stream) ;
#line 326 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__mark_as_read_only(text_stream *stream) ;
#line 330 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__declare_as_HTML(text_stream *stream, HTML_file_state *hs) ;
#line 334 "inweb/foundation-module/Chapter 2/Streams.w"
HTML_file_state * Streams__get_HTML_file_state(text_stream *stream) ;
#line 341 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__log(OUTPUT_STREAM, void *vS) ;
#line 364 "inweb/foundation-module/Chapter 2/Streams.w"
text_stream * Streams__get_stdout(void) ;
#line 383 "inweb/foundation-module/Chapter 2/Streams.w"
text_stream * Streams__get_stderr(void) ;
#line 400 "inweb/foundation-module/Chapter 2/Streams.w"
int  Streams__open_to_file(text_stream *stream, filename *name, int encoding) ;
#line 419 "inweb/foundation-module/Chapter 2/Streams.w"
int  Streams__open_to_file_append(text_stream *stream, filename *name, int encoding) ;
#line 440 "inweb/foundation-module/Chapter 2/Streams.w"
int  Streams__open_to_memory(text_stream *stream, int capacity) ;
#line 456 "inweb/foundation-module/Chapter 2/Streams.w"
text_stream  Streams__new_buffer(int capacity, inchar32_t *at) ;
#line 474 "inweb/foundation-module/Chapter 2/Streams.w"
int  Streams__open_from_wide_string(text_stream *stream, const inchar32_t *c_string, int capacity) ;
#line 481 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__write_wide_string(text_stream *stream, const inchar32_t *c_string) ;
#line 489 "inweb/foundation-module/Chapter 2/Streams.w"
int  Streams__open_from_ISO_string(text_stream *stream, const char *c_string) ;
#line 497 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__write_ISO_string(text_stream *stream, const char *c_string) ;
#line 504 "inweb/foundation-module/Chapter 2/Streams.w"
int  Streams__open_from_UTF8_string(text_stream *stream, const char *c_string) ;
#line 512 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__write_UTF8_string(text_stream *stream, const char *c_string) ;
#line 531 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__write_as_wide_string(inchar32_t *C_string, text_stream *stream, int buffer_size) ;
#line 550 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__write_as_ISO_string(char *C_string, text_stream *stream, int buffer_size) ;
#line 567 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__write_as_UTF8_string(char *C_string, text_stream *stream, int buffer_size) ;
#line 607 "inweb/foundation-module/Chapter 2/Streams.w"
int  Streams__open_from_locale_string(text_stream *stream, const char *C_string) ;
#line 616 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__write_as_locale_string(char *C_string, text_stream *stream, int buffer_size) ;
#line 624 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__write_locale_string(text_stream *stream, char *C_string) ;
#line 637 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__flush(text_stream *stream) ;
#line 645 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__close(text_stream *stream) ;
#line 696 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__putc(inchar32_t c, text_stream *stream) ;
#line 744 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__putci(int c_int, text_stream *stream) ;
#line 817 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__literal(text_stream *stream, char *p) ;
#line 831 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__indent(text_stream *stream) ;
#line 836 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__outdent(text_stream *stream) ;
#line 845 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__set_indentation(text_stream *stream, int N) ;
#line 852 "inweb/foundation-module/Chapter 2/Streams.w"
int  Streams__get_indentation(text_stream *stream) ;
#line 864 "inweb/foundation-module/Chapter 2/Streams.w"
int  Streams__get_position(text_stream *stream) ;
#line 878 "inweb/foundation-module/Chapter 2/Streams.w"
int  Streams__latest(text_stream *stream) ;
#line 894 "inweb/foundation-module/Chapter 2/Streams.w"
inchar32_t  Streams__get_char_at_index(text_stream *stream, int position) ;
#line 906 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__put_char_at_index(text_stream *stream, int position, inchar32_t C) ;
#line 932 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__set_position(text_stream *stream, int position) ;
#line 956 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__copy(text_stream *to, text_stream *from) ;
#line 973 "inweb/foundation-module/Chapter 2/Streams.w"
void  Streams__writer(OUTPUT_STREAM, char *format_string, void *vS) ;
#line 51 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
void  Writers__log_escape_usage(void) ;
#line 67 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
void  Writers__register_writer(int esc, void (*f)(text_stream *, char *, void *)) ;
#line 70 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
void  Writers__register_logger(int esc, void (*f)(text_stream *, void *)) ;
#line 73 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
void  Writers__register_writer_I(int esc, void (*f)(text_stream *, char *, int)) ;
#line 76 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
void  Writers__register_logger_I(int esc, void (*f)(text_stream *, int)) ;
#line 87 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
void  Writers__register_writer_p(int set, int esc, void *f, int cat) ;
#line 130 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
void  Writers__printf(text_stream *stream, char *fmt, ...) ;
#line 30 "inweb/foundation-module/Chapter 2/Methods.w"
method_set * Methods__new_set(void) ;
#line 73 "inweb/foundation-module/Chapter 2/Methods.w"
void  Methods__add(method_set *S, int ID, void *function) ;
#line 87 "inweb/foundation-module/Chapter 2/Methods.w"
int  Methods__provided(method_set *S, int ID) ;
#line 29 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
linked_list * LinkedLists__new(void) ;
#line 35 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
void  LinkedLists__empty(linked_list *ll) ;
#line 46 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
void  LinkedLists__add(linked_list *L, void *P, int to_end) ;
#line 74 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
void * LinkedLists__remove_from_front(linked_list *L) ;
#line 87 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
void * LinkedLists__delete(int N, linked_list *L) ;
#line 111 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
void  LinkedLists__insert(linked_list *L, int N, void *P) ;
#line 139 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
int  LinkedLists__len(linked_list *L) ;
#line 142 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
linked_list_item * LinkedLists__first(linked_list *L) ;
#line 145 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
void * LinkedLists__entry(int N, linked_list *L) ;
#line 152 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
void  LinkedLists__set_entry(int N, linked_list *L, void *P) ;
#line 159 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
linked_list_item * LinkedLists__last(linked_list *L) ;
#line 162 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
linked_list_item * LinkedLists__next(linked_list_item *I) ;
#line 165 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"
void * LinkedLists__content(linked_list_item *I) ;
#line 32 "inweb/foundation-module/Chapter 2/Dictionaries.w"
dictionary * Dictionaries__new(int S, int textual) ;
#line 50 "inweb/foundation-module/Chapter 2/Dictionaries.w"
void  Dictionaries__log(OUTPUT_STREAM, dictionary *D) ;
#line 70 "inweb/foundation-module/Chapter 2/Dictionaries.w"
int  Dictionaries__hash(text_stream *K, int N) ;
#line 84 "inweb/foundation-module/Chapter 2/Dictionaries.w"
dict_entry * Dictionaries__find(dictionary *D, text_stream *K) ;
#line 87 "inweb/foundation-module/Chapter 2/Dictionaries.w"
dict_entry * Dictionaries__create(dictionary *D, text_stream *K) ;
#line 90 "inweb/foundation-module/Chapter 2/Dictionaries.w"
void  Dictionaries__destroy(dictionary *D, text_stream *K) ;
#line 99 "inweb/foundation-module/Chapter 2/Dictionaries.w"
dict_entry * Dictionaries__find_literal(dictionary *D, inchar32_t *lit) ;
#line 106 "inweb/foundation-module/Chapter 2/Dictionaries.w"
dict_entry * Dictionaries__create_literal(dictionary *D, inchar32_t *lit) ;
#line 113 "inweb/foundation-module/Chapter 2/Dictionaries.w"
void  Dictionaries__destroy_literal(dictionary *D, inchar32_t *lit) ;
#line 124 "inweb/foundation-module/Chapter 2/Dictionaries.w"
dict_entry * Dictionaries__find_p(dictionary *D, text_stream *K, int change) ;
#line 201 "inweb/foundation-module/Chapter 2/Dictionaries.w"
void * Dictionaries__value_for_entry(dict_entry *de) ;
#line 206 "inweb/foundation-module/Chapter 2/Dictionaries.w"
void * Dictionaries__read_value(dictionary *D, text_stream *key) ;
#line 214 "inweb/foundation-module/Chapter 2/Dictionaries.w"
void * Dictionaries__read_value_literal(dictionary *D, inchar32_t *key) ;
#line 223 "inweb/foundation-module/Chapter 2/Dictionaries.w"
void  Dictionaries__write_value(dictionary *D, text_stream *key, void *val) ;
#line 231 "inweb/foundation-module/Chapter 2/Dictionaries.w"
void  Dictionaries__write_value_literal(dictionary *D, inchar32_t *key, void *val) ;
#line 244 "inweb/foundation-module/Chapter 2/Dictionaries.w"
text_stream * Dictionaries__create_text(dictionary *D, text_stream *key) ;
#line 250 "inweb/foundation-module/Chapter 2/Dictionaries.w"
text_stream * Dictionaries__create_text_literal(dictionary *D, inchar32_t *lit) ;
#line 261 "inweb/foundation-module/Chapter 2/Dictionaries.w"
text_stream * Dictionaries__get_text(dictionary *D, text_stream *key) ;
#line 269 "inweb/foundation-module/Chapter 2/Dictionaries.w"
text_stream * Dictionaries__get_text_literal(dictionary *D, inchar32_t *lit) ;
#line 282 "inweb/foundation-module/Chapter 2/Dictionaries.w"
void  Dictionaries__dispose_of(dictionary *D) ;
#line 17 "inweb/foundation-module/Chapter 2/Trees.w"
heterogeneous_tree * Trees__new(tree_type *type) ;
#line 38 "inweb/foundation-module/Chapter 2/Trees.w"
tree_node * Trees__new_node(heterogeneous_tree *T, tree_node_type *type, general_pointer wrapping) ;
#line 59 "inweb/foundation-module/Chapter 2/Trees.w"
tree_node * Trees__new_child(tree_node *of, tree_node_type *type, general_pointer wrapping) ;
#line 78 "inweb/foundation-module/Chapter 2/Trees.w"
tree_type * Trees__new_type(text_stream *name, int (*verifier)(tree_node *)) ;
#line 96 "inweb/foundation-module/Chapter 2/Trees.w"
tree_node_type * Trees__new_node_type(text_stream *name, int req, 	int (*verifier)(tree_node *)) ;
#line 110 "inweb/foundation-module/Chapter 2/Trees.w"
void  Trees__make_root(heterogeneous_tree *T, tree_node *N) ;
#line 122 "inweb/foundation-module/Chapter 2/Trees.w"
void  Trees__remove_root(heterogeneous_tree *T) ;
#line 130 "inweb/foundation-module/Chapter 2/Trees.w"
void  Trees__make_child(tree_node *N, tree_node *of) ;
#line 147 "inweb/foundation-module/Chapter 2/Trees.w"
void  Trees__make_eldest_child(tree_node *N, tree_node *of) ;
#line 158 "inweb/foundation-module/Chapter 2/Trees.w"
void  Trees__make_sibling(tree_node *N, tree_node *of) ;
#line 175 "inweb/foundation-module/Chapter 2/Trees.w"
void  Trees__remove(tree_node *N) ;
#line 190 "inweb/foundation-module/Chapter 2/Trees.w"
int  Trees__verify_children(tree_node *N) ;
#line 206 "inweb/foundation-module/Chapter 2/Trees.w"
void  Trees__traverse_tree(heterogeneous_tree *T, 	int (*visitor)(tree_node *, void *, int L), void *state) ;
#line 212 "inweb/foundation-module/Chapter 2/Trees.w"
void  Trees__traverse_from(tree_node *N, 	int (*visitor)(tree_node *, void *, int L), void *state, int L) ;
#line 219 "inweb/foundation-module/Chapter 2/Trees.w"
void  Trees__traverse(tree_node *N, 	int (*visitor)(tree_node *, void *, int L), void *state, int L) ;
#line 229 "inweb/foundation-module/Chapter 2/Trees.w"
void  Trees__prune_tree(heterogeneous_tree *T, 	int (*visitor)(tree_node *, void *), void *state) ;
#line 235 "inweb/foundation-module/Chapter 2/Trees.w"
void  Trees__prune_from(tree_node *N, 	int (*visitor)(tree_node *, void *), void *state) ;
#line 245 "inweb/foundation-module/Chapter 2/Trees.w"
void  Trees__prune(tree_node *N, 	int (*visitor)(tree_node *, void *), void *state) ;
#line 13 "inweb/foundation-module/Chapter 3/Error Messages.w"
void  Errors__set_handler(int (*f)(text_stream *, int)) ;
#line 16 "inweb/foundation-module/Chapter 3/Error Messages.w"
void  Errors__set_internal_handler(void (*f)(void *, char *, char *, int)) ;
#line 21 "inweb/foundation-module/Chapter 3/Error Messages.w"
int  Errors__have_occurred(void) ;
#line 26 "inweb/foundation-module/Chapter 3/Error Messages.w"
void  Errors__issue(text_stream *message, int fatality) ;
#line 43 "inweb/foundation-module/Chapter 3/Error Messages.w"
void  Errors__fatal(char *message) ;
#line 50 "inweb/foundation-module/Chapter 3/Error Messages.w"
void  Errors__fatal_with_C_string(char *message, char *parameter) ;
#line 59 "inweb/foundation-module/Chapter 3/Error Messages.w"
void  Errors__fatal_with_text(char *message, text_stream *parameter) ;
#line 68 "inweb/foundation-module/Chapter 3/Error Messages.w"
void  Errors__fatal_with_file(char *message, filename *F) ;
#line 75 "inweb/foundation-module/Chapter 3/Error Messages.w"
void  Errors__fatal_with_path(char *message, pathname *P) ;
#line 91 "inweb/foundation-module/Chapter 3/Error Messages.w"
void  Errors__internal_error_handler(void *p, char *message, char *f, int lc) ;
#line 106 "inweb/foundation-module/Chapter 3/Error Messages.w"
void  Errors__enter_debugger_mode(void) ;
#line 111 "inweb/foundation-module/Chapter 3/Error Messages.w"
void  Errors__die(void) ;
#line 126 "inweb/foundation-module/Chapter 3/Error Messages.w"
void  Errors__nowhere(char *message) ;
#line 130 "inweb/foundation-module/Chapter 3/Error Messages.w"
void  Errors__in_text_file(char *message, text_file_position *here) ;
#line 137 "inweb/foundation-module/Chapter 3/Error Messages.w"
void  Errors__in_text_file_S(text_stream *message, text_file_position *here) ;
#line 147 "inweb/foundation-module/Chapter 3/Error Messages.w"
void  Errors__at_position(char *message, filename *file, int line) ;
#line 156 "inweb/foundation-module/Chapter 3/Error Messages.w"
void  Errors__at_position_S(text_stream *message, filename *file, int line) ;
#line 168 "inweb/foundation-module/Chapter 3/Error Messages.w"
void  Errors__with_file(char *message, filename *F) ;
#line 175 "inweb/foundation-module/Chapter 3/Error Messages.w"
void  Errors__with_text(char *message, text_stream *T) ;
#line 38 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
command_line_subcommand * CommandLine__new_subcommand(int id, inchar32_t *name) ;
#line 48 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
command_line_subcommand * CommandLine__get_empty_subcommand(void) ;
#line 54 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void  CommandLine__begin_subcommand(int id, inchar32_t *name) ;
#line 61 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
command_line_subcommand * CommandLine__current_subcommand(void) ;
#line 67 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void  CommandLine__declare_heading(inchar32_t *heading_text_literal) ;
#line 72 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void  CommandLine__add_to_current_subcommand(command_line_switch *cls) ;
#line 79 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
command_line_switch * CommandLine__find_cls(command_line_subcommand *context, 	text_stream *opt) ;
#line 86 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void  CommandLine__end_subcommand(void) ;
#line 128 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void  CommandLine__begin_group(int id, text_stream *name) ;
#line 134 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void  CommandLine__resume_group(int id) ;
#line 139 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void  CommandLine__end_group(void) ;
#line 144 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
command_line_switch * CommandLine__declare_switch(int id, 	inchar32_t *name_literal, int val, inchar32_t *help_literal) ;
#line 150 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
command_line_switch * CommandLine__declare_switch_p(int id, 	text_stream *name, int val, text_stream *help_literal) ;
#line 185 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
command_line_switch * CommandLine__declare_boolean_switch(int id, 	inchar32_t *name_literal, int val, inchar32_t *help_literal, int active) ;
#line 204 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void  CommandLine__declare_numerical_switch(int id, 	inchar32_t *name_literal, int val, inchar32_t *help_literal) ;
#line 211 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void  CommandLine__declare_textual_switch(int id, 	inchar32_t *name_literal, int val, inchar32_t *help_literal) ;
#line 251 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
int  CommandLine__read(int argc, char **argv, void *state, 	void (*f)(int, int, text_stream *, void *), void (*g)(int, text_stream *, void *)) ;
#line 266 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void  CommandLine__set_locale(int argc, char **argv) ;
#line 275 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void  CommandLine__read_array(clf_reader_state *crs, int argc, char **argv) ;
#line 319 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void  CommandLine__also_read_file(filename *F) ;
#line 330 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void  CommandLine__record_log(text_stream *line) ;
#line 336 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void  CommandLine__play_back_log(void) ;
#line 353 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void  CommandLine__read_file(clf_reader_state *crs) ;
#line 365 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void  CommandLine__read_file_helper(text_stream *text, text_file_position *tfp, void *state) ;
#line 396 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void  CommandLine__read_one(clf_reader_state *crs, text_stream *opt) ;
#line 404 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
int  CommandLine__read_pair(clf_reader_state *crs, text_stream *opt, text_stream *arg) ;
#line 428 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
int  CommandLine__read_pair_p(command_line_subcommand *sub, text_stream *opt, text_stream *opt_val, int N, 	text_stream *arg, void *state, 	void (*f)(int, int, text_stream *, void *), int *substantive) ;
#line 520 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
void  CommandLine__write_help(OUTPUT_STREAM, command_line_subcommand *help_on) ;
#line 621 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"
int  CommandLine__compare_names(const void *ent1, const void *ent2) ;
#line 56 "inweb/foundation-module/Chapter 3/Pathnames.w"
void  Pathnames__start(void) ;
#line 69 "inweb/foundation-module/Chapter 3/Pathnames.w"
void  Pathnames__set_installation_path(pathname *P) ;
#line 72 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname * Pathnames__installation_path(const char *V, text_stream *def) ;
#line 90 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname * Pathnames__installation_path_of(const char *V, text_stream *def) ;
#line 105 "inweb/foundation-module/Chapter 3/Pathnames.w"
void  Pathnames__set_path_to_LP_resources(pathname *P) ;
#line 110 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname * Pathnames__path_to_LP_resources(void) ;
#line 121 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname * Pathnames__path_to_inweb(void) ;
#line 135 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname * Pathnames__path_to_inweb_patterns(void) ;
#line 140 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname * Pathnames__path_to_inweb_materials(void) ;
#line 150 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname * Pathnames__down(pathname *P, text_stream *dir_name) ;
#line 154 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname * Pathnames__primitive(text_stream *str, int from, int to, pathname *par) ;
#line 174 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname * Pathnames__from_text(text_stream *path) ;
#line 178 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname * Pathnames__from_text_relative(pathname *P, text_stream *path) ;
#line 195 "inweb/foundation-module/Chapter 3/Pathnames.w"
void  Pathnames__writer(OUTPUT_STREAM, char *format_string, void *vP) ;
#line 202 "inweb/foundation-module/Chapter 3/Pathnames.w"
void  Pathnames__writer_r(OUTPUT_STREAM, pathname *P, inchar32_t divider) ;
#line 238 "inweb/foundation-module/Chapter 3/Pathnames.w"
void  Pathnames__to_text_relative(OUTPUT_STREAM, pathname *P, pathname *R) ;
#line 253 "inweb/foundation-module/Chapter 3/Pathnames.w"
void  Pathnames__to_text_relative_forward_slashed(OUTPUT_STREAM, pathname *P, pathname *R) ;
#line 268 "inweb/foundation-module/Chapter 3/Pathnames.w"
pathname * Pathnames__up(pathname *P) ;
#line 273 "inweb/foundation-module/Chapter 3/Pathnames.w"
text_stream * Pathnames__directory_name(pathname *P) ;
#line 281 "inweb/foundation-module/Chapter 3/Pathnames.w"
int  Pathnames__resemble(pathname *P1, pathname *P2) ;
#line 298 "inweb/foundation-module/Chapter 3/Pathnames.w"
void  Pathnames__relative_URL(OUTPUT_STREAM, pathname *from, pathname *to) ;
#line 334 "inweb/foundation-module/Chapter 3/Pathnames.w"
int  Pathnames__create_in_file_system(pathname *P) ;
#line 346 "inweb/foundation-module/Chapter 3/Pathnames.w"
int  Pathnames__create_in_file_system_recursively(pathname *P) ;
#line 359 "inweb/foundation-module/Chapter 3/Pathnames.w"
int  Pathnames__rsync(pathname *source, pathname *dest) ;
#line 376 "inweb/foundation-module/Chapter 3/Pathnames.w"
int  Pathnames__move_directory(pathname *from, pathname *to) ;
#line 25 "inweb/foundation-module/Chapter 3/Filenames.w"
filename * Filenames__in(pathname *P, text_stream *file_name) ;
#line 29 "inweb/foundation-module/Chapter 3/Filenames.w"
filename * Filenames__primitive(text_stream *S, int from, int to, pathname *P) ;
#line 47 "inweb/foundation-module/Chapter 3/Filenames.w"
filename * Filenames__from_text(text_stream *path) ;
#line 63 "inweb/foundation-module/Chapter 3/Filenames.w"
filename * Filenames__from_text_relative(pathname *from, text_stream *path) ;
#line 80 "inweb/foundation-module/Chapter 3/Filenames.w"
void  Filenames__writer(OUTPUT_STREAM, char *format_string, void *vF) ;
#line 96 "inweb/foundation-module/Chapter 3/Filenames.w"
void  Filenames__to_text_relative(OUTPUT_STREAM, filename *F, pathname *P) ;
#line 120 "inweb/foundation-module/Chapter 3/Filenames.w"
pathname * Filenames__up(filename *F) ;
#line 128 "inweb/foundation-module/Chapter 3/Filenames.w"
filename * Filenames__without_path(filename *F) ;
#line 132 "inweb/foundation-module/Chapter 3/Filenames.w"
text_stream * Filenames__get_leafname(filename *F) ;
#line 145 "inweb/foundation-module/Chapter 3/Filenames.w"
void  Filenames__write_unextended_leafname(OUTPUT_STREAM, filename *F) ;
#line 153 "inweb/foundation-module/Chapter 3/Filenames.w"
void  Filenames__write_extension(OUTPUT_STREAM, filename *F) ;
#line 168 "inweb/foundation-module/Chapter 3/Filenames.w"
filename * Filenames__set_extension(filename *F, text_stream *extension) ;
#line 183 "inweb/foundation-module/Chapter 3/Filenames.w"
void  Filenames__write_final_extension(OUTPUT_STREAM, filename *F) ;
#line 197 "inweb/foundation-module/Chapter 3/Filenames.w"
void  Filenames__write_penultimate_extension(OUTPUT_STREAM, filename *F) ;
#line 229 "inweb/foundation-module/Chapter 3/Filenames.w"
int  Filenames__guess_format(filename *F) ;
#line 274 "inweb/foundation-module/Chapter 3/Filenames.w"
FILE * Filenames__fopen(filename *F, char *usage) ;
#line 283 "inweb/foundation-module/Chapter 3/Filenames.w"
FILE * Filenames__fopen_caseless(filename *F, char *usage) ;
#line 298 "inweb/foundation-module/Chapter 3/Filenames.w"
int  Filenames__eq(filename *F1, filename *F2) ;
#line 310 "inweb/foundation-module/Chapter 3/Filenames.w"
int  Filenames__eq_insensitive(filename *F1, filename *F2) ;
#line 325 "inweb/foundation-module/Chapter 3/Filenames.w"
time_t  Filenames__timestamp(filename *F) ;
#line 335 "inweb/foundation-module/Chapter 3/Filenames.w"
int  Filenames__size(filename *F) ;
#line 350 "inweb/foundation-module/Chapter 3/Filenames.w"
int  Filenames__rename(filename *F, text_stream *new_name) ;
#line 375 "inweb/foundation-module/Chapter 3/Filenames.w"
void  Filenames__copy_file(filename *from, filename *to) ;
#line 392 "inweb/foundation-module/Chapter 3/Filenames.w"
int  Filenames__move_file(filename *from, filename *to) ;
#ifdef PLATFORM_POSIX
#line 51 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
FILE * CIFilingSystem__fopen(const char *path, const char *mode) ;
#endif /* PLATFORM_POSIX */
#line 209 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
char * CIFilingSystem__strrchr(const char *p) ;
#line 229 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
int  CIFilingSystem__match_in_directory(void *vd, 	char *name, char *last_match) ;
#ifndef PLATFORM_POSIX
#line 249 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"
FILE * CIFilingSystem__fopen(const char *path, const char *mode) ;
#endif /* PLATFORM_POSIX */
#line 14 "inweb/foundation-module/Chapter 3/Shell.w"
void  Shell__quote_path(OUTPUT_STREAM, pathname *P) ;
#line 21 "inweb/foundation-module/Chapter 3/Shell.w"
void  Shell__quote_file(OUTPUT_STREAM, filename *F) ;
#line 28 "inweb/foundation-module/Chapter 3/Shell.w"
void  Shell__plain(OUTPUT_STREAM, char *raw) ;
#line 32 "inweb/foundation-module/Chapter 3/Shell.w"
void  Shell__plain_text(OUTPUT_STREAM, text_stream *raw) ;
#line 36 "inweb/foundation-module/Chapter 3/Shell.w"
void  Shell__quote_text(OUTPUT_STREAM, text_stream *raw) ;
#line 50 "inweb/foundation-module/Chapter 3/Shell.w"
void  Shell__apply(char *command, filename *F) ;
#line 58 "inweb/foundation-module/Chapter 3/Shell.w"
void  Shell__apply_S(text_stream *command, filename *F) ;
#line 70 "inweb/foundation-module/Chapter 3/Shell.w"
void  Shell__rm(filename *F) ;
#line 74 "inweb/foundation-module/Chapter 3/Shell.w"
void  Shell__copy(filename *F, pathname *T, char *options) ;
#line 89 "inweb/foundation-module/Chapter 3/Shell.w"
void  Shell__redirect(OUTPUT_STREAM, filename *F) ;
#line 106 "inweb/foundation-module/Chapter 3/Shell.w"
void  Shell__verbose(void) ;
#line 110 "inweb/foundation-module/Chapter 3/Shell.w"
int  Shell__run(OUTPUT_STREAM) ;
#line 18 "inweb/foundation-module/Chapter 3/Directories.w"
scan_directory * Directories__open_from(text_stream *name) ;
#line 26 "inweb/foundation-module/Chapter 3/Directories.w"
scan_directory * Directories__open(pathname *P) ;
#line 34 "inweb/foundation-module/Chapter 3/Directories.w"
int  Directories__next(scan_directory *D, text_stream *leafname) ;
#line 46 "inweb/foundation-module/Chapter 3/Directories.w"
void  Directories__close(scan_directory *D) ;
#line 54 "inweb/foundation-module/Chapter 3/Directories.w"
int  Directories__exists(pathname *P) ;
#line 73 "inweb/foundation-module/Chapter 3/Directories.w"
linked_list * Directories__listing(pathname *P) ;
#line 101 "inweb/foundation-module/Chapter 3/Directories.w"
int  Directories__compare_names(const void *ent1, const void *ent2) ;
#line 113 "inweb/foundation-module/Chapter 3/Directories.w"
int  Directories__rename(pathname *P, text_stream *new_name) ;
#line 142 "inweb/foundation-module/Chapter 3/Directories.w"
int  Directories__delete_contents(pathname *P, text_stream *extension) ;
#line 146 "inweb/foundation-module/Chapter 3/Directories.w"
int  Directories__delete_contents_recursively(pathname *P, text_stream *extension) ;
#line 150 "inweb/foundation-module/Chapter 3/Directories.w"
int  Directories__delete_contents_inner(pathname *P, text_stream *extension, int recurse) ;
#line 13 "inweb/foundation-module/Chapter 3/Time.w"
void  Time__begin(void) ;
#line 26 "inweb/foundation-module/Chapter 3/Time.w"
void  Time__fix(void) ;
#line 35 "inweb/foundation-module/Chapter 3/Time.w"
int  Time__fixed(void) ;
#line 79 "inweb/foundation-module/Chapter 3/Time.w"
void  Time__easter(int year, int *d, int *m) ;
#line 102 "inweb/foundation-module/Chapter 3/Time.w"
int  Time__feast(void) ;
#line 144 "inweb/foundation-module/Chapter 3/Time.w"
stopwatch_timer * Time__start_stopwatch(stopwatch_timer *within, text_stream *name) ;
#line 165 "inweb/foundation-module/Chapter 3/Time.w"
int  Time__stop_stopwatch(stopwatch_timer *st) ;
#line 192 "inweb/foundation-module/Chapter 3/Time.w"
int  Time__compare_watches(const void *w1, const void *w2) ;
#line 207 "inweb/foundation-module/Chapter 3/Time.w"
void  Time__resume_stopwatch(stopwatch_timer *st) ;
#line 219 "inweb/foundation-module/Chapter 3/Time.w"
void  Time__log_timing(stopwatch_timer *st, int total) ;
#line 8 "inweb/foundation-module/Chapter 4/Characters.w"
inchar32_t  Characters__tolower(inchar32_t c) ;
#line 11 "inweb/foundation-module/Chapter 4/Characters.w"
inchar32_t  Characters__toupper(inchar32_t c) ;
#line 14 "inweb/foundation-module/Chapter 4/Characters.w"
int  Characters__isalpha(inchar32_t c) ;
#line 17 "inweb/foundation-module/Chapter 4/Characters.w"
int  Characters__isdigit(inchar32_t c) ;
#line 20 "inweb/foundation-module/Chapter 4/Characters.w"
int  Characters__isupper(inchar32_t c) ;
#line 23 "inweb/foundation-module/Chapter 4/Characters.w"
int  Characters__islower(inchar32_t c) ;
#line 26 "inweb/foundation-module/Chapter 4/Characters.w"
int  Characters__isalnum(inchar32_t c) ;
#line 29 "inweb/foundation-module/Chapter 4/Characters.w"
int  Characters__iscntrl(inchar32_t c) ;
#line 32 "inweb/foundation-module/Chapter 4/Characters.w"
int  Characters__vowel(inchar32_t c) ;
#line 40 "inweb/foundation-module/Chapter 4/Characters.w"
int  Characters__is_space_or_tab(inchar32_t c) ;
#line 44 "inweb/foundation-module/Chapter 4/Characters.w"
int  Characters__is_whitespace(inchar32_t c) ;
#line 54 "inweb/foundation-module/Chapter 4/Characters.w"
int  Characters__is_babel_whitespace(inchar32_t c) ;
#line 64 "inweb/foundation-module/Chapter 4/Characters.w"
int  Characters__is_Unicode_whitespace(inchar32_t c) ;
#line 93 "inweb/foundation-module/Chapter 4/Characters.w"
int  Characters__is_ASCII_punctuation(inchar32_t c) ;
#line 106 "inweb/foundation-module/Chapter 4/Characters.w"
int  Characters__is_Unicode_punctuation(inchar32_t c) ;
#line 937 "inweb/foundation-module/Chapter 4/Characters.w"
void  Characters__full_Unicode_fold(inchar32_t c, inchar32_t *F) ;
#line 1754 "inweb/foundation-module/Chapter 4/Characters.w"
int  Characters__is_ASCII_letter(inchar32_t c) ;
#line 1760 "inweb/foundation-module/Chapter 4/Characters.w"
int  Characters__is_ASCII_digit(inchar32_t c) ;
#line 1765 "inweb/foundation-module/Chapter 4/Characters.w"
int  Characters__is_control_character(inchar32_t c) ;
#line 1778 "inweb/foundation-module/Chapter 4/Characters.w"
inchar32_t  Characters__combine_accent(inchar32_t accent, inchar32_t letter) ;
#line 1832 "inweb/foundation-module/Chapter 4/Characters.w"
inchar32_t  Characters__make_filename_safe(inchar32_t charcode) ;
#line 1841 "inweb/foundation-module/Chapter 4/Characters.w"
inchar32_t  Characters__remove_accent(inchar32_t charcode) ;
#line 1871 "inweb/foundation-module/Chapter 4/Characters.w"
int  Characters__isalphabetic(inchar32_t letter) ;
#line 25 "inweb/foundation-module/Chapter 4/C Strings.w"
int  CStrings__strlen_unbounded(const char *p) ;
#line 35 "inweb/foundation-module/Chapter 4/C Strings.w"
int  CStrings__check_len(int n) ;
#line 44 "inweb/foundation-module/Chapter 4/C Strings.w"
int  CStrings__len(char *str) ;
#line 55 "inweb/foundation-module/Chapter 4/C Strings.w"
void  CStrings__copy(char *to, char *from) ;
#line 65 "inweb/foundation-module/Chapter 4/C Strings.w"
int  CStrings__eq(char *A, char *B) ;
#line 69 "inweb/foundation-module/Chapter 4/C Strings.w"
int  CStrings__ne(char *A, char *B) ;
#line 76 "inweb/foundation-module/Chapter 4/C Strings.w"
int  CStrings__cmp(char *A, char *B) ;
#line 89 "inweb/foundation-module/Chapter 4/C Strings.w"
void  CStrings__transcode_ISO_string_to_UTF8(char *p, char *dest) ;
#line 110 "inweb/foundation-module/Chapter 4/C Strings.w"
void  CStrings__truncated_strcpy(char *to, char *from, int max) ;
#line 128 "inweb/foundation-module/Chapter 4/C Strings.w"
char * CStrings__park_string(char *from) ;
#line 139 "inweb/foundation-module/Chapter 4/C Strings.w"
void  CStrings__free_ssas(void) ;
#line 11 "inweb/foundation-module/Chapter 4/Wide Strings.w"
int  Wide__len(const inchar32_t *p) ;
#line 20 "inweb/foundation-module/Chapter 4/Wide Strings.w"
int  Wide__cmp(inchar32_t *A, inchar32_t *B) ;
#line 40 "inweb/foundation-module/Chapter 4/Wide Strings.w"
int  Wide__atoi(inchar32_t *p) ;
#line 57 "inweb/foundation-module/Chapter 4/Wide Strings.w"
void  Wide__copy(inchar32_t *to, inchar32_t *from) ;
#line 38 "inweb/foundation-module/Chapter 4/String Manipulation.w"
text_stream * Str__new(void) ;
#line 42 "inweb/foundation-module/Chapter 4/String Manipulation.w"
text_stream * Str__new_with_capacity(int c) ;
#line 48 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__dispose_of(text_stream *text) ;
#line 57 "inweb/foundation-module/Chapter 4/String Manipulation.w"
text_stream * Str__duplicate(text_stream *E) ;
#line 73 "inweb/foundation-module/Chapter 4/String Manipulation.w"
text_stream * Str__new_from_wide_string(const inchar32_t *C_string) ;
#line 80 "inweb/foundation-module/Chapter 4/String Manipulation.w"
text_stream * Str__new_from_ISO_string(const char *C_string) ;
#line 86 "inweb/foundation-module/Chapter 4/String Manipulation.w"
text_stream * Str__new_from_UTF8_string(const char *C_string) ;
#line 92 "inweb/foundation-module/Chapter 4/String Manipulation.w"
text_stream * Str__new_from_locale_string(const char *C_string) ;
#line 101 "inweb/foundation-module/Chapter 4/String Manipulation.w"
text_stream * Str__from_wide_string(text_stream *S, inchar32_t *c_string) ;
#line 107 "inweb/foundation-module/Chapter 4/String Manipulation.w"
text_stream * Str__from_locale_string(text_stream *S, char *c_string) ;
#line 115 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__copy_to_ISO_string(char *C_string, text_stream *S, int buffer_size) ;
#line 119 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__copy_to_UTF8_string(char *C_string, text_stream *S, int buffer_size) ;
#line 123 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__copy_to_wide_string(inchar32_t *C_string, text_stream *S, int buffer_size) ;
#line 127 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__copy_to_locale_string(char *C_string, text_stream *S, int buffer_size) ;
#line 134 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__atoi(text_stream *S, int index) ;
#line 148 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__len(text_stream *S) ;
#line 169 "inweb/foundation-module/Chapter 4/String Manipulation.w"
string_position  Str__start(text_stream *S) ;
#line 173 "inweb/foundation-module/Chapter 4/String Manipulation.w"
string_position  Str__at(text_stream *S, int i) ;
#line 179 "inweb/foundation-module/Chapter 4/String Manipulation.w"
string_position  Str__end(text_stream *S) ;
#line 186 "inweb/foundation-module/Chapter 4/String Manipulation.w"
string_position  Str__back(string_position P) ;
#line 190 "inweb/foundation-module/Chapter 4/String Manipulation.w"
string_position  Str__forward(string_position P) ;
#line 194 "inweb/foundation-module/Chapter 4/String Manipulation.w"
string_position  Str__plus(string_position P, int increment) ;
#line 198 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__width_between(string_position P1, string_position P2) ;
#line 203 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__in_range(string_position P) ;
#line 208 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__index(string_position P) ;
#line 224 "inweb/foundation-module/Chapter 4/String Manipulation.w"
inchar32_t  Str__get(string_position P) ;
#line 229 "inweb/foundation-module/Chapter 4/String Manipulation.w"
inchar32_t  Str__get_at(text_stream *S, int index) ;
#line 234 "inweb/foundation-module/Chapter 4/String Manipulation.w"
inchar32_t  Str__get_first_char(text_stream *S) ;
#line 238 "inweb/foundation-module/Chapter 4/String Manipulation.w"
inchar32_t  Str__get_last_char(text_stream *S) ;
#line 245 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__put(string_position P, inchar32_t C) ;
#line 257 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__put_at(text_stream *S, int index, inchar32_t C) ;
#line 264 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__clear(text_stream *S) ;
#line 268 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__truncate(text_stream *S, int len) ;
#line 276 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__remove_indentation(text_stream *S, int spaces_per_tab) ;
#line 302 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__rectify_indentation(text_stream *S, int spaces_per_tab) ;
#line 315 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__concatenate(text_stream *S1, text_stream *S2) ;
#line 319 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__copy(text_stream *S1, text_stream *S2) ;
#line 325 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__copy_tail(text_stream *S1, text_stream *S2, int from) ;
#line 336 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__copy_ISO_string(text_stream *S, char *C_string) ;
#line 341 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__copy_UTF8_string(text_stream *S, char *C_string) ;
#line 346 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__copy_wide_string(text_stream *S, inchar32_t *C_string) ;
#line 355 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__eq(text_stream *S1, text_stream *S2) ;
#line 360 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__eq_insensitive(text_stream *S1, text_stream *S2) ;
#line 365 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__ne(text_stream *S1, text_stream *S2) ;
#line 370 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__ne_insensitive(text_stream *S1, text_stream *S2) ;
#line 394 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__cmp(text_stream *S1, text_stream *S2) ;
#line 404 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__cmp_insensitive(text_stream *S1, text_stream *S2) ;
#line 425 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__prefix_eq(text_stream *S1, text_stream *S2, int N) ;
#line 434 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__suffix_eq(text_stream *S1, text_stream *S2, int N) ;
#line 443 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__begins_with(text_stream *S1, text_stream *S2) ;
#line 447 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__ends_with(text_stream *S1, text_stream *S2) ;
#line 454 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__prefix_eq_insensitive(text_stream *S1, text_stream *S2, int N) ;
#line 463 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__suffix_eq_insensitive(text_stream *S1, text_stream *S2, int N) ;
#line 472 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__begins_with_insensitive(text_stream *S1, text_stream *S2) ;
#line 476 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__ends_with_insensitive(text_stream *S1, text_stream *S2) ;
#line 483 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__begins_with_wide_string(text_stream *S, inchar32_t *prefix) ;
#line 492 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__ends_with_wide_string(text_stream *S, inchar32_t *suffix) ;
#line 502 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__eq_wide_string(text_stream *S1, inchar32_t *S2) ;
#line 513 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__eq_narrow_string(text_stream *S1, char *S2) ;
#line 524 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__ne_wide_string(text_stream *S1, inchar32_t *S2) ;
#line 531 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__is_whitespace(text_stream *S) ;
#line 541 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__trim_white_space(text_stream *S) ;
#line 570 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__trim_white_space_at_end(text_stream *S) ;
#line 581 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__trim_all_white_space_at_end(text_stream *S) ;
#line 595 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__delete_first_character(text_stream *S) ;
#line 599 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__delete_last_character(text_stream *S) ;
#line 604 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__delete_nth_character(text_stream *S, int n) ;
#line 609 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__delete_n_characters(text_stream *S, int n) ;
#line 622 "inweb/foundation-module/Chapter 4/String Manipulation.w"
void  Str__substr(OUTPUT_STREAM, string_position from, string_position to) ;
#line 628 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__includes_character(text_stream *S, inchar32_t c) ;
#line 636 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__includes_wide_string_at(text_stream *S, inchar32_t *prefix, int j) ;
#line 645 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__includes_wide_string_at_insensitive(text_stream *S, inchar32_t *prefix, int j) ;
#line 654 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__includes(text_stream *S, text_stream *T) ;
#line 669 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__includes_insensitive(text_stream *S, text_stream *T) ;
#line 685 "inweb/foundation-module/Chapter 4/String Manipulation.w"
int  Str__includes_at(text_stream *line, int i, text_stream *pattern) ;
#line 708 "inweb/foundation-module/Chapter 4/String Manipulation.w"
text_stream * Str__literal(inchar32_t *wide_C_string) ;
#line 24 "inweb/foundation-module/Chapter 4/Tab Stops.w"
tabbed_string_iterator  TabbedStr__new(text_stream *line, int tab_spacing) ;
#line 37 "inweb/foundation-module/Chapter 4/Tab Stops.w"
int  TabbedStr__get_index(tabbed_string_iterator *mdw) ;
#line 41 "inweb/foundation-module/Chapter 4/Tab Stops.w"
int  TabbedStr__get_position(tabbed_string_iterator *mdw) ;
#line 50 "inweb/foundation-module/Chapter 4/Tab Stops.w"
inchar32_t  TabbedStr__get_character(tabbed_string_iterator *mdw) ;
#line 60 "inweb/foundation-module/Chapter 4/Tab Stops.w"
int  TabbedStr__at_whole_character(tabbed_string_iterator *mdw) ;
#line 70 "inweb/foundation-module/Chapter 4/Tab Stops.w"
void  TabbedStr__advance(tabbed_string_iterator *mdw) ;
#line 75 "inweb/foundation-module/Chapter 4/Tab Stops.w"
void  TabbedStr__advance_by(tabbed_string_iterator *mdw, int N) ;
#line 84 "inweb/foundation-module/Chapter 4/Tab Stops.w"
int  TabbedStr__seek(tabbed_string_iterator *mdw, int pos) ;
#line 97 "inweb/foundation-module/Chapter 4/Tab Stops.w"
int  TabbedStr__eat_space(tabbed_string_iterator *mdw) ;
#line 106 "inweb/foundation-module/Chapter 4/Tab Stops.w"
int  TabbedStr__eat_spaces(int N, tabbed_string_iterator *mdw) ;
#line 120 "inweb/foundation-module/Chapter 4/Tab Stops.w"
int  TabbedStr__spaces_available(tabbed_string_iterator *mdw) ;
#line 130 "inweb/foundation-module/Chapter 4/Tab Stops.w"
int  TabbedStr__blank_from_here(tabbed_string_iterator *mdw) ;
#line 27 "inweb/foundation-module/Chapter 4/Textual Tables.w"
textual_table * TextualTables__new_table(void) ;
#line 39 "inweb/foundation-module/Chapter 4/Textual Tables.w"
text_stream * TextualTables__next_cell(textual_table *T) ;
#line 50 "inweb/foundation-module/Chapter 4/Textual Tables.w"
textual_table_row * TextualTables__begin_row(textual_table *T) ;
#line 62 "inweb/foundation-module/Chapter 4/Textual Tables.w"
textual_table_row * TextualTables__begin_footer_row(textual_table *T) ;
#line 73 "inweb/foundation-module/Chapter 4/Textual Tables.w"
void  TextualTables__tabulate(OUTPUT_STREAM, textual_table *T) ;
#line 80 "inweb/foundation-module/Chapter 4/Textual Tables.w"
void  TextualTables__tabulate_sorted(OUTPUT_STREAM, textual_table *T, int on) ;
#line 135 "inweb/foundation-module/Chapter 4/Textual Tables.w"
int  TextualTables__compare_rows(const void *ent1, const void *ent2) ;
#line 20 "inweb/foundation-module/Chapter 4/Text Files.w"
int  TextFiles__exists(filename *F) ;
#line 52 "inweb/foundation-module/Chapter 4/Text Files.w"
int  TextFiles__get_line_count(text_file_position *tfp) ;
#line 57 "inweb/foundation-module/Chapter 4/Text Files.w"
filename * TextFiles__get_filename(text_file_position *tfp) ;
#line 65 "inweb/foundation-module/Chapter 4/Text Files.w"
text_file_position  TextFiles__nowhere(void) ;
#line 75 "inweb/foundation-module/Chapter 4/Text Files.w"
text_file_position  TextFiles__at(filename *F, int line) ;
#line 89 "inweb/foundation-module/Chapter 4/Text Files.w"
int  TextFiles__read(filename *F, int escape_oddities, char *message, int serious, 	void (iterator)(text_stream *, text_file_position *, void *), 	text_file_position *start_at, void *state) ;
#line 185 "inweb/foundation-module/Chapter 4/Text Files.w"
void  TextFiles__read_line(OUTPUT_STREAM, int escape_oddities, text_file_position *tfp) ;
#line 210 "inweb/foundation-module/Chapter 4/Text Files.w"
void  TextFiles__lose_interest(text_file_position *tfp) ;
#line 248 "inweb/foundation-module/Chapter 4/Text Files.w"
unicode_file_buffer  TextFiles__create_ufb(void) ;
#line 255 "inweb/foundation-module/Chapter 4/Text Files.w"
unicode_file_buffer  TextFiles__create_filtered_ufb(int mode) ;
#line 261 "inweb/foundation-module/Chapter 4/Text Files.w"
inchar32_t  TextFiles__utf8_fgetc(FILE *from, const char **or_from, unicode_file_buffer *ufb) ;
#line 353 "inweb/foundation-module/Chapter 4/Text Files.w"
int  TextFiles__write_file_contents(OUTPUT_STREAM, filename *F) ;
#line 358 "inweb/foundation-module/Chapter 4/Text Files.w"
void  TextFiles__write_file_contents_helper(text_stream *text, text_file_position *tfp, 	void *state) ;
#line 30 "inweb/foundation-module/Chapter 4/Preprocessor.w"
linked_list * Preprocessor__preprocess(filename *prototype, filename *F, text_stream *header, 	linked_list *special_macros, general_pointer specifics, inchar32_t comment_char, 	int encoding) ;
#line 101 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void  Preprocessor__set_loop_var_name(preprocessor_loop *loop, text_stream *name) ;
#line 104 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void  Preprocessor__add_loop_iteration(preprocessor_loop *loop, text_stream *value) ;
#line 116 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void  Preprocessor__scan_line(text_stream *line, text_file_position *tfp, void *X) ;
#line 232 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void  Preprocessor__expand(text_stream *text, text_file_position *tfp, preprocessor_state *PPS) ;
#line 479 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void  Preprocessor__error(preprocessor_state *PPS, text_file_position *tfp, text_stream *text) ;
#line 494 "inweb/foundation-module/Chapter 4/Preprocessor.w"
int  Preprocessor__acceptable_variable_name(text_stream *name) ;
#line 513 "inweb/foundation-module/Chapter 4/Preprocessor.w"
text_stream * Preprocessor__read_variable(preprocessor_variable *var) ;
#line 517 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void  Preprocessor__write_variable(preprocessor_variable *var, text_stream *val) ;
#line 532 "inweb/foundation-module/Chapter 4/Preprocessor.w"
preprocessor_variable_set * Preprocessor__new_variable_set(preprocessor_variable_set *outer) ;
#line 539 "inweb/foundation-module/Chapter 4/Preprocessor.w"
preprocessor_variable * Preprocessor__find_variable_in_one(text_stream *name, 	preprocessor_variable_set *set) ;
#line 549 "inweb/foundation-module/Chapter 4/Preprocessor.w"
preprocessor_variable * Preprocessor__find_variable(text_stream *name, 	preprocessor_variable_set *set) ;
#line 563 "inweb/foundation-module/Chapter 4/Preprocessor.w"
preprocessor_variable * Preprocessor__ensure_variable(text_stream *name, 	preprocessor_variable_set *in_set) ;
#line 638 "inweb/foundation-module/Chapter 4/Preprocessor.w"
preprocessor_macro * Preprocessor__new_macro(linked_list *L, text_stream *name, 	text_stream *parameter_specification, 	void (*expander)(preprocessor_macro *, preprocessor_state *, text_stream **, preprocessor_loop *, text_file_position *), 	text_file_position *tfp) ;
#line 646 "inweb/foundation-module/Chapter 4/Preprocessor.w"
preprocessor_macro * Preprocessor__new_internal_macro(preprocessor_state *PPS, 	linked_list *L, text_stream *name, text_stream *parameter_specification, 	void (*expander)(preprocessor_macro *, preprocessor_state *, text_stream **, preprocessor_loop *, text_file_position *), 	text_file_position *tfp) ;
#line 706 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void  Preprocessor__add_line_to_macro(preprocessor_state *PPS, preprocessor_macro *mm, 	text_stream *line, text_file_position *tfp) ;
#line 724 "inweb/foundation-module/Chapter 4/Preprocessor.w"
linked_list * Preprocessor__list_of_reserved_macros(linked_list *special_macros) ;
#line 737 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void  Preprocessor__do_not_suppress_whitespace(preprocessor_macro *mm) ;
#line 742 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void  Preprocessor__new_loop_macro(linked_list *L, text_stream *name, 	text_stream *parameter_specification, 	void (*expander)(preprocessor_macro *, preprocessor_state *, text_stream **, preprocessor_loop *, text_file_position *), 	text_file_position *tfp) ;
#line 781 "inweb/foundation-module/Chapter 4/Preprocessor.w"
preprocessor_macro * Preprocessor__find_macro(linked_list *L, text_stream *name) ;
#line 796 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void  Preprocessor__default_expander(preprocessor_macro *mm, preprocessor_state *PPS, 	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) ;
#line 813 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void  Preprocessor__set_expander(preprocessor_macro *mm, preprocessor_state *PPS, 	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) ;
#line 828 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void  Preprocessor__repeat_expander(preprocessor_macro *mm, preprocessor_state *PPS, 	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) ;
#line 857 "inweb/foundation-module/Chapter 4/Preprocessor.w"
void  Preprocessor__end_loop_expander(preprocessor_macro *mm, preprocessor_state *PPS, 	text_stream **parameter_values, preprocessor_loop *loop, text_file_position *tfp) ;
#line 77 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
inchar32_t * Tries__search(match_trie *T, text_stream *p, inchar32_t *add_outcome) ;
#line 237 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
int  Tries__matches(match_trie *pos, inchar32_t c) ;
#line 257 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
int  Tries__is_ambiguous(match_trie *pos) ;
#line 267 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
match_trie * Tries__new(int mc) ;
#line 293 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
match_avinue * Tries__new_avinue(int from_start) ;
#line 300 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
void  Tries__add_to_avinue(match_avinue *mt, text_stream *from, inchar32_t *to) ;
#line 309 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
match_avinue * Tries__duplicate_avinue(match_avinue *A) ;
#line 327 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
inchar32_t * Tries__search_avinue(match_avinue *T, text_stream *p) ;
#line 339 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
void  Tries__log_avinue(OUTPUT_STREAM, void *vA) ;
#line 352 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"
void  Tries__log(OUTPUT_STREAM, match_trie *T) ;
#line 28 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
finite_state_machine * FSM__new_machine(fsm_state *start) ;
#line 71 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
fsm_state * FSM__new_state(text_stream *memo) ;
#line 82 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
fsm_state * FSM__new_state_from(fsm_state *existing) ;
#line 96 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
fsm_state * FSM__last_nonintermediate_state(finite_state_machine *fsm) ;
#line 108 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void  FSM__attach(fsm_state *state, finite_state_machine *fsm) ;
#line 132 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
fsm_transitions  FSM__new_transitions(fsm_state *state) ;
#line 162 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void  FSM__add_primitive(fsm_state *from, fsm_transitions *bank, inchar32_t c, 	fsm_state *to, int event, int first_cycle_only, general_pointer parameter, int len) ;
#line 219 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
fsm_state * FSM__find_next(fsm_state *from, inchar32_t c, int first_cycle_only) ;
#line 236 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void  FSM__add_transition(fsm_state *from, inchar32_t c, fsm_state *to) ;
#line 240 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void  FSM__add_entry_transition(fsm_state *from, inchar32_t c, fsm_state *to) ;
#line 244 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void  FSM__add_entry_transition_with_event(fsm_state *from, inchar32_t c, fsm_state *to, int event) ;
#line 248 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void  FSM__add_transition_with_event(fsm_state *from, inchar32_t c, fsm_state *to, int event) ;
#line 252 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void  FSM__add_general_transition(fsm_state *from, inchar32_t c, fsm_state *to, 	int event, int first_cycle_only, general_pointer par, int len) ;
#line 263 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void  FSM__add_transition_spelling_out(fsm_state *from, text_stream *text, fsm_state *to) ;
#line 267 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void  FSM__add_transition_spelling_out_with_events(fsm_state *from, text_stream *text, 	fsm_state *to, int fallback_event, int event) ;
#line 272 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void  FSM__add_transition_spelling_out_with_events_and_parameter(fsm_state *from, text_stream *text, 	fsm_state *to, int fallback_event, int event, general_pointer parameter) ;
#line 300 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void  FSM__reset_machine(finite_state_machine *fsm) ;
#line 308 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
int  FSM__cycle_machine(finite_state_machine *fsm, inchar32_t c, int *len) ;
#line 369 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
general_pointer  FSM__get_last_parameter(finite_state_machine *fsm) ;
#line 378 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void  FSM__write_fsm(OUTPUT_STREAM, finite_state_machine *fsm) ;
#line 425 "inweb/foundation-module/Chapter 4/Finite State Machines.w"
void  FSM__write_state(OUTPUT_STREAM, fsm_state *state) ;
#line 10 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int  Regexp__white_space(inchar32_t c) ;
#line 20 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int  Regexp__identifier_char(inchar32_t c) ;
#line 35 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int  Regexp__find_expansion(text_stream *text, inchar32_t on1, inchar32_t on2, 	inchar32_t off1, inchar32_t off2, int *len) ;
#line 51 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int  Regexp__find_open_brace(text_stream *text) ;
#line 62 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int  Regexp__string_is_white_space(text_stream *text) ;
#line 144 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
match_results  Regexp__create_mr(void) ;
#line 154 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
void  Regexp__dispose_of(match_results *mr) ;
#line 168 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int  Regexp__match(match_results *mr, text_stream *text, inchar32_t *pattern) ;
#line 175 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int  Regexp__match_from(match_results *mr, text_stream *text, inchar32_t *pattern, 	int x, int allow_partial) ;
#line 191 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
void  Regexp__prepare(match_results *mr) ;
#line 207 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int  Regexp__match_r(match_results *mr, text_stream *text, inchar32_t *pattern, 	match_position *scan_from, int allow_partial) ;
#line 352 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int  Regexp__get_cclass(inchar32_t *pattern, int ppos, int *len, int *from, int *to, int *reverse) ;
#line 385 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int  Regexp__test_cclass(inchar32_t c, int chcl, int range_from, int range_to, inchar32_t *drawn_from, int reverse) ;
#line 437 "inweb/foundation-module/Chapter 4/Pattern Matching.w"
int  Regexp__replace(text_stream *text, inchar32_t *pattern, inchar32_t *replacement, int options) ;
#line 47 "inweb/foundation-module/Chapter 4/JSON.w"
void  JSON__write_type(OUTPUT_STREAM, int t) ;
#line 79 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__new_null(void) ;
#line 93 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__new_boolean(int b) ;
#line 101 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__new_number(int b) ;
#line 108 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__new_double(double d) ;
#line 115 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__new_string(text_stream *S) ;
#line 126 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__new_array(void) ;
#line 133 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__add_to_array(JSON_value *array, JSON_value *new_entry) ;
#line 147 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__new_object(void) ;
#line 155 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__add_to_object(JSON_value *obj, text_stream *key, JSON_value *value) ;
#line 172 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__look_up_object(JSON_value *obj, text_stream *key) ;
#line 184 "inweb/foundation-module/Chapter 4/JSON.w"
void  JSON__change_object(JSON_value *obj, text_stream *key, JSON_value *val) ;
#line 197 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__error(text_stream *msg) ;
#line 208 "inweb/foundation-module/Chapter 4/JSON.w"
int  JSON__eq(JSON_value *val1, JSON_value *val2) ;
#line 232 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__decode(text_stream *T, text_file_position *tfp) ;
#line 236 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__decode_error(text_stream *err, text_file_position *tfp) ;
#line 245 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__decode_error_q(text_stream *err, text_file_position *tfp, 	text_stream *T, int from, int to) ;
#line 271 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__decode_range(text_stream *T, int from, int to, text_file_position *tfp) ;
#line 318 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__decode_array(JSON_value *array, text_stream *T, int from, int to, 	text_file_position *tfp) ;
#line 347 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__decode_array_entry(JSON_value *array, text_stream *T, int from, int to, 	text_file_position *tfp) ;
#line 356 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__decode_object(JSON_value *obj, text_stream *T, int from, int to, 	text_file_position *tfp) ;
#line 393 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__decode_object_entry(JSON_value *obj, text_stream *T, int from, int to, 	text_file_position *tfp) ;
#line 431 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__decode_number(text_stream *T, int from, int to, text_file_position *tfp) ;
#line 468 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_value * JSON__decode_string(text_stream *T, int from, int to, text_file_position *tfp) ;
#line 521 "inweb/foundation-module/Chapter 4/JSON.w"
void  JSON__encode(OUTPUT_STREAM, JSON_value *J) ;
#line 581 "inweb/foundation-module/Chapter 4/JSON.w"
void  JSON__encode_string(OUTPUT_STREAM, text_stream *T) ;
#line 613 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_requirement * JSON__single_choice(JSON_single_requirement *sing) ;
#line 620 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_requirement * JSON__add_alternative(JSON_requirement *so_far, 	JSON_single_requirement *sing) ;
#line 642 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_single_requirement * JSON__require_requirement(JSON_requirement *req) ;
#line 650 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_single_requirement * JSON__require_value(JSON_value *value) ;
#line 658 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_single_requirement * JSON__require_type(int t) ;
#line 686 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_type * JSON__new_type_requirement(int t) ;
#line 714 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_single_requirement * JSON__require_array_of(JSON_requirement *E_req) ;
#line 725 "inweb/foundation-module/Chapter 4/JSON.w"
void  JSON__require_entry(JSON_single_requirement *array_sr, JSON_requirement *entry_sr) ;
#line 737 "inweb/foundation-module/Chapter 4/JSON.w"
void  JSON__require_pair(JSON_single_requirement *obj_sr, text_stream *key, JSON_requirement *req) ;
#line 741 "inweb/foundation-module/Chapter 4/JSON.w"
void  JSON__allow_pair(JSON_single_requirement *obj_sr, text_stream *key, JSON_requirement *req) ;
#line 745 "inweb/foundation-module/Chapter 4/JSON.w"
void  JSON__require_pair_inner(JSON_single_requirement *obj_sr, text_stream *key, 	JSON_requirement *req, int opt) ;
#line 764 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_pair_requirement * JSON__look_up_pair(JSON_single_requirement *obj_sr, text_stream *key) ;
#line 777 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_single_requirement * JSON__error_sr(text_stream *msg) ;
#line 794 "inweb/foundation-module/Chapter 4/JSON.w"
int  JSON__validate(JSON_value *val, JSON_requirement *req, linked_list *errs) ;
#line 805 "inweb/foundation-module/Chapter 4/JSON.w"
void  JSON__validation_error(linked_list *errs, text_stream *err, lifo_stack *location) ;
#line 828 "inweb/foundation-module/Chapter 4/JSON.w"
int  JSON__validate_r(JSON_value *val, JSON_requirement *req, linked_list *errs, 	lifo_stack *location) ;
#line 847 "inweb/foundation-module/Chapter 4/JSON.w"
int  JSON__validate_single_r(JSON_value *val, JSON_single_requirement *req, 	linked_list *errs, lifo_stack *location) ;
#line 999 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_requirement * JSON__decode_req(text_stream *T, dictionary *known_names) ;
#line 1007 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_requirement * JSON__decode_req_range(text_stream *T, int from, int to, 	dictionary *known_names) ;
#line 1040 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_requirement * JSON__decode_req_alternative(JSON_requirement *req, text_stream *T, 	int from, int to, dictionary *known_names) ;
#line 1052 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_single_requirement * JSON__decode_sreq_range(text_stream *T, int from, int to, 	dictionary *known_names) ;
#line 1139 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_single_requirement * JSON__decode_req_array(JSON_single_requirement *array_sr, 	text_stream *T, int from, int to, dictionary *known_names) ;
#line 1173 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_single_requirement * JSON__decode_req_array_entry(JSON_single_requirement *array_sr, 	text_stream *T, int from, int to, dictionary *known_names) ;
#line 1183 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_single_requirement * JSON__decode_req_object(JSON_single_requirement *obj, 	text_stream *T, int from, int to, dictionary *known_names) ;
#line 1212 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_single_requirement * JSON__decode_req_object_entry(JSON_single_requirement *obj, 	text_stream *T, int from, int to, dictionary *known_names) ;
#line 1260 "inweb/foundation-module/Chapter 4/JSON.w"
void  JSON__encode_req(OUTPUT_STREAM, JSON_requirement *req) ;
#line 1264 "inweb/foundation-module/Chapter 4/JSON.w"
void  JSON__encode_req_r(OUTPUT_STREAM, JSON_requirement *req) ;
#line 1277 "inweb/foundation-module/Chapter 4/JSON.w"
void  JSON__encode_sreq_r(OUTPUT_STREAM, JSON_single_requirement *sing) ;
#line 1283 "inweb/foundation-module/Chapter 4/JSON.w"
void  JSON__encode_type(OUTPUT_STREAM, JSON_type *type) ;
#line 1362 "inweb/foundation-module/Chapter 4/JSON.w"
dictionary * JSON__read_requirements_file(dictionary *known, filename *F) ;
#line 1374 "inweb/foundation-module/Chapter 4/JSON.w"
void  JSON__read_requirements_file_helper(text_stream *text, text_file_position *tfp, 	void *v_state) ;
#line 1398 "inweb/foundation-module/Chapter 4/JSON.w"
void  JSON__process_req_defn(JSON_rrf_state *state) ;
#line 1411 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_requirement * JSON__decode_printing_errors(text_stream *defn, dictionary *dict, 	text_file_position *tfp) ;
#line 1430 "inweb/foundation-module/Chapter 4/JSON.w"
JSON_requirement * JSON__look_up_requirements(dictionary *known, text_stream *name) ;
#line 8 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__header(OUTPUT_STREAM, text_stream *title, filename *css1, filename *css2, 	filename *js1, filename *js2, void *state) ;
#line 24 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__footer(OUTPUT_STREAM) ;
#line 61 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__declare_as_HTML(OUTPUT_STREAM, int XHTML) ;
#line 83 "inweb/foundation-module/Chapter 5/HTML.w"
int  HTML__push_tag(OUTPUT_STREAM, char *tag, char *fn, int lc) ;
#line 98 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__pop_tag(OUTPUT_STREAM, char *tag, char *fn, int lc) ;
#line 118 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__completed(OUTPUT_STREAM) ;
#line 150 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__tag(OUTPUT_STREAM, char *tag, text_stream *details) ;
#line 159 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__tag_sc(OUTPUT_STREAM, char *tag, text_stream *details) ;
#line 166 "inweb/foundation-module/Chapter 5/HTML.w"
int  HTML__tag_formatting(char *tag) ;
#line 175 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__open(OUTPUT_STREAM, char *tag, text_stream *details, char *fn, int lc) ;
#line 184 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__close(OUTPUT_STREAM, char *tag, char *fn, int lc) ;
#line 193 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__open_indented_p(OUTPUT_STREAM, int depth, char *class) ;
#line 201 "inweb/foundation-module/Chapter 5/HTML.w"
int  HTML__pair_formatting(char *tag) ;
#line 223 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__begin_head(OUTPUT_STREAM, filename *CSS_file) ;
#line 241 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__end_head(OUTPUT_STREAM) ;
#line 246 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__title(OUTPUT_STREAM, text_stream *title) ;
#line 255 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__open_javascript(OUTPUT_STREAM, int define_project) ;
#line 264 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__close_javascript(OUTPUT_STREAM) ;
#line 270 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__incorporate_javascript(OUTPUT_STREAM, int define_project, filename *M) ;
#line 290 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__incorporate_javascript_from_file(OUTPUT_STREAM, filename *M) ;
#line 297 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__open_CSS(OUTPUT_STREAM) ;
#line 302 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__close_CSS(OUTPUT_STREAM) ;
#line 307 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__incorporate_CSS(OUTPUT_STREAM, filename *M) ;
#line 325 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__incorporate_CSS_from_file(OUTPUT_STREAM, filename *M) ;
#line 334 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__incorporate_HTML(OUTPUT_STREAM, filename *M) ;
#line 350 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__incorporate_HTML_from_file(OUTPUT_STREAM, filename *M) ;
#line 358 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__incorporate_helper(text_stream *line_of_template, 	text_file_position *tfp, void *OUT) ;
#line 366 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__begin_body(OUTPUT_STREAM, text_stream *class) ;
#line 371 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__end_body(OUTPUT_STREAM) ;
#line 379 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__begin_div_with_id(OUTPUT_STREAM, char *id) ;
#line 383 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__begin_div_with_class(OUTPUT_STREAM, char *cl) ;
#line 387 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__begin_div_with_class_and_id(OUTPUT_STREAM, char *cl, char *id, int hide) ;
#line 392 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__begin_div_with_id_S(OUTPUT_STREAM, text_stream *id, char *fn, int lc) ;
#line 399 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__begin_div_with_class_S(OUTPUT_STREAM, text_stream *cl, char *fn, int lc) ;
#line 406 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__begin_div_with_class_and_id_S(OUTPUT_STREAM, text_stream *cl, 	text_stream *id, int hide, char *fn, int lc) ;
#line 415 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__end_div(OUTPUT_STREAM) ;
#line 422 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__image(OUTPUT_STREAM, filename *F) ;
#line 426 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__image_to_dimensions(OUTPUT_STREAM, filename *F, text_stream *A, int w, int h) ;
#line 444 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__icon_with_tooltip(OUTPUT_STREAM, text_stream *icon_name, 	text_stream *tip, text_stream *tip2) ;
#line 460 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__anchor(OUTPUT_STREAM, text_stream *id) ;
#line 464 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__anchor_with_class(OUTPUT_STREAM, text_stream *id, text_stream *cl) ;
#line 468 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__begin_link(OUTPUT_STREAM, text_stream *to) ;
#line 472 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__begin_download_link(OUTPUT_STREAM, text_stream *to) ;
#line 476 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__begin_link_with_class(OUTPUT_STREAM, text_stream *cl, text_stream *to) ;
#line 480 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__begin_link_with_class_title(OUTPUT_STREAM, text_stream *cl, text_stream *to, text_stream *ti) ;
#line 484 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__begin_link_with_class_onclick(OUTPUT_STREAM, text_stream *cl, text_stream *to, text_stream *on) ;
#line 488 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__begin_link_with_class_title_onclick(OUTPUT_STREAM, text_stream *cl, text_stream *to, text_stream *ti, text_stream *on) ;
#line 497 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__end_link(OUTPUT_STREAM) ;
#line 506 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__set_link_abbreviation_path(pathname *P) ;
#line 509 "inweb/foundation-module/Chapter 5/HTML.w"
pathname * HTML__get_link_abbreviation_path(void) ;
#line 517 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__begin_plain_html_table(OUTPUT_STREAM) ;
#line 521 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__begin_wide_html_table(OUTPUT_STREAM) ;
#line 528 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__begin_html_table(OUTPUT_STREAM, text_stream *classname, int full_width, 	int border, int cellspacing, int cellpadding, int height, int width) ;
#line 540 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__begin_html_table_bg(OUTPUT_STREAM, text_stream *classname, int full_width, 	int border, int cellspacing, int cellpadding, int height, int width, text_stream *bg) ;
#line 553 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__first_html_column(OUTPUT_STREAM, int width) ;
#line 558 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__first_html_column_nowrap(OUTPUT_STREAM, int width, text_stream *classname) ;
#line 569 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__first_html_column_spaced(OUTPUT_STREAM, int width) ;
#line 577 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__first_html_column_coloured(OUTPUT_STREAM, int width, text_stream *classname, 	int cs) ;
#line 590 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__next_html_column(OUTPUT_STREAM, int width) ;
#line 596 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__next_html_column_centred(OUTPUT_STREAM, int width) ;
#line 602 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__next_html_column_spanning(OUTPUT_STREAM, int width, int sp) ;
#line 608 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__next_html_column_nowrap(OUTPUT_STREAM, int width) ;
#line 614 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__next_html_column_spaced(OUTPUT_STREAM, int width) ;
#line 620 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__next_html_column_nw(OUTPUT_STREAM, int width) ;
#line 626 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__next_html_column_w(OUTPUT_STREAM, int width) ;
#line 632 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__next_html_column_right_justified(OUTPUT_STREAM, int width) ;
#line 637 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__end_html_row(OUTPUT_STREAM) ;
#line 641 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__end_html_table(OUTPUT_STREAM) ;
#line 652 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__open_coloured_box(OUTPUT_STREAM, text_stream *classname, int rounding) ;
#line 660 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__close_coloured_box(OUTPUT_STREAM, text_stream *classname, int rounding) ;
#line 666 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__box_corner(OUTPUT_STREAM, text_stream *classname, text_stream *corner) ;
#line 676 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__comment(OUTPUT_STREAM, text_stream *text) ;
#line 680 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__heading(OUTPUT_STREAM, char *tag, text_stream *text) ;
#line 687 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__hr(OUTPUT_STREAM, char *class) ;
#line 852 "inweb/foundation-module/Chapter 5/HTML.w"
inchar32_t * HTML__translate_colour_name(inchar32_t *original) ;
#line 860 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__begin_colour(OUTPUT_STREAM, text_stream *col) ;
#line 863 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__end_colour(OUTPUT_STREAM) ;
#line 870 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__begin_span(OUTPUT_STREAM, text_stream *class_name) ;
#line 877 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__end_span(OUTPUT_STREAM) ;
#line 885 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__write_xml_safe_text(OUTPUT_STREAM, text_stream *txt) ;
#line 916 "inweb/foundation-module/Chapter 5/HTML.w"
void  HTML__put(OUTPUT_STREAM, inchar32_t charcode) ;
#line 16 "inweb/foundation-module/Chapter 5/HTML Entities.w"
int  HTMLEntities__parse(text_stream *entity, inchar32_t *A, inchar32_t *B) ;
#line 57 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__set_tracing(int state) ;
#line 99 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__parse(text_stream *text) ;
#line 103 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__parse_using(text_stream *text, md_links_dictionary *dict) ;
#line 107 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__parse_block_structure(text_stream *text) ;
#line 111 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__parse_block_structure_using(text_stream *text, 	md_links_dictionary *dict) ;
#line 116 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__parse_inline(text_stream *text) ;
#line 120 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__parse_inline_using(text_stream *text, md_links_dictionary *dict) ;
#line 124 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__parse_all_blocks_inline(markdown_item *tree, text_stream *text) ;
#line 128 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__parse_all_blocks_inline_using(markdown_item *tree, 	text_stream *text, md_links_dictionary *dict) ;
#line 133 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__parse_extended(text_stream *text, markdown_variation *variation) ;
#line 137 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__parse_using_extended(text_stream *text, md_links_dictionary *dict, 	markdown_variation *variation) ;
#line 142 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__parse_block_structure_extended(text_stream *text, 	markdown_variation *variation) ;
#line 147 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__parse_block_structure_using_extended(text_stream *text, 	md_links_dictionary *dict, markdown_variation *variation) ;
#line 152 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__parse_inline_extended(text_stream *text, 	markdown_variation *variation) ;
#line 157 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__parse_inline_using_extended(text_stream *text, 	md_links_dictionary *dict, markdown_variation *variation) ;
#line 162 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__parse_all_blocks_inline_extended(markdown_item *tree, 	text_stream *text, markdown_variation *variation) ;
#line 167 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__parse_all_blocks_inline_using_extended(markdown_item *tree, 	text_stream *text, md_links_dictionary *dict, markdown_variation *variation) ;
#line 176 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__parse_general(markdown_item *tree, text_stream *text, 	md_links_dictionary *dict, int phase_I, int phase_II, markdown_variation *variation) ;
#line 252 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__render(OUTPUT_STREAM, markdown_item *tree) ;
#line 256 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__render_extended(OUTPUT_STREAM, markdown_item *tree, 	markdown_variation *variation) ;
#line 261 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__render_bodied_extended(OUTPUT_STREAM, markdown_item *tree, 	markdown_variation *variation) ;
#line 362 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__new_item_type(int mit, text_stream *name) ;
#line 371 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__new_container_block_type(int mit, text_stream *name) ;
#line 377 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__new_leaf_block_type(int mit, text_stream *name) ;
#line 382 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__new_inline_type(int mit, text_stream *name) ;
#line 387 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__new_plainish_inline_type(int mit, text_stream *name) ;
#line 394 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__new_quasiplainish_inline_type(int mit, text_stream *name) ;
#line 400 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__create_item_types(void) ;
#line 453 "inweb/foundation-module/Chapter 5/Markdown.w"
text_stream * Markdown__item_type_name(int t) ;
#line 458 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__item_type_container_block(int t) ;
#line 463 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__item_type_leaf_block(int t) ;
#line 472 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__item_type_inline(int t) ;
#line 480 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__plainish(markdown_item *md) ;
#line 485 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__item_type_plainish(int t) ;
#line 493 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__quasi_plainish(markdown_item *md) ;
#line 498 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__item_type_quasi_plainish(int t) ;
#line 539 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__new_item(int type) ;
#line 566 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__deep_copy(markdown_item *md) ;
#line 587 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__add_to(markdown_item *md, markdown_item *owner) ;
#line 597 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__get_heading_level(markdown_item *md) ;
#line 602 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__set_heading_level(markdown_item *md, int L) ;
#line 611 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__get_column_count(markdown_item *md) ;
#line 616 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__set_column_count(markdown_item *md, int L) ;
#line 625 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__get_alignment(markdown_item *md) ;
#line 630 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__set_alignment(markdown_item *md, int L) ;
#line 639 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__get_filtered_state(markdown_item *md) ;
#line 644 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__set_filtered_state(markdown_item *md, int L) ;
#line 650 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__tag_should_be_filtered(text_stream *tag) ;
#line 666 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__get_add_protocol_state(markdown_item *md) ;
#line 673 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__set_add_protocol_state(markdown_item *md, int L) ;
#line 684 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__get_tick_state(markdown_item *md) ;
#line 689 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__set_tick_state(markdown_item *md, int L) ;
#line 699 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__get_backtick_count(markdown_item *md) ;
#line 704 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__set_backtick_count(markdown_item *md, int L) ;
#line 713 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__get_item_number(markdown_item *md) ;
#line 719 "inweb/foundation-module/Chapter 5/Markdown.w"
inchar32_t  Markdown__get_item_flavour(markdown_item *md) ;
#line 730 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__set_item_number_and_flavour(markdown_item *md, int L, inchar32_t f) ;
#line 754 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__get_alert_type(markdown_item *md) ;
#line 759 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__set_alert_type(markdown_item *md, int L) ;
#line 773 "inweb/foundation-module/Chapter 5/Markdown.w"
inchar32_t  Markdown__get_unescaped(md_charpos pos, int offset) ;
#line 786 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__unescaped_run(md_charpos pos, inchar32_t of) ;
#line 796 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__new_volume_marker(text_stream *title) ;
#line 802 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__new_file_marker(filename *F) ;
#line 808 "inweb/foundation-module/Chapter 5/Markdown.w"
filename * Markdown__get_filename(markdown_item *md) ;
#line 820 "inweb/foundation-module/Chapter 5/Markdown.w"
markdown_item * Markdown__new_slice(int type, text_stream *text, int from, int to) ;
#line 834 "inweb/foundation-module/Chapter 5/Markdown.w"
inchar32_t  Markdown__get_at(markdown_item *md, int at) ;
#line 845 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__width(markdown_item *md) ;
#line 884 "inweb/foundation-module/Chapter 5/Markdown.w"
md_charpos  Markdown__nowhere(void) ;
#line 891 "inweb/foundation-module/Chapter 5/Markdown.w"
md_charpos  Markdown__pos(markdown_item *md, int at) ;
#line 899 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__somewhere(md_charpos pos) ;
#line 907 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__pos_eq(md_charpos A, md_charpos B) ;
#line 918 "inweb/foundation-module/Chapter 5/Markdown.w"
int  Markdown__is_in(md_charpos pos, markdown_item *md) ;
#line 930 "inweb/foundation-module/Chapter 5/Markdown.w"
md_charpos  Markdown__left_edge_of(markdown_item *md) ;
#line 940 "inweb/foundation-module/Chapter 5/Markdown.w"
md_charpos  Markdown__advance(md_charpos pos) ;
#line 953 "inweb/foundation-module/Chapter 5/Markdown.w"
md_charpos  Markdown__advance_plainish_only(md_charpos pos) ;
#line 965 "inweb/foundation-module/Chapter 5/Markdown.w"
md_charpos  Markdown__advance_quasi_plainish_only(md_charpos pos) ;
#line 977 "inweb/foundation-module/Chapter 5/Markdown.w"
md_charpos  Markdown__advance_up_to(md_charpos pos, md_charpos end) ;
#line 984 "inweb/foundation-module/Chapter 5/Markdown.w"
md_charpos  Markdown__advance_up_to_plainish_only(md_charpos pos, md_charpos end) ;
#line 991 "inweb/foundation-module/Chapter 5/Markdown.w"
md_charpos  Markdown__advance_up_to_quasi_plainish_only(md_charpos pos, md_charpos end) ;
#line 1001 "inweb/foundation-module/Chapter 5/Markdown.w"
inchar32_t  Markdown__get(md_charpos pos) ;
#line 1005 "inweb/foundation-module/Chapter 5/Markdown.w"
inchar32_t  Markdown__get_offset(md_charpos pos, int by) ;
#line 1010 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__put(md_charpos pos, inchar32_t c) ;
#line 1014 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__put_offset(md_charpos pos, int by, inchar32_t c) ;
#line 1027 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__cut_to_just_before(markdown_item *chain_from, md_charpos cut_point, 	markdown_item **left_segment, markdown_item **right_segment) ;
#line 1057 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__cut_to_just_at(markdown_item *chain_from, md_charpos cut_point, 	markdown_item **left_segment, markdown_item **right_segment) ;
#line 1087 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__cut_interval(markdown_item *chain_from, md_charpos A, md_charpos B, 	markdown_item **left_segment, markdown_item **middle_segment, markdown_item **right_segment) ;
#line 1110 "inweb/foundation-module/Chapter 5/Markdown.w"
md_links_dictionary * Markdown__new_links_dictionary(void) ;
#line 1123 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__create(md_links_dictionary *dict, text_stream *label, 	text_stream *destination, text_stream *title) ;
#line 1146 "inweb/foundation-module/Chapter 5/Markdown.w"
md_link_dictionary_entry * Markdown__look_up(md_links_dictionary *dict, text_stream *label) ;
#line 1167 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__normalise_link_label(text_stream *label) ;
#line 1190 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__debug_char(OUTPUT_STREAM, inchar32_t c) ;
#line 1201 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__debug_char_briefly(OUTPUT_STREAM, inchar32_t c) ;
#line 1211 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__debug_pos(OUTPUT_STREAM, md_charpos A) ;
#line 1220 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__debug_interval(OUTPUT_STREAM, md_charpos A, md_charpos B) ;
#line 1235 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__debug_item(OUTPUT_STREAM, markdown_item *md) ;
#line 1283 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__debug_subtree(OUTPUT_STREAM, markdown_item *md) ;
#line 1288 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__debug_chain(OUTPUT_STREAM, markdown_item *md) ;
#line 1292 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__debug_chain_label(OUTPUT_STREAM, markdown_item *md, text_stream *label) ;
#line 1309 "inweb/foundation-module/Chapter 5/Markdown.w"
void  Markdown__debug_item_r(OUTPUT_STREAM, markdown_item *md) ;
#line 75 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
md_doc_state * MDBlockParser__initialise(markdown_variation *variation, 	markdown_item *head, md_links_dictionary *dict) ;
#line 121 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
markdown_item * MDBlockParser__latest_paragraph(md_doc_state *state) ;
#line 125 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
markdown_item * MDBlockParser__latest_HTML_block(md_doc_state *state) ;
#line 129 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
markdown_item * MDBlockParser__latest_code_block(md_doc_state *state) ;
#line 132 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
markdown_item * MDBlockParser__latest_receiver(md_doc_state *state, int type) ;
#line 144 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void  MDBlockParser__make_receiver(md_doc_state *state, markdown_item *block) ;
#line 155 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void  MDBlockParser__remove_receiver(md_doc_state *state, markdown_item *block) ;
#line 187 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void  MDBlockParser__clear_fencing_data(md_doc_state *state) ;
#line 198 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void  MDBlockParser__clear_HTML_data(md_doc_state *state) ;
#line 242 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void  MDBlockParser__clear_marker(positional_marker *marker) ;
#line 268 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void  MDBlockParser__impose_marker_limit(md_doc_state *state, int limit) ;
#line 272 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void  MDBlockParser__lift_marker_limit(md_doc_state *state) ;
#line 281 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
positional_marker * MDBlockParser__new_marker_at(md_doc_state *state, int position, int type) ;
#line 298 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
positional_marker * MDBlockParser__marker_at(md_doc_state *state, int position) ;
#line 308 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void  MDBlockParser__debug_positional_stack(OUTPUT_STREAM, 	md_doc_state *state) ;
#line 319 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void  MDBlockParser__debug_marker(OUTPUT_STREAM, positional_marker *marker, int in_full) ;
#line 343 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
tabbed_string_iterator  MDBlockParser__block_quote_marker(tabbed_string_iterator line_scanner) ;
#line 352 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
tabbed_string_iterator  MDBlockParser__bullet_list_marker(tabbed_string_iterator line_scanner, 	inchar32_t *flavour) ;
#line 371 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
tabbed_string_iterator  MDBlockParser__ordered_list_marker(tabbed_string_iterator line_scanner, 	int *v, inchar32_t *flavour) ;
#line 398 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
tabbed_string_iterator  MDBlockParser__footnote_text_marker(tabbed_string_iterator line_scanner, 	int *v) ;
#line 430 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int  MDBlockParser__thematic_marker(text_stream *line, int index) ;
#line 463 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int  MDBlockParser__parse_positional_markers(md_doc_state *state, tabbed_string_iterator *line_scanner) ;
#line 664 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
positional_marker * MDBlockParser__innermost_marker(md_doc_state *state) ;
#line 669 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int  MDBlockParser__marker_is_list_entry(positional_marker *marker) ;
#line 677 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int  MDBlockParser__marker_is_new_list_entry(positional_marker *marker) ;
#line 684 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int  MDBlockParser__marker_is_new_footnote_body(positional_marker *marker) ;
#line 701 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void  MDBlockParser__change_type(md_doc_state *state, markdown_item *block, int t) ;
#line 719 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void  MDBlockParser__mark_block_with_ws(md_doc_state *state, markdown_item *block) ;
#line 734 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void  MDBlockParser__open_block(md_doc_state *state, markdown_item *block) ;
#line 742 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void  MDBlockParser__close_block(md_doc_state *state, markdown_item *at) ;
#line 765 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void  MDBlockParser__turn_over_a_new_leaf(md_doc_state *state, markdown_item *block) ;
#line 776 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int  MDBlockParser__container_will_change(md_doc_state *state) ;
#line 809 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void  MDBlockParser__add_to_document(md_doc_state *state, text_stream *line) ;
#line 1614 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int  MDBlockParser__can_interpret_as(md_doc_state *state, text_stream *line, 	int indentation, int content_index, int which, text_stream *text_details, int *int_detail) ;
#line 2031 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int  MDBlockParser__advance_past_spacing(text_stream *tag, int i) ;
#line 2049 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int  MDBlockParser__remove_link_references(md_doc_state *state, markdown_item *at) ;
#line 2215 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int  MDBlockParser__count_cells(text_stream *line, int is_delimiter_row, 	markdown_item *table_item) ;
#line 2301 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void  MDBlockParser__gather_lists(md_doc_state *state, markdown_item *at) ;
#line 2320 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
int  MDBlockParser__in_same_list(markdown_item *A, markdown_item *B) ;
#line 2334 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void  MDBlockParser__propagate_white_space_follows(md_doc_state *state, markdown_item *at) ;
#line 2354 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"
void  MDBlockParser__task_list_items(md_doc_state *state, markdown_item *at) ;
#line 14 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
void  MDInlineParser__inline_recursion(markdown_variation *variation, 	md_links_dictionary *link_refs, markdown_item *at) ;
#line 54 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
markdown_item * MDInlineParser__inline(markdown_variation *variation, 	md_links_dictionary *link_refs, text_stream *text) ;
#line 74 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
markdown_item * MDInlineParser__make_inline_chain(markdown_variation *variation, 	markdown_item *owner, text_stream *text) ;
#line 115 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int  MDInlineParser__backtick_string(text_stream *text, int at, inchar32_t btc) ;
#line 629 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int  MDInlineParser__extended_autolink_domain_char(inchar32_t c) ;
#line 638 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int  MDInlineParser__extended_autolink_email_char(inchar32_t c) ;
#line 646 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int  MDInlineParser__extended_autolink_xmpp_resource_char(inchar32_t c) ;
#line 655 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int  MDInlineParser__extended_autolink_trailing_punctuation_char(inchar32_t c) ;
#line 893 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
void  MDInlineParser__links_and_images(markdown_variation *variation, 	md_links_dictionary *link_refs, markdown_item *owner, int images_only) ;
#line 1035 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
md_link_parse  MDInlineParser__first_valid_link(markdown_variation *variation, 	md_links_dictionary *link_refs, md_charpos from, md_charpos to, 	int images_only, int links_only) ;
#line 1376 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
void  MDInlineParser__emphasis(markdown_variation *variation, markdown_item *owner, 	int mask) ;
#line 1406 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int  MDInlineParser__delimiter_run(md_charpos pos, int mask) ;
#line 1449 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int  MDInlineParser__left_flanking(md_charpos pos, int count) ;
#line 1461 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int  MDInlineParser__right_flanking(md_charpos pos, int count) ;
#line 1476 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int  MDInlineParser__can_open_emphasis(md_charpos pos, int count) ;
#line 1485 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int  MDInlineParser__can_close_emphasis(md_charpos pos, int count) ;
#line 1806 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"
int  MDInlineParser__penalty(markdown_item *md) ;
#line 27 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
void  MDRenderer__render_extended(OUTPUT_STREAM, void *state, markdown_item *md, 	markdown_variation *variation, int extra_modes) ;
#line 35 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
void  MDRenderer__recurse(OUTPUT_STREAM, void *state, markdown_item *md, int mode, 	markdown_variation *variation) ;
#line 599 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
void  MDRenderer__slice(OUTPUT_STREAM, markdown_item *md, int mode) ;
#line 640 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
void  MDRenderer__stream(OUTPUT_STREAM, text_stream *stream, int mode) ;
#line 649 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
void  MDRenderer__char(OUTPUT_STREAM, inchar32_t c, int mode) ;
#line 703 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"
void  MDRenderer__hex_digit(OUTPUT_STREAM, unsigned int x) ;
#line 15 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void  MarkdownVariations__start(void) ;
#line 29 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_variation * MarkdownVariations__CommonMark(void) ;
#line 33 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_variation * MarkdownVariations__GitHub_flavored_Markdown(void) ;
#line 37 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_variation * MarkdownVariations__Inweb_flavoured_Markdown(void) ;
#line 41 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_variation * MarkdownVariations__simplified_Inweb_flavoured_Markdown(void) ;
#line 45 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_variation * MarkdownVariations__TeX_flavoured_Markdown(void) ;
#line 64 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_variation * MarkdownVariations__new(text_stream *name) ;
#line 74 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void  MarkdownVariations__add_feature(markdown_variation *variation, int feature_id) ;
#line 78 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void  MarkdownVariations__remove_feature(markdown_variation *variation, int feature_id) ;
#line 82 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void  MarkdownVariations__copy_features_of(markdown_variation *to, markdown_variation *from) ;
#line 97 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
markdown_feature * MarkdownVariations__new_feature(text_stream *name, int id) ;
#line 112 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
int  MarkdownVariations__supports(markdown_variation *variation, int feature_id) ;
#line 162 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void  MarkdownVariations__define_CommonMark(void) ;
#line 187 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void  MarkdownVariations__make_baseline_features_active(markdown_variation *variation) ;
#line 230 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void  MarkdownVariations__define_GFM(void) ;
#line 242 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void  MarkdownVariations__make_GitHub_features_active(markdown_variation *variation) ;
#line 254 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void  MarkdownVariations__GH_intervene_after_Phase_I(markdown_feature *feature, 	markdown_item *md, md_links_dictionary *link_references) ;
#line 259 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void  MarkdownVariations__find_alerts_r(markdown_item *md) ;
#line 325 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void  MarkdownVariations__define_IWFM(void) ;
#line 346 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void  MarkdownVariations__make_Inweb_features_active(markdown_variation *variation) ;
#line 355 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void  MarkdownVariations__make_simplified_Inweb_features_active(markdown_variation *variation) ;
#line 379 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void  MarkdownVariations__make_TeX_flavoured_Markdown_features_active(markdown_variation *variation) ;
#line 416 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
int  MarkdownVariations__intervene_in_rendering(markdown_variation *variation, 	text_stream *OUT, markdown_item *md, int mode) ;
#line 440 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void  MarkdownVariations__intervene_after_Phase_I(markdown_variation *variation, 	markdown_item *tree, md_links_dictionary *link_references) ;
#line 449 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void  MarkdownVariations__intervene_after_Phase_II(markdown_variation *variation, 	markdown_item *tree, md_links_dictionary *link_references) ;
#line 469 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
int  MarkdownVariations__multifile_mode(markdown_variation *variation, 	markdown_item *tree, md_links_dictionary *link_references) ;
#line 487 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void  MarkdownVariations__assign_URLs_to_headings(markdown_item *tree, 	md_links_dictionary *link_references) ;
#line 531 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
void  MarkdownVariations__multifile_r(markdown_item *md, md_links_dictionary *link_references, 	markdown_item *headings[7], markdown_item *file_item) ;
#line 583 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
text_stream * MarkdownVariations__URL_for_heading(markdown_item *md) ;
#line 12 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
markdown_variation * InformFlavouredMarkdown__variation(void) ;
#line 52 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
markdown_item * InformFlavouredMarkdown__error_item(text_stream *text) ;
#line 58 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
int  InformFlavouredMarkdown__render_errors(markdown_feature *feature, text_stream *OUT, 	markdown_item *md, int mode) ;
#line 95 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__OIH_intervene_after_Phase_I(markdown_feature *feature, 	markdown_item *md, md_links_dictionary *link_references) ;
#line 146 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__Inform_headings_intervene_after_Phase_I(markdown_feature *feature, 	markdown_item *tree, md_links_dictionary *link_references) ;
#line 151 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__Inform_headings_r(markdown_item *md) ;
#line 180 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__number_headings(markdown_item *tree) ;
#line 187 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__number_headings_r(markdown_item *md, 	int *section_number, int *chapter_number, text_stream *latest, int level) ;
#line 231 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
markdown_item * InformFlavouredMarkdown__find_section(markdown_item *md, text_stream *name) ;
#line 238 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__find_s(markdown_item *md, text_stream *name, markdown_item **result) ;
#line 262 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
int  InformFlavouredMarkdown__render_descriptive_headings(markdown_feature *feature, 	text_stream *OUT, markdown_item *md, int mode) ;
#line 327 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__EE_intervene_after_Phase_I(markdown_feature *feature, 	markdown_item *tree, md_links_dictionary *link_references) ;
#line 334 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__detect_embedded_examples_r(markdown_item *md, int *example_number) ;
#line 372 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__regroup_examples_r(markdown_item *md, int *example_number) ;
#line 399 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
markdown_item * InformFlavouredMarkdown__find_example(markdown_item *tree, int eg) ;
#line 407 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__find_e(markdown_item *md, int eg, markdown_item **result, 	int *counter) ;
#line 439 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
IFM_example * InformFlavouredMarkdown__new_example(text_stream *title, text_stream *desc, 	int star_count, int ecount) ;
#line 465 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
int  InformFlavouredMarkdown__EE_render(markdown_feature *feature, 	text_stream *OUT, markdown_item *md, int mode) ;
#line 478 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__render_example_heading(OUTPUT_STREAM, IFM_example *E, 	markdown_item *md) ;
#line 582 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__paste_buttons_intervene_after_Phase_I(markdown_feature *feature, 	markdown_item *tree, md_links_dictionary *link_references) ;
#line 587 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__pbiapi_r(markdown_item *md) ;
#line 643 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__PD_intervene_after_Phase_I(markdown_feature *feature, 	markdown_item *md, md_links_dictionary *link_references) ;
#line 649 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__PD_r(markdown_item *md, markdown_item **last_section) ;
#line 708 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
int  InformFlavouredMarkdown__PD_render(markdown_feature *feature, text_stream *OUT, 	markdown_item *md, int mode) ;
#line 763 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__HM_intervene_after_Phase_I(markdown_feature *feature, 	markdown_item *md, md_links_dictionary *link_references) ;
#line 800 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__PG_intervene_after_Phase_I(markdown_feature *feature, 	markdown_item *md, md_links_dictionary *link_references) ;
#line 822 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__expand_gate(markdown_item *md) ;
#line 843 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__set_gatekeeper_function(int (gatekeeper)(text_stream *)) ;
#line 847 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
int  InformFlavouredMarkdown__PG_render(markdown_feature *feature, text_stream *OUT, 	markdown_item *md, int mode) ;
#line 874 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
int  InformFlavouredMarkdown__SC_render(markdown_feature *feature, text_stream *OUT, 	markdown_item *md, int mode) ;
#ifdef LITERATE_MODULE
#line 1165 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__syntax_coloured_code(OUTPUT_STREAM, 	programming_language *pl, text_stream *text, text_stream *colouring, 	int from, int to, int mode) ;
#endif
#line 1191 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
void  InformFlavouredMarkdown__render_text(OUTPUT_STREAM, text_stream *text) ;
#line 99 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
ebook * Epub__new(text_stream *title, char *prefix) ;
#line 115 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
void  Epub__use_CSS_throughout(ebook *B, filename *F) ;
#line 119 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
void  Epub__use_CSS(ebook_volume *V, filename *F) ;
#line 123 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
text_stream * Epub__attach_metadata(ebook *B, inchar32_t *K, text_stream *V) ;
#line 137 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
text_stream * Epub__get_metadata(ebook *B, inchar32_t *K) ;
#line 145 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
text_stream * Epub__ensure_metadata(ebook *B, inchar32_t *K) ;
#line 151 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
ebook_page * Epub__note_page(ebook *B, filename *F, text_stream *title, text_stream *type) ;
#line 171 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
void  Epub__note_image(ebook *B, filename *F) ;
#line 179 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
ebook_volume * Epub__starts_volume(ebook *B, ebook_page *P, text_stream *title) ;
#line 190 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
ebook_chapter * Epub__starts_chapter(ebook *B, ebook_page *P, text_stream *title, text_stream *URL) ;
#line 203 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
void  Epub__set_mark_in_chapter(ebook_chapter *C, text_stream *text, text_stream *URL) ;
#line 216 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
pathname * Epub__begin_construction(ebook *B, pathname *P, filename *cover_image) ;
#line 300 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"
void  Epub__end_construction(ebook *B) ;
#line 10 "inweb/foundation-module/Chapter 6/Binary Files.w"
int  BinaryFiles__read_int8(FILE *binary_file, unsigned int *result) ;
#line 18 "inweb/foundation-module/Chapter 6/Binary Files.w"
int  BinaryFiles__read_int16(FILE *binary_file, unsigned int *result) ;
#line 29 "inweb/foundation-module/Chapter 6/Binary Files.w"
int  BinaryFiles__read_int32(FILE *binary_file, unsigned int *result) ;
#line 44 "inweb/foundation-module/Chapter 6/Binary Files.w"
int  BinaryFiles__read_int64(FILE *binary_file, unsigned long long *result) ;
#line 70 "inweb/foundation-module/Chapter 6/Binary Files.w"
int  BinaryFiles__write_int32(FILE *binary_file, unsigned int val) ;
#line 87 "inweb/foundation-module/Chapter 6/Binary Files.w"
void  BinaryFiles__swap_bytes32(unsigned int *value) ;
#line 95 "inweb/foundation-module/Chapter 6/Binary Files.w"
void  BinaryFiles__swap_bytes64(unsigned long long *value) ;
#line 113 "inweb/foundation-module/Chapter 6/Binary Files.w"
int  BinaryFiles__read_variable_length_integer(FILE *binary_file, unsigned int *result) ;
#line 130 "inweb/foundation-module/Chapter 6/Binary Files.w"
int  BinaryFiles__read_float80(FILE *binary_file, unsigned int *result) ;
#line 155 "inweb/foundation-module/Chapter 6/Binary Files.w"
int  BinaryFiles__read_string(FILE *binary_file, char *string, unsigned int length) ;
#line 167 "inweb/foundation-module/Chapter 6/Binary Files.w"
long int  BinaryFiles__size(filename *F) ;
#line 184 "inweb/foundation-module/Chapter 6/Binary Files.w"
FILE * BinaryFiles__open_for_reading(filename *F) ;
#line 190 "inweb/foundation-module/Chapter 6/Binary Files.w"
FILE * BinaryFiles__try_to_open_for_reading(filename *F) ;
#line 194 "inweb/foundation-module/Chapter 6/Binary Files.w"
FILE * BinaryFiles__open_for_writing(filename *F) ;
#line 200 "inweb/foundation-module/Chapter 6/Binary Files.w"
FILE * BinaryFiles__try_to_open_for_writing(filename *F) ;
#line 204 "inweb/foundation-module/Chapter 6/Binary Files.w"
void  BinaryFiles__close(FILE *handle) ;
#line 213 "inweb/foundation-module/Chapter 6/Binary Files.w"
int  BinaryFiles__copy(filename *from, filename *to, int suppress_error) ;
#line 243 "inweb/foundation-module/Chapter 6/Binary Files.w"
int  BinaryFiles__delete(filename *victim) ;
#line 271 "inweb/foundation-module/Chapter 6/Binary Files.w"
void  BinaryFiles__md5(OUTPUT_STREAM, filename *F, int (*mask)(uint64_t)) ;
#line 395 "inweb/foundation-module/Chapter 6/Binary Files.w"
uint32_t  BinaryFiles__rotate(uint32_t value, uint32_t shift) ;
#line 24 "inweb/foundation-module/Chapter 6/Image Dimensions.w"
int  ImageFiles__get_JPEG_dimensions(FILE *JPEG_file, unsigned int *width, unsigned int *height) ;
#line 77 "inweb/foundation-module/Chapter 6/Image Dimensions.w"
int  ImageFiles__get_PNG_dimensions(FILE *PNG_file, unsigned int *width, unsigned int *height) ;
#line 12 "inweb/foundation-module/Chapter 6/Sound Durations.w"
int  SoundFiles__get_AIFF_duration(FILE *pFile, unsigned int *pDuration, 	unsigned int *pBitsPerSecond, unsigned int *pChannels, unsigned int *pSampleRate) ;
#line 59 "inweb/foundation-module/Chapter 6/Sound Durations.w"
int  SoundFiles__get_OggVorbis_duration(FILE *pFile, unsigned int *pDuration, 	unsigned int *pBitsPerSecond, unsigned int *pChannels, unsigned int *pSampleRate) ;
#line 181 "inweb/foundation-module/Chapter 6/Sound Durations.w"
int  SoundFiles__get_MIDI_information(FILE *pFile, unsigned int *pType, 	unsigned int *pNumTracks) ;
#line 78 "inweb/foundation-module/Chapter 7/Version Numbers.w"
semantic_version_number  VersionNumbers__null(void) ;
#line 89 "inweb/foundation-module/Chapter 7/Version Numbers.w"
int  VersionNumbers__is_null(semantic_version_number V) ;
#line 103 "inweb/foundation-module/Chapter 7/Version Numbers.w"
void  VersionNumbers__to_text(OUTPUT_STREAM, semantic_version_number V) ;
#line 126 "inweb/foundation-module/Chapter 7/Version Numbers.w"
void  VersionNumbers__writer(OUTPUT_STREAM, char *format_string, void *vE) ;
#line 144 "inweb/foundation-module/Chapter 7/Version Numbers.w"
semantic_version_number  VersionNumbers__from_text(text_stream *T) ;
#line 219 "inweb/foundation-module/Chapter 7/Version Numbers.w"
int  VersionNumbers__le(semantic_version_number V1, semantic_version_number V2) ;
#line 257 "inweb/foundation-module/Chapter 7/Version Numbers.w"
int  VersionNumbers__floor(int N) ;
#line 267 "inweb/foundation-module/Chapter 7/Version Numbers.w"
int  VersionNumbers__strict_atoi(text_stream *T) ;
#line 283 "inweb/foundation-module/Chapter 7/Version Numbers.w"
int  VersionNumbers__eq(semantic_version_number V1, semantic_version_number V2) ;
#line 289 "inweb/foundation-module/Chapter 7/Version Numbers.w"
int  VersionNumbers__ne(semantic_version_number V1, semantic_version_number V2) ;
#line 293 "inweb/foundation-module/Chapter 7/Version Numbers.w"
int  VersionNumbers__gt(semantic_version_number V1, semantic_version_number V2) ;
#line 297 "inweb/foundation-module/Chapter 7/Version Numbers.w"
int  VersionNumbers__ge(semantic_version_number V1, semantic_version_number V2) ;
#line 301 "inweb/foundation-module/Chapter 7/Version Numbers.w"
int  VersionNumbers__lt(semantic_version_number V1, semantic_version_number V2) ;
#line 308 "inweb/foundation-module/Chapter 7/Version Numbers.w"
int  VersionNumbers__cmp(semantic_version_number V1, semantic_version_number V2) ;
#line 38 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
void  VersionNumberRanges__write_range(OUTPUT_STREAM, semver_range *R) ;
#line 57 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
semver_range * VersionNumberRanges__any_range(void) ;
#line 66 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
int  VersionNumberRanges__is_any_range(semver_range *R) ;
#line 86 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
semver_range * VersionNumberRanges__compatibility_range(semantic_version_number V) ;
#line 105 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
semver_range * VersionNumberRanges__at_least_range(semantic_version_number V) ;
#line 112 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
semver_range * VersionNumberRanges__at_most_range(semantic_version_number V) ;
#line 122 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
int  VersionNumberRanges__version_ge_end(semantic_version_number V, range_end E) ;
#line 138 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
int  VersionNumberRanges__version_le_end(semantic_version_number V, range_end E) ;
#line 157 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
int  VersionNumberRanges__in_range(semantic_version_number V, semver_range *R) ;
#line 177 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
int  VersionNumberRanges__stricter(range_end E1, range_end E2, int lower) ;
#line 201 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"
int  VersionNumberRanges__intersect_range(semver_range *R1, semver_range *R2) ;
#line 17 "inweb/foundation-module/Chapter 7/Licence Data.w"
void  LicenceData__new_licence(text_stream *id, text_stream *name, int deprecated) ;
#line 28 "inweb/foundation-module/Chapter 7/Licence Data.w"
open_source_licence * LicenceData__from_SPDX_id(text_stream *id) ;
#line 11 "inweb/foundation-module/Chapter 7/SPDX Licences.w"
void  SPDXLicences__create(void) ;
#line 66 "inblorb/Chapter 1/Main.w"
int  main(int argc, char *argv[]) ;
#line 133 "inblorb/Chapter 1/Main.w"
void  Main__switch(int id, int val, text_stream *arg, void *state) ;
#line 141 "inblorb/Chapter 1/Main.w"
void  Main__bareword(int id, text_stream *opt, void *state) ;
#line 187 "inblorb/Chapter 1/Main.w"
void  Main__initialise_time_variables(void) ;
#line 217 "inblorb/Chapter 1/Main.w"
void  Main__print_banner(void) ;
#line 235 "inblorb/Chapter 1/Main.w"
void  Main__print_report(void) ;
#line 327 "inblorb/Chapter 1/Main.w"
void  Main__apply_css(pathname *css_path, text_stream *leaf) ;
#line 345 "inblorb/Chapter 1/Main.w"
void  Main__read_css_line(text_stream *line, text_file_position *tfp, void *X) ;
#line 20 "inblorb/Chapter 1/Blorb Errors.w"
void  BlorbErrors__set_error_position(text_file_position *tfp) ;
#line 24 "inblorb/Chapter 1/Blorb Errors.w"
void  BlorbErrors__describe_file_position(OUTPUT_STREAM) ;
#line 35 "inblorb/Chapter 1/Blorb Errors.w"
void  BlorbErrors__fatal(char *erm) ;
#line 45 "inblorb/Chapter 1/Blorb Errors.w"
void  BlorbErrors__fatal_fs(char *erm, filename *fn) ;
#line 58 "inblorb/Chapter 1/Blorb Errors.w"
void  BlorbErrors__error(char *erm) ;
#line 66 "inblorb/Chapter 1/Blorb Errors.w"
void  BlorbErrors__error_1(char *erm, char *s) ;
#line 74 "inblorb/Chapter 1/Blorb Errors.w"
void  BlorbErrors__error_1S(char *erm, text_stream *s) ;
#line 82 "inblorb/Chapter 1/Blorb Errors.w"
void  BlorbErrors__error_1f(char *erm, filename *F) ;
#line 90 "inblorb/Chapter 1/Blorb Errors.w"
void  BlorbErrors__error_1p(char *erm, pathname *P) ;
#line 98 "inblorb/Chapter 1/Blorb Errors.w"
void  BlorbErrors__errorf_1S(char *erm, text_stream *s1) ;
#line 105 "inblorb/Chapter 1/Blorb Errors.w"
void  BlorbErrors__errorf_2S(char *erm, text_stream *s1, text_stream *s2) ;
#line 115 "inblorb/Chapter 1/Blorb Errors.w"
void  BlorbErrors__warning_s(char *s) ;
#line 122 "inblorb/Chapter 1/Blorb Errors.w"
void  BlorbErrors__warning(text_stream *S) ;
#line 134 "inblorb/Chapter 1/Blorb Errors.w"
void  BlorbErrors__spool_error(text_stream *S) ;
#line 9 "inblorb/Chapter 1/Blurb Parser.w"
void  Parser__parse_blurb_file(filename *F) ;
#line 187 "inblorb/Chapter 1/Blurb Parser.w"
void  Parser__summarise_blurb(void) ;
#line 203 "inblorb/Chapter 1/Blurb Parser.w"
void  Parser__interpret_line(text_stream *command, text_file_position *tf, void *state) ;
#line 419 "inblorb/Chapter 1/Blurb Parser.w"
void  Parser__qualify_placeholder(text_stream *openUrl_path, text_stream *fileUrl_path, 	text_stream *original) ;
#line 77 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__four_word(FILE *F, int n) ;
#line 84 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__two_word(FILE *F, int n) ;
#line 89 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__one_byte(FILE *F, int n) ;
#line 93 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__s_four_word(unsigned char *F, int n) ;
#line 100 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__s_two_word(unsigned char *F, int n) ;
#line 105 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__s_one_byte(unsigned char *F, int n) ;
#line 124 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__add_chunk_to_blorb(char *id, int resource_num, filename *supplied_filename, char *index, 	unsigned char *data, int length) ;
#line 206 "inblorb/Chapter 2/Blorb Writer.w"
int  Writer__chunk_type_is_legal(char *type) ;
#line 215 "inblorb/Chapter 2/Blorb Writer.w"
int  Writer__index_entry_is_legal(char *entry) ;
#line 230 "inblorb/Chapter 2/Blorb Writer.w"
int  Writer__resource_seen(linked_list *L, int value) ;
#line 246 "inblorb/Chapter 2/Blorb Writer.w"
int  Writer__chunk_type_is_already_an_IFF(char *type) ;
#line 254 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__author_chunk(text_stream *t) ;
#line 262 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__copyright_chunk(text_stream *t) ;
#line 271 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__frontispiece_chunk(int pn) ;
#line 281 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__release_chunk(int rn) ;
#line 293 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__picture_chunk(int n, filename *fn, text_stream *alt) ;
#line 325 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__picture_chunk_text(text_stream *name, filename *F) ;
#line 343 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__sound_chunk(int n, filename *fn, text_stream *alt) ;
#line 380 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__sound_chunk_text(text_stream *name, filename *F) ;
#line 394 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__data_chunk(int n, filename *fn, text_stream *format) ;
#line 411 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__data_chunk_text(text_stream *name, filename *F, text_stream *format) ;
#line 427 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__add_rdes_record(int usage, int n, char *alt) ;
#line 435 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__rdes_chunk(void) ;
#line 457 "inblorb/Chapter 2/Blorb Writer.w"
char * Writer__alt_text_for(int n) ;
#line 470 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__executable_chunk(filename *fn) ;
#line 486 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__metadata_chunk(filename *fn) ;
#line 493 "inblorb/Chapter 2/Blorb Writer.w"
void  Writer__write_blorb_file(filename *out) ;
#line 46 "inblorb/Chapter 3/Releaser.w"
request * Requests__request_0(int kind, int privacy) ;
#line 58 "inblorb/Chapter 3/Releaser.w"
request * Requests__request_1(int kind, text_stream *text1, int privacy) ;
#line 64 "inblorb/Chapter 3/Releaser.w"
request * Requests__request_2(int kind, text_stream *text1, text_stream *text2, int privacy) ;
#line 71 "inblorb/Chapter 3/Releaser.w"
request * Requests__request_3(int kind, text_stream *text1, text_stream *text2, text_stream *text3, int privacy) ;
#line 82 "inblorb/Chapter 3/Releaser.w"
void  Requests__request_copy(text_stream *from, text_stream *to, text_stream *subfolder) ;
#line 92 "inblorb/Chapter 3/Releaser.w"
void  Requests__any_last_requests(void) ;
#line 117 "inblorb/Chapter 3/Releaser.w"
void  Requests__create_requested_material(void) ;
#line 292 "inblorb/Chapter 3/Releaser.w"
void  Requests__read_requested_file(text_stream *filename, text_file_position *tfp, void *state) ;
#line 334 "inblorb/Chapter 3/Releaser.w"
void  Requests__read_requested_ifile(text_stream *manifestline, text_file_position *tfp, void *state) ;
#line 400 "inblorb/Chapter 3/Releaser.w"
void  Requests__release_file_into_website(text_stream *name, text_stream *t, text_stream *sub) ;
#line 437 "inblorb/Chapter 3/Releaser.w"
void  Requests__add_links_to_requested_resources(OUTPUT_STREAM) ;
#line 471 "inblorb/Chapter 3/Releaser.w"
void  Requests__declare_where_blorb_should_be_copied(pathname *path) ;
#line 486 "inblorb/Chapter 3/Releaser.w"
void  Requests__report_requested_material(text_stream *ph) ;
#line 656 "inblorb/Chapter 3/Releaser.w"
int  Requests__count_requests_of_type(int t) ;
#line 13 "inblorb/Chapter 3/Resource Map.w"
void  ResourceMap__register_resource(int is_picture, int n, filename *fn, text_stream *alt) ;
#line 21 "inblorb/Chapter 3/Resource Map.w"
void  ResourceMap__register_picture(int n, filename *fn, text_stream *alt) ;
#line 25 "inblorb/Chapter 3/Resource Map.w"
void  ResourceMap__register_sound(int n, filename *fn, text_stream *alt) ;
#line 29 "inblorb/Chapter 3/Resource Map.w"
int  ResourceMap__transfer_resource(int is_pictures, pathname *destination) ;
#line 55 "inblorb/Chapter 3/Resource Map.w"
void  ResourceMap__transfer_pictures(pathname *destination) ;
#line 60 "inblorb/Chapter 3/Resource Map.w"
void  ResourceMap__transfer_sounds(pathname *destination) ;
#line 70 "inblorb/Chapter 3/Resource Map.w"
void  ResourceMap__write(filename *map_filename) ;
#line 51 "inblorb/Chapter 3/Solution Deviser.w"
void  Solution__walkthrough(filename *Skein_filename, filename *walkthrough_filename) ;
#line 71 "inblorb/Chapter 3/Solution Deviser.w"
void  Solution__build_skein_tree(filename *Skein_filename) ;
#line 79 "inblorb/Chapter 3/Solution Deviser.w"
void  Solution__read_skein_pass_1(text_stream *line, text_file_position *tfp, void *state) ;
#line 80 "inblorb/Chapter 3/Solution Deviser.w"
void  Solution__read_skein_pass_2(text_stream *line, text_file_position *tfp, void *state) ;
#line 90 "inblorb/Chapter 3/Solution Deviser.w"
void  Solution__read_skein_line(text_stream *line, int pass) ;
#line 170 "inblorb/Chapter 3/Solution Deviser.w"
void  Solution__find_node_ID_in_tag(OUTPUT_STREAM, text_stream *line, char *tag) ;
#line 185 "inblorb/Chapter 3/Solution Deviser.w"
int  Solution__find_text_of_tag(OUTPUT_STREAM, text_stream *line, char *tag) ;
#line 205 "inblorb/Chapter 3/Solution Deviser.w"
skein_node * Solution__find_node_with_ID(text_stream *id) ;
#line 216 "inblorb/Chapter 3/Solution Deviser.w"
void  Solution__undo_XML_escapes_in_string(text_stream *p) ;
#line 252 "inblorb/Chapter 3/Solution Deviser.w"
void  Solution__identify_relevant_lines(void) ;
#line 288 "inblorb/Chapter 3/Solution Deviser.w"
void  Solution__prune_irrelevant_lines(void) ;
#line 310 "inblorb/Chapter 3/Solution Deviser.w"
void  Solution__write_solution_file(filename *walkthrough_filename) ;
#line 326 "inblorb/Chapter 3/Solution Deviser.w"
void  Solution__recursively_solve(OUTPUT_STREAM, skein_node *skn, skein_node *last_branch) ;
#line 382 "inblorb/Chapter 3/Solution Deviser.w"
void  Solution__write_command(OUTPUT_STREAM, skein_node *cmd_skn, int form) ;
#line 413 "inblorb/Chapter 3/Solution Deviser.w"
void  Solution__write_branch_name(OUTPUT_STREAM, skein_node *skn) ;
#line 28 "inblorb/Chapter 3/Links and Auxiliary Files.w"
void  Links__create_auxiliary_file(text_stream *fn, text_stream *description, text_stream *subfolder) ;
#line 53 "inblorb/Chapter 3/Links and Auxiliary Files.w"
void  Links__get_extension_from_textual_filename(OUTPUT_STREAM, text_stream *filename) ;
#line 62 "inblorb/Chapter 3/Links and Auxiliary Files.w"
void  Links__get_leafname_from_textual_filename(OUTPUT_STREAM, text_stream *filename) ;
#line 73 "inblorb/Chapter 3/Links and Auxiliary Files.w"
void  Links__expand_AUXILIARY_variable(OUTPUT_STREAM) ;
#line 90 "inblorb/Chapter 3/Links and Auxiliary Files.w"
void  Links__expand_DOWNLOAD_variable(OUTPUT_STREAM) ;
#line 101 "inblorb/Chapter 3/Links and Auxiliary Files.w"
void  Links__download_link(OUTPUT_STREAM, text_stream *desc, filename *F, text_stream *relative_url, text_stream *form) ;
#line 138 "inblorb/Chapter 3/Links and Auxiliary Files.w"
void  Links__expand_COVER_variable(OUTPUT_STREAM) ;
#line 156 "inblorb/Chapter 3/Links and Auxiliary Files.w"
void  Links__request_copy_of_auxiliaries(void) ;
#line 34 "inblorb/Chapter 3/Placeholders.w"
void  Placeholders__initialise(void) ;
#line 68 "inblorb/Chapter 3/Placeholders.w"
placeholder * Placeholders__find(text_stream *name) ;
#line 76 "inblorb/Chapter 3/Placeholders.w"
text_stream * Placeholders__read(text_stream *name) ;
#line 86 "inblorb/Chapter 3/Placeholders.w"
void  Placeholders__set_to_number(text_stream *var, int v) ;
#line 100 "inblorb/Chapter 3/Placeholders.w"
void  Placeholders__set_to(text_stream *var, text_stream *text, int reservation) ;
#line 103 "inblorb/Chapter 3/Placeholders.w"
void  Placeholders__append_to(text_stream *var, text_stream *text) ;
#line 110 "inblorb/Chapter 3/Placeholders.w"
void  Placeholders__set_to_inner(text_stream *var, text_stream *text, int reservation, int extend) ;
#line 140 "inblorb/Chapter 3/Placeholders.w"
void  Placeholders__write(OUTPUT_STREAM, text_stream *var) ;
#line 28 "inblorb/Chapter 3/Templates.w"
void  Templates__new_path(pathname *P) ;
#line 47 "inblorb/Chapter 3/Templates.w"
pathname * Templates__best_path(pathname *P, text_stream *name) ;
#line 70 "inblorb/Chapter 3/Templates.w"
template_path * Templates__seek_file(text_stream *name, text_stream *leafname, pathname **at) ;
#line 91 "inblorb/Chapter 3/Templates.w"
template * Templates__find(text_stream *name) ;
#line 123 "inblorb/Chapter 3/Templates.w"
filename * Templates__find_file_in_specific_template(text_stream *name, text_stream *needed) ;
#line 145 "inblorb/Chapter 3/Templates.w"
filename * Templates__try_single(template *t, text_stream *needed) ;
#line 105 "inblorb/Chapter 3/Website Maker.w"
void  Websites__open_style(OUTPUT_STREAM, char *new) ;
#line 123 "inblorb/Chapter 3/Website Maker.w"
void  Websites__close_style(OUTPUT_STREAM, char *old) ;
#line 149 "inblorb/Chapter 3/Website Maker.w"
void  Websites__change_style(OUTPUT_STREAM, char *new) ;
#line 161 "inblorb/Chapter 3/Website Maker.w"
void  Websites__open_code(OUTPUT_STREAM) ;
#line 167 "inblorb/Chapter 3/Website Maker.w"
void  Websites__close_code(OUTPUT_STREAM) ;
#line 177 "inblorb/Chapter 3/Website Maker.w"
void  Websites__open_code_paragraph(OUTPUT_STREAM, int indentation) ;
#line 199 "inblorb/Chapter 3/Website Maker.w"
void  Websites__close_code_paragraph(OUTPUT_STREAM) ;
#line 211 "inblorb/Chapter 3/Website Maker.w"
void  Websites__open_table_cell(OUTPUT_STREAM) ;
#line 219 "inblorb/Chapter 3/Website Maker.w"
void  Websites__close_table_cell(OUTPUT_STREAM) ;
#line 231 "inblorb/Chapter 3/Website Maker.w"
void  Websites__web_copy(filename *from, filename *to) ;
#line 255 "inblorb/Chapter 3/Website Maker.w"
void  Websites__copy_html_line(text_stream *line, text_file_position *tfp, void *state) ;
#line 260 "inblorb/Chapter 3/Website Maker.w"
void  Websites__copy_html_line_r(text_stream *line, text_file_position *tfp, void *state) ;
#line 296 "inblorb/Chapter 3/Website Maker.w"
void  Websites__web_copy_source(filename *template, pathname *website_pathname) ;
#line 322 "inblorb/Chapter 3/Website Maker.w"
void  Websites__scan_source_text(void) ;
#line 358 "inblorb/Chapter 3/Website Maker.w"
void  Websites__scan_source_line(text_stream *line, text_file_position *tfp, void *state) ;
#line 456 "inblorb/Chapter 3/Website Maker.w"
void  Websites__write_source_text_pages(filename *template, pathname *website_pathname) ;
#line 552 "inblorb/Chapter 3/Website Maker.w"
void  Websites__expand_PAGENUMBER_variable(OUTPUT_STREAM) ;
#line 564 "inblorb/Chapter 3/Website Maker.w"
void  Websites__expand_PAGEEXTENT_variable(OUTPUT_STREAM) ;
#line 575 "inblorb/Chapter 3/Website Maker.w"
void  Websites__expand_SOURCELINKS_variable(OUTPUT_STREAM) ;
#line 614 "inblorb/Chapter 3/Website Maker.w"
void  Websites__expand_SOURCE_or_SOURCENOTES_variable(OUTPUT_STREAM, int SN) ;
#line 682 "inblorb/Chapter 3/Website Maker.w"
void  Websites__source_write_iterator(text_stream *line, text_file_position *tfp, void *state) ;
#line 696 "inblorb/Chapter 3/Website Maker.w"
int  Websites__write_source_line(text_stream *line, text_file_position *tfp) ;
#line 1005 "inblorb/Chapter 3/Website Maker.w"
void  Websites__typeset_contents_listing(int source_contents) ;
#line 26 "inblorb/Chapter 3/Base64.w"
void  Base64__encode(filename *in_filename, filename *out_filename, text_stream *top, text_stream *tail) ;
#line 37 "inblorb/Chapter 3/Base64.w"
void  Base64__encode_inner(OUTPUT_STREAM, FILE *IN, text_stream *top, text_stream *tail) ;
void Inweb_InC_register_nonterminals(void);
extern text_stream *TL_IS_0;
extern text_stream *TL_IS_1;
extern text_stream *TL_IS_2;
extern text_stream *TL_IS_3;
extern text_stream *TL_IS_4;
extern text_stream *TL_IS_5;
extern text_stream *TL_IS_6;
extern text_stream *TL_IS_7;
extern text_stream *TL_IS_8;
extern text_stream *TL_IS_9;
extern text_stream *TL_IS_10;
extern text_stream *TL_IS_11;
extern text_stream *TL_IS_12;
extern text_stream *TL_IS_13;
extern text_stream *TL_IS_14;
extern text_stream *TL_IS_15;
extern text_stream *TL_IS_16;
extern text_stream *TL_IS_17;
extern text_stream *TL_IS_18;
extern text_stream *TL_IS_19;
extern text_stream *TL_IS_20;
extern text_stream *TL_IS_21;
extern text_stream *TL_IS_22;
extern text_stream *TL_IS_23;
extern text_stream *TL_IS_24;
extern text_stream *TL_IS_25;
extern text_stream *TL_IS_26;
extern text_stream *TL_IS_27;
extern text_stream *TL_IS_28;
extern text_stream *TL_IS_29;
extern text_stream *TL_IS_30;
extern text_stream *TL_IS_31;
extern text_stream *TL_IS_32;
extern text_stream *TL_IS_33;
extern text_stream *TL_IS_34;
extern text_stream *TL_IS_35;
extern text_stream *TL_IS_36;
extern text_stream *TL_IS_37;
extern text_stream *TL_IS_38;
extern text_stream *TL_IS_39;
extern text_stream *TL_IS_40;
extern text_stream *TL_IS_41;
extern text_stream *TL_IS_42;
extern text_stream *TL_IS_43;
extern text_stream *TL_IS_44;
extern text_stream *TL_IS_45;
extern text_stream *TL_IS_46;
extern text_stream *TL_IS_47;
extern text_stream *TL_IS_48;
extern text_stream *TL_IS_49;
extern text_stream *TL_IS_50;
extern text_stream *TL_IS_51;
extern text_stream *TL_IS_52;
extern text_stream *TL_IS_53;
extern text_stream *TL_IS_54;
extern text_stream *TL_IS_55;
extern text_stream *TL_IS_56;
extern text_stream *TL_IS_57;
extern text_stream *TL_IS_58;
extern text_stream *TL_IS_59;
extern text_stream *TL_IS_60;
extern text_stream *TL_IS_61;
extern text_stream *TL_IS_62;
extern text_stream *TL_IS_63;
extern text_stream *TL_IS_64;
extern text_stream *TL_IS_65;
extern text_stream *TL_IS_66;
extern text_stream *TL_IS_67;
extern text_stream *TL_IS_68;
extern text_stream *TL_IS_69;
extern text_stream *TL_IS_70;
extern text_stream *TL_IS_71;
extern text_stream *TL_IS_72;
extern text_stream *TL_IS_73;
extern text_stream *TL_IS_74;
extern text_stream *TL_IS_75;
extern text_stream *TL_IS_76;
extern text_stream *TL_IS_77;
extern text_stream *TL_IS_78;
extern text_stream *TL_IS_79;
extern text_stream *TL_IS_80;
extern text_stream *TL_IS_81;
extern text_stream *TL_IS_82;
extern text_stream *TL_IS_83;
extern text_stream *TL_IS_84;
extern text_stream *TL_IS_85;
extern text_stream *TL_IS_86;
extern text_stream *TL_IS_87;
extern text_stream *TL_IS_88;
extern text_stream *TL_IS_89;
extern text_stream *TL_IS_90;
extern text_stream *TL_IS_91;
extern text_stream *TL_IS_92;
extern text_stream *TL_IS_93;
extern text_stream *TL_IS_94;
extern text_stream *TL_IS_95;
extern text_stream *TL_IS_96;
extern text_stream *TL_IS_97;
extern text_stream *TL_IS_98;
extern text_stream *TL_IS_99;
extern text_stream *TL_IS_100;
extern text_stream *TL_IS_101;
extern text_stream *TL_IS_102;
extern text_stream *TL_IS_103;
extern text_stream *TL_IS_104;
extern text_stream *TL_IS_105;
extern text_stream *TL_IS_106;
extern text_stream *TL_IS_107;
extern text_stream *TL_IS_108;
extern text_stream *TL_IS_109;
extern text_stream *TL_IS_110;
extern text_stream *TL_IS_111;
extern text_stream *TL_IS_112;
extern text_stream *TL_IS_113;
extern text_stream *TL_IS_114;
extern text_stream *TL_IS_115;
extern text_stream *TL_IS_116;
extern text_stream *TL_IS_117;
extern text_stream *TL_IS_118;
extern text_stream *TL_IS_119;
extern text_stream *TL_IS_120;
extern text_stream *TL_IS_121;
extern text_stream *TL_IS_122;
extern text_stream *TL_IS_123;
extern text_stream *TL_IS_124;
extern text_stream *TL_IS_125;
extern text_stream *TL_IS_126;
extern text_stream *TL_IS_127;
extern text_stream *TL_IS_128;
extern text_stream *TL_IS_129;
extern text_stream *TL_IS_130;
extern text_stream *TL_IS_131;
extern text_stream *TL_IS_132;
extern text_stream *TL_IS_133;
extern text_stream *TL_IS_134;
extern text_stream *TL_IS_135;
extern text_stream *TL_IS_136;
extern text_stream *TL_IS_137;
extern text_stream *TL_IS_138;
extern text_stream *TL_IS_139;
extern text_stream *TL_IS_140;
extern text_stream *TL_IS_141;
extern text_stream *TL_IS_142;
extern text_stream *TL_IS_143;
extern text_stream *TL_IS_144;
extern text_stream *TL_IS_145;
extern text_stream *TL_IS_146;
extern text_stream *TL_IS_147;
extern text_stream *TL_IS_148;
extern text_stream *TL_IS_149;
extern text_stream *TL_IS_150;
extern text_stream *TL_IS_151;
extern text_stream *TL_IS_152;
extern text_stream *TL_IS_153;
extern text_stream *TL_IS_154;
extern text_stream *TL_IS_155;
extern text_stream *TL_IS_156;
extern text_stream *TL_IS_157;
extern text_stream *TL_IS_158;
extern text_stream *TL_IS_159;
extern text_stream *TL_IS_160;
extern text_stream *TL_IS_161;
extern text_stream *TL_IS_162;
extern text_stream *TL_IS_163;
extern text_stream *TL_IS_164;
extern text_stream *TL_IS_165;
extern text_stream *TL_IS_166;
extern text_stream *TL_IS_167;
extern text_stream *TL_IS_168;
extern text_stream *TL_IS_169;
extern text_stream *TL_IS_170;
extern text_stream *TL_IS_171;
extern text_stream *TL_IS_172;
extern text_stream *TL_IS_173;
extern text_stream *TL_IS_174;
extern text_stream *TL_IS_175;
extern text_stream *TL_IS_176;
extern text_stream *TL_IS_177;
extern text_stream *TL_IS_178;
extern text_stream *TL_IS_179;
extern text_stream *TL_IS_180;
extern text_stream *TL_IS_181;
extern text_stream *TL_IS_182;
extern text_stream *TL_IS_183;
extern text_stream *TL_IS_184;
extern text_stream *TL_IS_185;
extern text_stream *TL_IS_186;
extern text_stream *TL_IS_187;
extern text_stream *TL_IS_188;
extern text_stream *TL_IS_189;
extern text_stream *TL_IS_190;
extern text_stream *TL_IS_191;
extern text_stream *TL_IS_192;
extern text_stream *TL_IS_193;
extern text_stream *TL_IS_194;
extern text_stream *TL_IS_195;
extern text_stream *TL_IS_196;
extern text_stream *TL_IS_197;
extern text_stream *TL_IS_198;
extern text_stream *TL_IS_199;
extern text_stream *TL_IS_200;
extern text_stream *TL_IS_201;
extern text_stream *TL_IS_202;
extern text_stream *TL_IS_203;
extern text_stream *TL_IS_204;
extern text_stream *TL_IS_205;
extern text_stream *TL_IS_206;
extern text_stream *TL_IS_207;
extern text_stream *TL_IS_208;
extern text_stream *TL_IS_209;
extern text_stream *TL_IS_210;
extern text_stream *TL_IS_211;
extern text_stream *TL_IS_212;
extern text_stream *TL_IS_213;
extern text_stream *TL_IS_214;
extern text_stream *TL_IS_215;
extern text_stream *TL_IS_216;
extern text_stream *TL_IS_217;
extern text_stream *TL_IS_218;
extern text_stream *TL_IS_219;
extern text_stream *TL_IS_220;
extern text_stream *TL_IS_221;
extern text_stream *TL_IS_222;
extern text_stream *TL_IS_223;
extern text_stream *TL_IS_224;
extern text_stream *TL_IS_225;
extern text_stream *TL_IS_226;
extern text_stream *TL_IS_227;
extern text_stream *TL_IS_228;
extern text_stream *TL_IS_229;
extern text_stream *TL_IS_230;
extern text_stream *TL_IS_231;
extern text_stream *TL_IS_232;
extern text_stream *TL_IS_233;
extern text_stream *TL_IS_234;
extern text_stream *TL_IS_235;
extern text_stream *TL_IS_236;
extern text_stream *TL_IS_237;
extern text_stream *TL_IS_238;
extern text_stream *TL_IS_239;
extern text_stream *TL_IS_240;
extern text_stream *TL_IS_241;
extern text_stream *TL_IS_242;
extern text_stream *TL_IS_243;
extern text_stream *TL_IS_244;
extern text_stream *TL_IS_245;
extern text_stream *TL_IS_246;
extern text_stream *TL_IS_247;
extern text_stream *TL_IS_248;
extern text_stream *TL_IS_249;
extern text_stream *TL_IS_250;
extern text_stream *TL_IS_251;
extern text_stream *TL_IS_252;
extern text_stream *TL_IS_253;
extern text_stream *TL_IS_254;
extern text_stream *TL_IS_255;
extern text_stream *TL_IS_256;
extern text_stream *TL_IS_257;
extern text_stream *TL_IS_258;
extern text_stream *TL_IS_259;
extern text_stream *TL_IS_260;
extern text_stream *TL_IS_261;
extern text_stream *TL_IS_262;
extern text_stream *TL_IS_263;
extern text_stream *TL_IS_264;
extern text_stream *TL_IS_265;
extern text_stream *TL_IS_266;
extern text_stream *TL_IS_267;
extern text_stream *TL_IS_268;
extern text_stream *TL_IS_269;
extern text_stream *TL_IS_270;
extern text_stream *TL_IS_271;
extern text_stream *TL_IS_272;
extern text_stream *TL_IS_273;
extern text_stream *TL_IS_274;
extern text_stream *TL_IS_275;
extern text_stream *TL_IS_276;
extern text_stream *TL_IS_277;
extern text_stream *TL_IS_278;
extern text_stream *TL_IS_279;
extern text_stream *TL_IS_280;
extern text_stream *TL_IS_281;
extern text_stream *TL_IS_282;
extern text_stream *TL_IS_283;
extern text_stream *TL_IS_284;
extern text_stream *TL_IS_285;
extern text_stream *TL_IS_286;
extern text_stream *TL_IS_287;
extern text_stream *TL_IS_288;
extern text_stream *TL_IS_289;
extern text_stream *TL_IS_290;
extern text_stream *TL_IS_291;
extern text_stream *TL_IS_292;
extern text_stream *TL_IS_293;
extern text_stream *TL_IS_294;
extern text_stream *TL_IS_295;
extern text_stream *TL_IS_296;
extern text_stream *TL_IS_297;
extern text_stream *TL_IS_298;
extern text_stream *TL_IS_299;
extern text_stream *TL_IS_300;
extern text_stream *TL_IS_301;
extern text_stream *TL_IS_302;
extern text_stream *TL_IS_303;
extern text_stream *TL_IS_304;
extern text_stream *TL_IS_305;
extern text_stream *TL_IS_306;
extern text_stream *TL_IS_307;
extern text_stream *TL_IS_308;
extern text_stream *TL_IS_309;
extern text_stream *TL_IS_310;
extern text_stream *TL_IS_311;
extern text_stream *TL_IS_312;
extern text_stream *TL_IS_313;
extern text_stream *TL_IS_314;
extern text_stream *TL_IS_315;
extern text_stream *TL_IS_316;
extern text_stream *TL_IS_317;
extern text_stream *TL_IS_318;
extern text_stream *TL_IS_319;
extern text_stream *TL_IS_320;
extern text_stream *TL_IS_321;
extern text_stream *TL_IS_322;
extern text_stream *TL_IS_323;
extern text_stream *TL_IS_324;
extern text_stream *TL_IS_325;
extern text_stream *TL_IS_326;
extern text_stream *TL_IS_327;
extern text_stream *TL_IS_328;
extern text_stream *TL_IS_329;
extern text_stream *TL_IS_330;
extern text_stream *TL_IS_331;
extern text_stream *TL_IS_332;
extern text_stream *TL_IS_333;
extern text_stream *TL_IS_334;
extern text_stream *TL_IS_335;
extern text_stream *TL_IS_336;
extern text_stream *TL_IS_337;
extern text_stream *TL_IS_338;
extern text_stream *TL_IS_339;
extern text_stream *TL_IS_340;
extern text_stream *TL_IS_341;
extern text_stream *TL_IS_342;
extern text_stream *TL_IS_343;
extern text_stream *TL_IS_344;
extern text_stream *TL_IS_345;
extern text_stream *TL_IS_346;
extern text_stream *TL_IS_347;
extern text_stream *TL_IS_348;
extern text_stream *TL_IS_349;
extern text_stream *TL_IS_350;
extern text_stream *TL_IS_351;
extern text_stream *TL_IS_352;
extern text_stream *TL_IS_353;
extern text_stream *TL_IS_354;
extern text_stream *TL_IS_355;
extern text_stream *TL_IS_356;
extern text_stream *TL_IS_357;
extern text_stream *TL_IS_358;
extern text_stream *TL_IS_359;
extern text_stream *TL_IS_360;
extern text_stream *TL_IS_361;
extern text_stream *TL_IS_362;
extern text_stream *TL_IS_363;
extern text_stream *TL_IS_364;
extern text_stream *TL_IS_365;
extern text_stream *TL_IS_366;
extern text_stream *TL_IS_367;
extern text_stream *TL_IS_368;
extern text_stream *TL_IS_369;
extern text_stream *TL_IS_370;
extern text_stream *TL_IS_371;
extern text_stream *TL_IS_372;
extern text_stream *TL_IS_373;
extern text_stream *TL_IS_374;
extern text_stream *TL_IS_375;
extern text_stream *TL_IS_376;
extern text_stream *TL_IS_377;
extern text_stream *TL_IS_378;
extern text_stream *TL_IS_379;
extern text_stream *TL_IS_380;
extern text_stream *TL_IS_381;
extern text_stream *TL_IS_382;
extern text_stream *TL_IS_383;
extern text_stream *TL_IS_384;
extern text_stream *TL_IS_385;
extern text_stream *TL_IS_386;
extern text_stream *TL_IS_387;
extern text_stream *TL_IS_388;
extern text_stream *TL_IS_389;
extern text_stream *TL_IS_390;
extern text_stream *TL_IS_391;
extern text_stream *TL_IS_392;
extern text_stream *TL_IS_393;
extern text_stream *TL_IS_394;
extern text_stream *TL_IS_395;
extern text_stream *TL_IS_396;
extern text_stream *TL_IS_397;
extern text_stream *TL_IS_398;
extern text_stream *TL_IS_399;
extern text_stream *TL_IS_400;
extern text_stream *TL_IS_401;
extern text_stream *TL_IS_402;
extern text_stream *TL_IS_403;
extern text_stream *TL_IS_404;
extern text_stream *TL_IS_405;
extern text_stream *TL_IS_406;
extern text_stream *TL_IS_407;
extern text_stream *TL_IS_408;
extern text_stream *TL_IS_409;
extern text_stream *TL_IS_410;
extern text_stream *TL_IS_411;
extern text_stream *TL_IS_412;
extern text_stream *TL_IS_413;
extern text_stream *TL_IS_414;
extern text_stream *TL_IS_415;
extern text_stream *TL_IS_416;
extern text_stream *TL_IS_417;
extern text_stream *TL_IS_418;
extern text_stream *TL_IS_419;
extern text_stream *TL_IS_420;
extern text_stream *TL_IS_421;
extern text_stream *TL_IS_422;
extern text_stream *TL_IS_423;
extern text_stream *TL_IS_424;
extern text_stream *TL_IS_425;
extern text_stream *TL_IS_426;
extern text_stream *TL_IS_427;
extern text_stream *TL_IS_428;
extern text_stream *TL_IS_429;
extern text_stream *TL_IS_430;
extern text_stream *TL_IS_431;
extern text_stream *TL_IS_432;
extern text_stream *TL_IS_433;
extern text_stream *TL_IS_434;
extern text_stream *TL_IS_435;
extern text_stream *TL_IS_436;
extern text_stream *TL_IS_437;
extern text_stream *TL_IS_438;
extern text_stream *TL_IS_439;
extern text_stream *TL_IS_440;
extern text_stream *TL_IS_441;
extern text_stream *TL_IS_442;
extern text_stream *TL_IS_443;
extern text_stream *TL_IS_444;
extern text_stream *TL_IS_445;
extern text_stream *TL_IS_446;
extern text_stream *TL_IS_447;
extern text_stream *TL_IS_448;
extern text_stream *TL_IS_449;
extern text_stream *TL_IS_450;
extern text_stream *TL_IS_451;
extern text_stream *TL_IS_452;
extern text_stream *TL_IS_453;
extern text_stream *TL_IS_454;
extern text_stream *TL_IS_455;
extern text_stream *TL_IS_456;
extern text_stream *TL_IS_457;
extern text_stream *TL_IS_458;
extern text_stream *TL_IS_459;
extern text_stream *TL_IS_460;
extern text_stream *TL_IS_461;
extern text_stream *TL_IS_462;
extern text_stream *TL_IS_463;
extern text_stream *TL_IS_464;
extern text_stream *TL_IS_465;
extern text_stream *TL_IS_466;
extern text_stream *TL_IS_467;
extern text_stream *TL_IS_468;
extern text_stream *TL_IS_469;
extern text_stream *TL_IS_470;
extern text_stream *TL_IS_471;
extern text_stream *TL_IS_472;
extern text_stream *TL_IS_473;
extern text_stream *TL_IS_474;
extern text_stream *TL_IS_475;
extern text_stream *TL_IS_476;
extern text_stream *TL_IS_477;
extern text_stream *TL_IS_478;
extern text_stream *TL_IS_479;
extern text_stream *TL_IS_480;
extern text_stream *TL_IS_481;
extern text_stream *TL_IS_482;
extern text_stream *TL_IS_483;
extern text_stream *TL_IS_484;
extern text_stream *TL_IS_485;
extern text_stream *TL_IS_486;
extern text_stream *TL_IS_487;
extern text_stream *TL_IS_488;
extern text_stream *TL_IS_489;
extern text_stream *TL_IS_490;
extern text_stream *TL_IS_491;
extern text_stream *TL_IS_492;
extern text_stream *TL_IS_493;
extern text_stream *TL_IS_494;
extern text_stream *TL_IS_495;
extern text_stream *TL_IS_496;
extern text_stream *TL_IS_497;
extern text_stream *TL_IS_498;
extern text_stream *TL_IS_499;
extern text_stream *TL_IS_500;
extern text_stream *TL_IS_501;
extern text_stream *TL_IS_502;
extern text_stream *TL_IS_503;
extern text_stream *TL_IS_504;
extern text_stream *TL_IS_505;
extern text_stream *TL_IS_506;
extern text_stream *TL_IS_507;
extern text_stream *TL_IS_508;
extern text_stream *TL_IS_509;
extern text_stream *TL_IS_510;
extern text_stream *TL_IS_511;
extern text_stream *TL_IS_512;
extern text_stream *TL_IS_513;
extern text_stream *TL_IS_514;
extern text_stream *TL_IS_515;
extern text_stream *TL_IS_516;
extern text_stream *TL_IS_517;
extern text_stream *TL_IS_518;
extern text_stream *TL_IS_519;
extern text_stream *TL_IS_520;
extern text_stream *TL_IS_521;
extern text_stream *TL_IS_522;
extern text_stream *TL_IS_523;
extern text_stream *TL_IS_524;
extern text_stream *TL_IS_525;
extern text_stream *TL_IS_526;
extern text_stream *TL_IS_527;
extern text_stream *TL_IS_528;
extern text_stream *TL_IS_529;
extern text_stream *TL_IS_530;
extern text_stream *TL_IS_531;
extern text_stream *TL_IS_532;
extern text_stream *TL_IS_533;
extern text_stream *TL_IS_534;
extern text_stream *TL_IS_535;
extern text_stream *TL_IS_536;
extern text_stream *TL_IS_537;
extern text_stream *TL_IS_538;
extern text_stream *TL_IS_539;
extern text_stream *TL_IS_540;
extern text_stream *TL_IS_541;
extern text_stream *TL_IS_542;
extern text_stream *TL_IS_543;
extern text_stream *TL_IS_544;
extern text_stream *TL_IS_545;
extern text_stream *TL_IS_546;
extern text_stream *TL_IS_547;
extern text_stream *TL_IS_548;
extern text_stream *TL_IS_549;
extern text_stream *TL_IS_550;
extern text_stream *TL_IS_551;
extern text_stream *TL_IS_552;
extern text_stream *TL_IS_553;
extern text_stream *TL_IS_554;
extern text_stream *TL_IS_555;
extern text_stream *TL_IS_556;
extern text_stream *TL_IS_557;
extern text_stream *TL_IS_558;
extern text_stream *TL_IS_559;
extern text_stream *TL_IS_560;
extern text_stream *TL_IS_561;
extern text_stream *TL_IS_562;
extern text_stream *TL_IS_563;
extern text_stream *TL_IS_564;
extern text_stream *TL_IS_565;
extern text_stream *TL_IS_566;
extern text_stream *TL_IS_567;
extern text_stream *TL_IS_568;
extern text_stream *TL_IS_569;
extern text_stream *TL_IS_570;
extern text_stream *TL_IS_571;
extern text_stream *TL_IS_572;
extern text_stream *TL_IS_573;
extern text_stream *TL_IS_574;
extern text_stream *TL_IS_575;
extern text_stream *TL_IS_576;
extern text_stream *TL_IS_577;
extern text_stream *TL_IS_578;
extern text_stream *TL_IS_579;
extern text_stream *TL_IS_580;
extern text_stream *TL_IS_581;
extern text_stream *TL_IS_582;
extern text_stream *TL_IS_583;
extern text_stream *TL_IS_584;
extern text_stream *TL_IS_585;
extern text_stream *TL_IS_586;
extern text_stream *TL_IS_587;
extern text_stream *TL_IS_588;
extern text_stream *TL_IS_589;
extern text_stream *TL_IS_590;
extern text_stream *TL_IS_591;
extern text_stream *TL_IS_592;
extern text_stream *TL_IS_593;
extern text_stream *TL_IS_594;
extern text_stream *TL_IS_595;
extern text_stream *TL_IS_596;
extern text_stream *TL_IS_597;
extern text_stream *TL_IS_598;
extern text_stream *TL_IS_599;
extern text_stream *TL_IS_600;
extern text_stream *TL_IS_601;
extern text_stream *TL_IS_602;
extern text_stream *TL_IS_603;
extern text_stream *TL_IS_604;
extern text_stream *TL_IS_605;
extern text_stream *TL_IS_606;
extern text_stream *TL_IS_607;
extern text_stream *TL_IS_608;
extern text_stream *TL_IS_609;
extern text_stream *TL_IS_610;
extern text_stream *TL_IS_611;
extern text_stream *TL_IS_612;
extern text_stream *TL_IS_613;
extern text_stream *TL_IS_614;
extern text_stream *TL_IS_615;
extern text_stream *TL_IS_616;
extern text_stream *TL_IS_617;
extern text_stream *TL_IS_618;
extern text_stream *TL_IS_619;
extern text_stream *TL_IS_620;
extern text_stream *TL_IS_621;
extern text_stream *TL_IS_622;
extern text_stream *TL_IS_623;
extern text_stream *TL_IS_624;
extern text_stream *TL_IS_625;
extern text_stream *TL_IS_626;
extern text_stream *TL_IS_627;
extern text_stream *TL_IS_628;
extern text_stream *TL_IS_629;
extern text_stream *TL_IS_630;
extern text_stream *TL_IS_631;
extern text_stream *TL_IS_632;
extern text_stream *TL_IS_633;
extern text_stream *TL_IS_634;
extern text_stream *TL_IS_635;
extern text_stream *TL_IS_636;
extern text_stream *TL_IS_637;
extern text_stream *TL_IS_638;
extern text_stream *TL_IS_639;
extern text_stream *TL_IS_640;
extern text_stream *TL_IS_641;
extern text_stream *TL_IS_642;
extern text_stream *TL_IS_643;
extern text_stream *TL_IS_644;
extern text_stream *TL_IS_645;
extern text_stream *TL_IS_646;
extern text_stream *TL_IS_647;
extern text_stream *TL_IS_648;
extern text_stream *TL_IS_649;
extern text_stream *TL_IS_650;
extern text_stream *TL_IS_651;
extern text_stream *TL_IS_652;
extern text_stream *TL_IS_653;
extern text_stream *TL_IS_654;
extern text_stream *TL_IS_655;
extern text_stream *TL_IS_656;
extern text_stream *TL_IS_657;
extern text_stream *TL_IS_658;
extern text_stream *TL_IS_659;
extern text_stream *TL_IS_660;
extern text_stream *TL_IS_661;
extern text_stream *TL_IS_662;
extern text_stream *TL_IS_663;
extern text_stream *TL_IS_664;
extern text_stream *TL_IS_665;
extern text_stream *TL_IS_666;
extern text_stream *TL_IS_667;
extern text_stream *TL_IS_668;
extern text_stream *TL_IS_669;
extern text_stream *TL_IS_670;
extern text_stream *TL_IS_671;
extern text_stream *TL_IS_672;
extern text_stream *TL_IS_673;
extern text_stream *TL_IS_674;
extern text_stream *TL_IS_675;
extern text_stream *TL_IS_676;
extern text_stream *TL_IS_677;
extern text_stream *TL_IS_678;
extern text_stream *TL_IS_679;
extern text_stream *TL_IS_680;
extern text_stream *TL_IS_681;
extern text_stream *TL_IS_682;
extern text_stream *TL_IS_683;
extern text_stream *TL_IS_684;
extern text_stream *TL_IS_685;
extern text_stream *TL_IS_686;
extern text_stream *TL_IS_687;
extern text_stream *TL_IS_688;
extern text_stream *TL_IS_689;
extern text_stream *TL_IS_690;
extern text_stream *TL_IS_691;
extern text_stream *TL_IS_692;
extern text_stream *TL_IS_693;
extern text_stream *TL_IS_694;
extern text_stream *TL_IS_695;
extern text_stream *TL_IS_696;
extern text_stream *TL_IS_697;
extern text_stream *TL_IS_698;
extern text_stream *TL_IS_699;
extern text_stream *TL_IS_700;
extern text_stream *TL_IS_701;
extern text_stream *TL_IS_702;
extern text_stream *TL_IS_703;
extern text_stream *TL_IS_704;
extern text_stream *TL_IS_705;
extern text_stream *TL_IS_706;
extern text_stream *TL_IS_707;
extern text_stream *TL_IS_708;
extern text_stream *TL_IS_709;
extern text_stream *TL_IS_710;
extern text_stream *TL_IS_711;
extern text_stream *TL_IS_712;
extern text_stream *TL_IS_713;
extern text_stream *TL_IS_714;
extern text_stream *TL_IS_715;
extern text_stream *TL_IS_716;
extern text_stream *TL_IS_717;
extern text_stream *TL_IS_718;
extern text_stream *TL_IS_719;
extern text_stream *TL_IS_720;
extern text_stream *TL_IS_721;
extern text_stream *TL_IS_722;
extern text_stream *TL_IS_723;
extern text_stream *TL_IS_724;
extern text_stream *TL_IS_725;
extern text_stream *TL_IS_726;
extern text_stream *TL_IS_727;
extern text_stream *TL_IS_728;
extern text_stream *TL_IS_729;
extern text_stream *TL_IS_730;
extern text_stream *TL_IS_731;
extern text_stream *TL_IS_732;
extern text_stream *TL_IS_733;
extern text_stream *TL_IS_734;
extern text_stream *TL_IS_735;
extern text_stream *TL_IS_736;
extern text_stream *TL_IS_737;
extern text_stream *TL_IS_738;
extern text_stream *TL_IS_739;
extern text_stream *TL_IS_740;
extern text_stream *TL_IS_741;
extern text_stream *TL_IS_742;
extern text_stream *TL_IS_743;
extern text_stream *TL_IS_744;
extern text_stream *TL_IS_745;
extern text_stream *TL_IS_746;
extern text_stream *TL_IS_747;
extern text_stream *TL_IS_748;
extern text_stream *TL_IS_749;
extern text_stream *TL_IS_750;
extern text_stream *TL_IS_751;
extern text_stream *TL_IS_752;
extern text_stream *TL_IS_753;
extern text_stream *TL_IS_754;
extern text_stream *TL_IS_755;
extern text_stream *TL_IS_756;
extern text_stream *TL_IS_757;
extern text_stream *TL_IS_758;
extern text_stream *TL_IS_759;
extern text_stream *TL_IS_760;
extern text_stream *TL_IS_761;
extern text_stream *TL_IS_762;
extern text_stream *TL_IS_763;
extern text_stream *TL_IS_764;
extern text_stream *TL_IS_765;
extern text_stream *TL_IS_766;
extern text_stream *TL_IS_767;
extern text_stream *TL_IS_768;
extern text_stream *TL_IS_769;
extern text_stream *TL_IS_770;
extern text_stream *TL_IS_771;
extern text_stream *TL_IS_772;
extern text_stream *TL_IS_773;
extern text_stream *TL_IS_774;
extern text_stream *TL_IS_775;
extern text_stream *TL_IS_776;
extern text_stream *TL_IS_777;
extern text_stream *TL_IS_778;
extern text_stream *TL_IS_779;
extern text_stream *TL_IS_780;
extern text_stream *TL_IS_781;
extern text_stream *TL_IS_782;
extern text_stream *TL_IS_783;
extern text_stream *TL_IS_784;
extern text_stream *TL_IS_785;
extern text_stream *TL_IS_786;
extern text_stream *TL_IS_787;
extern text_stream *TL_IS_788;
extern text_stream *TL_IS_789;
extern text_stream *TL_IS_790;
extern text_stream *TL_IS_791;
extern text_stream *TL_IS_792;
extern text_stream *TL_IS_793;
extern text_stream *TL_IS_794;
extern text_stream *TL_IS_795;
extern text_stream *TL_IS_796;
extern text_stream *TL_IS_797;
extern text_stream *TL_IS_798;
extern text_stream *TL_IS_799;
extern text_stream *TL_IS_800;
extern text_stream *TL_IS_801;
extern text_stream *TL_IS_802;
extern text_stream *TL_IS_803;
extern text_stream *TL_IS_804;
extern text_stream *TL_IS_805;
extern text_stream *TL_IS_806;
extern text_stream *TL_IS_807;
extern text_stream *TL_IS_808;
extern text_stream *TL_IS_809;
extern text_stream *TL_IS_810;
extern text_stream *TL_IS_811;
extern text_stream *TL_IS_812;
extern text_stream *TL_IS_813;
extern text_stream *TL_IS_814;
extern text_stream *TL_IS_815;
extern text_stream *TL_IS_816;
extern text_stream *TL_IS_817;
extern text_stream *TL_IS_818;
extern text_stream *TL_IS_819;
extern text_stream *TL_IS_820;
extern text_stream *TL_IS_821;
extern text_stream *TL_IS_822;
extern text_stream *TL_IS_823;
extern text_stream *TL_IS_824;
extern text_stream *TL_IS_825;
extern text_stream *TL_IS_826;
extern text_stream *TL_IS_827;
extern text_stream *TL_IS_828;
extern text_stream *TL_IS_829;
extern text_stream *TL_IS_830;
extern text_stream *TL_IS_831;
extern text_stream *TL_IS_832;
extern text_stream *TL_IS_833;
extern text_stream *TL_IS_834;
extern text_stream *TL_IS_835;
extern text_stream *TL_IS_836;
extern text_stream *TL_IS_837;
extern text_stream *TL_IS_838;
extern text_stream *TL_IS_839;
extern text_stream *TL_IS_840;
extern text_stream *TL_IS_841;
extern text_stream *TL_IS_842;
extern text_stream *TL_IS_843;
extern text_stream *TL_IS_844;
extern text_stream *TL_IS_845;
extern text_stream *TL_IS_846;
extern text_stream *TL_IS_847;
extern text_stream *TL_IS_848;
extern text_stream *TL_IS_849;
extern text_stream *TL_IS_850;
extern text_stream *TL_IS_851;
extern text_stream *TL_IS_852;
extern text_stream *TL_IS_853;
extern text_stream *TL_IS_854;
extern text_stream *TL_IS_855;
extern text_stream *TL_IS_856;
extern text_stream *TL_IS_857;
extern text_stream *TL_IS_858;
extern text_stream *TL_IS_859;
extern text_stream *TL_IS_860;
extern text_stream *TL_IS_861;
extern text_stream *TL_IS_862;
extern text_stream *TL_IS_863;
extern text_stream *TL_IS_864;
extern text_stream *TL_IS_865;
extern text_stream *TL_IS_866;
extern text_stream *TL_IS_867;
extern text_stream *TL_IS_868;
extern text_stream *TL_IS_869;
extern text_stream *TL_IS_870;
extern text_stream *TL_IS_871;
extern text_stream *TL_IS_872;
extern text_stream *TL_IS_873;
extern text_stream *TL_IS_874;
extern text_stream *TL_IS_875;
extern text_stream *TL_IS_876;
extern text_stream *TL_IS_877;
extern text_stream *TL_IS_878;
extern text_stream *TL_IS_879;
extern text_stream *TL_IS_880;
extern text_stream *TL_IS_881;
extern text_stream *TL_IS_882;
extern text_stream *TL_IS_883;
extern text_stream *TL_IS_884;
extern text_stream *TL_IS_885;
extern text_stream *TL_IS_886;
extern text_stream *TL_IS_887;
extern text_stream *TL_IS_888;
extern text_stream *TL_IS_889;
extern text_stream *TL_IS_890;
extern text_stream *TL_IS_891;
extern text_stream *TL_IS_892;
extern text_stream *TL_IS_893;
extern text_stream *TL_IS_894;
extern text_stream *TL_IS_895;
extern text_stream *TL_IS_896;
extern text_stream *TL_IS_897;
extern text_stream *TL_IS_898;
extern text_stream *TL_IS_899;
extern text_stream *TL_IS_900;
extern text_stream *TL_IS_901;
extern text_stream *TL_IS_902;
extern text_stream *TL_IS_903;
extern text_stream *TL_IS_904;
extern text_stream *TL_IS_905;
extern text_stream *TL_IS_906;
extern text_stream *TL_IS_907;
extern text_stream *TL_IS_908;
extern text_stream *TL_IS_909;
extern text_stream *TL_IS_910;
extern text_stream *TL_IS_911;
extern text_stream *TL_IS_912;
extern text_stream *TL_IS_913;
extern text_stream *TL_IS_914;
extern text_stream *TL_IS_915;
extern text_stream *TL_IS_916;
extern text_stream *TL_IS_917;
extern text_stream *TL_IS_918;
extern text_stream *TL_IS_919;
extern text_stream *TL_IS_920;
extern text_stream *TL_IS_921;
extern text_stream *TL_IS_922;
extern text_stream *TL_IS_923;
extern text_stream *TL_IS_924;
extern text_stream *TL_IS_925;
extern text_stream *TL_IS_926;
extern text_stream *TL_IS_927;
extern text_stream *TL_IS_928;
extern text_stream *TL_IS_929;
extern text_stream *TL_IS_930;
extern text_stream *TL_IS_931;
extern text_stream *TL_IS_932;
extern text_stream *TL_IS_933;
extern text_stream *TL_IS_934;
extern text_stream *TL_IS_935;
extern text_stream *TL_IS_936;
extern text_stream *TL_IS_937;
extern text_stream *TL_IS_938;
extern text_stream *TL_IS_939;
extern text_stream *TL_IS_940;
extern text_stream *TL_IS_941;
extern text_stream *TL_IS_942;
extern text_stream *TL_IS_943;
extern text_stream *TL_IS_944;
extern text_stream *TL_IS_945;
extern text_stream *TL_IS_946;
extern text_stream *TL_IS_947;
extern text_stream *TL_IS_948;
extern text_stream *TL_IS_949;
extern text_stream *TL_IS_950;
extern text_stream *TL_IS_951;
extern text_stream *TL_IS_952;
extern text_stream *TL_IS_953;
extern text_stream *TL_IS_954;
extern text_stream *TL_IS_955;
extern text_stream *TL_IS_956;
extern text_stream *TL_IS_957;
extern text_stream *TL_IS_958;
extern text_stream *TL_IS_959;
extern text_stream *TL_IS_960;
extern text_stream *TL_IS_961;
extern text_stream *TL_IS_962;
extern text_stream *TL_IS_963;
extern text_stream *TL_IS_964;
extern text_stream *TL_IS_965;
extern text_stream *TL_IS_966;
extern text_stream *TL_IS_967;
extern text_stream *TL_IS_968;
extern text_stream *TL_IS_969;
extern text_stream *TL_IS_970;
extern text_stream *TL_IS_971;
extern text_stream *TL_IS_972;
extern text_stream *TL_IS_973;
extern text_stream *TL_IS_974;
extern text_stream *TL_IS_975;
extern text_stream *TL_IS_976;
extern text_stream *TL_IS_977;
extern text_stream *TL_IS_978;
extern text_stream *TL_IS_979;
extern text_stream *TL_IS_980;
extern text_stream *TL_IS_981;
extern text_stream *TL_IS_982;
extern text_stream *TL_IS_983;
extern text_stream *TL_IS_984;
extern text_stream *TL_IS_985;
extern text_stream *TL_IS_986;
extern text_stream *TL_IS_987;
extern text_stream *TL_IS_988;
extern text_stream *TL_IS_989;
extern text_stream *TL_IS_990;
extern text_stream *TL_IS_991;
extern text_stream *TL_IS_992;
extern text_stream *TL_IS_993;
extern text_stream *TL_IS_994;
extern text_stream *TL_IS_995;
extern text_stream *TL_IS_996;
extern text_stream *TL_IS_997;
extern text_stream *TL_IS_998;
extern text_stream *TL_IS_999;
extern text_stream *TL_IS_1000;
extern text_stream *TL_IS_1001;
extern text_stream *TL_IS_1002;
extern text_stream *TL_IS_1003;
extern text_stream *TL_IS_1004;
extern text_stream *TL_IS_1005;
extern text_stream *TL_IS_1006;
extern text_stream *TL_IS_1007;
extern text_stream *TL_IS_1008;
extern text_stream *TL_IS_1009;
extern text_stream *TL_IS_1010;
extern text_stream *TL_IS_1011;
extern text_stream *TL_IS_1012;
extern text_stream *TL_IS_1013;
extern text_stream *TL_IS_1014;
extern text_stream *TL_IS_1015;
extern text_stream *TL_IS_1016;
extern text_stream *TL_IS_1017;
extern text_stream *TL_IS_1018;
extern text_stream *TL_IS_1019;
extern text_stream *TL_IS_1020;
extern text_stream *TL_IS_1021;
extern text_stream *TL_IS_1022;
extern text_stream *TL_IS_1023;
extern text_stream *TL_IS_1024;
extern text_stream *TL_IS_1025;
extern text_stream *TL_IS_1026;
extern text_stream *TL_IS_1027;
extern text_stream *TL_IS_1028;
extern text_stream *TL_IS_1029;
extern text_stream *TL_IS_1030;
extern text_stream *TL_IS_1031;
extern text_stream *TL_IS_1032;
extern text_stream *TL_IS_1033;
extern text_stream *TL_IS_1034;
extern text_stream *TL_IS_1035;
extern text_stream *TL_IS_1036;
extern text_stream *TL_IS_1037;
extern text_stream *TL_IS_1038;
extern text_stream *TL_IS_1039;
extern text_stream *TL_IS_1040;
extern text_stream *TL_IS_1041;
extern text_stream *TL_IS_1042;
extern text_stream *TL_IS_1043;
extern text_stream *TL_IS_1044;
extern text_stream *TL_IS_1045;
extern text_stream *TL_IS_1046;
extern text_stream *TL_IS_1047;
extern text_stream *TL_IS_1048;
extern text_stream *TL_IS_1049;
extern text_stream *TL_IS_1050;
extern text_stream *TL_IS_1051;
extern text_stream *TL_IS_1052;
extern text_stream *TL_IS_1053;
extern text_stream *TL_IS_1054;
extern text_stream *TL_IS_1055;
extern text_stream *TL_IS_1056;
extern text_stream *TL_IS_1057;
extern text_stream *TL_IS_1058;
extern text_stream *TL_IS_1059;
extern text_stream *TL_IS_1060;
extern text_stream *TL_IS_1061;
extern text_stream *TL_IS_1062;
extern text_stream *TL_IS_1063;
extern text_stream *TL_IS_1064;
extern text_stream *TL_IS_1065;
extern text_stream *TL_IS_1066;
extern text_stream *TL_IS_1067;
extern text_stream *TL_IS_1068;
extern text_stream *TL_IS_1069;
extern text_stream *TL_IS_1070;
extern text_stream *TL_IS_1071;
extern text_stream *TL_IS_1072;
extern text_stream *TL_IS_1073;
extern text_stream *TL_IS_1074;
extern text_stream *TL_IS_1075;
extern text_stream *TL_IS_1076;
extern text_stream *TL_IS_1077;
extern text_stream *TL_IS_1078;
extern text_stream *TL_IS_1079;
extern text_stream *TL_IS_1080;
extern text_stream *TL_IS_1081;
extern text_stream *TL_IS_1082;
extern text_stream *TL_IS_1083;
extern text_stream *TL_IS_1084;
extern text_stream *TL_IS_1085;
extern text_stream *TL_IS_1086;
extern text_stream *TL_IS_1087;
extern text_stream *TL_IS_1088;
extern text_stream *TL_IS_1089;
extern text_stream *TL_IS_1090;
extern text_stream *TL_IS_1091;
extern text_stream *TL_IS_1092;
extern text_stream *TL_IS_1093;
extern text_stream *TL_IS_1094;
extern text_stream *TL_IS_1095;
extern text_stream *TL_IS_1096;
extern text_stream *TL_IS_1097;
extern text_stream *TL_IS_1098;
extern text_stream *TL_IS_1099;
extern text_stream *TL_IS_1100;
extern text_stream *TL_IS_1101;
extern text_stream *TL_IS_1102;
extern text_stream *TL_IS_1103;
extern text_stream *TL_IS_1104;
extern text_stream *TL_IS_1105;
extern text_stream *TL_IS_1106;
extern text_stream *TL_IS_1107;
extern text_stream *TL_IS_1108;
extern text_stream *TL_IS_1109;
extern text_stream *TL_IS_1110;
extern text_stream *TL_IS_1111;
extern text_stream *TL_IS_1112;
extern text_stream *TL_IS_1113;
extern text_stream *TL_IS_1114;
extern text_stream *TL_IS_1115;
extern text_stream *TL_IS_1116;
extern text_stream *TL_IS_1117;
extern text_stream *TL_IS_1118;
extern text_stream *TL_IS_1119;
extern text_stream *TL_IS_1120;
extern text_stream *TL_IS_1121;
extern text_stream *TL_IS_1122;
extern text_stream *TL_IS_1123;
extern text_stream *TL_IS_1124;
extern text_stream *TL_IS_1125;
extern text_stream *TL_IS_1126;
extern text_stream *TL_IS_1127;
extern text_stream *TL_IS_1128;
extern text_stream *TL_IS_1129;
extern text_stream *TL_IS_1130;
extern text_stream *TL_IS_1131;
extern text_stream *TL_IS_1132;
extern text_stream *TL_IS_1133;
extern text_stream *TL_IS_1134;
extern text_stream *TL_IS_1135;
extern text_stream *TL_IS_1136;
extern text_stream *TL_IS_1137;
extern text_stream *TL_IS_1138;
extern text_stream *TL_IS_1139;
extern text_stream *TL_IS_1140;
extern text_stream *TL_IS_1141;
extern text_stream *TL_IS_1142;
extern text_stream *TL_IS_1143;
extern text_stream *TL_IS_1144;
extern text_stream *TL_IS_1145;
extern text_stream *TL_IS_1146;
extern text_stream *TL_IS_1147;
extern text_stream *TL_IS_1148;
extern text_stream *TL_IS_1149;
extern text_stream *TL_IS_1150;
extern text_stream *TL_IS_1151;
extern text_stream *TL_IS_1152;
extern text_stream *TL_IS_1153;
extern text_stream *TL_IS_1154;
extern text_stream *TL_IS_1155;
extern text_stream *TL_IS_1156;
extern text_stream *TL_IS_1157;
extern text_stream *TL_IS_1158;
extern text_stream *TL_IS_1159;
extern text_stream *TL_IS_1160;
extern text_stream *TL_IS_1161;
extern text_stream *TL_IS_1162;
extern text_stream *TL_IS_1163;
extern text_stream *TL_IS_1164;
extern text_stream *TL_IS_1165;
extern text_stream *TL_IS_1166;
extern text_stream *TL_IS_1167;
extern text_stream *TL_IS_1168;
extern text_stream *TL_IS_1169;
extern text_stream *TL_IS_1170;
extern text_stream *TL_IS_1171;
extern text_stream *TL_IS_1172;
extern text_stream *TL_IS_1173;
extern text_stream *TL_IS_1174;
extern text_stream *TL_IS_1175;
extern text_stream *TL_IS_1176;
extern text_stream *TL_IS_1177;
extern text_stream *TL_IS_1178;
extern text_stream *TL_IS_1179;
extern text_stream *TL_IS_1180;
extern text_stream *TL_IS_1181;
extern text_stream *TL_IS_1182;
extern text_stream *TL_IS_1183;
extern text_stream *TL_IS_1184;
extern text_stream *TL_IS_1185;
extern text_stream *TL_IS_1186;
extern text_stream *TL_IS_1187;
extern text_stream *TL_IS_1188;
extern text_stream *TL_IS_1189;
extern text_stream *TL_IS_1190;
extern text_stream *TL_IS_1191;
extern text_stream *TL_IS_1192;
extern text_stream *TL_IS_1193;
extern text_stream *TL_IS_1194;
extern text_stream *TL_IS_1195;
extern text_stream *TL_IS_1196;
extern text_stream *TL_IS_1197;
extern text_stream *TL_IS_1198;
extern text_stream *TL_IS_1199;
extern text_stream *TL_IS_1200;
extern text_stream *TL_IS_1201;
extern text_stream *TL_IS_1202;
extern text_stream *TL_IS_1203;
extern text_stream *TL_IS_1204;
extern text_stream *TL_IS_1205;
extern text_stream *TL_IS_1206;
extern text_stream *TL_IS_1207;
extern text_stream *TL_IS_1208;
extern text_stream *TL_IS_1209;
extern text_stream *TL_IS_1210;
extern text_stream *TL_IS_1211;
extern text_stream *TL_IS_1212;
extern text_stream *TL_IS_1213;
extern text_stream *TL_IS_1214;
extern text_stream *TL_IS_1215;
extern text_stream *TL_IS_1216;
extern text_stream *TL_IS_1217;
extern text_stream *TL_IS_1218;
extern text_stream *TL_IS_1219;
extern text_stream *TL_IS_1220;
extern text_stream *TL_IS_1221;
extern text_stream *TL_IS_1222;
extern text_stream *TL_IS_1223;
extern text_stream *TL_IS_1224;
extern text_stream *TL_IS_1225;
extern text_stream *TL_IS_1226;
extern text_stream *TL_IS_1227;
extern text_stream *TL_IS_1228;
extern text_stream *TL_IS_1229;
extern text_stream *TL_IS_1230;
extern text_stream *TL_IS_1231;
extern text_stream *TL_IS_1232;
extern text_stream *TL_IS_1233;
extern text_stream *TL_IS_1234;
extern text_stream *TL_IS_1235;
extern text_stream *TL_IS_1236;
extern text_stream *TL_IS_1237;
extern text_stream *TL_IS_1238;
extern text_stream *TL_IS_1239;
extern text_stream *TL_IS_1240;
extern text_stream *TL_IS_1241;
extern text_stream *TL_IS_1242;
extern text_stream *TL_IS_1243;
extern text_stream *TL_IS_1244;
extern text_stream *TL_IS_1245;
extern text_stream *TL_IS_1246;
extern text_stream *TL_IS_1247;
extern text_stream *TL_IS_1248;
extern text_stream *TL_IS_1249;
extern text_stream *TL_IS_1250;
extern text_stream *TL_IS_1251;
extern text_stream *TL_IS_1252;
extern text_stream *TL_IS_1253;
extern text_stream *TL_IS_1254;
extern text_stream *TL_IS_1255;
extern text_stream *TL_IS_1256;
extern text_stream *TL_IS_1257;
extern text_stream *TL_IS_1258;
extern text_stream *TL_IS_1259;
extern text_stream *TL_IS_1260;
extern text_stream *TL_IS_1261;
extern text_stream *TL_IS_1262;
extern text_stream *TL_IS_1263;
extern text_stream *TL_IS_1264;
extern text_stream *TL_IS_1265;
extern text_stream *TL_IS_1266;
extern text_stream *TL_IS_1267;
extern text_stream *TL_IS_1268;
extern text_stream *TL_IS_1269;
extern text_stream *TL_IS_1270;
extern text_stream *TL_IS_1271;
extern text_stream *TL_IS_1272;
extern text_stream *TL_IS_1273;
extern text_stream *TL_IS_1274;
extern text_stream *TL_IS_1275;
extern text_stream *TL_IS_1276;
extern text_stream *TL_IS_1277;
extern text_stream *TL_IS_1278;
extern text_stream *TL_IS_1279;
extern text_stream *TL_IS_1280;
extern text_stream *TL_IS_1281;
extern text_stream *TL_IS_1282;
extern text_stream *TL_IS_1283;
extern text_stream *TL_IS_1284;
extern text_stream *TL_IS_1285;
extern text_stream *TL_IS_1286;
extern text_stream *TL_IS_1287;
extern text_stream *TL_IS_1288;
extern text_stream *TL_IS_1289;
extern text_stream *TL_IS_1290;
extern text_stream *TL_IS_1291;
extern text_stream *TL_IS_1292;
extern text_stream *TL_IS_1293;
extern text_stream *TL_IS_1294;
extern text_stream *TL_IS_1295;
extern text_stream *TL_IS_1296;
extern text_stream *TL_IS_1297;
extern text_stream *TL_IS_1298;
extern text_stream *TL_IS_1299;
extern text_stream *TL_IS_1300;
extern text_stream *TL_IS_1301;
extern text_stream *TL_IS_1302;
extern text_stream *TL_IS_1303;
extern text_stream *TL_IS_1304;
extern text_stream *TL_IS_1305;
extern text_stream *TL_IS_1306;
extern text_stream *TL_IS_1307;
extern text_stream *TL_IS_1308;
extern text_stream *TL_IS_1309;
extern text_stream *TL_IS_1310;
extern text_stream *TL_IS_1311;
extern text_stream *TL_IS_1312;
extern text_stream *TL_IS_1313;
extern text_stream *TL_IS_1314;
extern text_stream *TL_IS_1315;
extern text_stream *TL_IS_1316;
extern text_stream *TL_IS_1317;
extern text_stream *TL_IS_1318;
extern text_stream *TL_IS_1319;
extern text_stream *TL_IS_1320;
extern text_stream *TL_IS_1321;
extern text_stream *TL_IS_1322;
extern text_stream *TL_IS_1323;
extern text_stream *TL_IS_1324;
extern text_stream *TL_IS_1325;
extern text_stream *TL_IS_1326;
extern text_stream *TL_IS_1327;
extern text_stream *TL_IS_1328;
extern text_stream *TL_IS_1329;
extern text_stream *TL_IS_1330;
extern text_stream *TL_IS_1331;
extern text_stream *TL_IS_1332;
extern text_stream *TL_IS_1333;
extern text_stream *TL_IS_1334;
extern text_stream *TL_IS_1335;
extern text_stream *TL_IS_1336;
extern text_stream *TL_IS_1337;
extern text_stream *TL_IS_1338;
extern text_stream *TL_IS_1339;
extern text_stream *TL_IS_1340;
extern text_stream *TL_IS_1341;
extern text_stream *TL_IS_1342;
extern text_stream *TL_IS_1343;
extern text_stream *TL_IS_1344;
extern text_stream *TL_IS_1345;
extern text_stream *TL_IS_1346;
extern text_stream *TL_IS_1347;
extern text_stream *TL_IS_1348;
extern text_stream *TL_IS_1349;
extern text_stream *TL_IS_1350;
extern text_stream *TL_IS_1351;
extern text_stream *TL_IS_1352;
extern text_stream *TL_IS_1353;
extern text_stream *TL_IS_1354;
extern text_stream *TL_IS_1355;
extern text_stream *TL_IS_1356;
extern text_stream *TL_IS_1357;
extern text_stream *TL_IS_1358;
extern text_stream *TL_IS_1359;
extern text_stream *TL_IS_1360;
extern text_stream *TL_IS_1361;
extern text_stream *TL_IS_1362;
extern text_stream *TL_IS_1363;
extern text_stream *TL_IS_1364;
extern text_stream *TL_IS_1365;
extern text_stream *TL_IS_1366;
extern text_stream *TL_IS_1367;
extern text_stream *TL_IS_1368;
extern text_stream *TL_IS_1369;
extern text_stream *TL_IS_1370;
extern text_stream *TL_IS_1371;
extern text_stream *TL_IS_1372;
extern text_stream *TL_IS_1373;
extern text_stream *TL_IS_1374;
extern text_stream *TL_IS_1375;
extern text_stream *TL_IS_1376;
extern text_stream *TL_IS_1377;
extern text_stream *TL_IS_1378;
extern text_stream *TL_IS_1379;
extern text_stream *TL_IS_1380;
extern text_stream *TL_IS_1381;
extern text_stream *TL_IS_1382;
extern text_stream *TL_IS_1383;
extern text_stream *TL_IS_1384;
extern text_stream *TL_IS_1385;
extern text_stream *TL_IS_1386;
extern text_stream *TL_IS_1387;
extern text_stream *TL_IS_1388;
extern text_stream *TL_IS_1389;
extern text_stream *TL_IS_1390;
extern text_stream *TL_IS_1391;
extern text_stream *TL_IS_1392;
extern text_stream *TL_IS_1393;
extern text_stream *TL_IS_1394;
extern text_stream *TL_IS_1395;
extern text_stream *TL_IS_1396;
extern text_stream *TL_IS_1397;
extern text_stream *TL_IS_1398;
extern text_stream *TL_IS_1399;
extern text_stream *TL_IS_1400;
extern text_stream *TL_IS_1401;
extern text_stream *TL_IS_1402;
extern text_stream *TL_IS_1403;
extern text_stream *TL_IS_1404;
extern text_stream *TL_IS_1405;
extern text_stream *TL_IS_1406;
extern text_stream *TL_IS_1407;
extern text_stream *TL_IS_1408;
extern text_stream *TL_IS_1409;
extern text_stream *TL_IS_1410;
extern text_stream *TL_IS_1411;
extern text_stream *TL_IS_1412;
extern text_stream *TL_IS_1413;
extern text_stream *TL_IS_1414;
extern text_stream *TL_IS_1415;
extern text_stream *TL_IS_1416;
extern text_stream *TL_IS_1417;
extern text_stream *TL_IS_1418;
extern text_stream *TL_IS_1419;
extern text_stream *TL_IS_1420;
extern text_stream *TL_IS_1421;
extern text_stream *TL_IS_1422;
extern text_stream *TL_IS_1423;
extern text_stream *TL_IS_1424;
extern text_stream *TL_IS_1425;
extern text_stream *TL_IS_1426;
extern text_stream *TL_IS_1427;
extern text_stream *TL_IS_1428;
extern text_stream *TL_IS_1429;
extern text_stream *TL_IS_1430;
extern text_stream *TL_IS_1431;
extern text_stream *TL_IS_1432;
extern text_stream *TL_IS_1433;
extern text_stream *TL_IS_1434;
extern text_stream *TL_IS_1435;
extern text_stream *TL_IS_1436;
extern text_stream *TL_IS_1437;
extern text_stream *TL_IS_1438;
extern text_stream *TL_IS_1439;
extern text_stream *TL_IS_1440;
extern text_stream *TL_IS_1441;
extern text_stream *TL_IS_1442;
extern text_stream *TL_IS_1443;
extern text_stream *TL_IS_1444;
extern text_stream *TL_IS_1445;
extern text_stream *TL_IS_1446;
extern text_stream *TL_IS_1447;
extern text_stream *TL_IS_1448;
extern text_stream *TL_IS_1449;
extern text_stream *TL_IS_1450;
extern text_stream *TL_IS_1451;
extern text_stream *TL_IS_1452;
extern text_stream *TL_IS_1453;
extern text_stream *TL_IS_1454;
extern text_stream *TL_IS_1455;
extern text_stream *TL_IS_1456;
extern text_stream *TL_IS_1457;
extern text_stream *TL_IS_1458;
extern text_stream *TL_IS_1459;
extern text_stream *TL_IS_1460;
extern text_stream *TL_IS_1461;
extern text_stream *TL_IS_1462;
extern text_stream *TL_IS_1463;
extern text_stream *TL_IS_1464;
extern text_stream *TL_IS_1465;
extern text_stream *TL_IS_1466;
extern text_stream *TL_IS_1467;
extern text_stream *TL_IS_1468;
extern text_stream *TL_IS_1469;
extern text_stream *TL_IS_1470;
extern text_stream *TL_IS_1471;
extern text_stream *TL_IS_1472;
extern text_stream *TL_IS_1473;
extern text_stream *TL_IS_1474;
extern text_stream *TL_IS_1475;
extern text_stream *TL_IS_1476;
extern text_stream *TL_IS_1477;
extern text_stream *TL_IS_1478;
extern text_stream *TL_IS_1479;
extern text_stream *TL_IS_1480;
extern text_stream *TL_IS_1481;
extern text_stream *TL_IS_1482;
extern text_stream *TL_IS_1483;
extern text_stream *TL_IS_1484;
extern text_stream *TL_IS_1485;
extern text_stream *TL_IS_1486;
extern text_stream *TL_IS_1487;
extern text_stream *TL_IS_1488;
extern text_stream *TL_IS_1489;
extern text_stream *TL_IS_1490;
extern text_stream *TL_IS_1491;
extern text_stream *TL_IS_1492;
extern text_stream *TL_IS_1493;
extern text_stream *TL_IS_1494;
extern text_stream *TL_IS_1495;
extern text_stream *TL_IS_1496;
extern text_stream *TL_IS_1497;
extern text_stream *TL_IS_1498;
extern text_stream *TL_IS_1499;
extern text_stream *TL_IS_1500;
extern text_stream *TL_IS_1501;
extern text_stream *TL_IS_1502;
extern text_stream *TL_IS_1503;
extern text_stream *TL_IS_1504;
extern text_stream *TL_IS_1505;
extern text_stream *TL_IS_1506;
extern text_stream *TL_IS_1507;
extern text_stream *TL_IS_1508;
extern text_stream *TL_IS_1509;
extern text_stream *TL_IS_1510;
extern text_stream *TL_IS_1511;
extern text_stream *TL_IS_1512;
extern text_stream *TL_IS_1513;
extern text_stream *TL_IS_1514;
extern text_stream *TL_IS_1515;
extern text_stream *TL_IS_1516;
extern text_stream *TL_IS_1517;
extern text_stream *TL_IS_1518;
extern text_stream *TL_IS_1519;
extern text_stream *TL_IS_1520;
extern text_stream *TL_IS_1521;
extern text_stream *TL_IS_1522;
extern text_stream *TL_IS_1523;
extern text_stream *TL_IS_1524;
extern text_stream *TL_IS_1525;
extern text_stream *TL_IS_1526;
extern text_stream *TL_IS_1527;
extern text_stream *TL_IS_1528;
extern text_stream *TL_IS_1529;
extern text_stream *TL_IS_1530;
extern text_stream *TL_IS_1531;
extern text_stream *TL_IS_1532;
extern text_stream *TL_IS_1533;
extern text_stream *TL_IS_1534;
extern text_stream *TL_IS_1535;
extern text_stream *TL_IS_1536;
extern text_stream *TL_IS_1537;
extern text_stream *TL_IS_1538;
extern text_stream *TL_IS_1539;
extern text_stream *TL_IS_1540;
extern text_stream *TL_IS_1541;
extern text_stream *TL_IS_1542;
extern text_stream *TL_IS_1543;
extern text_stream *TL_IS_1544;
extern text_stream *TL_IS_1545;
extern text_stream *TL_IS_1546;
extern text_stream *TL_IS_1547;
extern text_stream *TL_IS_1548;
extern text_stream *TL_IS_1549;
extern text_stream *TL_IS_1550;
extern text_stream *TL_IS_1551;
extern text_stream *TL_IS_1552;
extern text_stream *TL_IS_1553;
extern text_stream *TL_IS_1554;
extern text_stream *TL_IS_1555;
extern text_stream *TL_IS_1556;
extern text_stream *TL_IS_1557;
extern text_stream *TL_IS_1558;
extern text_stream *TL_IS_1559;
extern text_stream *TL_IS_1560;
extern text_stream *TL_IS_1561;
extern text_stream *TL_IS_1562;
extern text_stream *TL_IS_1563;
extern text_stream *TL_IS_1564;
extern text_stream *TL_IS_1565;
extern text_stream *TL_IS_1566;
extern text_stream *TL_IS_1567;
extern text_stream *TL_IS_1568;
extern text_stream *TL_IS_1569;
extern text_stream *TL_IS_1570;
extern text_stream *TL_IS_1571;
extern text_stream *TL_IS_1572;
extern text_stream *TL_IS_1573;
extern text_stream *TL_IS_1574;
extern text_stream *TL_IS_1575;
extern text_stream *TL_IS_1576;
extern text_stream *TL_IS_1577;
extern text_stream *TL_IS_1578;
extern text_stream *TL_IS_1579;
extern text_stream *TL_IS_1580;
extern text_stream *TL_IS_1581;
extern text_stream *TL_IS_1582;
extern text_stream *TL_IS_1583;
extern text_stream *TL_IS_1584;
extern text_stream *TL_IS_1585;
extern text_stream *TL_IS_1586;
extern text_stream *TL_IS_1587;
extern text_stream *TL_IS_1588;
extern text_stream *TL_IS_1589;
extern text_stream *TL_IS_1590;
extern text_stream *TL_IS_1591;
extern text_stream *TL_IS_1592;
extern text_stream *TL_IS_1593;
extern text_stream *TL_IS_1594;
extern text_stream *TL_IS_1595;
extern text_stream *TL_IS_1596;
extern text_stream *TL_IS_1597;
extern text_stream *TL_IS_1598;
extern text_stream *TL_IS_1599;
extern text_stream *TL_IS_1600;
extern text_stream *TL_IS_1601;
extern text_stream *TL_IS_1602;
extern text_stream *TL_IS_1603;
extern text_stream *TL_IS_1604;
extern text_stream *TL_IS_1605;
extern text_stream *TL_IS_1606;
extern text_stream *TL_IS_1607;
extern text_stream *TL_IS_1608;
extern text_stream *TL_IS_1609;
extern text_stream *TL_IS_1610;
extern text_stream *TL_IS_1611;
extern text_stream *TL_IS_1612;
extern text_stream *TL_IS_1613;
extern text_stream *TL_IS_1614;
extern text_stream *TL_IS_1615;
extern text_stream *TL_IS_1616;
extern text_stream *TL_IS_1617;
extern text_stream *TL_IS_1618;
extern text_stream *TL_IS_1619;
extern text_stream *TL_IS_1620;
extern text_stream *TL_IS_1621;
extern text_stream *TL_IS_1622;
extern text_stream *TL_IS_1623;
extern text_stream *TL_IS_1624;
extern text_stream *TL_IS_1625;
extern text_stream *TL_IS_1626;
extern text_stream *TL_IS_1627;
extern text_stream *TL_IS_1628;
extern text_stream *TL_IS_1629;
extern text_stream *TL_IS_1630;
extern text_stream *TL_IS_1631;
extern text_stream *TL_IS_1632;
extern text_stream *TL_IS_1633;
extern text_stream *TL_IS_1634;
extern text_stream *TL_IS_1635;
extern text_stream *TL_IS_1636;
extern text_stream *TL_IS_1637;
extern text_stream *TL_IS_1638;
extern text_stream *TL_IS_1639;
extern text_stream *TL_IS_1640;
extern text_stream *TL_IS_1641;
extern text_stream *TL_IS_1642;
extern text_stream *TL_IS_1643;
extern text_stream *TL_IS_1644;
extern text_stream *TL_IS_1645;
extern text_stream *TL_IS_1646;
extern text_stream *TL_IS_1647;
extern text_stream *TL_IS_1648;
extern text_stream *TL_IS_1649;
extern text_stream *TL_IS_1650;
extern text_stream *TL_IS_1651;
extern text_stream *TL_IS_1652;
extern text_stream *TL_IS_1653;
extern text_stream *TL_IS_1654;
extern text_stream *TL_IS_1655;
extern text_stream *TL_IS_1656;
extern text_stream *TL_IS_1657;
extern text_stream *TL_IS_1658;
extern text_stream *TL_IS_1659;
extern text_stream *TL_IS_1660;
extern text_stream *TL_IS_1661;
extern text_stream *TL_IS_1662;
extern text_stream *TL_IS_1663;
extern text_stream *TL_IS_1664;
extern text_stream *TL_IS_1665;
extern text_stream *TL_IS_1666;
extern text_stream *TL_IS_1667;
extern text_stream *TL_IS_1668;
extern text_stream *TL_IS_1669;
extern text_stream *TL_IS_1670;
extern text_stream *TL_IS_1671;
extern text_stream *TL_IS_1672;
extern text_stream *TL_IS_1673;
extern text_stream *TL_IS_1674;
extern text_stream *TL_IS_1675;
extern text_stream *TL_IS_1676;
extern text_stream *TL_IS_1677;
extern text_stream *TL_IS_1678;
extern text_stream *TL_IS_1679;
extern text_stream *TL_IS_1680;
extern text_stream *TL_IS_1681;
extern text_stream *TL_IS_1682;
extern text_stream *TL_IS_1683;
extern text_stream *TL_IS_1684;
extern text_stream *TL_IS_1685;
extern text_stream *TL_IS_1686;
extern text_stream *TL_IS_1687;
extern text_stream *TL_IS_1688;
extern text_stream *TL_IS_1689;
extern text_stream *TL_IS_1690;
extern text_stream *TL_IS_1691;
extern text_stream *TL_IS_1692;
extern text_stream *TL_IS_1693;
extern text_stream *TL_IS_1694;
extern text_stream *TL_IS_1695;
extern text_stream *TL_IS_1696;
extern text_stream *TL_IS_1697;
extern text_stream *TL_IS_1698;
extern text_stream *TL_IS_1699;
extern text_stream *TL_IS_1700;
extern text_stream *TL_IS_1701;
extern text_stream *TL_IS_1702;
extern text_stream *TL_IS_1703;
extern text_stream *TL_IS_1704;
extern text_stream *TL_IS_1705;
extern text_stream *TL_IS_1706;
extern text_stream *TL_IS_1707;
extern text_stream *TL_IS_1708;
extern text_stream *TL_IS_1709;
extern text_stream *TL_IS_1710;
extern text_stream *TL_IS_1711;
extern text_stream *TL_IS_1712;
extern text_stream *TL_IS_1713;
extern text_stream *TL_IS_1714;
extern text_stream *TL_IS_1715;
extern text_stream *TL_IS_1716;
extern text_stream *TL_IS_1717;
extern text_stream *TL_IS_1718;
extern text_stream *TL_IS_1719;
extern text_stream *TL_IS_1720;
extern text_stream *TL_IS_1721;
extern text_stream *TL_IS_1722;
extern text_stream *TL_IS_1723;
extern text_stream *TL_IS_1724;
extern text_stream *TL_IS_1725;
extern text_stream *TL_IS_1726;
extern text_stream *TL_IS_1727;
extern text_stream *TL_IS_1728;
extern text_stream *TL_IS_1729;
extern text_stream *TL_IS_1730;
extern text_stream *TL_IS_1731;
extern text_stream *TL_IS_1732;
extern text_stream *TL_IS_1733;
extern text_stream *TL_IS_1734;
extern text_stream *TL_IS_1735;
extern text_stream *TL_IS_1736;
extern text_stream *TL_IS_1737;
extern text_stream *TL_IS_1738;
extern text_stream *TL_IS_1739;
extern text_stream *TL_IS_1740;
extern text_stream *TL_IS_1741;
extern text_stream *TL_IS_1742;
extern text_stream *TL_IS_1743;
extern text_stream *TL_IS_1744;
extern text_stream *TL_IS_1745;
extern text_stream *TL_IS_1746;
extern text_stream *TL_IS_1747;
extern text_stream *TL_IS_1748;
extern text_stream *TL_IS_1749;
extern text_stream *TL_IS_1750;
extern text_stream *TL_IS_1751;
extern text_stream *TL_IS_1752;
extern text_stream *TL_IS_1753;
extern text_stream *TL_IS_1754;
extern text_stream *TL_IS_1755;
extern text_stream *TL_IS_1756;
extern text_stream *TL_IS_1757;
extern text_stream *TL_IS_1758;
extern text_stream *TL_IS_1759;
extern text_stream *TL_IS_1760;
extern text_stream *TL_IS_1761;
extern text_stream *TL_IS_1762;
extern text_stream *TL_IS_1763;
extern text_stream *TL_IS_1764;
extern text_stream *TL_IS_1765;
extern text_stream *TL_IS_1766;
extern text_stream *TL_IS_1767;
extern text_stream *TL_IS_1768;
extern text_stream *TL_IS_1769;
extern text_stream *TL_IS_1770;
extern text_stream *TL_IS_1771;
extern text_stream *TL_IS_1772;
extern text_stream *TL_IS_1773;
extern text_stream *TL_IS_1774;
extern text_stream *TL_IS_1775;
extern text_stream *TL_IS_1776;
extern text_stream *TL_IS_1777;
extern text_stream *TL_IS_1778;
extern text_stream *TL_IS_1779;
extern text_stream *TL_IS_1780;
extern text_stream *TL_IS_1781;
extern text_stream *TL_IS_1782;
extern text_stream *TL_IS_1783;
extern text_stream *TL_IS_1784;
extern text_stream *TL_IS_1785;
extern text_stream *TL_IS_1786;
extern text_stream *TL_IS_1787;
extern text_stream *TL_IS_1788;
extern text_stream *TL_IS_1789;
extern text_stream *TL_IS_1790;
extern text_stream *TL_IS_1791;
extern text_stream *TL_IS_1792;
extern text_stream *TL_IS_1793;
extern text_stream *TL_IS_1794;
extern text_stream *TL_IS_1795;
extern text_stream *TL_IS_1796;
extern text_stream *TL_IS_1797;
extern text_stream *TL_IS_1798;
extern text_stream *TL_IS_1799;
extern text_stream *TL_IS_1800;
extern text_stream *TL_IS_1801;
extern text_stream *TL_IS_1802;
extern text_stream *TL_IS_1803;
extern text_stream *TL_IS_1804;
extern text_stream *TL_IS_1805;
extern text_stream *TL_IS_1806;
extern text_stream *TL_IS_1807;
extern text_stream *TL_IS_1808;
extern text_stream *TL_IS_1809;
extern text_stream *TL_IS_1810;
extern text_stream *TL_IS_1811;
extern text_stream *TL_IS_1812;
extern text_stream *TL_IS_1813;
extern text_stream *TL_IS_1814;
extern text_stream *TL_IS_1815;
extern text_stream *TL_IS_1816;
extern text_stream *TL_IS_1817;
extern text_stream *TL_IS_1818;
extern text_stream *TL_IS_1819;
extern text_stream *TL_IS_1820;
extern text_stream *TL_IS_1821;
extern text_stream *TL_IS_1822;
extern text_stream *TL_IS_1823;
extern text_stream *TL_IS_1824;
extern text_stream *TL_IS_1825;
extern text_stream *TL_IS_1826;
extern text_stream *TL_IS_1827;
extern text_stream *TL_IS_1828;
extern text_stream *TL_IS_1829;
extern text_stream *TL_IS_1830;
extern text_stream *TL_IS_1831;
extern text_stream *TL_IS_1832;
extern text_stream *TL_IS_1833;
extern text_stream *TL_IS_1834;
extern text_stream *TL_IS_1835;
extern text_stream *TL_IS_1836;
extern text_stream *TL_IS_1837;
extern text_stream *TL_IS_1838;
extern text_stream *TL_IS_1839;
extern text_stream *TL_IS_1840;
extern text_stream *TL_IS_1841;
extern text_stream *TL_IS_1842;
extern text_stream *TL_IS_1843;
extern text_stream *TL_IS_1844;
extern text_stream *TL_IS_1845;
extern text_stream *TL_IS_1846;
extern text_stream *TL_IS_1847;
extern text_stream *TL_IS_1848;
extern text_stream *TL_IS_1849;
extern text_stream *TL_IS_1850;
extern text_stream *TL_IS_1851;
extern text_stream *TL_IS_1852;
extern text_stream *TL_IS_1853;
extern text_stream *TL_IS_1854;
extern text_stream *TL_IS_1855;
extern text_stream *TL_IS_1856;
extern text_stream *TL_IS_1857;
extern text_stream *TL_IS_1858;
extern text_stream *TL_IS_1859;
extern text_stream *TL_IS_1860;
extern text_stream *TL_IS_1861;
extern text_stream *TL_IS_1862;
extern text_stream *TL_IS_1863;
extern text_stream *TL_IS_1864;
extern text_stream *TL_IS_1865;
extern text_stream *TL_IS_1866;
extern text_stream *TL_IS_1867;
extern text_stream *TL_IS_1868;
extern text_stream *TL_IS_1869;
extern text_stream *TL_IS_1870;
extern text_stream *TL_IS_1871;
extern text_stream *TL_IS_1872;
extern text_stream *TL_IS_1873;
extern text_stream *TL_IS_1874;
extern text_stream *TL_IS_1875;
extern text_stream *TL_IS_1876;
extern text_stream *TL_IS_1877;
extern text_stream *TL_IS_1878;
extern text_stream *TL_IS_1879;
extern text_stream *TL_IS_1880;
extern text_stream *TL_IS_1881;
extern text_stream *TL_IS_1882;
extern text_stream *TL_IS_1883;
extern text_stream *TL_IS_1884;
extern text_stream *TL_IS_1885;
extern text_stream *TL_IS_1886;
extern text_stream *TL_IS_1887;
extern text_stream *TL_IS_1888;
extern text_stream *TL_IS_1889;
extern text_stream *TL_IS_1890;
extern text_stream *TL_IS_1891;
extern text_stream *TL_IS_1892;
extern text_stream *TL_IS_1893;
extern text_stream *TL_IS_1894;
extern text_stream *TL_IS_1895;
extern text_stream *TL_IS_1896;
extern text_stream *TL_IS_1897;
extern text_stream *TL_IS_1898;
extern text_stream *TL_IS_1899;
extern text_stream *TL_IS_1900;
extern text_stream *TL_IS_1901;
extern text_stream *TL_IS_1902;
extern text_stream *TL_IS_1903;
extern text_stream *TL_IS_1904;
extern text_stream *TL_IS_1905;
extern text_stream *TL_IS_1906;
extern text_stream *TL_IS_1907;
extern text_stream *TL_IS_1908;
extern text_stream *TL_IS_1909;
extern text_stream *TL_IS_1910;
extern text_stream *TL_IS_1911;
extern text_stream *TL_IS_1912;
extern text_stream *TL_IS_1913;
extern text_stream *TL_IS_1914;
extern text_stream *TL_IS_1915;
extern text_stream *TL_IS_1916;
extern text_stream *TL_IS_1917;
extern text_stream *TL_IS_1918;
extern text_stream *TL_IS_1919;
extern text_stream *TL_IS_1920;
extern text_stream *TL_IS_1921;
extern text_stream *TL_IS_1922;
extern text_stream *TL_IS_1923;
extern text_stream *TL_IS_1924;
extern text_stream *TL_IS_1925;
extern text_stream *TL_IS_1926;
extern text_stream *TL_IS_1927;
extern text_stream *TL_IS_1928;
extern text_stream *TL_IS_1929;
extern text_stream *TL_IS_1930;
extern text_stream *TL_IS_1931;
extern text_stream *TL_IS_1932;
extern text_stream *TL_IS_1933;
extern text_stream *TL_IS_1934;
extern text_stream *TL_IS_1935;
extern text_stream *TL_IS_1936;
extern text_stream *TL_IS_1937;
extern text_stream *TL_IS_1938;
extern text_stream *TL_IS_1939;
extern text_stream *TL_IS_1940;
extern text_stream *TL_IS_1941;
extern text_stream *TL_IS_1942;
extern text_stream *TL_IS_1943;
extern text_stream *TL_IS_1944;
extern text_stream *TL_IS_1945;
extern text_stream *TL_IS_1946;
extern text_stream *TL_IS_1947;
extern text_stream *TL_IS_1948;
extern text_stream *TL_IS_1949;
extern text_stream *TL_IS_1950;
extern text_stream *TL_IS_1951;
extern text_stream *TL_IS_1952;
extern text_stream *TL_IS_1953;
extern text_stream *TL_IS_1954;
extern text_stream *TL_IS_1955;
extern text_stream *TL_IS_1956;
extern text_stream *TL_IS_1957;
extern text_stream *TL_IS_1958;
extern text_stream *TL_IS_1959;
extern text_stream *TL_IS_1960;
extern text_stream *TL_IS_1961;
extern text_stream *TL_IS_1962;
extern text_stream *TL_IS_1963;
extern text_stream *TL_IS_1964;
extern text_stream *TL_IS_1965;
extern text_stream *TL_IS_1966;
extern text_stream *TL_IS_1967;
extern text_stream *TL_IS_1968;
extern text_stream *TL_IS_1969;
extern text_stream *TL_IS_1970;
extern text_stream *TL_IS_1971;
extern text_stream *TL_IS_1972;
extern text_stream *TL_IS_1973;
extern text_stream *TL_IS_1974;
extern text_stream *TL_IS_1975;
extern text_stream *TL_IS_1976;
extern text_stream *TL_IS_1977;
extern text_stream *TL_IS_1978;
extern text_stream *TL_IS_1979;
extern text_stream *TL_IS_1980;
extern text_stream *TL_IS_1981;
extern text_stream *TL_IS_1982;
extern text_stream *TL_IS_1983;
extern text_stream *TL_IS_1984;
extern text_stream *TL_IS_1985;
extern text_stream *TL_IS_1986;
extern text_stream *TL_IS_1987;
extern text_stream *TL_IS_1988;
extern text_stream *TL_IS_1989;
extern text_stream *TL_IS_1990;
extern text_stream *TL_IS_1991;
extern text_stream *TL_IS_1992;
extern text_stream *TL_IS_1993;
extern text_stream *TL_IS_1994;
extern text_stream *TL_IS_1995;
extern text_stream *TL_IS_1996;
extern text_stream *TL_IS_1997;
extern text_stream *TL_IS_1998;
extern text_stream *TL_IS_1999;
extern text_stream *TL_IS_2000;
extern text_stream *TL_IS_2001;
extern text_stream *TL_IS_2002;
extern text_stream *TL_IS_2003;
extern text_stream *TL_IS_2004;
extern text_stream *TL_IS_2005;
extern text_stream *TL_IS_2006;
extern text_stream *TL_IS_2007;
extern text_stream *TL_IS_2008;
extern text_stream *TL_IS_2009;
extern text_stream *TL_IS_2010;
extern text_stream *TL_IS_2011;
extern text_stream *TL_IS_2012;
extern text_stream *TL_IS_2013;
extern text_stream *TL_IS_2014;
extern text_stream *TL_IS_2015;
extern text_stream *TL_IS_2016;
extern text_stream *TL_IS_2017;
extern text_stream *TL_IS_2018;
extern text_stream *TL_IS_2019;
extern text_stream *TL_IS_2020;
extern text_stream *TL_IS_2021;
extern text_stream *TL_IS_2022;
extern text_stream *TL_IS_2023;
extern text_stream *TL_IS_2024;
extern text_stream *TL_IS_2025;
extern text_stream *TL_IS_2026;
extern text_stream *TL_IS_2027;
extern text_stream *TL_IS_2028;
extern text_stream *TL_IS_2029;
extern text_stream *TL_IS_2030;
extern text_stream *TL_IS_2031;
extern text_stream *TL_IS_2032;
extern text_stream *TL_IS_2033;
extern text_stream *TL_IS_2034;
extern text_stream *TL_IS_2035;
extern text_stream *TL_IS_2036;
extern text_stream *TL_IS_2037;
extern text_stream *TL_IS_2038;
extern text_stream *TL_IS_2039;
extern text_stream *TL_IS_2040;
extern text_stream *TL_IS_2041;
extern text_stream *TL_IS_2042;
extern text_stream *TL_IS_2043;
extern text_stream *TL_IS_2044;
extern text_stream *TL_IS_2045;
extern text_stream *TL_IS_2046;
extern text_stream *TL_IS_2047;
extern text_stream *TL_IS_2048;
extern text_stream *TL_IS_2049;
extern text_stream *TL_IS_2050;
extern text_stream *TL_IS_2051;
extern text_stream *TL_IS_2052;
extern text_stream *TL_IS_2053;
extern text_stream *TL_IS_2054;
extern text_stream *TL_IS_2055;
extern text_stream *TL_IS_2056;
extern text_stream *TL_IS_2057;
extern text_stream *TL_IS_2058;
extern text_stream *TL_IS_2059;
extern text_stream *TL_IS_2060;
extern text_stream *TL_IS_2061;
extern text_stream *TL_IS_2062;
extern text_stream *TL_IS_2063;
extern text_stream *TL_IS_2064;
extern text_stream *TL_IS_2065;
extern text_stream *TL_IS_2066;
extern text_stream *TL_IS_2067;
extern text_stream *TL_IS_2068;
extern text_stream *TL_IS_2069;
extern text_stream *TL_IS_2070;
extern text_stream *TL_IS_2071;
extern text_stream *TL_IS_2072;
extern text_stream *TL_IS_2073;
extern text_stream *TL_IS_2074;
extern text_stream *TL_IS_2075;
extern text_stream *TL_IS_2076;
extern text_stream *TL_IS_2077;
extern text_stream *TL_IS_2078;
extern text_stream *TL_IS_2079;
extern text_stream *TL_IS_2080;
extern text_stream *TL_IS_2081;
extern text_stream *TL_IS_2082;
extern text_stream *TL_IS_2083;
extern text_stream *TL_IS_2084;
extern text_stream *TL_IS_2085;
extern text_stream *TL_IS_2086;
extern text_stream *TL_IS_2087;
extern text_stream *TL_IS_2088;
extern text_stream *TL_IS_2089;
extern text_stream *TL_IS_2090;
extern text_stream *TL_IS_2091;
extern text_stream *TL_IS_2092;
extern text_stream *TL_IS_2093;
extern text_stream *TL_IS_2094;
extern text_stream *TL_IS_2095;
extern text_stream *TL_IS_2096;
extern text_stream *TL_IS_2097;
extern text_stream *TL_IS_2098;
extern text_stream *TL_IS_2099;
extern text_stream *TL_IS_2100;
extern text_stream *TL_IS_2101;
extern text_stream *TL_IS_2102;
extern text_stream *TL_IS_2103;
extern text_stream *TL_IS_2104;
extern text_stream *TL_IS_2105;
extern text_stream *TL_IS_2106;
extern text_stream *TL_IS_2107;
extern text_stream *TL_IS_2108;
extern text_stream *TL_IS_2109;
extern text_stream *TL_IS_2110;
extern text_stream *TL_IS_2111;
extern text_stream *TL_IS_2112;
extern text_stream *TL_IS_2113;
extern text_stream *TL_IS_2114;
extern text_stream *TL_IS_2115;
extern text_stream *TL_IS_2116;
extern text_stream *TL_IS_2117;
extern text_stream *TL_IS_2118;
extern text_stream *TL_IS_2119;
extern text_stream *TL_IS_2120;
extern text_stream *TL_IS_2121;
extern text_stream *TL_IS_2122;
extern text_stream *TL_IS_2123;
extern text_stream *TL_IS_2124;
extern text_stream *TL_IS_2125;
extern text_stream *TL_IS_2126;
extern text_stream *TL_IS_2127;
extern text_stream *TL_IS_2128;
extern text_stream *TL_IS_2129;
extern text_stream *TL_IS_2130;
extern text_stream *TL_IS_2131;
extern text_stream *TL_IS_2132;
extern text_stream *TL_IS_2133;
extern text_stream *TL_IS_2134;
extern text_stream *TL_IS_2135;
extern text_stream *TL_IS_2136;
extern text_stream *TL_IS_2137;
extern text_stream *TL_IS_2138;
extern text_stream *TL_IS_2139;
extern text_stream *TL_IS_2140;
extern text_stream *TL_IS_2141;
extern text_stream *TL_IS_2142;
extern text_stream *TL_IS_2143;
extern text_stream *TL_IS_2144;
extern text_stream *TL_IS_2145;
extern text_stream *TL_IS_2146;
extern text_stream *TL_IS_2147;
extern text_stream *TL_IS_2148;
extern text_stream *TL_IS_2149;
extern text_stream *TL_IS_2150;
extern text_stream *TL_IS_2151;
extern text_stream *TL_IS_2152;
extern text_stream *TL_IS_2153;
extern text_stream *TL_IS_2154;
extern text_stream *TL_IS_2155;
extern text_stream *TL_IS_2156;
extern text_stream *TL_IS_2157;
extern text_stream *TL_IS_2158;
extern text_stream *TL_IS_2159;
extern text_stream *TL_IS_2160;
extern text_stream *TL_IS_2161;
extern text_stream *TL_IS_2162;
extern text_stream *TL_IS_2163;
extern text_stream *TL_IS_2164;
extern text_stream *TL_IS_2165;
extern text_stream *TL_IS_2166;
extern text_stream *TL_IS_2167;
extern text_stream *TL_IS_2168;
extern text_stream *TL_IS_2169;
extern text_stream *TL_IS_2170;
extern text_stream *TL_IS_2171;
extern text_stream *TL_IS_2172;
extern text_stream *TL_IS_2173;
extern text_stream *TL_IS_2174;
extern text_stream *TL_IS_2175;
extern text_stream *TL_IS_2176;
extern text_stream *TL_IS_2177;
extern text_stream *TL_IS_2178;
extern text_stream *TL_IS_2179;
extern text_stream *TL_IS_2180;
extern text_stream *TL_IS_2181;
extern text_stream *TL_IS_2182;
extern text_stream *TL_IS_2183;
extern text_stream *TL_IS_2184;
extern text_stream *TL_IS_2185;
extern text_stream *TL_IS_2186;
extern text_stream *TL_IS_2187;
extern text_stream *TL_IS_2188;
extern text_stream *TL_IS_2189;
extern text_stream *TL_IS_2190;
extern text_stream *TL_IS_2191;
extern text_stream *TL_IS_2192;
extern text_stream *TL_IS_2193;
extern text_stream *TL_IS_2194;
extern text_stream *TL_IS_2195;
extern text_stream *TL_IS_2196;
extern text_stream *TL_IS_2197;
extern text_stream *TL_IS_2198;
extern text_stream *TL_IS_2199;
extern text_stream *TL_IS_2200;
extern text_stream *TL_IS_2201;
extern text_stream *TL_IS_2202;
extern text_stream *TL_IS_2203;
extern text_stream *TL_IS_2204;
extern text_stream *TL_IS_2205;
extern text_stream *TL_IS_2206;
extern text_stream *TL_IS_2207;
extern text_stream *TL_IS_2208;
extern text_stream *TL_IS_2209;
extern text_stream *TL_IS_2210;
extern text_stream *TL_IS_2211;
extern text_stream *TL_IS_2212;
extern text_stream *TL_IS_2213;
extern text_stream *TL_IS_2214;
extern text_stream *TL_IS_2215;
extern text_stream *TL_IS_2216;
extern text_stream *TL_IS_2217;
extern text_stream *TL_IS_2218;
extern text_stream *TL_IS_2219;
extern text_stream *TL_IS_2220;
extern text_stream *TL_IS_2221;
extern text_stream *TL_IS_2222;
extern text_stream *TL_IS_2223;
extern text_stream *TL_IS_2224;
extern text_stream *TL_IS_2225;
extern text_stream *TL_IS_2226;
extern text_stream *TL_IS_2227;
extern text_stream *TL_IS_2228;
extern text_stream *TL_IS_2229;
extern text_stream *TL_IS_2230;
extern text_stream *TL_IS_2231;
extern text_stream *TL_IS_2232;
extern text_stream *TL_IS_2233;
extern text_stream *TL_IS_2234;
extern text_stream *TL_IS_2235;
extern text_stream *TL_IS_2236;
extern text_stream *TL_IS_2237;
extern text_stream *TL_IS_2238;
extern text_stream *TL_IS_2239;
extern text_stream *TL_IS_2240;
extern text_stream *TL_IS_2241;
extern text_stream *TL_IS_2242;
extern text_stream *TL_IS_2243;
extern text_stream *TL_IS_2244;
extern text_stream *TL_IS_2245;
extern text_stream *TL_IS_2246;
extern text_stream *TL_IS_2247;
extern text_stream *TL_IS_2248;
extern text_stream *TL_IS_2249;
extern text_stream *TL_IS_2250;
extern text_stream *TL_IS_2251;
extern text_stream *TL_IS_2252;
extern text_stream *TL_IS_2253;
extern text_stream *TL_IS_2254;
extern text_stream *TL_IS_2255;
extern text_stream *TL_IS_2256;
extern text_stream *TL_IS_2257;
extern text_stream *TL_IS_2258;
extern text_stream *TL_IS_2259;
extern text_stream *TL_IS_2260;
extern text_stream *TL_IS_2261;
extern text_stream *TL_IS_2262;
extern text_stream *TL_IS_2263;
extern text_stream *TL_IS_2264;
extern text_stream *TL_IS_2265;
extern text_stream *TL_IS_2266;
extern text_stream *TL_IS_2267;
extern text_stream *TL_IS_2268;
extern text_stream *TL_IS_2269;
extern text_stream *TL_IS_2270;
extern text_stream *TL_IS_2271;
extern text_stream *TL_IS_2272;
extern text_stream *TL_IS_2273;
extern text_stream *TL_IS_2274;
extern text_stream *TL_IS_2275;
extern text_stream *TL_IS_2276;
extern text_stream *TL_IS_2277;
extern text_stream *TL_IS_2278;
extern text_stream *TL_IS_2279;
extern text_stream *TL_IS_2280;
extern text_stream *TL_IS_2281;
extern text_stream *TL_IS_2282;
extern text_stream *TL_IS_2283;
extern text_stream *TL_IS_2284;
extern text_stream *TL_IS_2285;
extern text_stream *TL_IS_2286;
extern text_stream *TL_IS_2287;
extern text_stream *TL_IS_2288;
extern text_stream *TL_IS_2289;
extern text_stream *TL_IS_2290;
extern text_stream *TL_IS_2291;
extern text_stream *TL_IS_2292;
extern text_stream *TL_IS_2293;
extern text_stream *TL_IS_2294;
extern text_stream *TL_IS_2295;
extern text_stream *TL_IS_2296;
extern text_stream *TL_IS_2297;
extern text_stream *TL_IS_2298;
extern text_stream *TL_IS_2299;
extern text_stream *TL_IS_2300;
extern text_stream *TL_IS_2301;
extern text_stream *TL_IS_2302;
extern text_stream *TL_IS_2303;
extern text_stream *TL_IS_2304;
extern text_stream *TL_IS_2305;
extern text_stream *TL_IS_2306;
extern text_stream *TL_IS_2307;
extern text_stream *TL_IS_2308;
extern text_stream *TL_IS_2309;
extern text_stream *TL_IS_2310;
extern text_stream *TL_IS_2311;
extern text_stream *TL_IS_2312;
extern text_stream *TL_IS_2313;
extern text_stream *TL_IS_2314;
extern text_stream *TL_IS_2315;
extern text_stream *TL_IS_2316;
extern text_stream *TL_IS_2317;
extern text_stream *TL_IS_2318;
extern text_stream *TL_IS_2319;
extern text_stream *TL_IS_2320;
extern text_stream *TL_IS_2321;
extern text_stream *TL_IS_2322;
extern text_stream *TL_IS_2323;
extern text_stream *TL_IS_2324;
extern text_stream *TL_IS_2325;
extern text_stream *TL_IS_2326;
extern text_stream *TL_IS_2327;
extern text_stream *TL_IS_2328;
extern text_stream *TL_IS_2329;
extern text_stream *TL_IS_2330;
extern text_stream *TL_IS_2331;
extern text_stream *TL_IS_2332;
extern text_stream *TL_IS_2333;
extern text_stream *TL_IS_2334;
extern text_stream *TL_IS_2335;
extern text_stream *TL_IS_2336;
extern text_stream *TL_IS_2337;
extern text_stream *TL_IS_2338;
extern text_stream *TL_IS_2339;
extern text_stream *TL_IS_2340;
extern text_stream *TL_IS_2341;
extern text_stream *TL_IS_2342;
extern text_stream *TL_IS_2343;
extern text_stream *TL_IS_2344;
extern text_stream *TL_IS_2345;
extern text_stream *TL_IS_2346;
extern text_stream *TL_IS_2347;
extern text_stream *TL_IS_2348;
extern text_stream *TL_IS_2349;
extern text_stream *TL_IS_2350;
extern text_stream *TL_IS_2351;
extern text_stream *TL_IS_2352;
extern text_stream *TL_IS_2353;
extern text_stream *TL_IS_2354;
extern text_stream *TL_IS_2355;
extern text_stream *TL_IS_2356;
extern text_stream *TL_IS_2357;
extern text_stream *TL_IS_2358;
extern text_stream *TL_IS_2359;
extern text_stream *TL_IS_2360;
extern text_stream *TL_IS_2361;
extern text_stream *TL_IS_2362;
extern text_stream *TL_IS_2363;
extern text_stream *TL_IS_2364;
extern text_stream *TL_IS_2365;
extern text_stream *TL_IS_2366;
extern text_stream *TL_IS_2367;
extern text_stream *TL_IS_2368;
extern text_stream *TL_IS_2369;
extern text_stream *TL_IS_2370;
extern text_stream *TL_IS_2371;
extern text_stream *TL_IS_2372;
extern text_stream *TL_IS_2373;
extern text_stream *TL_IS_2374;
extern text_stream *TL_IS_2375;
extern text_stream *TL_IS_2376;
extern text_stream *TL_IS_2377;
extern text_stream *TL_IS_2378;
extern text_stream *TL_IS_2379;
extern text_stream *TL_IS_2380;
extern text_stream *TL_IS_2381;
extern text_stream *TL_IS_2382;
extern text_stream *TL_IS_2383;
extern text_stream *TL_IS_2384;
extern text_stream *TL_IS_2385;
extern text_stream *TL_IS_2386;
extern text_stream *TL_IS_2387;
extern text_stream *TL_IS_2388;
extern text_stream *TL_IS_2389;
extern text_stream *TL_IS_2390;
extern text_stream *TL_IS_2391;
extern text_stream *TL_IS_2392;
extern text_stream *TL_IS_2393;
extern text_stream *TL_IS_2394;
extern text_stream *TL_IS_2395;
extern text_stream *TL_IS_2396;
extern text_stream *TL_IS_2397;
extern text_stream *TL_IS_2398;
extern text_stream *TL_IS_2399;
extern text_stream *TL_IS_2400;
extern text_stream *TL_IS_2401;
extern text_stream *TL_IS_2402;
extern text_stream *TL_IS_2403;
extern text_stream *TL_IS_2404;
extern text_stream *TL_IS_2405;
extern text_stream *TL_IS_2406;
extern text_stream *TL_IS_2407;
extern text_stream *TL_IS_2408;
extern text_stream *TL_IS_2409;
extern text_stream *TL_IS_2410;
extern text_stream *TL_IS_2411;
extern text_stream *TL_IS_2412;
extern text_stream *TL_IS_2413;
extern text_stream *TL_IS_2414;
extern text_stream *TL_IS_2415;
extern text_stream *TL_IS_2416;
extern text_stream *TL_IS_2417;
extern text_stream *TL_IS_2418;
extern text_stream *TL_IS_2419;
extern text_stream *TL_IS_2420;
extern text_stream *TL_IS_2421;
extern text_stream *TL_IS_2422;
extern text_stream *TL_IS_2423;
extern text_stream *TL_IS_2424;
extern text_stream *TL_IS_2425;
extern text_stream *TL_IS_2426;
extern text_stream *TL_IS_2427;
extern text_stream *TL_IS_2428;
extern text_stream *TL_IS_2429;
extern text_stream *TL_IS_2430;
extern text_stream *TL_IS_2431;
extern text_stream *TL_IS_2432;
extern text_stream *TL_IS_2433;
extern text_stream *TL_IS_2434;
extern text_stream *TL_IS_2435;
extern text_stream *TL_IS_2436;
extern text_stream *TL_IS_2437;
extern text_stream *TL_IS_2438;
extern text_stream *TL_IS_2439;
extern text_stream *TL_IS_2440;
extern text_stream *TL_IS_2441;
extern text_stream *TL_IS_2442;
extern text_stream *TL_IS_2443;
extern text_stream *TL_IS_2444;
extern text_stream *TL_IS_2445;
extern text_stream *TL_IS_2446;
extern text_stream *TL_IS_2447;
extern text_stream *TL_IS_2448;
extern text_stream *TL_IS_2449;
extern text_stream *TL_IS_2450;
extern text_stream *TL_IS_2451;
extern text_stream *TL_IS_2452;
extern text_stream *TL_IS_2453;
extern text_stream *TL_IS_2454;
extern text_stream *TL_IS_2455;
extern text_stream *TL_IS_2456;
extern text_stream *TL_IS_2457;
extern text_stream *TL_IS_2458;
extern text_stream *TL_IS_2459;
extern text_stream *TL_IS_2460;
extern text_stream *TL_IS_2461;
extern text_stream *TL_IS_2462;
extern text_stream *TL_IS_2463;
extern text_stream *TL_IS_2464;
extern text_stream *TL_IS_2465;
extern text_stream *TL_IS_2466;
extern text_stream *TL_IS_2467;
extern text_stream *TL_IS_2468;
extern text_stream *TL_IS_2469;
extern text_stream *TL_IS_2470;
extern text_stream *TL_IS_2471;
extern text_stream *TL_IS_2472;
extern text_stream *TL_IS_2473;
extern text_stream *TL_IS_2474;
extern text_stream *TL_IS_2475;
extern text_stream *TL_IS_2476;
extern text_stream *TL_IS_2477;
extern text_stream *TL_IS_2478;
extern text_stream *TL_IS_2479;
extern text_stream *TL_IS_2480;
extern text_stream *TL_IS_2481;
extern text_stream *TL_IS_2482;
extern text_stream *TL_IS_2483;
extern text_stream *TL_IS_2484;
extern text_stream *TL_IS_2485;
extern text_stream *TL_IS_2486;
extern text_stream *TL_IS_2487;
extern text_stream *TL_IS_2488;
extern text_stream *TL_IS_2489;
extern text_stream *TL_IS_2490;
extern text_stream *TL_IS_2491;
extern text_stream *TL_IS_2492;
extern text_stream *TL_IS_2493;
extern text_stream *TL_IS_2494;
extern text_stream *TL_IS_2495;
extern text_stream *TL_IS_2496;
extern text_stream *TL_IS_2497;
extern text_stream *TL_IS_2498;
extern text_stream *TL_IS_2499;
extern text_stream *TL_IS_2500;
extern text_stream *TL_IS_2501;
extern text_stream *TL_IS_2502;
extern text_stream *TL_IS_2503;
extern text_stream *TL_IS_2504;
extern text_stream *TL_IS_2505;
extern text_stream *TL_IS_2506;
extern text_stream *TL_IS_2507;
extern text_stream *TL_IS_2508;
extern text_stream *TL_IS_2509;
extern text_stream *TL_IS_2510;
extern text_stream *TL_IS_2511;
extern text_stream *TL_IS_2512;
extern text_stream *TL_IS_2513;
extern text_stream *TL_IS_2514;
extern text_stream *TL_IS_2515;
extern text_stream *TL_IS_2516;
extern text_stream *TL_IS_2517;
extern text_stream *TL_IS_2518;
extern text_stream *TL_IS_2519;
extern text_stream *TL_IS_2520;
extern text_stream *TL_IS_2521;
extern text_stream *TL_IS_2522;
extern text_stream *TL_IS_2523;
extern text_stream *TL_IS_2524;
extern text_stream *TL_IS_2525;
extern text_stream *TL_IS_2526;
extern text_stream *TL_IS_2527;
extern text_stream *TL_IS_2528;
extern text_stream *TL_IS_2529;
extern text_stream *TL_IS_2530;
extern text_stream *TL_IS_2531;
extern text_stream *TL_IS_2532;
extern text_stream *TL_IS_2533;
extern text_stream *TL_IS_2534;
extern text_stream *TL_IS_2535;
extern text_stream *TL_IS_2536;
extern text_stream *TL_IS_2537;
extern text_stream *TL_IS_2538;
extern text_stream *TL_IS_2539;
extern text_stream *TL_IS_2540;
extern text_stream *TL_IS_2541;
extern text_stream *TL_IS_2542;
extern text_stream *TL_IS_2543;
extern text_stream *TL_IS_2544;
extern text_stream *TL_IS_2545;
extern text_stream *TL_IS_2546;
extern text_stream *TL_IS_2547;
extern text_stream *TL_IS_2548;
extern text_stream *TL_IS_2549;
extern text_stream *TL_IS_2550;
extern text_stream *TL_IS_2551;
extern text_stream *TL_IS_2552;
extern text_stream *TL_IS_2553;
extern text_stream *TL_IS_2554;
extern text_stream *TL_IS_2555;
extern text_stream *TL_IS_2556;
extern text_stream *TL_IS_2557;
extern text_stream *TL_IS_2558;
extern text_stream *TL_IS_2559;
extern text_stream *TL_IS_2560;
extern text_stream *TL_IS_2561;
extern text_stream *TL_IS_2562;
extern text_stream *TL_IS_2563;
extern text_stream *TL_IS_2564;
extern text_stream *TL_IS_2565;
extern text_stream *TL_IS_2566;
extern text_stream *TL_IS_2567;
extern text_stream *TL_IS_2568;
extern text_stream *TL_IS_2569;
extern text_stream *TL_IS_2570;
extern text_stream *TL_IS_2571;
extern text_stream *TL_IS_2572;
extern text_stream *TL_IS_2573;
extern text_stream *TL_IS_2574;
extern text_stream *TL_IS_2575;
extern text_stream *TL_IS_2576;
extern text_stream *TL_IS_2577;
extern text_stream *TL_IS_2578;
extern text_stream *TL_IS_2579;
extern text_stream *TL_IS_2580;
extern text_stream *TL_IS_2581;
extern text_stream *TL_IS_2582;
extern text_stream *TL_IS_2583;
extern text_stream *TL_IS_2584;
extern text_stream *TL_IS_2585;
extern text_stream *TL_IS_2586;
extern text_stream *TL_IS_2587;
extern text_stream *TL_IS_2588;
extern text_stream *TL_IS_2589;
extern text_stream *TL_IS_2590;
extern text_stream *TL_IS_2591;
extern text_stream *TL_IS_2592;
extern text_stream *TL_IS_2593;
extern text_stream *TL_IS_2594;
extern text_stream *TL_IS_2595;
extern text_stream *TL_IS_2596;
extern text_stream *TL_IS_2597;
extern text_stream *TL_IS_2598;
extern text_stream *TL_IS_2599;
extern text_stream *TL_IS_2600;
extern text_stream *TL_IS_2601;
extern text_stream *TL_IS_2602;
extern text_stream *TL_IS_2603;
extern text_stream *TL_IS_2604;
extern text_stream *TL_IS_2605;
extern text_stream *TL_IS_2606;
extern text_stream *TL_IS_2607;
extern text_stream *TL_IS_2608;
extern text_stream *TL_IS_2609;
extern text_stream *TL_IS_2610;
extern text_stream *TL_IS_2611;
extern text_stream *TL_IS_2612;
extern text_stream *TL_IS_2613;
extern text_stream *TL_IS_2614;
extern text_stream *TL_IS_2615;
extern text_stream *TL_IS_2616;
extern text_stream *TL_IS_2617;
extern text_stream *TL_IS_2618;
extern text_stream *TL_IS_2619;
extern text_stream *TL_IS_2620;
extern text_stream *TL_IS_2621;
extern text_stream *TL_IS_2622;
extern text_stream *TL_IS_2623;
extern text_stream *TL_IS_2624;
extern text_stream *TL_IS_2625;
extern text_stream *TL_IS_2626;
extern text_stream *TL_IS_2627;
extern text_stream *TL_IS_2628;
extern text_stream *TL_IS_2629;
extern text_stream *TL_IS_2630;
extern text_stream *TL_IS_2631;
extern text_stream *TL_IS_2632;
extern text_stream *TL_IS_2633;
extern text_stream *TL_IS_2634;
extern text_stream *TL_IS_2635;
extern text_stream *TL_IS_2636;
extern text_stream *TL_IS_2637;
extern text_stream *TL_IS_2638;
extern text_stream *TL_IS_2639;
extern text_stream *TL_IS_2640;
extern text_stream *TL_IS_2641;
extern text_stream *TL_IS_2642;
extern text_stream *TL_IS_2643;
extern text_stream *TL_IS_2644;
extern text_stream *TL_IS_2645;
extern text_stream *TL_IS_2646;
extern text_stream *TL_IS_2647;
extern text_stream *TL_IS_2648;
extern text_stream *TL_IS_2649;
extern text_stream *TL_IS_2650;
extern text_stream *TL_IS_2651;
extern text_stream *TL_IS_2652;
extern text_stream *TL_IS_2653;
extern text_stream *TL_IS_2654;
extern text_stream *TL_IS_2655;
extern text_stream *TL_IS_2656;
extern text_stream *TL_IS_2657;
extern text_stream *TL_IS_2658;
extern text_stream *TL_IS_2659;
extern text_stream *TL_IS_2660;
extern text_stream *TL_IS_2661;
extern text_stream *TL_IS_2662;
extern text_stream *TL_IS_2663;
extern text_stream *TL_IS_2664;
extern text_stream *TL_IS_2665;
extern text_stream *TL_IS_2666;
extern text_stream *TL_IS_2667;
extern text_stream *TL_IS_2668;
extern text_stream *TL_IS_2669;
extern text_stream *TL_IS_2670;
extern text_stream *TL_IS_2671;
extern text_stream *TL_IS_2672;
extern text_stream *TL_IS_2673;
extern text_stream *TL_IS_2674;
extern text_stream *TL_IS_2675;
extern text_stream *TL_IS_2676;
extern text_stream *TL_IS_2677;
extern text_stream *TL_IS_2678;
extern text_stream *TL_IS_2679;
extern text_stream *TL_IS_2680;
extern text_stream *TL_IS_2681;
extern text_stream *TL_IS_2682;
extern text_stream *TL_IS_2683;
extern text_stream *TL_IS_2684;
extern text_stream *TL_IS_2685;
extern text_stream *TL_IS_2686;
extern text_stream *TL_IS_2687;
extern text_stream *TL_IS_2688;
extern text_stream *TL_IS_2689;
extern text_stream *TL_IS_2690;
extern text_stream *TL_IS_2691;
extern text_stream *TL_IS_2692;
extern text_stream *TL_IS_2693;
extern text_stream *TL_IS_2694;
extern text_stream *TL_IS_2695;
extern text_stream *TL_IS_2696;
extern text_stream *TL_IS_2697;
extern text_stream *TL_IS_2698;
extern text_stream *TL_IS_2699;
extern text_stream *TL_IS_2700;
extern text_stream *TL_IS_2701;
extern text_stream *TL_IS_2702;
extern text_stream *TL_IS_2703;
extern text_stream *TL_IS_2704;
extern text_stream *TL_IS_2705;
extern text_stream *TL_IS_2706;
extern text_stream *TL_IS_2707;
extern text_stream *TL_IS_2708;
extern text_stream *TL_IS_2709;
extern text_stream *TL_IS_2710;
extern text_stream *TL_IS_2711;
extern text_stream *TL_IS_2712;
extern text_stream *TL_IS_2713;
extern text_stream *TL_IS_2714;
extern text_stream *TL_IS_2715;
extern text_stream *TL_IS_2716;
extern text_stream *TL_IS_2717;
extern text_stream *TL_IS_2718;
extern text_stream *TL_IS_2719;
extern text_stream *TL_IS_2720;
extern text_stream *TL_IS_2721;
extern text_stream *TL_IS_2722;
extern text_stream *TL_IS_2723;
extern text_stream *TL_IS_2724;
extern text_stream *TL_IS_2725;
extern text_stream *TL_IS_2726;
extern text_stream *TL_IS_2727;
extern text_stream *TL_IS_2728;
extern text_stream *TL_IS_2729;
extern text_stream *TL_IS_2730;
extern text_stream *TL_IS_2731;
extern text_stream *TL_IS_2732;
extern text_stream *TL_IS_2733;
extern text_stream *TL_IS_2734;
extern text_stream *TL_IS_2735;
extern text_stream *TL_IS_2736;
extern text_stream *TL_IS_2737;
extern text_stream *TL_IS_2738;
extern text_stream *TL_IS_2739;
extern text_stream *TL_IS_2740;
extern text_stream *TL_IS_2741;
extern text_stream *TL_IS_2742;
extern text_stream *TL_IS_2743;
extern text_stream *TL_IS_2744;
extern text_stream *TL_IS_2745;
extern text_stream *TL_IS_2746;
extern text_stream *TL_IS_2747;
extern text_stream *TL_IS_2748;
extern text_stream *TL_IS_2749;
extern text_stream *TL_IS_2750;
extern text_stream *TL_IS_2751;
extern text_stream *TL_IS_2752;
extern text_stream *TL_IS_2753;
extern text_stream *TL_IS_2754;
extern text_stream *TL_IS_2755;
extern text_stream *TL_IS_2756;
extern text_stream *TL_IS_2757;
extern text_stream *TL_IS_2758;
extern text_stream *TL_IS_2759;
extern text_stream *TL_IS_2760;
extern text_stream *TL_IS_2761;
extern text_stream *TL_IS_2762;
extern text_stream *TL_IS_2763;
extern text_stream *TL_IS_2764;
extern text_stream *TL_IS_2765;
extern text_stream *TL_IS_2766;
extern text_stream *TL_IS_2767;
extern text_stream *TL_IS_2768;
extern text_stream *TL_IS_2769;
extern text_stream *TL_IS_2770;
extern text_stream *TL_IS_2771;
extern text_stream *TL_IS_2772;
extern text_stream *TL_IS_2773;
extern text_stream *TL_IS_2774;
extern text_stream *TL_IS_2775;
extern text_stream *TL_IS_2776;
extern text_stream *TL_IS_2777;
extern text_stream *TL_IS_2778;
extern text_stream *TL_IS_2779;
extern text_stream *TL_IS_2780;
extern text_stream *TL_IS_2781;
extern text_stream *TL_IS_2782;
extern text_stream *TL_IS_2783;
extern text_stream *TL_IS_2784;
extern text_stream *TL_IS_2785;
extern text_stream *TL_IS_2786;
extern text_stream *TL_IS_2787;
extern text_stream *TL_IS_2788;
extern text_stream *TL_IS_2789;
extern text_stream *TL_IS_2790;
extern text_stream *TL_IS_2791;
extern text_stream *TL_IS_2792;
extern text_stream *TL_IS_2793;
extern text_stream *TL_IS_2794;
extern text_stream *TL_IS_2795;
extern text_stream *TL_IS_2796;
extern text_stream *TL_IS_2797;
extern text_stream *TL_IS_2798;
extern text_stream *TL_IS_2799;
extern text_stream *TL_IS_2800;
extern text_stream *TL_IS_2801;
extern text_stream *TL_IS_2802;
extern text_stream *TL_IS_2803;
extern text_stream *TL_IS_2804;
extern text_stream *TL_IS_2805;
extern text_stream *TL_IS_2806;
extern text_stream *TL_IS_2807;
extern text_stream *TL_IS_2808;
extern text_stream *TL_IS_2809;
extern text_stream *TL_IS_2810;
extern text_stream *TL_IS_2811;
extern text_stream *TL_IS_2812;
extern text_stream *TL_IS_2813;
extern text_stream *TL_IS_2814;
extern text_stream *TL_IS_2815;
extern text_stream *TL_IS_2816;
extern text_stream *TL_IS_2817;
extern text_stream *TL_IS_2818;
extern text_stream *TL_IS_2819;
extern text_stream *TL_IS_2820;
extern text_stream *TL_IS_2821;
extern text_stream *TL_IS_2822;
extern text_stream *TL_IS_2823;
extern text_stream *TL_IS_2824;
extern text_stream *TL_IS_2825;
extern text_stream *TL_IS_2826;
extern text_stream *TL_IS_2827;
extern text_stream *TL_IS_2828;
extern text_stream *TL_IS_2829;
extern text_stream *TL_IS_2830;
extern text_stream *TL_IS_2831;
extern text_stream *TL_IS_2832;
extern text_stream *TL_IS_2833;
extern text_stream *TL_IS_2834;
extern text_stream *TL_IS_2835;
extern text_stream *TL_IS_2836;
extern text_stream *TL_IS_2837;
extern text_stream *TL_IS_2838;
extern text_stream *TL_IS_2839;
extern text_stream *TL_IS_2840;
extern text_stream *TL_IS_2841;
extern text_stream *TL_IS_2842;
extern text_stream *TL_IS_2843;
extern text_stream *TL_IS_2844;
extern text_stream *TL_IS_2845;
extern text_stream *TL_IS_2846;
extern text_stream *TL_IS_2847;
extern text_stream *TL_IS_2848;
extern text_stream *TL_IS_2849;
extern text_stream *TL_IS_2850;
extern text_stream *TL_IS_2851;
extern text_stream *TL_IS_2852;
extern text_stream *TL_IS_2853;
extern text_stream *TL_IS_2854;
extern text_stream *TL_IS_2855;
extern text_stream *TL_IS_2856;
extern text_stream *TL_IS_2857;
extern text_stream *TL_IS_2858;
extern text_stream *TL_IS_2859;
extern text_stream *TL_IS_2860;
extern text_stream *TL_IS_2861;
extern text_stream *TL_IS_2862;
extern text_stream *TL_IS_2863;
extern text_stream *TL_IS_2864;
extern text_stream *TL_IS_2865;
extern text_stream *TL_IS_2866;
extern text_stream *TL_IS_2867;
extern text_stream *TL_IS_2868;
extern text_stream *TL_IS_2869;
extern text_stream *TL_IS_2870;
extern text_stream *TL_IS_2871;
extern text_stream *TL_IS_2872;
extern text_stream *TL_IS_2873;
extern text_stream *TL_IS_2874;
extern text_stream *TL_IS_2875;
extern text_stream *TL_IS_2876;
extern text_stream *TL_IS_2877;
extern text_stream *TL_IS_2878;
extern text_stream *TL_IS_2879;
extern text_stream *TL_IS_2880;
extern text_stream *TL_IS_2881;
extern text_stream *TL_IS_2882;
extern text_stream *TL_IS_2883;
extern text_stream *TL_IS_2884;
extern text_stream *TL_IS_2885;
extern text_stream *TL_IS_2886;
extern text_stream *TL_IS_2887;
extern text_stream *TL_IS_2888;
extern text_stream *TL_IS_2889;
extern text_stream *TL_IS_2890;
extern text_stream *TL_IS_2891;
extern text_stream *TL_IS_2892;
extern text_stream *TL_IS_2893;
extern text_stream *TL_IS_2894;
extern text_stream *TL_IS_2895;
extern text_stream *TL_IS_2896;
extern text_stream *TL_IS_2897;
extern text_stream *TL_IS_2898;
extern text_stream *TL_IS_2899;
extern text_stream *TL_IS_2900;
extern text_stream *TL_IS_2901;
extern text_stream *TL_IS_2902;
extern text_stream *TL_IS_2903;
extern text_stream *TL_IS_2904;
extern text_stream *TL_IS_2905;
extern text_stream *TL_IS_2906;
extern text_stream *TL_IS_2907;
extern text_stream *TL_IS_2908;
extern text_stream *TL_IS_2909;
extern text_stream *TL_IS_2910;
extern text_stream *TL_IS_2911;
extern text_stream *TL_IS_2912;
extern text_stream *TL_IS_2913;
extern text_stream *TL_IS_2914;
extern text_stream *TL_IS_2915;
extern text_stream *TL_IS_2916;
extern text_stream *TL_IS_2917;
extern text_stream *TL_IS_2918;
extern text_stream *TL_IS_2919;
extern text_stream *TL_IS_2920;
extern text_stream *TL_IS_2921;
extern text_stream *TL_IS_2922;
extern text_stream *TL_IS_2923;
extern text_stream *TL_IS_2924;
extern text_stream *TL_IS_2925;
extern text_stream *TL_IS_2926;
extern text_stream *TL_IS_2927;
extern text_stream *TL_IS_2928;
extern text_stream *TL_IS_2929;
extern text_stream *TL_IS_2930;
extern text_stream *TL_IS_2931;
extern text_stream *TL_IS_2932;
extern text_stream *TL_IS_2933;
extern text_stream *TL_IS_2934;
extern text_stream *TL_IS_2935;
extern text_stream *TL_IS_2936;
extern text_stream *TL_IS_2937;
extern text_stream *TL_IS_2938;
extern text_stream *TL_IS_2939;
extern text_stream *TL_IS_2940;
extern text_stream *TL_IS_2941;
extern text_stream *TL_IS_2942;
extern text_stream *TL_IS_2943;
extern text_stream *TL_IS_2944;
extern text_stream *TL_IS_2945;
extern text_stream *TL_IS_2946;
extern text_stream *TL_IS_2947;
extern text_stream *TL_IS_2948;
extern text_stream *TL_IS_2949;
extern text_stream *TL_IS_2950;
extern text_stream *TL_IS_2951;
extern text_stream *TL_IS_2952;
extern text_stream *TL_IS_2953;
extern text_stream *TL_IS_2954;
extern text_stream *TL_IS_2955;
extern text_stream *TL_IS_2956;
extern text_stream *TL_IS_2957;
extern text_stream *TL_IS_2958;
extern text_stream *TL_IS_2959;
extern text_stream *TL_IS_2960;
extern text_stream *TL_IS_2961;
extern text_stream *TL_IS_2962;
extern text_stream *TL_IS_2963;
extern text_stream *TL_IS_2964;
extern text_stream *TL_IS_2965;
extern text_stream *TL_IS_2966;
extern text_stream *TL_IS_2967;
extern text_stream *TL_IS_2968;
extern text_stream *TL_IS_2969;
extern text_stream *TL_IS_2970;
extern text_stream *TL_IS_2971;
extern text_stream *TL_IS_2972;
extern text_stream *TL_IS_2973;
extern text_stream *TL_IS_2974;
extern text_stream *TL_IS_2975;
extern text_stream *TL_IS_2976;
extern text_stream *TL_IS_2977;
extern text_stream *TL_IS_2978;
extern text_stream *TL_IS_2979;
extern text_stream *TL_IS_2980;
extern text_stream *TL_IS_2981;
extern text_stream *TL_IS_2982;
extern text_stream *TL_IS_2983;
extern text_stream *TL_IS_2984;
extern text_stream *TL_IS_2985;
extern text_stream *TL_IS_2986;
extern text_stream *TL_IS_2987;
extern text_stream *TL_IS_2988;
extern text_stream *TL_IS_2989;
extern text_stream *TL_IS_2990;
extern text_stream *TL_IS_2991;
extern text_stream *TL_IS_2992;
extern text_stream *TL_IS_2993;
extern text_stream *TL_IS_2994;
extern text_stream *TL_IS_2995;
extern text_stream *TL_IS_2996;
extern text_stream *TL_IS_2997;
extern text_stream *TL_IS_2998;
extern text_stream *TL_IS_2999;
extern text_stream *TL_IS_3000;
extern text_stream *TL_IS_3001;
extern text_stream *TL_IS_3002;
extern text_stream *TL_IS_3003;
extern text_stream *TL_IS_3004;
extern text_stream *TL_IS_3005;
extern text_stream *TL_IS_3006;
extern text_stream *TL_IS_3007;
extern text_stream *TL_IS_3008;
extern text_stream *TL_IS_3009;
extern text_stream *TL_IS_3010;
extern text_stream *TL_IS_3011;
extern text_stream *TL_IS_3012;
extern text_stream *TL_IS_3013;
extern text_stream *TL_IS_3014;
extern text_stream *TL_IS_3015;
extern text_stream *TL_IS_3016;
extern text_stream *TL_IS_3017;
extern text_stream *TL_IS_3018;
extern text_stream *TL_IS_3019;
extern text_stream *TL_IS_3020;
extern text_stream *TL_IS_3021;
extern text_stream *TL_IS_3022;
extern text_stream *TL_IS_3023;
extern text_stream *TL_IS_3024;
extern text_stream *TL_IS_3025;
extern text_stream *TL_IS_3026;
extern text_stream *TL_IS_3027;
extern text_stream *TL_IS_3028;
extern text_stream *TL_IS_3029;
extern text_stream *TL_IS_3030;
extern text_stream *TL_IS_3031;
extern text_stream *TL_IS_3032;
extern text_stream *TL_IS_3033;
extern text_stream *TL_IS_3034;
extern text_stream *TL_IS_3035;
extern text_stream *TL_IS_3036;
extern text_stream *TL_IS_3037;
extern text_stream *TL_IS_3038;
extern text_stream *TL_IS_3039;
extern text_stream *TL_IS_3040;
extern text_stream *TL_IS_3041;
extern text_stream *TL_IS_3042;
extern text_stream *TL_IS_3043;
extern text_stream *TL_IS_3044;
extern text_stream *TL_IS_3045;
extern text_stream *TL_IS_3046;
extern text_stream *TL_IS_3047;
extern text_stream *TL_IS_3048;
extern text_stream *TL_IS_3049;
extern text_stream *TL_IS_3050;
extern text_stream *TL_IS_3051;
extern text_stream *TL_IS_3052;
extern text_stream *TL_IS_3053;
extern text_stream *TL_IS_3054;
extern text_stream *TL_IS_3055;
extern text_stream *TL_IS_3056;
extern text_stream *TL_IS_3057;
extern text_stream *TL_IS_3058;
extern text_stream *TL_IS_3059;
extern text_stream *TL_IS_3060;
extern text_stream *TL_IS_3061;
extern text_stream *TL_IS_3062;
extern text_stream *TL_IS_3063;
extern text_stream *TL_IS_3064;
extern text_stream *TL_IS_3065;
extern text_stream *TL_IS_3066;
extern text_stream *TL_IS_3067;
extern text_stream *TL_IS_3068;
extern text_stream *TL_IS_3069;
extern text_stream *TL_IS_3070;
extern text_stream *TL_IS_3071;
extern text_stream *TL_IS_3072;
extern text_stream *TL_IS_3073;
extern text_stream *TL_IS_3074;
extern text_stream *TL_IS_3075;
extern text_stream *TL_IS_3076;
extern text_stream *TL_IS_3077;
extern text_stream *TL_IS_3078;
extern text_stream *TL_IS_3079;
extern text_stream *TL_IS_3080;
extern text_stream *TL_IS_3081;
extern text_stream *TL_IS_3082;
extern text_stream *TL_IS_3083;
extern text_stream *TL_IS_3084;
extern text_stream *TL_IS_3085;
extern text_stream *TL_IS_3086;
extern text_stream *TL_IS_3087;
extern text_stream *TL_IS_3088;
extern text_stream *TL_IS_3089;
extern text_stream *TL_IS_3090;
extern text_stream *TL_IS_3091;
extern text_stream *TL_IS_3092;
extern text_stream *TL_IS_3093;
extern text_stream *TL_IS_3094;
extern text_stream *TL_IS_3095;
extern text_stream *TL_IS_3096;
extern text_stream *TL_IS_3097;
extern text_stream *TL_IS_3098;
extern text_stream *TL_IS_3099;
extern text_stream *TL_IS_3100;
extern text_stream *TL_IS_3101;
extern text_stream *TL_IS_3102;
extern text_stream *TL_IS_3103;
extern text_stream *TL_IS_3104;
extern text_stream *TL_IS_3105;
extern text_stream *TL_IS_3106;
extern text_stream *TL_IS_3107;
extern text_stream *TL_IS_3108;
extern text_stream *TL_IS_3109;
extern text_stream *TL_IS_3110;
extern text_stream *TL_IS_3111;
extern text_stream *TL_IS_3112;
extern text_stream *TL_IS_3113;
extern text_stream *TL_IS_3114;
extern text_stream *TL_IS_3115;
extern text_stream *TL_IS_3116;
extern text_stream *TL_IS_3117;
extern text_stream *TL_IS_3118;
extern text_stream *TL_IS_3119;
extern text_stream *TL_IS_3120;
extern text_stream *TL_IS_3121;
extern text_stream *TL_IS_3122;
extern text_stream *TL_IS_3123;
extern text_stream *TL_IS_3124;
extern text_stream *TL_IS_3125;
extern text_stream *TL_IS_3126;
extern text_stream *TL_IS_3127;
extern text_stream *TL_IS_3128;
extern text_stream *TL_IS_3129;
extern text_stream *TL_IS_3130;
extern text_stream *TL_IS_3131;
extern text_stream *TL_IS_3132;
extern text_stream *TL_IS_3133;
extern text_stream *TL_IS_3134;
extern text_stream *TL_IS_3135;
extern text_stream *TL_IS_3136;
extern text_stream *TL_IS_3137;
extern text_stream *TL_IS_3138;
extern text_stream *TL_IS_3139;
extern text_stream *TL_IS_3140;
extern text_stream *TL_IS_3141;
extern text_stream *TL_IS_3142;
extern text_stream *TL_IS_3143;
extern text_stream *TL_IS_3144;
extern text_stream *TL_IS_3145;
extern text_stream *TL_IS_3146;
extern text_stream *TL_IS_3147;
extern text_stream *TL_IS_3148;
extern text_stream *TL_IS_3149;
extern text_stream *TL_IS_3150;
extern text_stream *TL_IS_3151;
extern text_stream *TL_IS_3152;
extern text_stream *TL_IS_3153;
extern text_stream *TL_IS_3154;
extern text_stream *TL_IS_3155;
extern text_stream *TL_IS_3156;
extern text_stream *TL_IS_3157;
extern text_stream *TL_IS_3158;
extern text_stream *TL_IS_3159;
extern text_stream *TL_IS_3160;
extern text_stream *TL_IS_3161;
extern text_stream *TL_IS_3162;
extern text_stream *TL_IS_3163;
extern text_stream *TL_IS_3164;
extern text_stream *TL_IS_3165;
extern text_stream *TL_IS_3166;
extern text_stream *TL_IS_3167;
extern text_stream *TL_IS_3168;
extern text_stream *TL_IS_3169;
extern text_stream *TL_IS_3170;
extern text_stream *TL_IS_3171;
extern text_stream *TL_IS_3172;
extern text_stream *TL_IS_3173;
extern text_stream *TL_IS_3174;
extern text_stream *TL_IS_3175;
extern text_stream *TL_IS_3176;
extern text_stream *TL_IS_3177;
extern text_stream *TL_IS_3178;
extern text_stream *TL_IS_3179;
extern text_stream *TL_IS_3180;
extern text_stream *TL_IS_3181;
extern text_stream *TL_IS_3182;
extern text_stream *TL_IS_3183;
extern text_stream *TL_IS_3184;
extern text_stream *TL_IS_3185;
extern text_stream *TL_IS_3186;
extern text_stream *TL_IS_3187;
extern text_stream *TL_IS_3188;
extern text_stream *TL_IS_3189;
extern text_stream *TL_IS_3190;
extern text_stream *TL_IS_3191;
extern text_stream *TL_IS_3192;
extern text_stream *TL_IS_3193;
extern text_stream *TL_IS_3194;
extern text_stream *TL_IS_3195;
extern text_stream *TL_IS_3196;
extern text_stream *TL_IS_3197;
extern text_stream *TL_IS_3198;
extern text_stream *TL_IS_3199;
extern text_stream *TL_IS_3200;
extern text_stream *TL_IS_3201;
extern text_stream *TL_IS_3202;
extern text_stream *TL_IS_3203;
extern text_stream *TL_IS_3204;
extern text_stream *TL_IS_3205;
extern text_stream *TL_IS_3206;
extern text_stream *TL_IS_3207;
extern text_stream *TL_IS_3208;
extern text_stream *TL_IS_3209;
extern text_stream *TL_IS_3210;
extern text_stream *TL_IS_3211;
extern text_stream *TL_IS_3212;
extern text_stream *TL_IS_3213;
extern text_stream *TL_IS_3214;
extern text_stream *TL_IS_3215;
extern text_stream *TL_IS_3216;
extern text_stream *TL_IS_3217;
extern text_stream *TL_IS_3218;
extern text_stream *TL_IS_3219;
extern text_stream *TL_IS_3220;
extern text_stream *TL_IS_3221;
extern text_stream *TL_IS_3222;
extern text_stream *TL_IS_3223;
extern text_stream *TL_IS_3224;
extern text_stream *TL_IS_3225;
extern text_stream *TL_IS_3226;
extern text_stream *TL_IS_3227;
extern text_stream *TL_IS_3228;
extern text_stream *TL_IS_3229;
extern text_stream *TL_IS_3230;
extern text_stream *TL_IS_3231;
extern text_stream *TL_IS_3232;
extern text_stream *TL_IS_3233;
extern text_stream *TL_IS_3234;
extern text_stream *TL_IS_3235;
extern text_stream *TL_IS_3236;
extern text_stream *TL_IS_3237;
extern text_stream *TL_IS_3238;
extern text_stream *TL_IS_3239;
extern text_stream *TL_IS_3240;
extern text_stream *TL_IS_3241;
extern text_stream *TL_IS_3242;
extern text_stream *TL_IS_3243;
extern text_stream *TL_IS_3244;
extern text_stream *TL_IS_3245;
extern text_stream *TL_IS_3246;
extern text_stream *TL_IS_3247;
extern text_stream *TL_IS_3248;
extern text_stream *TL_IS_3249;
extern text_stream *TL_IS_3250;
extern text_stream *TL_IS_3251;
extern text_stream *TL_IS_3252;
extern text_stream *TL_IS_3253;
extern text_stream *TL_IS_3254;
extern text_stream *TL_IS_3255;
extern text_stream *TL_IS_3256;
extern text_stream *TL_IS_3257;
extern text_stream *TL_IS_3258;
extern text_stream *TL_IS_3259;
extern text_stream *TL_IS_3260;
extern text_stream *TL_IS_3261;
extern text_stream *TL_IS_3262;
extern text_stream *TL_IS_3263;
extern text_stream *TL_IS_3264;
extern text_stream *TL_IS_3265;
extern text_stream *TL_IS_3266;
extern text_stream *TL_IS_3267;
extern text_stream *TL_IS_3268;
extern text_stream *TL_IS_3269;
extern text_stream *TL_IS_3270;
extern text_stream *TL_IS_3271;
extern text_stream *TL_IS_3272;
extern text_stream *TL_IS_3273;
extern text_stream *TL_IS_3274;
extern text_stream *TL_IS_3275;
extern text_stream *TL_IS_3276;
extern text_stream *TL_IS_3277;
extern text_stream *TL_IS_3278;
extern text_stream *TL_IS_3279;
extern text_stream *TL_IS_3280;
extern text_stream *TL_IS_3281;
extern text_stream *TL_IS_3282;
extern text_stream *TL_IS_3283;
extern text_stream *TL_IS_3284;
extern text_stream *TL_IS_3285;
extern text_stream *TL_IS_3286;
extern text_stream *TL_IS_3287;
extern text_stream *TL_IS_3288;
extern text_stream *TL_IS_3289;
extern text_stream *TL_IS_3290;
extern text_stream *TL_IS_3291;
extern text_stream *TL_IS_3292;
extern text_stream *TL_IS_3293;
extern text_stream *TL_IS_3294;
extern text_stream *TL_IS_3295;
extern text_stream *TL_IS_3296;
extern text_stream *TL_IS_3297;
extern text_stream *TL_IS_3298;
extern text_stream *TL_IS_3299;
extern text_stream *TL_IS_3300;
extern text_stream *TL_IS_3301;
extern text_stream *TL_IS_3302;
extern text_stream *TL_IS_3303;
extern text_stream *TL_IS_3304;
extern text_stream *TL_IS_3305;
extern text_stream *TL_IS_3306;
extern text_stream *TL_IS_3307;
extern text_stream *TL_IS_3308;
extern text_stream *TL_IS_3309;
extern text_stream *TL_IS_3310;
extern text_stream *TL_IS_3311;
extern text_stream *TL_IS_3312;
extern text_stream *TL_IS_3313;
extern text_stream *TL_IS_3314;
extern text_stream *TL_IS_3315;
extern text_stream *TL_IS_3316;
extern text_stream *TL_IS_3317;
extern text_stream *TL_IS_3318;
extern text_stream *TL_IS_3319;
extern text_stream *TL_IS_3320;
extern text_stream *TL_IS_3321;
extern text_stream *TL_IS_3322;
extern text_stream *TL_IS_3323;
extern text_stream *TL_IS_3324;
extern text_stream *TL_IS_3325;
extern text_stream *TL_IS_3326;
extern text_stream *TL_IS_3327;
extern text_stream *TL_IS_3328;
extern text_stream *TL_IS_3329;
extern text_stream *TL_IS_3330;
extern text_stream *TL_IS_3331;
extern text_stream *TL_IS_3332;
extern text_stream *TL_IS_3333;
extern text_stream *TL_IS_3334;
extern text_stream *TL_IS_3335;
extern text_stream *TL_IS_3336;
extern text_stream *TL_IS_3337;
extern text_stream *TL_IS_3338;
extern text_stream *TL_IS_3339;
extern text_stream *TL_IS_3340;
extern text_stream *TL_IS_3341;
extern text_stream *TL_IS_3342;
extern text_stream *TL_IS_3343;
extern text_stream *TL_IS_3344;
extern text_stream *TL_IS_3345;
extern text_stream *TL_IS_3346;
extern text_stream *TL_IS_3347;
extern text_stream *TL_IS_3348;
extern text_stream *TL_IS_3349;
extern text_stream *TL_IS_3350;
extern text_stream *TL_IS_3351;
extern text_stream *TL_IS_3352;
extern text_stream *TL_IS_3353;
extern text_stream *TL_IS_3354;
extern text_stream *TL_IS_3355;
extern text_stream *TL_IS_3356;
extern text_stream *TL_IS_3357;
extern text_stream *TL_IS_3358;
extern text_stream *TL_IS_3359;
extern text_stream *TL_IS_3360;
extern text_stream *TL_IS_3361;
extern text_stream *TL_IS_3362;
extern text_stream *TL_IS_3363;
extern text_stream *TL_IS_3364;
extern text_stream *TL_IS_3365;
extern text_stream *TL_IS_3366;
extern text_stream *TL_IS_3367;
extern text_stream *TL_IS_3368;
extern text_stream *TL_IS_3369;
extern text_stream *TL_IS_3370;
extern text_stream *TL_IS_3371;
extern text_stream *TL_IS_3372;
extern text_stream *TL_IS_3373;
extern text_stream *TL_IS_3374;
extern text_stream *TL_IS_3375;
extern text_stream *TL_IS_3376;
extern text_stream *TL_IS_3377;
extern text_stream *TL_IS_3378;
extern text_stream *TL_IS_3379;
extern text_stream *TL_IS_3380;
extern text_stream *TL_IS_3381;
extern text_stream *TL_IS_3382;
extern text_stream *TL_IS_3383;
extern text_stream *TL_IS_3384;
extern text_stream *TL_IS_3385;
extern text_stream *TL_IS_3386;
extern text_stream *TL_IS_3387;
extern text_stream *TL_IS_3388;
extern text_stream *TL_IS_3389;
extern text_stream *TL_IS_3390;
extern text_stream *TL_IS_3391;
extern text_stream *TL_IS_3392;
extern text_stream *TL_IS_3393;
extern text_stream *TL_IS_3394;
extern text_stream *TL_IS_3395;
extern text_stream *TL_IS_3396;
extern text_stream *TL_IS_3397;
extern text_stream *TL_IS_3398;
extern text_stream *TL_IS_3399;
extern text_stream *TL_IS_3400;
extern text_stream *TL_IS_3401;
extern text_stream *TL_IS_3402;
extern text_stream *TL_IS_3403;
extern text_stream *TL_IS_3404;
extern text_stream *TL_IS_3405;
extern text_stream *TL_IS_3406;
extern text_stream *TL_IS_3407;
extern text_stream *TL_IS_3408;
extern text_stream *TL_IS_3409;
extern text_stream *TL_IS_3410;
extern text_stream *TL_IS_3411;
extern text_stream *TL_IS_3412;
extern text_stream *TL_IS_3413;
extern text_stream *TL_IS_3414;
extern text_stream *TL_IS_3415;
extern text_stream *TL_IS_3416;
extern text_stream *TL_IS_3417;
extern text_stream *TL_IS_3418;
extern text_stream *TL_IS_3419;
extern text_stream *TL_IS_3420;
extern text_stream *TL_IS_3421;
extern text_stream *TL_IS_3422;
extern text_stream *TL_IS_3423;
extern text_stream *TL_IS_3424;
extern text_stream *TL_IS_3425;
extern text_stream *TL_IS_3426;
extern text_stream *TL_IS_3427;
extern text_stream *TL_IS_3428;
extern text_stream *TL_IS_3429;
extern text_stream *TL_IS_3430;
extern text_stream *TL_IS_3431;
extern text_stream *TL_IS_3432;
extern text_stream *TL_IS_3433;
extern text_stream *TL_IS_3434;
extern text_stream *TL_IS_3435;
extern text_stream *TL_IS_3436;
extern text_stream *TL_IS_3437;
extern text_stream *TL_IS_3438;
extern text_stream *TL_IS_3439;
extern text_stream *TL_IS_3440;
extern text_stream *TL_IS_3441;
extern text_stream *TL_IS_3442;
extern text_stream *TL_IS_3443;
extern text_stream *TL_IS_3444;
extern text_stream *TL_IS_3445;
extern text_stream *TL_IS_3446;
extern text_stream *TL_IS_3447;
extern text_stream *TL_IS_3448;
extern text_stream *TL_IS_3449;
extern text_stream *TL_IS_3450;
extern text_stream *TL_IS_3451;
extern text_stream *TL_IS_3452;
extern text_stream *TL_IS_3453;
extern text_stream *TL_IS_3454;
extern text_stream *TL_IS_3455;
extern text_stream *TL_IS_3456;
extern text_stream *TL_IS_3457;
extern text_stream *TL_IS_3458;
extern text_stream *TL_IS_3459;
extern text_stream *TL_IS_3460;
extern text_stream *TL_IS_3461;
extern text_stream *TL_IS_3462;
extern text_stream *TL_IS_3463;
extern text_stream *TL_IS_3464;
extern text_stream *TL_IS_3465;
extern text_stream *TL_IS_3466;
extern text_stream *TL_IS_3467;
extern text_stream *TL_IS_3468;
extern text_stream *TL_IS_3469;
extern text_stream *TL_IS_3470;
extern text_stream *TL_IS_3471;
extern text_stream *TL_IS_3472;
extern text_stream *TL_IS_3473;
extern text_stream *TL_IS_3474;
extern text_stream *TL_IS_3475;
extern text_stream *TL_IS_3476;
extern text_stream *TL_IS_3477;
extern text_stream *TL_IS_3478;
extern text_stream *TL_IS_3479;
extern text_stream *TL_IS_3480;
extern text_stream *TL_IS_3481;
extern text_stream *TL_IS_3482;
extern text_stream *TL_IS_3483;
extern text_stream *TL_IS_3484;
extern text_stream *TL_IS_3485;
extern text_stream *TL_IS_3486;
extern text_stream *TL_IS_3487;
extern text_stream *TL_IS_3488;
extern text_stream *TL_IS_3489;
extern text_stream *TL_IS_3490;
extern text_stream *TL_IS_3491;
extern text_stream *TL_IS_3492;
extern text_stream *TL_IS_3493;
extern text_stream *TL_IS_3494;
extern text_stream *TL_IS_3495;
extern text_stream *TL_IS_3496;
extern text_stream *TL_IS_3497;
extern text_stream *TL_IS_3498;
extern text_stream *TL_IS_3499;
extern text_stream *TL_IS_3500;
extern text_stream *TL_IS_3501;
extern text_stream *TL_IS_3502;
extern text_stream *TL_IS_3503;
extern text_stream *TL_IS_3504;
extern text_stream *TL_IS_3505;
extern text_stream *TL_IS_3506;
extern text_stream *TL_IS_3507;
extern text_stream *TL_IS_3508;
extern text_stream *TL_IS_3509;
extern text_stream *TL_IS_3510;
extern text_stream *TL_IS_3511;
extern text_stream *TL_IS_3512;
extern text_stream *TL_IS_3513;
extern text_stream *TL_IS_3514;
extern text_stream *TL_IS_3515;
extern text_stream *TL_IS_3516;
extern text_stream *TL_IS_3517;
extern text_stream *TL_IS_3518;
extern text_stream *TL_IS_3519;
extern text_stream *TL_IS_3520;
extern text_stream *TL_IS_3521;
extern text_stream *TL_IS_3522;
extern text_stream *TL_IS_3523;
extern text_stream *TL_IS_3524;
extern text_stream *TL_IS_3525;
extern text_stream *TL_IS_3526;
extern text_stream *TL_IS_3527;
extern text_stream *TL_IS_3528;
extern text_stream *TL_IS_3529;
extern text_stream *TL_IS_3530;
extern text_stream *TL_IS_3531;
extern text_stream *TL_IS_3532;
extern text_stream *TL_IS_3533;
extern text_stream *TL_IS_3534;
extern text_stream *TL_IS_3535;
extern text_stream *TL_IS_3536;
extern text_stream *TL_IS_3537;
extern text_stream *TL_IS_3538;
extern text_stream *TL_IS_3539;
extern text_stream *TL_IS_3540;
extern text_stream *TL_IS_3541;
extern text_stream *TL_IS_3542;
extern text_stream *TL_IS_3543;
extern text_stream *TL_IS_3544;
extern text_stream *TL_IS_3545;
extern text_stream *TL_IS_3546;
extern text_stream *TL_IS_3547;
extern text_stream *TL_IS_3548;
extern text_stream *TL_IS_3549;
extern text_stream *TL_IS_3550;
extern text_stream *TL_IS_3551;
extern text_stream *TL_IS_3552;
extern text_stream *TL_IS_3553;
extern text_stream *TL_IS_3554;
extern text_stream *TL_IS_3555;
extern text_stream *TL_IS_3556;
extern text_stream *TL_IS_3557;
extern text_stream *TL_IS_3558;
extern text_stream *TL_IS_3559;
extern text_stream *TL_IS_3560;
extern text_stream *TL_IS_3561;
extern text_stream *TL_IS_3562;
extern text_stream *TL_IS_3563;
extern text_stream *TL_IS_3564;
extern text_stream *TL_IS_3565;
extern text_stream *TL_IS_3566;
extern text_stream *TL_IS_3567;
extern text_stream *TL_IS_3568;
extern text_stream *TL_IS_3569;
extern text_stream *TL_IS_3570;
extern text_stream *TL_IS_3571;
extern text_stream *TL_IS_3572;
extern text_stream *TL_IS_3573;
extern text_stream *TL_IS_3574;
extern text_stream *TL_IS_3575;
extern text_stream *TL_IS_3576;
extern text_stream *TL_IS_3577;
extern text_stream *TL_IS_3578;
extern text_stream *TL_IS_3579;
extern text_stream *TL_IS_3580;
extern text_stream *TL_IS_3581;
extern text_stream *TL_IS_3582;
extern text_stream *TL_IS_3583;
extern text_stream *TL_IS_3584;
extern text_stream *TL_IS_3585;
extern text_stream *TL_IS_3586;
extern text_stream *TL_IS_3587;
extern text_stream *TL_IS_3588;
extern text_stream *TL_IS_3589;
extern text_stream *TL_IS_3590;
extern text_stream *TL_IS_3591;
extern text_stream *TL_IS_3592;
extern text_stream *TL_IS_3593;
extern text_stream *TL_IS_3594;
extern text_stream *TL_IS_3595;
extern text_stream *TL_IS_3596;
extern text_stream *TL_IS_3597;
extern text_stream *TL_IS_3598;
extern text_stream *TL_IS_3599;
extern text_stream *TL_IS_3600;
extern text_stream *TL_IS_3601;
extern text_stream *TL_IS_3602;
extern text_stream *TL_IS_3603;
extern text_stream *TL_IS_3604;
extern text_stream *TL_IS_3605;
extern text_stream *TL_IS_3606;
extern text_stream *TL_IS_3607;
extern text_stream *TL_IS_3608;
extern text_stream *TL_IS_3609;
extern text_stream *TL_IS_3610;
extern text_stream *TL_IS_3611;
extern text_stream *TL_IS_3612;
extern text_stream *TL_IS_3613;
extern text_stream *TL_IS_3614;
extern text_stream *TL_IS_3615;
extern text_stream *TL_IS_3616;
extern text_stream *TL_IS_3617;
extern text_stream *TL_IS_3618;
extern text_stream *TL_IS_3619;
extern text_stream *TL_IS_3620;
extern text_stream *TL_IS_3621;
extern text_stream *TL_IS_3622;
extern text_stream *TL_IS_3623;
extern text_stream *TL_IS_3624;
extern text_stream *TL_IS_3625;
extern text_stream *TL_IS_3626;
extern text_stream *TL_IS_3627;
extern text_stream *TL_IS_3628;
extern text_stream *TL_IS_3629;
extern text_stream *TL_IS_3630;
extern text_stream *TL_IS_3631;
extern text_stream *TL_IS_3632;
extern text_stream *TL_IS_3633;
extern text_stream *TL_IS_3634;
extern text_stream *TL_IS_3635;
extern text_stream *TL_IS_3636;
extern text_stream *TL_IS_3637;
extern text_stream *TL_IS_3638;
extern text_stream *TL_IS_3639;
extern text_stream *TL_IS_3640;
extern text_stream *TL_IS_3641;
extern text_stream *TL_IS_3642;
extern text_stream *TL_IS_3643;
extern text_stream *TL_IS_3644;
extern text_stream *TL_IS_3645;
extern text_stream *TL_IS_3646;
extern text_stream *TL_IS_3647;
extern text_stream *TL_IS_3648;
extern text_stream *TL_IS_3649;
extern text_stream *TL_IS_3650;
extern text_stream *TL_IS_3651;
extern text_stream *TL_IS_3652;
extern text_stream *TL_IS_3653;
extern text_stream *TL_IS_3654;
extern text_stream *TL_IS_3655;
extern text_stream *TL_IS_3656;
extern text_stream *TL_IS_3657;
extern text_stream *TL_IS_3658;
extern text_stream *TL_IS_3659;
extern text_stream *TL_IS_3660;
extern text_stream *TL_IS_3661;
extern text_stream *TL_IS_3662;
extern text_stream *TL_IS_3663;
extern text_stream *TL_IS_3664;
extern text_stream *TL_IS_3665;
extern text_stream *TL_IS_3666;
extern text_stream *TL_IS_3667;
extern text_stream *TL_IS_3668;
extern text_stream *TL_IS_3669;
extern text_stream *TL_IS_3670;
extern text_stream *TL_IS_3671;
extern text_stream *TL_IS_3672;
extern text_stream *TL_IS_3673;
extern text_stream *TL_IS_3674;
extern text_stream *TL_IS_3675;
extern text_stream *TL_IS_3676;
extern text_stream *TL_IS_3677;
extern text_stream *TL_IS_3678;
extern text_stream *TL_IS_3679;
extern text_stream *TL_IS_3680;
extern text_stream *TL_IS_3681;
extern text_stream *TL_IS_3682;
extern text_stream *TL_IS_3683;
extern text_stream *TL_IS_3684;
extern text_stream *TL_IS_3685;
extern text_stream *TL_IS_3686;
extern text_stream *TL_IS_3687;
extern text_stream *TL_IS_3688;
extern text_stream *TL_IS_3689;
extern text_stream *TL_IS_3690;
extern text_stream *TL_IS_3691;
extern text_stream *TL_IS_3692;
extern text_stream *TL_IS_3693;
extern text_stream *TL_IS_3694;
extern text_stream *TL_IS_3695;
extern text_stream *TL_IS_3696;
extern text_stream *TL_IS_3697;
extern text_stream *TL_IS_3698;
extern text_stream *TL_IS_3699;
extern text_stream *TL_IS_3700;
extern text_stream *TL_IS_3701;
extern text_stream *TL_IS_3702;
extern text_stream *TL_IS_3703;
extern text_stream *TL_IS_3704;
extern text_stream *TL_IS_3705;
extern text_stream *TL_IS_3706;
extern text_stream *TL_IS_3707;
extern text_stream *TL_IS_3708;
extern text_stream *TL_IS_3709;
extern text_stream *TL_IS_3710;
extern text_stream *TL_IS_3711;
extern text_stream *TL_IS_3712;
extern text_stream *TL_IS_3713;
extern text_stream *TL_IS_3714;
extern text_stream *TL_IS_3715;
extern text_stream *TL_IS_3716;
extern text_stream *TL_IS_3717;
extern text_stream *TL_IS_3718;
extern text_stream *TL_IS_3719;
extern text_stream *TL_IS_3720;
extern text_stream *TL_IS_3721;
extern text_stream *TL_IS_3722;
extern text_stream *TL_IS_3723;
extern text_stream *TL_IS_3724;
extern text_stream *TL_IS_3725;
extern text_stream *TL_IS_3726;
extern text_stream *TL_IS_3727;
extern text_stream *TL_IS_3728;
extern text_stream *TL_IS_3729;
extern text_stream *TL_IS_3730;
extern text_stream *TL_IS_3731;
extern text_stream *TL_IS_3732;
extern text_stream *TL_IS_3733;
extern text_stream *TL_IS_3734;
extern text_stream *TL_IS_3735;
extern text_stream *TL_IS_3736;
extern text_stream *TL_IS_3737;
extern text_stream *TL_IS_3738;
extern text_stream *TL_IS_3739;
extern text_stream *TL_IS_3740;
extern text_stream *TL_IS_3741;
extern text_stream *TL_IS_3742;
extern text_stream *TL_IS_3743;
extern text_stream *TL_IS_3744;
extern text_stream *TL_IS_3745;
extern text_stream *TL_IS_3746;
extern text_stream *TL_IS_3747;
extern text_stream *TL_IS_3748;
extern text_stream *TL_IS_3749;
extern text_stream *TL_IS_3750;
extern text_stream *TL_IS_3751;
extern text_stream *TL_IS_3752;
extern text_stream *TL_IS_3753;
extern text_stream *TL_IS_3754;
extern text_stream *TL_IS_3755;
extern text_stream *TL_IS_3756;
extern text_stream *TL_IS_3757;
extern text_stream *TL_IS_3758;
extern text_stream *TL_IS_3759;
extern text_stream *TL_IS_3760;
extern text_stream *TL_IS_3761;
extern text_stream *TL_IS_3762;
extern text_stream *TL_IS_3763;
extern text_stream *TL_IS_3764;
extern text_stream *TL_IS_3765;
extern text_stream *TL_IS_3766;
extern text_stream *TL_IS_3767;
extern text_stream *TL_IS_3768;
extern text_stream *TL_IS_3769;
extern text_stream *TL_IS_3770;
extern text_stream *TL_IS_3771;
extern text_stream *TL_IS_3772;
extern text_stream *TL_IS_3773;
extern text_stream *TL_IS_3774;
extern text_stream *TL_IS_3775;
extern text_stream *TL_IS_3776;
extern text_stream *TL_IS_3777;
extern text_stream *TL_IS_3778;
extern text_stream *TL_IS_3779;
extern text_stream *TL_IS_3780;
extern text_stream *TL_IS_3781;
extern text_stream *TL_IS_3782;
extern text_stream *TL_IS_3783;
extern text_stream *TL_IS_3784;
extern text_stream *TL_IS_3785;
extern text_stream *TL_IS_3786;
extern text_stream *TL_IS_3787;
extern text_stream *TL_IS_3788;
extern text_stream *TL_IS_3789;
extern text_stream *TL_IS_3790;
extern text_stream *TL_IS_3791;
extern text_stream *TL_IS_3792;
extern text_stream *TL_IS_3793;
extern text_stream *TL_IS_3794;
extern text_stream *TL_IS_3795;
extern text_stream *TL_IS_3796;
extern text_stream *TL_IS_3797;
extern text_stream *TL_IS_3798;
extern text_stream *TL_IS_3799;
extern text_stream *TL_IS_3800;
extern text_stream *TL_IS_3801;
extern text_stream *TL_IS_3802;
extern text_stream *TL_IS_3803;
extern text_stream *TL_IS_3804;
extern text_stream *TL_IS_3805;
extern text_stream *TL_IS_3806;
extern text_stream *TL_IS_3807;
extern text_stream *TL_IS_3808;
extern text_stream *TL_IS_3809;
extern text_stream *TL_IS_3810;
extern text_stream *TL_IS_3811;
extern text_stream *TL_IS_3812;
extern text_stream *TL_IS_3813;
extern text_stream *TL_IS_3814;
extern text_stream *TL_IS_3815;
extern text_stream *TL_IS_3816;
extern text_stream *TL_IS_3817;
extern text_stream *TL_IS_3818;
extern text_stream *TL_IS_3819;
extern text_stream *TL_IS_3820;
extern text_stream *TL_IS_3821;
extern text_stream *TL_IS_3822;
extern text_stream *TL_IS_3823;
extern text_stream *TL_IS_3824;
extern text_stream *TL_IS_3825;
extern text_stream *TL_IS_3826;
extern text_stream *TL_IS_3827;
extern text_stream *TL_IS_3828;
extern text_stream *TL_IS_3829;
extern text_stream *TL_IS_3830;
extern text_stream *TL_IS_3831;
extern text_stream *TL_IS_3832;
extern text_stream *TL_IS_3833;
extern text_stream *TL_IS_3834;
extern text_stream *TL_IS_3835;
extern text_stream *TL_IS_3836;
extern text_stream *TL_IS_3837;
extern text_stream *TL_IS_3838;
extern text_stream *TL_IS_3839;
extern text_stream *TL_IS_3840;
extern text_stream *TL_IS_3841;
extern text_stream *TL_IS_3842;
extern text_stream *TL_IS_3843;
extern text_stream *TL_IS_3844;
extern text_stream *TL_IS_3845;
extern text_stream *TL_IS_3846;
extern text_stream *TL_IS_3847;
extern text_stream *TL_IS_3848;
extern text_stream *TL_IS_3849;
extern text_stream *TL_IS_3850;
extern text_stream *TL_IS_3851;
extern text_stream *TL_IS_3852;
extern text_stream *TL_IS_3853;
extern text_stream *TL_IS_3854;
extern text_stream *TL_IS_3855;
extern text_stream *TL_IS_3856;
extern text_stream *TL_IS_3857;
extern text_stream *TL_IS_3858;
extern text_stream *TL_IS_3859;
extern text_stream *TL_IS_3860;
extern text_stream *TL_IS_3861;
extern text_stream *TL_IS_3862;
extern text_stream *TL_IS_3863;
extern text_stream *TL_IS_3864;
extern text_stream *TL_IS_3865;
extern text_stream *TL_IS_3866;
extern text_stream *TL_IS_3867;
extern text_stream *TL_IS_3868;
extern text_stream *TL_IS_3869;
extern text_stream *TL_IS_3870;
extern text_stream *TL_IS_3871;
extern text_stream *TL_IS_3872;
extern text_stream *TL_IS_3873;
extern text_stream *TL_IS_3874;
extern text_stream *TL_IS_3875;
extern text_stream *TL_IS_3876;
extern text_stream *TL_IS_3877;
extern text_stream *TL_IS_3878;
extern text_stream *TL_IS_3879;
extern text_stream *TL_IS_3880;
extern text_stream *TL_IS_3881;
extern text_stream *TL_IS_3882;
extern text_stream *TL_IS_3883;
extern text_stream *TL_IS_3884;
extern text_stream *TL_IS_3885;
extern text_stream *TL_IS_3886;
extern text_stream *TL_IS_3887;
extern text_stream *TL_IS_3888;
extern text_stream *TL_IS_3889;
extern text_stream *TL_IS_3890;
extern text_stream *TL_IS_3891;
extern text_stream *TL_IS_3892;
extern text_stream *TL_IS_3893;
extern text_stream *TL_IS_3894;
extern text_stream *TL_IS_3895;
extern text_stream *TL_IS_3896;
extern text_stream *TL_IS_3897;
extern text_stream *TL_IS_3898;
extern text_stream *TL_IS_3899;
extern text_stream *TL_IS_3900;
extern text_stream *TL_IS_3901;
extern text_stream *TL_IS_3902;
extern text_stream *TL_IS_3903;
extern text_stream *TL_IS_3904;
extern text_stream *TL_IS_3905;
extern text_stream *TL_IS_3906;
extern text_stream *TL_IS_3907;
extern text_stream *TL_IS_3908;
extern text_stream *TL_IS_3909;
extern text_stream *TL_IS_3910;
extern text_stream *TL_IS_3911;
extern text_stream *TL_IS_3912;
extern text_stream *TL_IS_3913;
extern text_stream *TL_IS_3914;
extern text_stream *TL_IS_3915;
extern text_stream *TL_IS_3916;
extern text_stream *TL_IS_3917;
extern text_stream *TL_IS_3918;
extern text_stream *TL_IS_3919;
extern text_stream *TL_IS_3920;
extern text_stream *TL_IS_3921;
extern text_stream *TL_IS_3922;
extern text_stream *TL_IS_3923;
extern text_stream *TL_IS_3924;
extern text_stream *TL_IS_3925;
extern text_stream *TL_IS_3926;
extern text_stream *TL_IS_3927;
extern text_stream *TL_IS_3928;
extern text_stream *TL_IS_3929;
extern text_stream *TL_IS_3930;
extern text_stream *TL_IS_3931;
extern text_stream *TL_IS_3932;
extern text_stream *TL_IS_3933;
extern text_stream *TL_IS_3934;
extern text_stream *TL_IS_3935;
extern text_stream *TL_IS_3936;
extern text_stream *TL_IS_3937;
extern text_stream *TL_IS_3938;
extern text_stream *TL_IS_3939;
extern text_stream *TL_IS_3940;
extern text_stream *TL_IS_3941;
extern text_stream *TL_IS_3942;
extern text_stream *TL_IS_3943;
extern text_stream *TL_IS_3944;
extern text_stream *TL_IS_3945;
extern text_stream *TL_IS_3946;
extern text_stream *TL_IS_3947;
extern text_stream *TL_IS_3948;
extern text_stream *TL_IS_3949;
extern text_stream *TL_IS_3950;
extern text_stream *TL_IS_3951;
extern text_stream *TL_IS_3952;
extern text_stream *TL_IS_3953;
extern text_stream *TL_IS_3954;
extern text_stream *TL_IS_3955;
extern text_stream *TL_IS_3956;
extern text_stream *TL_IS_3957;
extern text_stream *TL_IS_3958;
extern text_stream *TL_IS_3959;
extern text_stream *TL_IS_3960;
extern text_stream *TL_IS_3961;
extern text_stream *TL_IS_3962;
extern text_stream *TL_IS_3963;
extern text_stream *TL_IS_3964;
extern text_stream *TL_IS_3965;
extern text_stream *TL_IS_3966;
extern text_stream *TL_IS_3967;
extern text_stream *TL_IS_3968;
extern text_stream *TL_IS_3969;
extern text_stream *TL_IS_3970;
extern text_stream *TL_IS_3971;
extern text_stream *TL_IS_3972;
extern text_stream *TL_IS_3973;
extern text_stream *TL_IS_3974;
extern text_stream *TL_IS_3975;
extern text_stream *TL_IS_3976;
extern text_stream *TL_IS_3977;
extern text_stream *TL_IS_3978;
extern text_stream *TL_IS_3979;
extern text_stream *TL_IS_3980;
extern text_stream *TL_IS_3981;
extern text_stream *TL_IS_3982;
extern text_stream *TL_IS_3983;
extern text_stream *TL_IS_3984;
extern text_stream *TL_IS_3985;
extern text_stream *TL_IS_3986;
extern text_stream *TL_IS_3987;
extern text_stream *TL_IS_3988;
extern text_stream *TL_IS_3989;
extern text_stream *TL_IS_3990;
extern text_stream *TL_IS_3991;
extern text_stream *TL_IS_3992;
extern text_stream *TL_IS_3993;
extern text_stream *TL_IS_3994;
extern text_stream *TL_IS_3995;
extern text_stream *TL_IS_3996;
extern text_stream *TL_IS_3997;
extern text_stream *TL_IS_3998;
extern text_stream *TL_IS_3999;
extern text_stream *TL_IS_4000;
extern text_stream *TL_IS_4001;
extern text_stream *TL_IS_4002;
extern text_stream *TL_IS_4003;
extern text_stream *TL_IS_4004;
extern text_stream *TL_IS_4005;
extern text_stream *TL_IS_4006;
extern text_stream *TL_IS_4007;
extern text_stream *TL_IS_4008;
extern text_stream *TL_IS_4009;
extern text_stream *TL_IS_4010;
extern text_stream *TL_IS_4011;
extern text_stream *TL_IS_4012;
extern text_stream *TL_IS_4013;
extern text_stream *TL_IS_4014;
extern text_stream *TL_IS_4015;
extern text_stream *TL_IS_4016;
extern text_stream *TL_IS_4017;
extern text_stream *TL_IS_4018;
extern text_stream *TL_IS_4019;
extern text_stream *TL_IS_4020;
extern text_stream *TL_IS_4021;
extern text_stream *TL_IS_4022;
extern text_stream *TL_IS_4023;
extern text_stream *TL_IS_4024;
extern text_stream *TL_IS_4025;
extern text_stream *TL_IS_4026;
extern text_stream *TL_IS_4027;
extern text_stream *TL_IS_4028;
extern text_stream *TL_IS_4029;
extern text_stream *TL_IS_4030;
extern text_stream *TL_IS_4031;
extern text_stream *TL_IS_4032;
extern text_stream *TL_IS_4033;
extern text_stream *TL_IS_4034;
extern text_stream *TL_IS_4035;
extern text_stream *TL_IS_4036;
extern text_stream *TL_IS_4037;
extern text_stream *TL_IS_4038;
extern text_stream *TL_IS_4039;
extern text_stream *TL_IS_4040;
extern text_stream *TL_IS_4041;
extern text_stream *TL_IS_4042;
extern text_stream *TL_IS_4043;
extern text_stream *TL_IS_4044;
extern text_stream *TL_IS_4045;
extern text_stream *TL_IS_4046;
extern text_stream *TL_IS_4047;
extern text_stream *TL_IS_4048;
extern text_stream *TL_IS_4049;
extern text_stream *TL_IS_4050;
extern text_stream *TL_IS_4051;
extern text_stream *TL_IS_4052;
extern text_stream *TL_IS_4053;
extern text_stream *TL_IS_4054;
extern text_stream *TL_IS_4055;
extern text_stream *TL_IS_4056;
extern text_stream *TL_IS_4057;
extern text_stream *TL_IS_4058;
extern text_stream *TL_IS_4059;
extern text_stream *TL_IS_4060;
extern text_stream *TL_IS_4061;
extern text_stream *TL_IS_4062;
extern text_stream *TL_IS_4063;
extern text_stream *TL_IS_4064;
extern text_stream *TL_IS_4065;
extern text_stream *TL_IS_4066;
extern text_stream *TL_IS_4067;
extern text_stream *TL_IS_4068;
extern text_stream *TL_IS_4069;
extern text_stream *TL_IS_4070;
extern text_stream *TL_IS_4071;
extern text_stream *TL_IS_4072;
extern text_stream *TL_IS_4073;
extern text_stream *TL_IS_4074;
extern text_stream *TL_IS_4075;
extern text_stream *TL_IS_4076;
extern text_stream *TL_IS_4077;
extern text_stream *TL_IS_4078;
extern text_stream *TL_IS_4079;
extern text_stream *TL_IS_4080;
extern text_stream *TL_IS_4081;
extern text_stream *TL_IS_4082;
extern text_stream *TL_IS_4083;
extern text_stream *TL_IS_4084;
extern text_stream *TL_IS_4085;
extern text_stream *TL_IS_4086;
extern text_stream *TL_IS_4087;
extern text_stream *TL_IS_4088;
extern text_stream *TL_IS_4089;
extern text_stream *TL_IS_4090;
extern text_stream *TL_IS_4091;
extern text_stream *TL_IS_4092;
extern text_stream *TL_IS_4093;
extern text_stream *TL_IS_4094;
extern text_stream *TL_IS_4095;
extern text_stream *TL_IS_4096;
extern text_stream *TL_IS_4097;
extern text_stream *TL_IS_4098;
extern text_stream *TL_IS_4099;
extern text_stream *TL_IS_4100;
extern text_stream *TL_IS_4101;
extern text_stream *TL_IS_4102;
extern text_stream *TL_IS_4103;
extern text_stream *TL_IS_4104;
extern text_stream *TL_IS_4105;
extern text_stream *TL_IS_4106;
extern text_stream *TL_IS_4107;
extern text_stream *TL_IS_4108;
extern text_stream *TL_IS_4109;
extern text_stream *TL_IS_4110;
extern text_stream *TL_IS_4111;
extern text_stream *TL_IS_4112;
extern text_stream *TL_IS_4113;
extern text_stream *TL_IS_4114;
extern text_stream *TL_IS_4115;
extern text_stream *TL_IS_4116;
extern text_stream *TL_IS_4117;
extern text_stream *TL_IS_4118;
extern text_stream *TL_IS_4119;
extern text_stream *TL_IS_4120;
extern text_stream *TL_IS_4121;
extern text_stream *TL_IS_4122;
extern text_stream *TL_IS_4123;
extern text_stream *TL_IS_4124;
extern text_stream *TL_IS_4125;
extern text_stream *TL_IS_4126;
extern text_stream *TL_IS_4127;
extern text_stream *TL_IS_4128;
extern text_stream *TL_IS_4129;
extern text_stream *TL_IS_4130;
extern text_stream *TL_IS_4131;
extern text_stream *TL_IS_4132;
extern text_stream *TL_IS_4133;
extern text_stream *TL_IS_4134;
extern text_stream *TL_IS_4135;
extern text_stream *TL_IS_4136;
extern text_stream *TL_IS_4137;
#line 4177 "inblorb/Chapter 3/Base64.w"
void Inweb_InC_register_I_literals(void);
extern text_stream *DL;
#line 50 "inweb/foundation-module/Chapter 1/Foundation Module.w"

#line 57 "inweb/foundation-module/Chapter 2/Streams.w"
#define WRITE(args...) Writers__printf(OUT, args)

#define PRINT(args...) Writers__printf(STDOUT, args)

#define WRITE_TO(stream, args...) Writers__printf(stream, args)

#define LOG(args...) Writers__printf(DL, args)

#define LOGIF(aspect, args...) { \
	if (Log__aspect_switched_on(aspect##_DA)) Writers__printf(DL, args); \
}



#line 104 "inweb/foundation-module/Chapter 1/Foundation Module.w"

#line 181 "inweb/foundation-module/Chapter 1/Foundation Module.w"

#ifdef PLATFORM_POSIX
#line 85 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 94 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
#ifndef LOCALE_IS_ISO
#ifndef LOCALE_IS_UTF8
#define LOCALE_IS_UTF8 1
#endif
#endif

#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 106 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_LINUX
#ifdef PLATFORM_POSIX
#line 121 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_LINUX */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_UNIX
#ifdef PLATFORM_POSIX
#line 170 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_UNIX */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_ANDROID
#ifdef PLATFORM_POSIX
#line 177 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_ANDROID */
#endif /* PLATFORM_POSIX */
#ifndef PLATFORM_MACOS
#ifdef PLATFORM_POSIX
#line 190 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_MACOS */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_MACOS
#ifdef PLATFORM_POSIX
#line 212 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"
#include <spawn.h>
#include <sys/wait.h>

extern char **environ;

#line 230 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_MACOS */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 241 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#line 246 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#line 265 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#line 270 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 279 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#line 285 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 295 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 307 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 319 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#line 325 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#line 331 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 348 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#line 361 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 368 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_MACOS
#ifdef PLATFORM_POSIX
#line 390 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_MACOS */
#endif /* PLATFORM_POSIX */
#ifndef PLATFORM_MACOS
#ifdef PLATFORM_POSIX
#line 396 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_MACOS */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 409 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_POSIX
#line 423 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#line 427 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#line 432 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#line 438 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_LINUX
#ifdef PLATFORM_POSIX
#line 459 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_LINUX */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_MACOS
#ifdef PLATFORM_POSIX
#line 475 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_MACOS */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_ANDROID
#ifdef PLATFORM_POSIX
#line 483 "inweb/foundation-module/Chapter 1/POSIX Platforms.w"

#endif /* PLATFORM_ANDROID */
#endif /* PLATFORM_POSIX */
#ifdef PLATFORM_WINDOWS
#line 42 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 93 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 177 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#line 182 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#line 199 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#line 204 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 213 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#line 219 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 226 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 233 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 246 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#line 346 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 354 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 360 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 369 "inweb/foundation-module/Chapter 1/Windows Platform.w"
#define WIN32CONS_RESET_MODE 1
#define WIN32CONS_RESET_OUTCP 2

extern int Win32_ResetConsole;
extern DWORD Win32_ConsoleMode;
extern UINT Win32_ConsoleOutCP;
#line 375 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#line 384 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#line 409 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
DWORD WINAPI Platform__Win32_Thread_Func(LPVOID param);
#line 430 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#line 445 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#line 449 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#line 453 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#line 457 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 476 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#endif /* PLATFORM_WINDOWS */
#ifdef PLATFORM_WINDOWS
#line 488 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#line 494 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#line 500 "inweb/foundation-module/Chapter 1/Windows Platform.w"

#endif /* PLATFORM_WINDOWS */
extern text_stream debug_log_file_struct;
extern text_stream *debug_log_file;
#line 12 "inweb/foundation-module/Chapter 2/Debugging Log.w"









extern int das_created;
extern debugging_aspect the_debugging_aspects[NO_DEFINED_DA_VALUES];
#line 64 "inweb/foundation-module/Chapter 2/Debugging Log.w"

#line 75 "inweb/foundation-module/Chapter 2/Debugging Log.w"

extern filename *debug_log_filename;
#line 111 "inweb/foundation-module/Chapter 2/Debugging Log.w"

#line 115 "inweb/foundation-module/Chapter 2/Debugging Log.w"

#line 119 "inweb/foundation-module/Chapter 2/Debugging Log.w"

#line 131 "inweb/foundation-module/Chapter 2/Debugging Log.w"

#line 140 "inweb/foundation-module/Chapter 2/Debugging Log.w"

#line 147 "inweb/foundation-module/Chapter 2/Debugging Log.w"

extern char debug_log_phase[32];
extern int debug_log_subheading;
#line 164 "inweb/foundation-module/Chapter 2/Debugging Log.w"

#line 170 "inweb/foundation-module/Chapter 2/Debugging Log.w"

#line 185 "inweb/foundation-module/Chapter 2/Debugging Log.w"

#line 189 "inweb/foundation-module/Chapter 2/Debugging Log.w"

#line 201 "inweb/foundation-module/Chapter 2/Debugging Log.w"

#line 236 "inweb/foundation-module/Chapter 2/Debugging Log.w"

#line 255 "inweb/foundation-module/Chapter 2/Debugging Log.w"

#line 274 "inweb/foundation-module/Chapter 2/Debugging Log.w"

#line 282 "inweb/foundation-module/Chapter 2/Debugging Log.w"














extern allocation_status_structure alloc_status[NO_DEFINED_CLASS_VALUES];
#line 80 "inweb/foundation-module/Chapter 2/Memory.w"

#line 93 "inweb/foundation-module/Chapter 2/Memory.w"

extern int no_blocks_allocated;
extern int total_objects_allocated;
#line 132 "inweb/foundation-module/Chapter 2/Memory.w"







extern memblock_header *first_memblock_header;
extern memblock_header *current_memblock_header;
#line 148 "inweb/foundation-module/Chapter 2/Memory.w"

extern int used_in_current_memblock;
#line 150 "inweb/foundation-module/Chapter 2/Memory.w"

#line 154 "inweb/foundation-module/Chapter 2/Memory.w"

#line 171 "inweb/foundation-module/Chapter 2/Memory.w"

#line 209 "inweb/foundation-module/Chapter 2/Memory.w"








extern memory_frame *first_memory_frame;
extern memory_frame *last_memory_frame;
#line 234 "inweb/foundation-module/Chapter 2/Memory.w"

extern int calls_to_cmi;
#line 254 "inweb/foundation-module/Chapter 2/Memory.w"

#line 265 "inweb/foundation-module/Chapter 2/Memory.w"

#line 298 "inweb/foundation-module/Chapter 2/Memory.w"

#line 478 "inweb/foundation-module/Chapter 2/Memory.w"

extern char *memory_needs[NO_DEFINED_MREASON_VALUES];
#line 483 "inweb/foundation-module/Chapter 2/Memory.w"

#line 488 "inweb/foundation-module/Chapter 2/Memory.w"

#line 493 "inweb/foundation-module/Chapter 2/Memory.w"

extern int max_memory_at_once_for_each_need[NO_DEFINED_MREASON_VALUES], memory_claimed_for_each_need[NO_DEFINED_MREASON_VALUES], number_of_claims_for_each_need[NO_DEFINED_MREASON_VALUES];
extern int total_claimed_simply;
#line 506 "inweb/foundation-module/Chapter 2/Memory.w"

#line 520 "inweb/foundation-module/Chapter 2/Memory.w"

#line 533 "inweb/foundation-module/Chapter 2/Memory.w"

#line 583 "inweb/foundation-module/Chapter 2/Memory.w"

#line 587 "inweb/foundation-module/Chapter 2/Memory.w"

#line 606 "inweb/foundation-module/Chapter 2/Memory.w"

#line 692 "inweb/foundation-module/Chapter 2/Memory.w"

#line 699 "inweb/foundation-module/Chapter 2/Memory.w"

#line 711 "inweb/foundation-module/Chapter 2/Memory.w"

#line 721 "inweb/foundation-module/Chapter 2/Memory.w"





#line 748 "inweb/foundation-module/Chapter 2/Memory.w"

#line 759 "inweb/foundation-module/Chapter 2/Memory.w"

QUIDDITY_DECLARE_REFERENCE_ROUTINES(char)
#line 810 "inweb/foundation-module/Chapter 2/Memory.w"

QUIDDITY_DECLARE_CLASS(debugging_aspect)
QUIDDITY_DECLARE_CLASS_ALLOCATED_IN_ARRAYS(text_stream)
QUIDDITY_DECLARE_CLASS(method_set)
QUIDDITY_DECLARE_CLASS(method)
QUIDDITY_DECLARE_CLASS(linked_list)
QUIDDITY_DECLARE_CLASS_ALLOCATED_IN_ARRAYS(linked_list_item)
QUIDDITY_DECLARE_CLASS(dictionary)
QUIDDITY_DECLARE_CLASS_ALLOCATED_IN_ARRAYS(dict_entry)
QUIDDITY_DECLARE_CLASS(heterogeneous_tree)
QUIDDITY_DECLARE_CLASS(tree_node)
QUIDDITY_DECLARE_CLASS(tree_type)
QUIDDITY_DECLARE_CLASS(tree_node_type)
QUIDDITY_DECLARE_CLASS(command_line_subcommand)
QUIDDITY_DECLARE_CLASS(command_line_switch)
QUIDDITY_DECLARE_CLASS(pathname)
QUIDDITY_DECLARE_CLASS(filename)
QUIDDITY_DECLARE_CLASS(scan_directory)
QUIDDITY_DECLARE_CLASS(stopwatch_timer)
QUIDDITY_DECLARE_CLASS(string_storage_area)
QUIDDITY_DECLARE_CLASS(textual_table)
QUIDDITY_DECLARE_CLASS(textual_table_row)
QUIDDITY_DECLARE_CLASS(preprocessor_error)
QUIDDITY_DECLARE_CLASS(preprocessor_variable)
QUIDDITY_DECLARE_CLASS(preprocessor_variable_set)
QUIDDITY_DECLARE_CLASS(preprocessor_macro)
QUIDDITY_DECLARE_CLASS(preprocessor_macro_parameter)
QUIDDITY_DECLARE_CLASS_ALLOCATED_IN_ARRAYS(match_trie)
QUIDDITY_DECLARE_CLASS_ALLOCATED_IN_ARRAYS(match_avinue)
QUIDDITY_DECLARE_CLASS(finite_state_machine)
QUIDDITY_DECLARE_CLASS(fsm_state)
QUIDDITY_DECLARE_CLASS(fsm_transition)
QUIDDITY_DECLARE_CLASS(JSON_value)
QUIDDITY_DECLARE_CLASS(JSON_requirement)
QUIDDITY_DECLARE_CLASS(JSON_single_requirement)
QUIDDITY_DECLARE_CLASS(JSON_type)
QUIDDITY_DECLARE_CLASS(JSON_pair_requirement)
QUIDDITY_DECLARE_CLASS(HTML_file_state)
QUIDDITY_DECLARE_CLASS_ALLOCATED_IN_ARRAYS(HTML_tag)
QUIDDITY_DECLARE_CLASS_ALLOCATED_IN_ARRAYS(markdown_item)
QUIDDITY_DECLARE_CLASS(md_links_dictionary)
QUIDDITY_DECLARE_CLASS_ALLOCATED_IN_ARRAYS(md_link_dictionary_entry)
QUIDDITY_DECLARE_CLASS(md_doc_state)
QUIDDITY_DECLARE_CLASS_ALLOCATED_IN_ARRAYS(md_emphasis_delimiter)
QUIDDITY_DECLARE_CLASS(markdown_variation)
QUIDDITY_DECLARE_CLASS(markdown_feature)
QUIDDITY_DECLARE_CLASS(IFM_example)
QUIDDITY_DECLARE_CLASS(ebook)
QUIDDITY_DECLARE_CLASS(ebook_datum)
QUIDDITY_DECLARE_CLASS(ebook_volume)
QUIDDITY_DECLARE_CLASS(ebook_chapter)
QUIDDITY_DECLARE_CLASS(ebook_page)
QUIDDITY_DECLARE_CLASS(ebook_mark)
QUIDDITY_DECLARE_CLASS(ebook_image)
QUIDDITY_DECLARE_CLASS(semantic_version_number_holder)
QUIDDITY_DECLARE_CLASS(semver_range)
QUIDDITY_DECLARE_CLASS(open_source_licence)
QUIDDITY_DECLARE_CLASS(chunk_metadata)
QUIDDITY_DECLARE_CLASS(resource_number)
QUIDDITY_DECLARE_CLASS(rdes_record)
QUIDDITY_DECLARE_CLASS(request)
QUIDDITY_DECLARE_CLASS(resource_map_entry)
QUIDDITY_DECLARE_CLASS(skein_node)
QUIDDITY_DECLARE_CLASS(auxiliary_file)
QUIDDITY_DECLARE_CLASS(placeholder)
QUIDDITY_DECLARE_CLASS(template_path)
QUIDDITY_DECLARE_CLASS(template)
QUIDDITY_DECLARE_CLASS(table)
QUIDDITY_DECLARE_CLASS(heading)
QUIDDITY_DECLARE_CLASS(segment)
#line 19 "inweb/foundation-module/Chapter 2/Locales.w"

#line 26 "inweb/foundation-module/Chapter 2/Locales.w"

extern int locales_unset;
extern int locale_settings[NO_DEFINED_LOCALE_VALUES];
#line 34 "inweb/foundation-module/Chapter 2/Locales.w"

#line 41 "inweb/foundation-module/Chapter 2/Locales.w"

#line 50 "inweb/foundation-module/Chapter 2/Locales.w"

#line 66 "inweb/foundation-module/Chapter 2/Locales.w"

#line 81 "inweb/foundation-module/Chapter 2/Locales.w"

#line 93 "inweb/foundation-module/Chapter 2/Locales.w"

#line 112 "inweb/foundation-module/Chapter 2/Locales.w"

#line 141 "inweb/foundation-module/Chapter 2/Locales.w"












extern int total_file_writes;
#line 261 "inweb/foundation-module/Chapter 2/Streams.w"

#line 285 "inweb/foundation-module/Chapter 2/Streams.w"

#line 295 "inweb/foundation-module/Chapter 2/Streams.w"

#line 300 "inweb/foundation-module/Chapter 2/Streams.w"

extern int I6_escapes_globally_enabled;
#line 306 "inweb/foundation-module/Chapter 2/Streams.w"

#line 312 "inweb/foundation-module/Chapter 2/Streams.w"

#line 316 "inweb/foundation-module/Chapter 2/Streams.w"

#line 320 "inweb/foundation-module/Chapter 2/Streams.w"

#line 325 "inweb/foundation-module/Chapter 2/Streams.w"

#line 329 "inweb/foundation-module/Chapter 2/Streams.w"

#line 333 "inweb/foundation-module/Chapter 2/Streams.w"

#line 337 "inweb/foundation-module/Chapter 2/Streams.w"

#line 357 "inweb/foundation-module/Chapter 2/Streams.w"

extern text_stream STDOUT_struct;
extern int stdout_wrapper_initialised;
#line 378 "inweb/foundation-module/Chapter 2/Streams.w"

extern text_stream STDERR_struct;
extern int stderr_wrapper_initialised;
#line 394 "inweb/foundation-module/Chapter 2/Streams.w"

#line 415 "inweb/foundation-module/Chapter 2/Streams.w"

#line 433 "inweb/foundation-module/Chapter 2/Streams.w"

#line 451 "inweb/foundation-module/Chapter 2/Streams.w"

#line 467 "inweb/foundation-module/Chapter 2/Streams.w"

#line 480 "inweb/foundation-module/Chapter 2/Streams.w"

#line 484 "inweb/foundation-module/Chapter 2/Streams.w"

#line 496 "inweb/foundation-module/Chapter 2/Streams.w"

#line 500 "inweb/foundation-module/Chapter 2/Streams.w"

#line 511 "inweb/foundation-module/Chapter 2/Streams.w"

#line 518 "inweb/foundation-module/Chapter 2/Streams.w"

#line 545 "inweb/foundation-module/Chapter 2/Streams.w"

#line 565 "inweb/foundation-module/Chapter 2/Streams.w"

#line 603 "inweb/foundation-module/Chapter 2/Streams.w"

#line 615 "inweb/foundation-module/Chapter 2/Streams.w"

#line 623 "inweb/foundation-module/Chapter 2/Streams.w"

#line 631 "inweb/foundation-module/Chapter 2/Streams.w"

#line 641 "inweb/foundation-module/Chapter 2/Streams.w"

#line 658 "inweb/foundation-module/Chapter 2/Streams.w"

#line 743 "inweb/foundation-module/Chapter 2/Streams.w"

#line 749 "inweb/foundation-module/Chapter 2/Streams.w"

#line 824 "inweb/foundation-module/Chapter 2/Streams.w"

#line 835 "inweb/foundation-module/Chapter 2/Streams.w"

#line 844 "inweb/foundation-module/Chapter 2/Streams.w"

#line 851 "inweb/foundation-module/Chapter 2/Streams.w"

#line 856 "inweb/foundation-module/Chapter 2/Streams.w"

#line 872 "inweb/foundation-module/Chapter 2/Streams.w"

#line 889 "inweb/foundation-module/Chapter 2/Streams.w"

#line 905 "inweb/foundation-module/Chapter 2/Streams.w"

#line 924 "inweb/foundation-module/Chapter 2/Streams.w"

#line 951 "inweb/foundation-module/Chapter 2/Streams.w"

#line 968 "inweb/foundation-module/Chapter 2/Streams.w"

#line 977 "inweb/foundation-module/Chapter 2/Streams.w"

extern int escapes_registered;
extern int escapes_category[2][128];
extern void *the_escapes[2][128];
#line 40 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"





#line 45 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
#ifdef WORDS_MODULE
	typedef void (*writer_function_W)(text_stream *, char *, wording);
	typedef void (*log_function_W)(text_stream *, wording);
#endif

#line 63 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"

#line 79 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"
#ifdef WORDS_MODULE
#define Writers__register_writer_W(esc, f) Writers__register_writer_p(0, esc, (void *) f, WORDING_ECAT);
#define Writers__register_logger_W(esc, f) Writers__register_writer_p(1, esc, (void *) f, WORDING_ECAT);
#endif

#line 100 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"

#line 161 "inweb/foundation-module/Chapter 2/Writers and Loggers.w"




#line 29 "inweb/foundation-module/Chapter 2/Methods.w"

#line 35 "inweb/foundation-module/Chapter 2/Methods.w"

#line 56 "inweb/foundation-module/Chapter 2/Methods.w"
INT_METHOD_TYPE(UNUSED_METHOD_ID_MTID, text_stream *example, int wont_be_used)






#line 72 "inweb/foundation-module/Chapter 2/Methods.w"

#line 86 "inweb/foundation-module/Chapter 2/Methods.w"

#line 94 "inweb/foundation-module/Chapter 2/Methods.w"








#line 22 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"






#line 34 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"

#line 41 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"

#line 70 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"

#line 83 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"

#line 106 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"

#line 135 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"

#line 168 "inweb/foundation-module/Chapter 2/Linked Lists and Stacks.w"







#line 19 "inweb/foundation-module/Chapter 2/Dictionaries.w"








#line 46 "inweb/foundation-module/Chapter 2/Dictionaries.w"

#line 62 "inweb/foundation-module/Chapter 2/Dictionaries.w"

#line 76 "inweb/foundation-module/Chapter 2/Dictionaries.w"

#line 93 "inweb/foundation-module/Chapter 2/Dictionaries.w"

#line 119 "inweb/foundation-module/Chapter 2/Dictionaries.w"

#line 129 "inweb/foundation-module/Chapter 2/Dictionaries.w"

#line 205 "inweb/foundation-module/Chapter 2/Dictionaries.w"

#line 222 "inweb/foundation-module/Chapter 2/Dictionaries.w"

#line 239 "inweb/foundation-module/Chapter 2/Dictionaries.w"

#line 256 "inweb/foundation-module/Chapter 2/Dictionaries.w"

#line 268 "inweb/foundation-module/Chapter 2/Dictionaries.w"

#line 276 "inweb/foundation-module/Chapter 2/Dictionaries.w"

#line 292 "inweb/foundation-module/Chapter 2/Dictionaries.w"






#line 23 "inweb/foundation-module/Chapter 2/Trees.w"










#line 55 "inweb/foundation-module/Chapter 2/Trees.w"

#line 64 "inweb/foundation-module/Chapter 2/Trees.w"






#line 84 "inweb/foundation-module/Chapter 2/Trees.w"







#line 104 "inweb/foundation-module/Chapter 2/Trees.w"

#line 121 "inweb/foundation-module/Chapter 2/Trees.w"

#line 126 "inweb/foundation-module/Chapter 2/Trees.w"

#line 146 "inweb/foundation-module/Chapter 2/Trees.w"

#line 157 "inweb/foundation-module/Chapter 2/Trees.w"

#line 170 "inweb/foundation-module/Chapter 2/Trees.w"

#line 189 "inweb/foundation-module/Chapter 2/Trees.w"

#line 196 "inweb/foundation-module/Chapter 2/Trees.w"

#line 211 "inweb/foundation-module/Chapter 2/Trees.w"

#line 218 "inweb/foundation-module/Chapter 2/Trees.w"

#line 225 "inweb/foundation-module/Chapter 2/Trees.w"

#line 234 "inweb/foundation-module/Chapter 2/Trees.w"

#line 244 "inweb/foundation-module/Chapter 2/Trees.w"

#line 253 "inweb/foundation-module/Chapter 2/Trees.w"

extern int (*errors_handler)(text_stream *, int);
extern void (*internal_errors_handler)(void *, char *, char *, int);
#line 12 "inweb/foundation-module/Chapter 3/Error Messages.w"

#line 19 "inweb/foundation-module/Chapter 3/Error Messages.w"

extern int problem_count;
#line 25 "inweb/foundation-module/Chapter 3/Error Messages.w"

#line 34 "inweb/foundation-module/Chapter 3/Error Messages.w"

#line 49 "inweb/foundation-module/Chapter 3/Error Messages.w"

#line 58 "inweb/foundation-module/Chapter 3/Error Messages.w"

#line 67 "inweb/foundation-module/Chapter 3/Error Messages.w"

#line 74 "inweb/foundation-module/Chapter 3/Error Messages.w"

#line 81 "inweb/foundation-module/Chapter 3/Error Messages.w"

#line 98 "inweb/foundation-module/Chapter 3/Error Messages.w"

extern int debugger_mode;
#line 110 "inweb/foundation-module/Chapter 3/Error Messages.w"

#line 120 "inweb/foundation-module/Chapter 3/Error Messages.w"

#line 129 "inweb/foundation-module/Chapter 3/Error Messages.w"

#line 136 "inweb/foundation-module/Chapter 3/Error Messages.w"

#line 143 "inweb/foundation-module/Chapter 3/Error Messages.w"

#line 155 "inweb/foundation-module/Chapter 3/Error Messages.w"

#line 164 "inweb/foundation-module/Chapter 3/Error Messages.w"

#line 174 "inweb/foundation-module/Chapter 3/Error Messages.w"

#line 183 "inweb/foundation-module/Chapter 3/Error Messages.w"








#line 35 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

extern command_line_subcommand *current_subcommand , *empty_subcommand;
#line 37 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 47 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 53 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 60 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 66 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 71 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 78 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 85 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 90 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"













extern int current_switch_group;
extern text_stream *switch_group_names[NO_DEFINED_CLSG_VALUES+1];
#line 169 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 203 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 210 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 217 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"










#line 250 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 265 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 274 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 313 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

extern filename *command_line_file;
#line 322 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

extern linked_list *command_line_logs;
#line 335 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 343 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 395 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 400 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 424 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 455 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 530 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"

#line 626 "inweb/foundation-module/Chapter 3/Command Line Arguments.w"







extern pathname *home_path;
#line 64 "inweb/foundation-module/Chapter 3/Pathnames.w"

extern pathname *installation_path;
#line 89 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 101 "inweb/foundation-module/Chapter 3/Pathnames.w"

extern pathname *path_to_LP_resources;
extern int path_to_LP_resources_set;
#line 104 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 109 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 120 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 134 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 139 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 144 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 153 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 165 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 177 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 190 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 201 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 209 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 252 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 267 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 272 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 277 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 291 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 328 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 345 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 352 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 372 "inweb/foundation-module/Chapter 3/Pathnames.w"

#line 390 "inweb/foundation-module/Chapter 3/Pathnames.w"






#line 28 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 42 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 62 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 75 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 92 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 116 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 124 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 131 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 136 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 152 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 167 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 179 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 196 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 210 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 266 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 282 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 291 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 309 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 321 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 334 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 344 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 371 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 388 "inweb/foundation-module/Chapter 3/Filenames.w"

#line 406 "inweb/foundation-module/Chapter 3/Filenames.w"

#ifdef PLATFORM_POSIX
#line 78 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"

#endif /* PLATFORM_POSIX */
#line 217 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"

#line 244 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"

#ifndef PLATFORM_POSIX
#line 252 "inweb/foundation-module/Chapter 3/Case-Insensitive Filenames.w"

#endif /* PLATFORM_POSIX */
#line 20 "inweb/foundation-module/Chapter 3/Shell.w"

#line 27 "inweb/foundation-module/Chapter 3/Shell.w"

#line 31 "inweb/foundation-module/Chapter 3/Shell.w"

#line 35 "inweb/foundation-module/Chapter 3/Shell.w"

#line 46 "inweb/foundation-module/Chapter 3/Shell.w"

#line 66 "inweb/foundation-module/Chapter 3/Shell.w"

#line 73 "inweb/foundation-module/Chapter 3/Shell.w"

#line 84 "inweb/foundation-module/Chapter 3/Shell.w"

#line 94 "inweb/foundation-module/Chapter 3/Shell.w"

extern int shell_verbosity;
#line 109 "inweb/foundation-module/Chapter 3/Shell.w"

#line 130 "inweb/foundation-module/Chapter 3/Shell.w"






#line 25 "inweb/foundation-module/Chapter 3/Directories.w"

#line 33 "inweb/foundation-module/Chapter 3/Directories.w"

#line 45 "inweb/foundation-module/Chapter 3/Directories.w"

#line 49 "inweb/foundation-module/Chapter 3/Directories.w"

#line 60 "inweb/foundation-module/Chapter 3/Directories.w"

#line 100 "inweb/foundation-module/Chapter 3/Directories.w"

#line 106 "inweb/foundation-module/Chapter 3/Directories.w"

#line 134 "inweb/foundation-module/Chapter 3/Directories.w"

#line 145 "inweb/foundation-module/Chapter 3/Directories.w"

#line 149 "inweb/foundation-module/Chapter 3/Directories.w"

#line 171 "inweb/foundation-module/Chapter 3/Directories.w"

extern time_t right_now;
extern struct tm *the_present;
extern int fix_time_mode;
#line 12 "inweb/foundation-module/Chapter 3/Time.w"

#line 18 "inweb/foundation-module/Chapter 3/Time.w"

#line 34 "inweb/foundation-module/Chapter 3/Time.w"

#line 38 "inweb/foundation-module/Chapter 3/Time.w"

#line 94 "inweb/foundation-module/Chapter 3/Time.w"

#line 120 "inweb/foundation-module/Chapter 3/Time.w"











#line 160 "inweb/foundation-module/Chapter 3/Time.w"

#line 175 "inweb/foundation-module/Chapter 3/Time.w"

#line 202 "inweb/foundation-module/Chapter 3/Time.w"

#line 213 "inweb/foundation-module/Chapter 3/Time.w"

#line 242 "inweb/foundation-module/Chapter 3/Time.w"

#line 36 "inweb/foundation-module/Chapter 4/Characters.w"

#line 48 "inweb/foundation-module/Chapter 4/Characters.w"

#line 59 "inweb/foundation-module/Chapter 4/Characters.w"

#line 88 "inweb/foundation-module/Chapter 4/Characters.w"

#line 100 "inweb/foundation-module/Chapter 4/Characters.w"

#line 931 "inweb/foundation-module/Chapter 4/Characters.w"

#line 1750 "inweb/foundation-module/Chapter 4/Characters.w"

#line 1759 "inweb/foundation-module/Chapter 4/Characters.w"

#line 1764 "inweb/foundation-module/Chapter 4/Characters.w"

#line 1770 "inweb/foundation-module/Chapter 4/Characters.w"

#line 1826 "inweb/foundation-module/Chapter 4/Characters.w"

#line 1837 "inweb/foundation-module/Chapter 4/Characters.w"

#line 1867 "inweb/foundation-module/Chapter 4/Characters.w"

#line 1874 "inweb/foundation-module/Chapter 4/Characters.w"




#line 28 "inweb/foundation-module/Chapter 4/C Strings.w"

#line 39 "inweb/foundation-module/Chapter 4/C Strings.w"

#line 50 "inweb/foundation-module/Chapter 4/C Strings.w"

#line 61 "inweb/foundation-module/Chapter 4/C Strings.w"

#line 68 "inweb/foundation-module/Chapter 4/C Strings.w"

#line 72 "inweb/foundation-module/Chapter 4/C Strings.w"

#line 84 "inweb/foundation-module/Chapter 4/C Strings.w"

#line 102 "inweb/foundation-module/Chapter 4/C Strings.w"

#line 115 "inweb/foundation-module/Chapter 4/C Strings.w"






#line 135 "inweb/foundation-module/Chapter 4/C Strings.w"

#line 144 "inweb/foundation-module/Chapter 4/C Strings.w"



#line 16 "inweb/foundation-module/Chapter 4/Wide Strings.w"

#line 38 "inweb/foundation-module/Chapter 4/Wide Strings.w"

#line 55 "inweb/foundation-module/Chapter 4/Wide Strings.w"

#line 66 "inweb/foundation-module/Chapter 4/Wide Strings.w"

#line 41 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 47 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 51 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 66 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 79 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 85 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 91 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 97 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 106 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 111 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 118 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 122 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 126 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 130 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 143 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 151 "inweb/foundation-module/Chapter 4/String Manipulation.w"






#line 172 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 178 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 182 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 189 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 193 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 197 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 202 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 207 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 211 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 228 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 233 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 237 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 243 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 256 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 260 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 267 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 272 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 301 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 311 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 318 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 324 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 332 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 340 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 345 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 350 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 359 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 364 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 369 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 374 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 403 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 413 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 433 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 442 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 446 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 450 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 462 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 471 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 475 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 479 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 491 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 500 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 527 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 537 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 569 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 580 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 591 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 598 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 603 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 608 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 618 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 627 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 635 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 644 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 653 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 668 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 684 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 694 "inweb/foundation-module/Chapter 4/String Manipulation.w"

extern dictionary *string_literals_dictionary;
#line 707 "inweb/foundation-module/Chapter 4/String Manipulation.w"

#line 716 "inweb/foundation-module/Chapter 4/String Manipulation.w"







#line 23 "inweb/foundation-module/Chapter 4/Tab Stops.w"

#line 32 "inweb/foundation-module/Chapter 4/Tab Stops.w"

#line 40 "inweb/foundation-module/Chapter 4/Tab Stops.w"

#line 44 "inweb/foundation-module/Chapter 4/Tab Stops.w"

#line 55 "inweb/foundation-module/Chapter 4/Tab Stops.w"

#line 66 "inweb/foundation-module/Chapter 4/Tab Stops.w"

#line 74 "inweb/foundation-module/Chapter 4/Tab Stops.w"

#line 79 "inweb/foundation-module/Chapter 4/Tab Stops.w"

#line 93 "inweb/foundation-module/Chapter 4/Tab Stops.w"

#line 105 "inweb/foundation-module/Chapter 4/Tab Stops.w"

#line 115 "inweb/foundation-module/Chapter 4/Tab Stops.w"

#line 126 "inweb/foundation-module/Chapter 4/Tab Stops.w"

#line 137 "inweb/foundation-module/Chapter 4/Tab Stops.w"




#line 14 "inweb/foundation-module/Chapter 4/Textual Tables.w"








#line 34 "inweb/foundation-module/Chapter 4/Textual Tables.w"

#line 45 "inweb/foundation-module/Chapter 4/Textual Tables.w"

#line 58 "inweb/foundation-module/Chapter 4/Textual Tables.w"

#line 67 "inweb/foundation-module/Chapter 4/Textual Tables.w"

#line 76 "inweb/foundation-module/Chapter 4/Textual Tables.w"

#line 89 "inweb/foundation-module/Chapter 4/Textual Tables.w"

#line 153 "inweb/foundation-module/Chapter 4/Textual Tables.w"

#line 34 "inweb/foundation-module/Chapter 4/Text Files.w"











#line 56 "inweb/foundation-module/Chapter 4/Text Files.w"

#line 61 "inweb/foundation-module/Chapter 4/Text Files.w"

#line 74 "inweb/foundation-module/Chapter 4/Text Files.w"

#line 81 "inweb/foundation-module/Chapter 4/Text Files.w"

#line 101 "inweb/foundation-module/Chapter 4/Text Files.w"

#line 205 "inweb/foundation-module/Chapter 4/Text Files.w"

#line 213 "inweb/foundation-module/Chapter 4/Text Files.w"






#line 247 "inweb/foundation-module/Chapter 4/Text Files.w"

#line 254 "inweb/foundation-module/Chapter 4/Text Files.w"

#line 260 "inweb/foundation-module/Chapter 4/Text Files.w"

#line 287 "inweb/foundation-module/Chapter 4/Text Files.w"

#line 357 "inweb/foundation-module/Chapter 4/Text Files.w"

#line 363 "inweb/foundation-module/Chapter 4/Text Files.w"

#line 53 "inweb/foundation-module/Chapter 4/Preprocessor.w"
















#line 75 "inweb/foundation-module/Chapter 4/Preprocessor.w"








#line 107 "inweb/foundation-module/Chapter 4/Preprocessor.w"

#line 124 "inweb/foundation-module/Chapter 4/Preprocessor.w"

#line 263 "inweb/foundation-module/Chapter 4/Preprocessor.w"





#line 478 "inweb/foundation-module/Chapter 4/Preprocessor.w"

#line 489 "inweb/foundation-module/Chapter 4/Preprocessor.w"

#line 504 "inweb/foundation-module/Chapter 4/Preprocessor.w"





#line 512 "inweb/foundation-module/Chapter 4/Preprocessor.w"

#line 521 "inweb/foundation-module/Chapter 4/Preprocessor.w"





#line 531 "inweb/foundation-module/Chapter 4/Preprocessor.w"

#line 538 "inweb/foundation-module/Chapter 4/Preprocessor.w"

#line 548 "inweb/foundation-module/Chapter 4/Preprocessor.w"

#line 558 "inweb/foundation-module/Chapter 4/Preprocessor.w"

#line 575 "inweb/foundation-module/Chapter 4/Preprocessor.w"






















#line 621 "inweb/foundation-module/Chapter 4/Preprocessor.w"







#line 645 "inweb/foundation-module/Chapter 4/Preprocessor.w"

#line 658 "inweb/foundation-module/Chapter 4/Preprocessor.w"

#line 714 "inweb/foundation-module/Chapter 4/Preprocessor.w"

#line 736 "inweb/foundation-module/Chapter 4/Preprocessor.w"

#line 741 "inweb/foundation-module/Chapter 4/Preprocessor.w"

#line 777 "inweb/foundation-module/Chapter 4/Preprocessor.w"

#line 788 "inweb/foundation-module/Chapter 4/Preprocessor.w"

#line 808 "inweb/foundation-module/Chapter 4/Preprocessor.w"

#line 824 "inweb/foundation-module/Chapter 4/Preprocessor.w"

#line 846 "inweb/foundation-module/Chapter 4/Preprocessor.w"

#line 874 "inweb/foundation-module/Chapter 4/Preprocessor.w"









#line 138 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"

#line 256 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"

#line 263 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"

#line 275 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"






#line 299 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"

#line 304 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"

#line 322 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"

#line 335 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"

#line 351 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"

#line 371 "inweb/foundation-module/Chapter 4/Tries and Avinues.w"








#line 27 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 39 "inweb/foundation-module/Chapter 4/Finite State Machines.w"









#line 70 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 81 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 91 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 101 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 116 "inweb/foundation-module/Chapter 4/Finite State Machines.w"





#line 131 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 138 "inweb/foundation-module/Chapter 4/Finite State Machines.w"














#line 179 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 230 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 239 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 243 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 247 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 251 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 256 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 266 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 271 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 294 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 304 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 321 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 373 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 397 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 429 "inweb/foundation-module/Chapter 4/Finite State Machines.w"

#line 14 "inweb/foundation-module/Chapter 4/Pattern Matching.w"

#line 27 "inweb/foundation-module/Chapter 4/Pattern Matching.w"

#line 47 "inweb/foundation-module/Chapter 4/Pattern Matching.w"

#line 57 "inweb/foundation-module/Chapter 4/Pattern Matching.w"

#line 68 "inweb/foundation-module/Chapter 4/Pattern Matching.w"























#line 153 "inweb/foundation-module/Chapter 4/Pattern Matching.w"

#line 164 "inweb/foundation-module/Chapter 4/Pattern Matching.w"

#line 174 "inweb/foundation-module/Chapter 4/Pattern Matching.w"

#line 190 "inweb/foundation-module/Chapter 4/Pattern Matching.w"

#line 205 "inweb/foundation-module/Chapter 4/Pattern Matching.w"

#line 250 "inweb/foundation-module/Chapter 4/Pattern Matching.w"

#line 383 "inweb/foundation-module/Chapter 4/Pattern Matching.w"

#line 422 "inweb/foundation-module/Chapter 4/Pattern Matching.w"

#line 474 "inweb/foundation-module/Chapter 4/Pattern Matching.w"

#line 60 "inweb/foundation-module/Chapter 4/JSON.w"













#line 92 "inweb/foundation-module/Chapter 4/JSON.w"

#line 100 "inweb/foundation-module/Chapter 4/JSON.w"

#line 107 "inweb/foundation-module/Chapter 4/JSON.w"

#line 114 "inweb/foundation-module/Chapter 4/JSON.w"

#line 121 "inweb/foundation-module/Chapter 4/JSON.w"

#line 132 "inweb/foundation-module/Chapter 4/JSON.w"

#line 142 "inweb/foundation-module/Chapter 4/JSON.w"

#line 154 "inweb/foundation-module/Chapter 4/JSON.w"

#line 167 "inweb/foundation-module/Chapter 4/JSON.w"

#line 180 "inweb/foundation-module/Chapter 4/JSON.w"

#line 192 "inweb/foundation-module/Chapter 4/JSON.w"

#line 203 "inweb/foundation-module/Chapter 4/JSON.w"

#line 221 "inweb/foundation-module/Chapter 4/JSON.w"

#line 235 "inweb/foundation-module/Chapter 4/JSON.w"

#line 244 "inweb/foundation-module/Chapter 4/JSON.w"

#line 261 "inweb/foundation-module/Chapter 4/JSON.w"

#line 298 "inweb/foundation-module/Chapter 4/JSON.w"

#line 346 "inweb/foundation-module/Chapter 4/JSON.w"

#line 352 "inweb/foundation-module/Chapter 4/JSON.w"

#line 384 "inweb/foundation-module/Chapter 4/JSON.w"

#line 424 "inweb/foundation-module/Chapter 4/JSON.w"

#line 463 "inweb/foundation-module/Chapter 4/JSON.w"

#line 498 "inweb/foundation-module/Chapter 4/JSON.w"

#line 576 "inweb/foundation-module/Chapter 4/JSON.w"

#line 598 "inweb/foundation-module/Chapter 4/JSON.w"




#line 612 "inweb/foundation-module/Chapter 4/JSON.w"

#line 619 "inweb/foundation-module/Chapter 4/JSON.w"

#line 626 "inweb/foundation-module/Chapter 4/JSON.w"







#line 649 "inweb/foundation-module/Chapter 4/JSON.w"

#line 657 "inweb/foundation-module/Chapter 4/JSON.w"

#line 665 "inweb/foundation-module/Chapter 4/JSON.w"












#line 680 "inweb/foundation-module/Chapter 4/JSON.w"





#line 685 "inweb/foundation-module/Chapter 4/JSON.w"

#line 709 "inweb/foundation-module/Chapter 4/JSON.w"

#line 719 "inweb/foundation-module/Chapter 4/JSON.w"

#line 732 "inweb/foundation-module/Chapter 4/JSON.w"

#line 740 "inweb/foundation-module/Chapter 4/JSON.w"

#line 744 "inweb/foundation-module/Chapter 4/JSON.w"

#line 759 "inweb/foundation-module/Chapter 4/JSON.w"

#line 772 "inweb/foundation-module/Chapter 4/JSON.w"

#line 782 "inweb/foundation-module/Chapter 4/JSON.w"

#line 804 "inweb/foundation-module/Chapter 4/JSON.w"

#line 821 "inweb/foundation-module/Chapter 4/JSON.w"

#line 843 "inweb/foundation-module/Chapter 4/JSON.w"

#line 859 "inweb/foundation-module/Chapter 4/JSON.w"

#line 1002 "inweb/foundation-module/Chapter 4/JSON.w"

#line 1039 "inweb/foundation-module/Chapter 4/JSON.w"

#line 1045 "inweb/foundation-module/Chapter 4/JSON.w"

#line 1123 "inweb/foundation-module/Chapter 4/JSON.w"

#line 1172 "inweb/foundation-module/Chapter 4/JSON.w"

#line 1179 "inweb/foundation-module/Chapter 4/JSON.w"

#line 1211 "inweb/foundation-module/Chapter 4/JSON.w"

#line 1244 "inweb/foundation-module/Chapter 4/JSON.w"

#line 1263 "inweb/foundation-module/Chapter 4/JSON.w"

#line 1276 "inweb/foundation-module/Chapter 4/JSON.w"

#line 1282 "inweb/foundation-module/Chapter 4/JSON.w"

#line 1326 "inweb/foundation-module/Chapter 4/JSON.w"







#line 1361 "inweb/foundation-module/Chapter 4/JSON.w"

#line 1373 "inweb/foundation-module/Chapter 4/JSON.w"

#line 1393 "inweb/foundation-module/Chapter 4/JSON.w"

#line 1410 "inweb/foundation-module/Chapter 4/JSON.w"

#line 1429 "inweb/foundation-module/Chapter 4/JSON.w"

#line 1435 "inweb/foundation-module/Chapter 4/JSON.w"

#line 23 "inweb/foundation-module/Chapter 5/HTML.w"

#line 28 "inweb/foundation-module/Chapter 5/HTML.w"







#line 60 "inweb/foundation-module/Chapter 5/HTML.w"

#line 69 "inweb/foundation-module/Chapter 5/HTML.w"

extern int unique_xref;
#line 76 "inweb/foundation-module/Chapter 5/HTML.w"






#line 82 "inweb/foundation-module/Chapter 5/HTML.w"

#line 96 "inweb/foundation-module/Chapter 5/HTML.w"

#line 114 "inweb/foundation-module/Chapter 5/HTML.w"

#line 124 "inweb/foundation-module/Chapter 5/HTML.w"

#line 133 "inweb/foundation-module/Chapter 5/HTML.w"
#define HTML_TAG_WITH(tag, args...) { \
	TEMPORARY_TEXT(details) \
	WRITE_TO(details, args); \
	HTML__tag(OUT, tag, details); \
	DISCARD_TEXT(details) \
}

#define HTML_OPEN_WITH(tag, args...) { \
	TEMPORARY_TEXT(details) \
	WRITE_TO(details, args); \
	HTML__open(OUT, tag, details, __FILE__, __LINE__); \
	DISCARD_TEXT(details) \
}

#line 158 "inweb/foundation-module/Chapter 5/HTML.w"

#line 165 "inweb/foundation-module/Chapter 5/HTML.w"

#line 174 "inweb/foundation-module/Chapter 5/HTML.w"

#line 183 "inweb/foundation-module/Chapter 5/HTML.w"

#line 192 "inweb/foundation-module/Chapter 5/HTML.w"

#line 200 "inweb/foundation-module/Chapter 5/HTML.w"

#line 219 "inweb/foundation-module/Chapter 5/HTML.w"

#line 240 "inweb/foundation-module/Chapter 5/HTML.w"

#line 244 "inweb/foundation-module/Chapter 5/HTML.w"

#line 251 "inweb/foundation-module/Chapter 5/HTML.w"

#line 263 "inweb/foundation-module/Chapter 5/HTML.w"

#line 267 "inweb/foundation-module/Chapter 5/HTML.w"

extern dictionary *HTML_incorporation_cache;
#line 269 "inweb/foundation-module/Chapter 5/HTML.w"

#line 289 "inweb/foundation-module/Chapter 5/HTML.w"

#line 296 "inweb/foundation-module/Chapter 5/HTML.w"

#line 301 "inweb/foundation-module/Chapter 5/HTML.w"

#line 306 "inweb/foundation-module/Chapter 5/HTML.w"

#line 324 "inweb/foundation-module/Chapter 5/HTML.w"

#line 333 "inweb/foundation-module/Chapter 5/HTML.w"

#line 349 "inweb/foundation-module/Chapter 5/HTML.w"

#line 354 "inweb/foundation-module/Chapter 5/HTML.w"

#line 362 "inweb/foundation-module/Chapter 5/HTML.w"

#line 370 "inweb/foundation-module/Chapter 5/HTML.w"

#line 375 "inweb/foundation-module/Chapter 5/HTML.w"

#line 382 "inweb/foundation-module/Chapter 5/HTML.w"

#line 386 "inweb/foundation-module/Chapter 5/HTML.w"

#line 391 "inweb/foundation-module/Chapter 5/HTML.w"

#line 398 "inweb/foundation-module/Chapter 5/HTML.w"

#line 405 "inweb/foundation-module/Chapter 5/HTML.w"

#line 414 "inweb/foundation-module/Chapter 5/HTML.w"

#line 418 "inweb/foundation-module/Chapter 5/HTML.w"

#line 425 "inweb/foundation-module/Chapter 5/HTML.w"

#line 438 "inweb/foundation-module/Chapter 5/HTML.w"

#line 456 "inweb/foundation-module/Chapter 5/HTML.w"

#line 463 "inweb/foundation-module/Chapter 5/HTML.w"

#line 467 "inweb/foundation-module/Chapter 5/HTML.w"

#line 471 "inweb/foundation-module/Chapter 5/HTML.w"

#line 475 "inweb/foundation-module/Chapter 5/HTML.w"

#line 479 "inweb/foundation-module/Chapter 5/HTML.w"

#line 483 "inweb/foundation-module/Chapter 5/HTML.w"

#line 487 "inweb/foundation-module/Chapter 5/HTML.w"

#line 496 "inweb/foundation-module/Chapter 5/HTML.w"

#line 500 "inweb/foundation-module/Chapter 5/HTML.w"

extern pathname *abbreviate_links_within;
#line 512 "inweb/foundation-module/Chapter 5/HTML.w"

#line 520 "inweb/foundation-module/Chapter 5/HTML.w"

#line 524 "inweb/foundation-module/Chapter 5/HTML.w"

#line 644 "inweb/foundation-module/Chapter 5/HTML.w"

#line 659 "inweb/foundation-module/Chapter 5/HTML.w"

#line 665 "inweb/foundation-module/Chapter 5/HTML.w"

#line 672 "inweb/foundation-module/Chapter 5/HTML.w"

#line 679 "inweb/foundation-module/Chapter 5/HTML.w"

#line 686 "inweb/foundation-module/Chapter 5/HTML.w"

#line 691 "inweb/foundation-module/Chapter 5/HTML.w"





#line 700 "inweb/foundation-module/Chapter 5/HTML.w"

extern colour_translation table_of_translations[];
#line 847 "inweb/foundation-module/Chapter 5/HTML.w"

#line 858 "inweb/foundation-module/Chapter 5/HTML.w"

#line 866 "inweb/foundation-module/Chapter 5/HTML.w"

#line 880 "inweb/foundation-module/Chapter 5/HTML.w"

#line 896 "inweb/foundation-module/Chapter 5/HTML.w"

extern text_stream *source_ref_fields[3];
extern int source_ref_field;
#line 915 "inweb/foundation-module/Chapter 5/HTML.w"

#line 938 "inweb/foundation-module/Chapter 5/HTML.w"

#line 2380 "inweb/foundation-module/Chapter 5/HTML Entities.w"

extern int tracing_Markdown_parser;
#line 60 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 102 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 106 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 110 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 115 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 119 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 123 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 127 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 132 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 136 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 141 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 146 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 151 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 156 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 161 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 166 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 171 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 212 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 255 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 260 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 265 "inweb/foundation-module/Chapter 5/Markdown.w"

extern markdown_type_metadata markdown_type_metadata_registry[NO_DEFINED_MIT_VALUES+1];
#line 352 "inweb/foundation-module/Chapter 5/Markdown.w"









#line 361 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 370 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 376 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 381 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 386 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 393 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 399 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 452 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 457 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 462 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 468 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 476 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 484 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 489 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 497 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 502 "inweb/foundation-module/Chapter 5/Markdown.w"





























#line 537 "inweb/foundation-module/Chapter 5/Markdown.w"

extern int md_ids;
#line 561 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 583 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 593 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 601 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 607 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 615 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 621 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 629 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 635 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 643 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 649 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 662 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 672 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 680 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 688 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 694 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 703 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 709 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 718 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 729 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 744 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 758 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 764 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 781 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 792 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 801 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 807 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 812 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 827 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 839 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 869 "inweb/foundation-module/Chapter 5/Markdown.w"






#line 890 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 898 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 903 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 912 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 925 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 934 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 949 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 961 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 973 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 983 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 990 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 997 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 1004 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 1009 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 1013 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 1017 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 1052 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 1082 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 1094 "inweb/foundation-module/Chapter 5/Markdown.w"




#line 1104 "inweb/foundation-module/Chapter 5/Markdown.w"





#line 1109 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 1115 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 1141 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 1157 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 1184 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 1200 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 1210 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 1219 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 1234 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 1274 "inweb/foundation-module/Chapter 5/Markdown.w"

extern int md_db_cycle_count;
#line 1282 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 1287 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 1291 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 1305 "inweb/foundation-module/Chapter 5/Markdown.w"

#line 1324 "inweb/foundation-module/Chapter 5/Markdown.w"






















#line 74 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 89 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 124 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 128 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 140 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 154 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 164 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"







#line 186 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 193 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 201 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"












#line 241 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 252 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 271 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 275 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 294 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 304 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 318 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 337 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 348 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 363 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 393 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 423 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 446 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 488 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 668 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 676 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 683 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 691 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 713 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 727 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 741 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 758 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 769 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 786 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 836 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 1631 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 2042 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 2069 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 2263 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 2319 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 2327 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 2342 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 2380 "inweb/foundation-module/Chapter 5/Markdown Phase I.w"

#line 26 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"

#line 73 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"

#line 108 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"

#line 122 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"

#line 633 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"

#line 642 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"

#line 650 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"

#line 660 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"

#line 940 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"


















#line 1071 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"

#line 1393 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"

#line 1435 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"

#line 1460 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"

#line 1472 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"

#line 1484 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"

#line 1493 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"









#line 1824 "inweb/foundation-module/Chapter 5/Markdown Phase II.w"

#line 34 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"

#line 119 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"

#line 636 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"

#line 644 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"

#line 690 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"

#line 708 "inweb/foundation-module/Chapter 5/Markdown Rendering.w"

extern markdown_feature *markdown_feature_registry[MAX_MARKDOWNFEATURES];
#line 14 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 22 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

extern markdown_variation *CommonMark_variation;
extern markdown_variation *GitHub_flavored_Markdown_variation;
extern markdown_variation *Inweb_flavoured_Markdown_variation;
extern markdown_variation *simplified_Inweb_flavoured_Markdown_variation;
extern markdown_variation *TeX_flavoured_Markdown_variation;
#line 28 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 32 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 36 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 40 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 44 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 48 "inweb/foundation-module/Chapter 5/Markdown Variations.w"






#line 63 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 73 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 77 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 81 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 86 "inweb/foundation-module/Chapter 5/Markdown Variations.w"






#line 96 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 107 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 115 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

extern markdown_feature *block_quotes_Markdown_feature;
extern markdown_feature *ordered_lists_Markdown_feature;
extern markdown_feature *unordered_lists_Markdown_feature;
extern markdown_feature *indented_code_blocks_Markdown_feature;
extern markdown_feature *fenced_code_blocks_Markdown_feature;
extern markdown_feature *HTML_blocks_Markdown_feature;
extern markdown_feature *thematic_markers_Markdown_feature;
extern markdown_feature *ATX_headings_Markdown_feature;
extern markdown_feature *setext_headings_Markdown_feature;
#line 150 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

extern markdown_feature *web_autolinks_Markdown_feature;
extern markdown_feature *email_autolinks_Markdown_feature;
extern markdown_feature *inline_HTML_Markdown_feature;
extern markdown_feature *backticked_code_Markdown_feature;
extern markdown_feature *links_Markdown_feature;
extern markdown_feature *images_Markdown_feature;
extern markdown_feature *asterisk_emphasis_Markdown_feature;
extern markdown_feature *underscore_emphasis_Markdown_feature;
#line 159 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

extern markdown_feature *entities_Markdown_feature;
#line 161 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 186 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 209 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

extern markdown_feature *strikethrough_Markdown_feature;
extern markdown_feature *tables_Markdown_feature;
extern markdown_feature *task_list_items_Markdown_feature;
extern markdown_feature *extended_autolinks_Markdown_feature;
extern markdown_feature *disallowed_raw_HTML_Markdown_feature;
extern markdown_feature *alerts_Markdown_feature;
#line 229 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 241 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 252 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 258 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 302 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

extern markdown_feature *TeX_Markdown_feature;
extern markdown_feature *alt_TeX_Markdown_feature;
extern markdown_feature *inweb_links_Markdown_feature;
extern markdown_feature *alt_inweb_links_Markdown_feature;
extern markdown_feature *inweb_syntax_colouring_Markdown_feature;
extern markdown_feature *text_as_images_Markdown_feature;
extern markdown_feature *footnotes_Markdown_feature;
extern markdown_feature *stroked_code_Markdown_feature;
#line 324 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 345 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 354 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 378 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 404 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 414 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
INT_METHOD_TYPE(RENDER_MARKDOWN_MTID, markdown_feature *feature, text_stream *OUT,
	markdown_item *md, int mode)
#line 428 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 436 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
VOID_METHOD_TYPE(POST_PHASE_I_MARKDOWN_MTID, markdown_feature *feature,
	markdown_item *tree, md_links_dictionary *link_references)
VOID_METHOD_TYPE(POST_PHASE_II_MARKDOWN_MTID, markdown_feature *feature,
	markdown_item *tree, md_links_dictionary *link_references)
#line 458 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 467 "inweb/foundation-module/Chapter 5/Markdown Variations.w"
INT_METHOD_TYPE(MULTIFILE_MARKDOWN_MTID, markdown_feature *feature,
	markdown_item *tree, md_links_dictionary *link_references)
#line 486 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 527 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 582 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

#line 589 "inweb/foundation-module/Chapter 5/Markdown Variations.w"

extern markdown_variation *Inform_flavoured_Markdown;
#line 11 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 35 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 57 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 70 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 121 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 150 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 174 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 186 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 229 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 237 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 260 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 300 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 333 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 365 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 395 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 406 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 417 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

















#line 438 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 459 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 477 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 566 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 586 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 627 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 648 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 681 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

extern int unique_defn_anchor_count;
#line 733 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 781 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 821 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 840 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

extern int (*IFM_gatekeeper)(text_stream *);
#line 842 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 846 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 859 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

extern int unique_i7_code_anchor_count;
#line 882 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"

#line 1164 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
#ifdef LITERATE_MODULE
#line 1185 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"
#endif

#line 1197 "inweb/foundation-module/Chapter 5/Inform-Flavoured Markdown.w"






























#line 60 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"





















#line 85 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"





#line 90 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"






#line 114 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"

#line 118 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"

#line 122 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"

#line 136 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"

#line 144 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"

#line 150 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"

#line 170 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"

#line 178 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"

#line 189 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"

#line 202 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"

#line 209 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"

#line 236 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"

#line 306 "inweb/foundation-module/Chapter 5/Epub Ebooks.w"

#line 17 "inweb/foundation-module/Chapter 6/Binary Files.w"

#line 28 "inweb/foundation-module/Chapter 6/Binary Files.w"

#line 43 "inweb/foundation-module/Chapter 6/Binary Files.w"

#line 68 "inweb/foundation-module/Chapter 6/Binary Files.w"

#line 82 "inweb/foundation-module/Chapter 6/Binary Files.w"

#line 94 "inweb/foundation-module/Chapter 6/Binary Files.w"

#line 106 "inweb/foundation-module/Chapter 6/Binary Files.w"

#line 125 "inweb/foundation-module/Chapter 6/Binary Files.w"

#line 149 "inweb/foundation-module/Chapter 6/Binary Files.w"

#line 163 "inweb/foundation-module/Chapter 6/Binary Files.w"

#line 180 "inweb/foundation-module/Chapter 6/Binary Files.w"

#line 189 "inweb/foundation-module/Chapter 6/Binary Files.w"

#line 193 "inweb/foundation-module/Chapter 6/Binary Files.w"

#line 199 "inweb/foundation-module/Chapter 6/Binary Files.w"

#line 203 "inweb/foundation-module/Chapter 6/Binary Files.w"

#line 207 "inweb/foundation-module/Chapter 6/Binary Files.w"

#line 239 "inweb/foundation-module/Chapter 6/Binary Files.w"

#line 251 "inweb/foundation-module/Chapter 6/Binary Files.w"

#line 351 "inweb/foundation-module/Chapter 6/Binary Files.w"

#line 399 "inweb/foundation-module/Chapter 6/Binary Files.w"

#line 67 "inweb/foundation-module/Chapter 6/Image Dimensions.w"

#line 97 "inweb/foundation-module/Chapter 6/Image Dimensions.w"

#line 55 "inweb/foundation-module/Chapter 6/Sound Durations.w"

#line 168 "inweb/foundation-module/Chapter 6/Sound Durations.w"

#line 331 "inweb/foundation-module/Chapter 6/Sound Durations.w"






#line 67 "inweb/foundation-module/Chapter 7/Version Numbers.w"





#line 88 "inweb/foundation-module/Chapter 7/Version Numbers.w"

#line 98 "inweb/foundation-module/Chapter 7/Version Numbers.w"

#line 119 "inweb/foundation-module/Chapter 7/Version Numbers.w"

#line 130 "inweb/foundation-module/Chapter 7/Version Numbers.w"

#line 201 "inweb/foundation-module/Chapter 7/Version Numbers.w"

#line 252 "inweb/foundation-module/Chapter 7/Version Numbers.w"

#line 261 "inweb/foundation-module/Chapter 7/Version Numbers.w"

#line 275 "inweb/foundation-module/Chapter 7/Version Numbers.w"

#line 288 "inweb/foundation-module/Chapter 7/Version Numbers.w"

#line 292 "inweb/foundation-module/Chapter 7/Version Numbers.w"

#line 296 "inweb/foundation-module/Chapter 7/Version Numbers.w"

#line 300 "inweb/foundation-module/Chapter 7/Version Numbers.w"

#line 304 "inweb/foundation-module/Chapter 7/Version Numbers.w"

#line 313 "inweb/foundation-module/Chapter 7/Version Numbers.w"





#line 28 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"






#line 52 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"

#line 65 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"

#line 72 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"

#line 100 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"

#line 111 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"

#line 118 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"

#line 137 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"

#line 153 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"

#line 163 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"

#line 192 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"

#line 219 "inweb/foundation-module/Chapter 7/Version Number Ranges.w"






#line 14 "inweb/foundation-module/Chapter 7/Licence Data.w"

extern dictionary *SPDX_licence_identifiers;
#line 16 "inweb/foundation-module/Chapter 7/Licence Data.w"

#line 27 "inweb/foundation-module/Chapter 7/Licence Data.w"

#line 33 "inweb/foundation-module/Chapter 7/Licence Data.w"

#line 1309 "inweb/foundation-module/Chapter 7/SPDX Licences.w"

extern inchar32_t *FONT_TAG;
extern inchar32_t *JAVASCRIPT_PRELUDE;
extern int escape_openUrl , escape_fileUrl;
extern int reverse_slash_openUrl , reverse_slash_fileUrl;
#line 21 "inblorb/Chapter 1/Main.w"

extern int error_count;
extern int warning_count;
#line 27 "inblorb/Chapter 1/Main.w"

extern int verbose_mode;
extern int current_year_AD;
#line 30 "inblorb/Chapter 1/Main.w"

extern int blorb_file_size;
extern int no_pictures_included;
extern int no_sounds_included;
extern int no_data_files_included;
extern int HTML_pages_created;
extern int source_HTML_pages_created;
extern int sound_resource_num;
extern int picture_resource_num;
extern int data_file_resource_num;
#line 40 "inblorb/Chapter 1/Main.w"

extern int use_css_code_styles;
extern pathname *project_folder;
extern pathname *release_folder;
extern filename *status_template;
extern filename *status_file;
extern int cover_exists;
extern int default_cover_used;
extern int cover_is_in_JPEG_format;
#line 49 "inblorb/Chapter 1/Main.w"

extern filename *blurb_filename;
extern filename *blorb_filename;
#line 65 "inblorb/Chapter 1/Main.w"

#line 91 "inblorb/Chapter 1/Main.w"

#line 140 "inblorb/Chapter 1/Main.w"

#line 150 "inblorb/Chapter 1/Main.w"

#line 209 "inblorb/Chapter 1/Main.w"

#line 227 "inblorb/Chapter 1/Main.w"

#line 244 "inblorb/Chapter 1/Main.w"

#line 344 "inblorb/Chapter 1/Main.w"

#line 349 "inblorb/Chapter 1/Main.w"

extern text_file_position *error_position;
#line 23 "inblorb/Chapter 1/Blorb Errors.w"

#line 31 "inblorb/Chapter 1/Blorb Errors.w"

#line 44 "inblorb/Chapter 1/Blorb Errors.w"

#line 54 "inblorb/Chapter 1/Blorb Errors.w"

#line 65 "inblorb/Chapter 1/Blorb Errors.w"

#line 73 "inblorb/Chapter 1/Blorb Errors.w"

#line 81 "inblorb/Chapter 1/Blorb Errors.w"

#line 89 "inblorb/Chapter 1/Blorb Errors.w"

#line 97 "inblorb/Chapter 1/Blorb Errors.w"

#line 104 "inblorb/Chapter 1/Blorb Errors.w"

#line 111 "inblorb/Chapter 1/Blorb Errors.w"

#line 121 "inblorb/Chapter 1/Blorb Errors.w"

#line 129 "inblorb/Chapter 1/Blorb Errors.w"

#line 141 "inblorb/Chapter 1/Blorb Errors.w"

#line 13 "inblorb/Chapter 1/Blurb Parser.w"








extern blurb_command syntaxes[];
#line 182 "inblorb/Chapter 1/Blurb Parser.w"

#line 197 "inblorb/Chapter 1/Blurb Parser.w"

#line 223 "inblorb/Chapter 1/Blurb Parser.w"

#line 442 "inblorb/Chapter 1/Blurb Parser.w"

extern int total_size_of_Blorb_chunks;
extern int no_indexed_chunks;
#line 23 "inblorb/Chapter 2/Blorb Writer.w"















#line 56 "inblorb/Chapter 2/Blorb Writer.w"

extern linked_list *sound_resource;
extern linked_list *pict_resource;
extern linked_list *data_resource;
#line 60 "inblorb/Chapter 2/Blorb Writer.w"







#line 83 "inblorb/Chapter 2/Blorb Writer.w"

#line 88 "inblorb/Chapter 2/Blorb Writer.w"

#line 92 "inblorb/Chapter 2/Blorb Writer.w"

#line 99 "inblorb/Chapter 2/Blorb Writer.w"

#line 104 "inblorb/Chapter 2/Blorb Writer.w"

#line 108 "inblorb/Chapter 2/Blorb Writer.w"

extern chunk_metadata *current_chunk;
#line 117 "inblorb/Chapter 2/Blorb Writer.w"

#line 148 "inblorb/Chapter 2/Blorb Writer.w"

extern char *legal_Blorb_chunk_types[];
#line 199 "inblorb/Chapter 2/Blorb Writer.w"

extern char *legal_Blorb_index_entries[];
#line 202 "inblorb/Chapter 2/Blorb Writer.w"

#line 214 "inblorb/Chapter 2/Blorb Writer.w"

#line 223 "inblorb/Chapter 2/Blorb Writer.w"

#line 240 "inblorb/Chapter 2/Blorb Writer.w"

#line 250 "inblorb/Chapter 2/Blorb Writer.w"

#line 258 "inblorb/Chapter 2/Blorb Writer.w"

#line 266 "inblorb/Chapter 2/Blorb Writer.w"

#line 277 "inblorb/Chapter 2/Blorb Writer.w"

#line 287 "inblorb/Chapter 2/Blorb Writer.w"

#line 317 "inblorb/Chapter 2/Blorb Writer.w"

#line 334 "inblorb/Chapter 2/Blorb Writer.w"

#line 376 "inblorb/Chapter 2/Blorb Writer.w"

#line 389 "inblorb/Chapter 2/Blorb Writer.w"

#line 407 "inblorb/Chapter 2/Blorb Writer.w"

#line 420 "inblorb/Chapter 2/Blorb Writer.w"

extern size_t size_of_rdes_chunk;
#line 426 "inblorb/Chapter 2/Blorb Writer.w"

#line 434 "inblorb/Chapter 2/Blorb Writer.w"

#line 456 "inblorb/Chapter 2/Blorb Writer.w"

#line 464 "inblorb/Chapter 2/Blorb Writer.w"

#line 480 "inblorb/Chapter 2/Blorb Writer.w"

#line 489 "inblorb/Chapter 2/Blorb Writer.w"

#line 509 "inblorb/Chapter 2/Blorb Writer.w"

extern int website_requested;
#line 29 "inblorb/Chapter 3/Releaser.w"










#line 57 "inblorb/Chapter 3/Releaser.w"

#line 63 "inblorb/Chapter 3/Releaser.w"

#line 70 "inblorb/Chapter 3/Releaser.w"

#line 78 "inblorb/Chapter 3/Releaser.w"

#line 85 "inblorb/Chapter 3/Releaser.w"

#line 113 "inblorb/Chapter 3/Releaser.w"

#line 147 "inblorb/Chapter 3/Releaser.w"

#line 298 "inblorb/Chapter 3/Releaser.w"

extern text_stream *current_placeholder;
extern int cp_written;
#line 346 "inblorb/Chapter 3/Releaser.w"

#line 416 "inblorb/Chapter 3/Releaser.w"

#line 465 "inblorb/Chapter 3/Releaser.w"

#line 477 "inblorb/Chapter 3/Releaser.w"

#line 506 "inblorb/Chapter 3/Releaser.w"

#line 664 "inblorb/Chapter 3/Releaser.w"







#line 12 "inblorb/Chapter 3/Resource Map.w"

#line 20 "inblorb/Chapter 3/Resource Map.w"

#line 24 "inblorb/Chapter 3/Resource Map.w"

#line 28 "inblorb/Chapter 3/Resource Map.w"

#line 54 "inblorb/Chapter 3/Resource Map.w"

#line 59 "inblorb/Chapter 3/Resource Map.w"

#line 64 "inblorb/Chapter 3/Resource Map.w"

#line 163 "inblorb/Chapter 3/Resource Map.w"













extern skein_node *root_skn;
#line 41 "inblorb/Chapter 3/Solution Deviser.w"

#line 65 "inblorb/Chapter 3/Solution Deviser.w"

extern skein_node *current_skein_node;
#line 70 "inblorb/Chapter 3/Solution Deviser.w"

#line 78 "inblorb/Chapter 3/Solution Deviser.w"

#line 81 "inblorb/Chapter 3/Solution Deviser.w"

#line 118 "inblorb/Chapter 3/Solution Deviser.w"

#line 181 "inblorb/Chapter 3/Solution Deviser.w"

#line 201 "inblorb/Chapter 3/Solution Deviser.w"

#line 212 "inblorb/Chapter 3/Solution Deviser.w"

#line 232 "inblorb/Chapter 3/Solution Deviser.w"

#line 269 "inblorb/Chapter 3/Solution Deviser.w"

#line 294 "inblorb/Chapter 3/Solution Deviser.w"

#line 320 "inblorb/Chapter 3/Solution Deviser.w"

#line 333 "inblorb/Chapter 3/Solution Deviser.w"

#line 405 "inblorb/Chapter 3/Solution Deviser.w"

#line 420 "inblorb/Chapter 3/Solution Deviser.w"









#line 52 "inblorb/Chapter 3/Links and Auxiliary Files.w"

#line 60 "inblorb/Chapter 3/Links and Auxiliary Files.w"

#line 67 "inblorb/Chapter 3/Links and Auxiliary Files.w"

#line 85 "inblorb/Chapter 3/Links and Auxiliary Files.w"

#line 96 "inblorb/Chapter 3/Links and Auxiliary Files.w"

#line 116 "inblorb/Chapter 3/Links and Auxiliary Files.w"

#line 150 "inblorb/Chapter 3/Links and Auxiliary Files.w"

#line 169 "inblorb/Chapter 3/Links and Auxiliary Files.w"








#line 63 "inblorb/Chapter 3/Placeholders.w"

#line 75 "inblorb/Chapter 3/Placeholders.w"

#line 81 "inblorb/Chapter 3/Placeholders.w"

#line 92 "inblorb/Chapter 3/Placeholders.w"

#line 106 "inblorb/Chapter 3/Placeholders.w"

#line 126 "inblorb/Chapter 3/Placeholders.w"

extern int escape_quotes_mode;
#line 167 "inblorb/Chapter 3/Placeholders.w"












extern int no_template_paths;
#line 34 "inblorb/Chapter 3/Templates.w"

#line 62 "inblorb/Chapter 3/Templates.w"

#line 83 "inblorb/Chapter 3/Templates.w"

#line 109 "inblorb/Chapter 3/Templates.w"

extern int template_doesnt_exist;
#line 141 "inblorb/Chapter 3/Templates.w"

#line 153 "inblorb/Chapter 3/Templates.w"





#line 17 "inblorb/Chapter 3/Website Maker.w"
























#line 122 "inblorb/Chapter 3/Website Maker.w"

#line 140 "inblorb/Chapter 3/Website Maker.w"

extern char *current_style;
#line 148 "inblorb/Chapter 3/Website Maker.w"

#line 154 "inblorb/Chapter 3/Website Maker.w"

#line 166 "inblorb/Chapter 3/Website Maker.w"

#line 172 "inblorb/Chapter 3/Website Maker.w"

#line 198 "inblorb/Chapter 3/Website Maker.w"

#line 206 "inblorb/Chapter 3/Website Maker.w"

#line 218 "inblorb/Chapter 3/Website Maker.w"

#line 226 "inblorb/Chapter 3/Website Maker.w"

extern text_stream *COPYTO;
#line 247 "inblorb/Chapter 3/Website Maker.w"

#line 259 "inblorb/Chapter 3/Website Maker.w"

#line 279 "inblorb/Chapter 3/Website Maker.w"

extern filename *source_text;
#line 295 "inblorb/Chapter 3/Website Maker.w"

#line 301 "inblorb/Chapter 3/Website Maker.w"

extern int within_a_table;
extern int scan_quoted_matter;
extern int scan_comment_nesting;
extern text_file_position *latest_line_position;
extern table *current_table;
extern heading *current_heading;
extern segment *current_segment;
extern int position_of_documentation_bar;
#line 314 "inblorb/Chapter 3/Website Maker.w"

#line 335 "inblorb/Chapter 3/Website Maker.w"

#line 372 "inblorb/Chapter 3/Website Maker.w"

extern segment *segment_being_written;
extern int no_doc_files , no_src_files;
#line 455 "inblorb/Chapter 3/Website Maker.w"

#line 467 "inblorb/Chapter 3/Website Maker.w"

#line 560 "inblorb/Chapter 3/Website Maker.w"

#line 571 "inblorb/Chapter 3/Website Maker.w"

#line 592 "inblorb/Chapter 3/Website Maker.w"

extern text_stream *SPAGE;
extern int SOURCENOTES_mode;
extern int quoted_matter;
extern int i6_matter;
extern int comment_nesting;
extern int footnote_comment_level;
extern int carry_over_indentation;
extern int next_footnote_number;
extern heading *latest_heading;
extern table *latest_table;
#line 609 "inblorb/Chapter 3/Website Maker.w"

#line 621 "inblorb/Chapter 3/Website Maker.w"

#line 686 "inblorb/Chapter 3/Website Maker.w"

#line 704 "inblorb/Chapter 3/Website Maker.w"

#line 1021 "inblorb/Chapter 3/Website Maker.w"

extern inchar32_t *RFC1113_table;
#line 22 "inblorb/Chapter 3/Base64.w"

#line 36 "inblorb/Chapter 3/Base64.w"

#line 51 "inblorb/Chapter 3/Base64.w"

#endif /* QUIDDITY_ORACLE_INBLORB_H */
