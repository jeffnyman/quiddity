/* Probe of the values module's encoding of real numbers (Literal Real Numbers):
 * LiteralReals::construct_float, which turns a sign, integer part, fractional part
 * and power of ten into an IEEE-754 single-precision word, and LiteralReals::ten_to_the.
 * Each is pure arithmetic, so the probe runs them over a grid of inputs, including
 * subnormal, overflowing and rounding cases, and prints the results exactly (words
 * in hexadecimal, doubles in C's %a notation). The values module's tests make the
 * same calls and compare their output with this probe's transcript
 * (literal-reals-oracle.txt).
 *
 * The probe links the reference build's inform7 modules as compiled with clang and
 * SUPPRESS_MAIN (~/clangprobe/inform7 holds the split oracle C and its objects).
 * Regenerate on Linux, from this directory:
 *   clang -std=c11 -w -DSUPPRESS_MAIN -D_POSIX_C_SOURCE=200112L -D_DEFAULT_SOURCE \
 *     -DPLATFORM_LINUX -I ~/clangprobe/inform7 -c literal-reals-probe.c -o probe.o
 *   clang probe.o $(ls ~/clangprobe/inform7/*.o) -o literal-reals-probe -lm -pthread
 *   ./literal-reals-probe > literal-reals-oracle.txt */
#include "inform7.h"

int main(void) {
	static const double ints[] = { 0.0, 1.0, 3.0, 12.0, 123.0, 65535.0, 16777215.0,
		16777217.0, 2147483647.0, 1e30 };
	static const double fracs[] = { 0.0, 0.5, 0.1, 0.333333, 0.999999 };
	static const int expos[] = { 0, 1, -1, 5, -5, 9, -9, 16, -16, 37, -37, 38, -38, 39,
		-39, 40, -40, 44, -44, 45, -45, 46, -46, 300, -330 };
	int ni = (int) (sizeof(ints)/sizeof(ints[0]));
	int nf = (int) (sizeof(fracs)/sizeof(fracs[0]));
	int ne = (int) (sizeof(expos)/sizeof(expos[0]));
	for (int e = -60; e <= 60; e++)
		printf("ten_to_the(%d) = %a\n", e, LiteralReals__ten_to_the(e));
	static const int far[] = { -340, -324, -310, -308, -300, 300, 308, 309, 340 };
	for (int k = 0; k < (int) (sizeof(far)/sizeof(far[0])); k++)
		printf("ten_to_the(%d) = %a\n", far[k], LiteralReals__ten_to_the(far[k]));
	for (int s = 0; s <= 1; s++)
		for (int i = 0; i < ni; i++)
			for (int f = 0; f < nf; f++)
				for (int e = 0; e < ne; e++) {
					int w = LiteralReals__construct_float(s, ints[i], fracs[f], expos[e]);
					printf("construct_float(%d, %a, %a, %d) = %08x\n",
						s, ints[i], fracs[f], expos[e], (unsigned int) w);
				}
	return 0;
}
