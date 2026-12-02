#!/usr/bin/env python3
"""Builds the schema corpus replayed by schemas-probe.c and SchemaProbeTests.

Usage: python3 schemas-corpus.py schemas-corpus.txt kits.raw i7.raw

The raw files are harvested by schemas-harvest.c: kits.raw from inter building each kit
(32-bit, or 16-bit for Architecture16Kit) from a private copy of the reference build's
Internal, run from a directory where inform7/Internal resolves to it, as upstream/stage.sh
builds kits; i7.raw from inform7 compiling the test cases Chapter2, Chapter4, Chapter6-G,
Chapter7 to Chapter17 and ManyKinds (with their Test:/For: header lines removed, for
Inform6/16 when marked For: Z-Machine and Inform6/32 otherwise). Records are kept once,
in order of first appearance, and followed by the crafted texts below: errors, which real
runs never produce, and corners of the tokeniser and ramifier. Three crafted texts which
crash the reference build are left out (CRASHERS), and are tested separately.
"""

import sys

# Crafted schema texts, appended to the harvested corpus: errors, which real runs never
# produce, and corners of the tokeniser and ramifier.
T = [
    # errors from ramification
    "if (x == 1) { print 1; ",
    "print 1; }",
    "do x++;",
    "font bold;",
    "move x;",
    "for (i=0) print i;",
    "for (i=0:i<3:i++:j++) print i;",
    "for (::) ;",
    "for i print i;",
    "if (x) print 1; else print 2; else print 3;",
    "x = + ;",
    "~~ ;",
    "a b;",
    "print (number) ;",
    "x = 1 2;",
    "x::y = 1;",
    "switch (x) { 1 to 5: print 1; }",
    "switch (x) { 1, 2 to 5: print 1; }",
    "y = (1, 2;",
    "y = 1);",
    "a ,, b;",
    "print_ret ;",
    "return return;",
    ".Label;",
    "read x;",
    "jump ;",
    "x = { 1 };",
    "@@@ 1;",
    "f(1)(2);",
    "x = a.b.c(1, 2);",
    "x = f.call(1, 2);",
    "(array-->2)(7, 8);",
    "x = in;",
    "x in y;",
    "x = y = z;",
    "x = a - b + c - d;",
    "x = - - y;",
    "x = 1 + ;",
    "x++; ++x; x--; --x;",
    "x = (+ the player +);",
    "x = (+ +);",
    "x = (+ unclosed",
    "{-open-brace}",
    "{-close-brace} print 1;",
    "while (x) {-open-brace}",
    "{-close-brace}",
    "{ print 1; } { print 2; }",
    "{ }",
    "if (x) ;",
    "while (x) ;",
    "objectloop (x ofclass K1_thing) print x;",
    "objectloop ((x ofclass K1_thing) && (x has container)) { print x; }",
    "objectloop (x) print x;",
    "objectloop (x in y) print x;",
    "switch (x) { 1, 2, 3: print 1; 4: print 2; default: print 3; }",
    "default: print 1;",
    "5: print 2;",
    "give O P; give O ~P;",
    "style roman; style bold; style underline; style reverse; style fancy;",
    "font on; font off;",
    "new_line; inversion; quit; restore Lab; spaces 3; remove x; break; continue;",
    "rtrue; rfalse; return; return 7;",
    "print \"a\", b, (the) c, (address) d, (char) e, (string) f, (object) g, (name) h, (property) i;",
    "print_ret \"a\", b;",
    "print_ret (A) x;",
    "\"Hello.\";",
    "@push x; @pull y;",
    "@aread a b -> c ?~rtrue;",
    "@jz x ?Lab; @jz x ?~Lab; @jz x ?rfalse; @jz x ?rtrue;",
    "@add sp 1 -> sp;",
    "@hypothetical -1 2 -> x;",
    "@glk 4 (x) -> y;",
    "x = $FF + $$1011 + $+1.5E3 + $-2.5e-2 + 12 + -12;",
    "x = 2-1; x = (2)-1; x = 2 - -1; x = y*-1;",
    "x = ##Take + #a$Name + #g$x + #r$f + _x + #dict_par1;",
    "x = 'a' + 'ab' + 'a//' + 'a//p' + '^' + 'b^c' + '@ss' + '@{41}' + '@@65';",
    "x = '''';",
    "print \"@'a@`e@^i@:o@~n@cc@,C@/o@\\O@ae@AE@et@Et@th@Th@LL@!!@??@<<@>>@ss@oa@oA@oe@OE@:Y\";",
    "print \"@'q@`q@^q@:q@~q@cq@/q@aq@Aq@eq@Eq@tq@Tq@Lq@!q@?q@<q@>q@sq@oq@Oq@zz\";",
    "print \"@@155@@200@@223@@224@@65@@0@@\";",
    "print \"@{263}@{zz}@{}\";",
    "print \"a^b~c[unicode 1060]d[unicode 0]e[unicode x]\";",
    "print \"a  \n   b\n\nc  \";",
    "print \"tab\there\";",
    "x = I7_string + COMMA_WORD + QUOTED_INAME_0_x + QUOTED_INAME_1_y;",
    "x = true + false + nothing;",
    "x = §a.b c§ + 1;",
    "x = a`b + c`d;",
    "#IFDEF DEBUG; print 1; #ENDIF;",
    "#ifndef X; print 1; #ifnot; print 2; #endif;",
    "#iftrue X == 1; print 1; #endif;",
    "#Origsource \"file.i7\" 10;",
    "#Origsource;",
    "! comment only",
    "x = 1; ! trailing comment\n y = 2;",
    "x = 1;\n\n\n y = 2; z = 3;\n w = 4;",
    "if (x) print 1;\nelse\n print 2;",
    "if (x) if (y) print 1; else print 2;",
    "if (x) { if (y) print 1; } else print 2;",
    "while (x) if (y) print 1; else print 2;",
    "for (i=0: i<3: i++) for (j=0: j<3: j++) print i, j;",
    "for (:i<3:) print i;",
    "for (i=0, j=1: i<3: i++, j++) print i;",
    "do { x++; } until (x > 3);",
    "x = f(a, (b, c), d);",
    "x = obj.prop(1);",
    "x = K>>obj.prop;",
    "x = obj has attr; y = obj hasnt attr;",
    "x = a provides b; y = a ofclass b; z = a notin b;",
    "x = a .& b; y = a .# b; z = a -> b; w = a --> b;",
    "x = a && b || ~~c; y = a & b | ~c;",
    "x = a == b or c or d;",
    "x = a >= b; y = a <= b; z = a ~= b; w = a > b; v = a < b;",
    "x = a % b / c * d;",
    "{-say:val:K} {-my:1} {-label:Say}{-counter-up:Say}",
    ".{-label:Say}{-counter-up:Say};",
    "{-primitive-definition:repeat-through} {-primitive-definition:extremal<height} {-list-together:articled}",
    "{-by-reference:t}{-new:list of numbers}{-unknown-command:x:y}",
    "{-backspace}{-erase}{-copy:a:b}",
    "{some text} { spaced} {|piped}",
    "x = {-by-value:y} + 1;",
    "if ({-matches-description:x:y}) print 1;",
    # errors found only in emission
    "#ifdef X; print 1;",
    "#endif;",
    "#ifdef; print 1; #endif;",
    "#iftrue; print 1; #endif;",
    "#iftrue X; print 1; #endif;",
    "#ifndef WORDSIZE; print 1; #ifnot; print 2; #endif;",
    "#iftrue WORDSIZE >= 4; print 1; #endif; #iftrue WORDSIZE < 4; print 2; #endif;",
    "#iftrue #version_number == 8; print 1; #endif; #ifdef STRICT_MODE; print 2; #endif;",
    "x = glk(1);",
    "x = $FFFFFFFFFF;",
    "x = 99999999999;",
    "x = $$102;",
    "x = random(3) + child(o) + children(o) + parent(o) + sibling(o) + metaclass(o) + indirect(f, 1);",
    "x = external__fn(1, 2);",
    "x = o.m(1, 2, 3);",
    "x = o.call(1, 2, 3, 4);",
    "x = o.call(1, 2, 3);",
    "x = (o.p)(1);",
    "f(1, 2, 3);",
    "x = 'a' + 'bc' + \"text\";",
    "\"Print and return.\";",
    "x = obj has a; y = obj hasnt a; z = K>>obj.p; w = obj.p; v = obj provides p;",
    "x = (a, b, c);",
    "jump Away; .Away; print 1;",
    "@jz x ?Away; .Away;",
    "@ (x);",
    "objectloop (o ofclass K) { print o; } objectloop (o) print o;",
]
S = [
    "*1 == *2",
    "*1.frog == *2.frog",
    "*=-*1 = *2",
    "*%1 = *2",
    "*$1",
    "*#1 + *_2 + *+3 + *|4 + *?5 + *<6 + *^7 + *>8",
    "*1 *& *2",
    "*!1",
    "*1 *-",
    "a ** b",
    "*x",
    "-*1",
    "(*1 - 1)",
    "*1 - -1",
    "{-text} *1",
    "(+ x +) *1",
]
CRASHERS = {"read x;", "*!1", "-*1"}
T = [t for t in T if t not in CRASHERS]
S = [t for t in S if t not in CRASHERS]


