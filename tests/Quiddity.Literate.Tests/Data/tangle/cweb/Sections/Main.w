Main.

The main section.

@h Definitions.
@d MAX_THINGS 100
@d ALPHA_BETA (1 + 2)
	+ (3 * 4)
	+ 5
@default DEFAULTED 7
@define TWICE(x) ((x)*2)

@ The program. ^"ifdef-WINDOWS"
=
#include <stdio.h>
int main(void) {
	printf("hello [[Title]] world\n");
	return 0;
}

@ Unix only. ^"ifndef-WINDOWS"
=
static int unix_only = 1;

@ Very early.
= (very early code)
/* very early */
= (late code)
/* late */
