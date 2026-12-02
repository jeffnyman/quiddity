Title: Classic Demo
Author: A. N. Other
Purpose: A demonstration of the classic notation.
Language: C
Version Number: 2.1.3

[Classic::] Classic Demo.

A summary under the title.

@h Definitions.
@d MAX_THINGS 100
@d ALPHA_BETA (1 + 2)
	+ continued
@e RED_COLOUR from 1
@e GREEN_COLOUR
@default DEFAULTED 7
@define TWICE(x) ((x)*2)

@ This paragraph has a footnote.[1] And some more.

[1] The footnote text.

[3] Wrongly numbered.

{{Setting up}} =
	int x = 0; /* a comment */
	x++; // line comment
	printf("hello [[Title]] world\n");
	char c = '\'';

@ And a holon which uses it.
=
int main(void) {
	{{Setting up}};
	{{Setti...}};
	{{Missing holon}};
	{{Main}};
	return 0;
}

{{Setting up}} +=
	x--;

{{Unused}} =
	never_used();

{{Loop}} =
	{{Loop}}

@ Early code.
= (early code)
#include <stdio.h>
= (late code)
/* late */
= (very early code)
/* very early */
= (very late code)
/* very late */

@ Text extracts.
= (text)
Some plain text.
= (text as Inform 7)
Say "hello".
= (hyperlinked text)
Linked.
= (undisplayed hyperlinked text as C)
int y;
= (text to output.txt)
Output.
= (bogus option text)
X.
= (unknown thing)
= (text from extract.txt)
= (text from missing.txt as C)

@ Insertions.
= (figure fig.png)
= (figure fig.png "A caption")
= (carousel "Slide one" above)
Text in the slide.
= (carousel "Slide two" below)
= (code)
	int z;
= (carousel end)
= (carousel end)
= (audio sound.mp3)
= (video film.mp4)
= (html page.html)
= (download file.zip "A file")
= (embedded YouTube video abc123)
= (carousel "Never ended")

@h No full stop
@ ^"Tagged" More text.
@h Heading with tag. ^"Second Tag: with caption"

>> A quotation.

@ A string left open.
=
	char *s = "unterminated;

@ A comment left open.
=
	/* never closed

@ Definitions after code.
@d LATE_DEF 1
@d {{Setting up}} 2