def records(path):
    data = open(path, 'rb').read()
    i = 0
    while i < len(data):
        nl = data.index(b'\n', i)
        hdr = data[i:nl].decode().split()
        assert hdr[0] == '@@@@', (path, i, hdr)
        kind, line, fl, tl = hdr[1], int(hdr[2]), int(hdr[3]), int(hdr[4])
        j = nl + 1
        f = data[j:j + fl]
        t = data[j + fl:j + fl + tl]
        assert data[j + fl + tl:j + fl + tl + 1] == b'\n'
        i = j + fl + tl + 1
        yield kind, line, f, t


def rec(kind, line, f, t):
    f = f.encode(); t = t.encode()
    return f'@@@@ {kind} {line} {len(f)} {len(t)}\n'.encode() + f + t + b'\n'

seen = set()
harvested = []
for p in sys.argv[2:]:
    for r in records(p):
        if r not in seen:
            seen.add(r)
            harvested.append(r)
with open(sys.argv[1], 'wb') as o:
    for kind, line, f, t in harvested:
        o.write(f'@@@@ {kind} {line} {len(f)} {len(t)}\n'.encode() + f + t + b'\n')
with open(sys.argv[1], 'ab') as o:
    for i, t in enumerate(T):
        o.write(rec('T', 100 + i, 'crafted.i6t', t))
    for t in S:
        o.write(rec('S', 0, '', t))
    # inline phrase definitions, with and without {-block}
    for i, t in enumerate([
        "  print {X};  ",
        "@push {-my:trcount}; for (trcount=1: trcount<=3: trcount++)\n    {-block}\n@pull trcount;",
        "{-block}",
        "while (x) {-block}",
        "  ",
        "if (x) {-open-brace} {-block} {-close-brace}",
    ]):
        o.write(rec('P', 200 + i, 'crafted.i7', t))
        o.write(rec('P', 0, '', t))
