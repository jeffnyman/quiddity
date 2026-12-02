/* Records what the reference platform's qsort (glibc 2.39) does with comparisons
 * which are not consistent, so that QSortTests can check that QSort makes the same
 * comparisons in the same order. Arrays of n = 0 to 40 integers (i*37 mod 101 for
 * i = 0, 1, ...) are sorted with each comparison, and the results printed one array
 * per line. Regenerate on Linux with:
 *   clang -std=c11 -o qsort-probe qsort-probe.c && ./qsort-probe > qsort-oracle.txt */
#include <stdio.h>
#include <stdlib.h>

static int by_value(const void *a, const void *b) { return *(const int *)a - *(const int *)b; }
static int by_tens(const void *a, const void *b) { return *(const int *)a / 10 - *(const int *)b / 10; }
static int inconsistent(const void *a, const void *b) {
	int x = *(const int *)a, y = *(const int *)b;
	return ((x * 7 + y * 3) % 5) - 2;
}

int main(void) {
	int (*cmps[3])(const void *, const void *) = { by_value, by_tens, inconsistent };
	for (int c = 0; c < 3; c++)
		for (int n = 0; n <= 40; n++) {
			int a[40];
			for (int i = 0; i < n; i++) a[i] = (i * 37) % 101;
			qsort(a, (size_t) n, sizeof(int), cmps[c]);
			printf("%d %d:", c, n);
			for (int i = 0; i < n; i++) printf(" %d", a[i]);
			printf("\n");
		}
	return 0;
}
