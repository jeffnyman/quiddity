#define _GNU_SOURCE
#include <dirent.h>
#include <dlfcn.h>
#include <stdlib.h>
#include <string.h>
/* Makes readdir return each directory's entries in strcmp order. */
typedef struct { DIR *real; struct dirent **ents; int n, i; } sdir;
#define MAXD 64
static sdir table[MAXD];
static DIR *(*r_opendir)(const char *); static struct dirent *(*r_readdir)(DIR *); static int (*r_closedir)(DIR *);
static void init(void) { if (!r_opendir) { r_opendir = dlsym(RTLD_NEXT, "opendir"); r_readdir = dlsym(RTLD_NEXT, "readdir"); r_closedir = dlsym(RTLD_NEXT, "closedir"); } }
static int cmp(const void *a, const void *b) { return strcmp((*(struct dirent **)a)->d_name, (*(struct dirent **)b)->d_name); }
DIR *opendir(const char *name) {
	init(); DIR *d = r_opendir(name); if (!d) return d;
	for (int k=0; k<MAXD; k++) if (table[k].real == NULL) {
		sdir *s = &table[k]; s->real = d; s->n = 0; s->i = 0; int cap = 64; s->ents = malloc(cap*sizeof(struct dirent *));
		struct dirent *e;
		while ((e = r_readdir(d))) { if (s->n == cap) { cap *= 2; s->ents = realloc(s->ents, cap*sizeof(struct dirent *)); }
			struct dirent *c = malloc(sizeof(struct dirent)); memcpy(c, e, sizeof(struct dirent)); s->ents[s->n++] = c; }
		qsort(s->ents, s->n, sizeof(struct dirent *), cmp);
		return d; }
	return d;
}
struct dirent *readdir(DIR *d) {
	init(); for (int k=0; k<MAXD; k++) if (table[k].real == d) { sdir *s = &table[k]; return (s->i < s->n) ? s->ents[s->i++] : NULL; }
	return r_readdir(d);
}
int closedir(DIR *d) {
	init(); for (int k=0; k<MAXD; k++) if (table[k].real == d) { sdir *s = &table[k];
		for (int j=0; j<s->n; j++) free(s->ents[j]); free(s->ents); s->real = NULL; }
	return r_closedir(d);
}
