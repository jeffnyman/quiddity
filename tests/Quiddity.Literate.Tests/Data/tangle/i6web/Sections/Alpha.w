Alpha.

Purpose of alpha.

@h Definitions.
@d ALPHA_MAX 10
@d MULTI 1
	+ 2
@default DEFAULTED 7
@e FIRST_ST from 1
@e SECOND_ST

@ Code. ^"ifdef-DEBUG"
=
[ Main x;
	x = ALPHA_MAX; print "hello [[Title]] and [[Nonexistent]]^";
	{-command:arg} (+ material +) {not a command} (not bplus) {-!ignored}
	{-bare} (+ unfinished
];

@ Early.
= (early code)
Global early_g;
= (very late code)
! very late

@ Untagged with ifndef. ^"ifndef-ZCODE" ^"ifdef-GLULX"
=
Global zg;

@d LATE_DEF "text"
