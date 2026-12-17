# The Z-Machine Test Interpreter as a Black Box

How the `dumb-frotz` interpreter that upstream's tests use writes its output, reads its input, and makes random numbers, as Ephemeris's terminal reproduces it.

This is a behavioral specification of the `dumb-frotz` interpreter (the build in
`inform6/Tests/Assistants/dumb-frotz/`, which reports itself as "DUMB-FROTZ V2.32R1"),
as used by upstream's test recipe:

    TZ=UTC LD_PRELOAD=fixtime.so dumb-frotz -w 1000 output.z8 < script.txt > a.txt 2>&1

with `time()` fixed at 1735689600 (2025-01-01 00:00:00 UTC). It was written **only from
experiments**: running the binary, its usage text (`dumb-frotz` with no arguments) and
its runtime help (typing `\help` as input; see `help.out`). No Frotz source was read.

Every rule cites the experiment that shows it. The experiments are in
`tests/Quiddity.Ephemeris.Tests/Data/terminal` as `NAME.inf` (Inform 6 source, compiled with
`inform6 -v8`, no library, or `-v3` for the Version 3 experiments, named `v3_*`), `NAME.in`
(stdin) and `NAME.out` (stdout and stderr, then `--- exit N`), with the story file `NAME.z8`
or `NAME.z3`. `manifest.txt` there lists the extra dumb-frotz
options of each (beside `-w 1000`), and `tools/ephemeris/capture-terminal.sh` records them
again from the reference build. Ephemeris's terminal (`src/Quiddity.Ephemeris/ZMachine/Terminal`)
implements these rules: `TerminalCasesTests` plays every experiment, and `PlayCases` plays the
536 corpus stories, comparing with these outputs and with the reference recordings byte for
byte. The helper programs this document names (the validation scripts and simulator, and the
random-number searches) were working tools of the investigation and are not kept.

Options used in experiments only to *observe* (never by the recipe): `-h N` (screen
height), `-R ln` (prefix each output line with its 2-digit screen row number, modulo 100),
`-R cn` (show the whole screen at every dump), `-R cm`, `-u N`, `-s N`, `-P`. The rules
below are for the recipe's configuration (no such options) unless stated.

Section 9 reports the validation: a simulator built from sections 1 and 3 predicts all
536 recorded Z-machine transcripts exactly.

---

## 1. Output model

### 1.1 The screen

R1.1. dumb-frotz keeps a character grid of **H rows by W columns**; with the recipe
H = 240 (default; `header.out`: header byte $20 = 240) and W = 1000 (`-w 1000`; wrapping
happens at column 1000, `wrap.out`). Rows are numbered 1..H from the top.

R1.2. Each cell holds a character, a reverse-video flag, and a **new** flag.
Text is never sent to stdout as it is printed; it is written into the grid, and the grid
is shown on stdout only at **dumps** (1.3, 1.4).

R1.3. Writing a character into a cell sets the cell's new flag when the character is
nonblank (not a space) and the cell's (character, reverse) pair changes. Writing a blank
never sets it. Consequences, each observed:
- rewriting the same text in the same style: not new (`spans.out` round r4: same "U4"
  over "U4"; `styles.out` r1: same text in bold; r3: same text in another color);
- the same text in reverse video over normal text: new (`newness.out` r4);
- blanking a row and writing the same text back before a dump: new (`newness.out` r2,
  r3 after `@erase_window 1`); changing then reverting before a dump: new (`newness.out` r1);
- reverse-video spaces over blanks: not new (`styles.out` r2);
- a space over a nonblank: not new (`spans.out` r6).
Bold, italic, fixed-pitch and colors are not part of a cell (see 4.1).

R1.4. When the lower window scrolls, rows move up together with their new flags
(`rows.out`: rows that only moved are not shown again; only rows holding text written
since the last dump are).

R1.5. Characters typed as line input are written into the grid (in the case typed, after
the prompt) **without** new flags (`rows.out`, `spans.out`: the input row `>a` is not
shown in the next dump unless it lies inside the printed range; `input2.out`: the echo
`>LOOK Around` keeps the typed case while the story receives `look around`).

### 1.2 What a dump prints

R1.6. Let **N** be the set of rows 2..H containing at least one cell with the new flag
(the cursor row included). **Row 1 never counts toward N** (`quit6.out`, `quit1.out`:
text only on row 1 at `@quit` prints nothing; `erase1.out`; `eofchar.out`;
`spans.out` -R cm). Let **C** be the row holding the cursor (the lower window's cursor, or
the upper window's if it is selected).

R1.7. An **input dump** (one made because input is about to be read, 1.4):
- if N is empty: print only the input line for row C (R1.10) (`charrow1.out` the
  second `K2?` dump; `eofchar.out`; `restart1.out` second prompt);
- otherwise: print row 1 as an ordinary line, then every row from min(N) to C in order,
  rows before C as ordinary lines (blank ones included) and row C as the input line
  (`spans.out` r1: rows 2..9 printed though only rows 2 and 5 changed; `blank1.out`: row
  2 blank and before min(N) is skipped, rows 3..6 blank or not are printed).

R1.8. Any **other dump** (intermediate, before a file-name prompt, final):
- if N is empty: print nothing at all (`quit6.out`; `erase1.out` "after erase" alone on
  row 1 is lost);
- otherwise: print row 1 as an ordinary line, then every row from min(N) to max(N)
  (`quitrange.out`: old text below max(N) is not printed; `quitgap.out`: an unchanged
  row between two changed rows is printed). Row C, if inside that range, is printed with
  type `]` (`quit2.out`, `quit3.out`, `quit7.out`); trailing blank rows below max(N) are
  not printed (`blank1.out` after input; `quit5.out`).

R1.9. After a dump every new flag is cleared, except after an input dump that printed only
the input line (N empty), which leaves the flags as they were and only restarts the
line-feed count (R1.14).

R1.9a. **Scrolling** marks every cell of the row that enters at the bottom as new, but a
row only counts toward N if one of its new cells is not blank. So a command typed on a
freshly scrolled bottom row (where its echo is the only text) is shown at the next dump
when the previous input dump printed only the input line, which is why, on a short
screen, typed commands appear in the output on alternate turns (`bottomecho.out`,
`v3_echo.out`).

R1.10. **Line formats.** Every printed line is: a type character, a space, then the
row's text.
- Ordinary line: type `' '` (so a line starts with two spaces), the row text with
  trailing blanks removed, then `\n`. A blank row prints as two spaces and `\n`
  (corpus: `  ` lines; `> >  ` where row 1 is blank, e.g. `cases/Dialogue.txt` line 47).
- Cursor row in a non-input dump: type `]`, trailing blanks removed, `\n`.
- Input line: the type character of the input kind (R1.11), a space, then the row's
  text **from column 1 up to the cursor, trailing spaces kept**, and **no newline**
  (corpus: `> Are you sure you want to quit? ` keeps the space after `?`; `> Loki > `).
  Whatever is printed next (the next dump, an interpreter message, or nothing at end of
  input) continues on the same physical line. Hence the corpus pattern
  `> >   Linda's Bunkhouse` = `"> "` + prompt `">"` + next dump's row 1 line
  `"  " + " Linda's Bunkhouse"` (Inform's status line starts with a space). After the
  final-question prompt `"> "` the same pattern has one more space: `> >    Cricket...`
  (`cases/LBW.txt`).
- Reverse video is not shown in any way (runtime setting "Reverse-Video mode NONE,
  Blanks reverse to ' '", `set.out`); reverse spaces are blanks and are trimmed.

R1.11. Input type characters (from the runtime help, `help.out`, and observed):
`>` untimed line input (all corpus prompts); `}` line input with preloaded text
(`input.out` `} Pre>abc`; `more1.out`); `)` untimed `@read_char` (`input.out`,
`charrow1.out`); `T` timed line input and `t` timed `@read_char` (`input.out`); `D`
timed preloaded (from help; not observed).

### 1.3 Row 1 example

In an Inform 7 game row 1 is the status line, so every dump that shows anything new
starts by re-showing it: this is why each turn of a corpus transcript begins with the
status line right after the previous prompt. In a story with no status line, row 1 is
the top lower-window row and is re-shown at each such dump (`read1.out`: `> >  Hello.`;
`basic/BIP-AdaptiveText.txt` line 242 repeats the then-top row at the final dump).

### 1.4 When dumps happen

R1.12. **Before line input** (`@aread`): an input dump, then one line is read from stdin.

R1.13. **Before `@read_char`**: keys come from stdin one line at a time. When a
`@read_char` needs a key and the current line is used up, an input dump is made and the
next line is read. A non-empty line yields its characters one per `@read_char` (its line
terminator yields nothing); an **empty line yields 13** (`input.out`: lines `ab`, ``,
` x...` give 97 98 13 32 120 ...; `charrow1.out`). No dump happens while keys remain in
the current line (`input.out`: one dump per stdin line).

R1.14. **Intermediate dumps**: dumb-frotz counts line feeds in the lower window since the
last dump (of any kind): every newline printed in the lower window, every line break made
by word wrapping (`wrapdump.out`), and the line feed that ends a line input (the Enter).
When the count reaches **(height of the lower window) - 1**, a non-input dump is made
(R1.8) and the count restarts. The lower window's height is H minus the upper window's.
- `read2.out` (-h 5, no upper window): dump after 4 line feeds; `read2_h3.out` (-h 3):
  after every 2; `more1.out` (-h 10, 3-row upper window): after every 6, counting the
  Enter (`B1`..`B5` plus Enter = 6).
- With the recipe: 239 with no upper window (`basic/BIP-AdaptiveText.txt`: 239 lines,
  then the next dump), **238 once Inform's 1-row status window exists**.
- Line feeds printed in the upper window do not count (`upperfeed.out`).
- "[MORE]" prompts are never shown ("More Prompts OFF", `set.out`).
Validated: 160 intermediate dumps at -h 20 and 1,295 at -h 7 over 29 corpus stories all
occur exactly at this count (section 9).

R1.15. **Before a file-name prompt** (`@save`, `@restore`, `@output_stream 2`): a
non-input dump, then the prompt (3.5).

R1.16. **At the end of the program** (`@quit`, or returning from the main routine,
`quit4.out`): a final non-input dump (R1.8), then exit with status 0.

R1.17. **Pending text at `@quit`**: with buffering on (the default), characters printed
since the last space or newline are held back and are **discarded** by `@quit`: `"A^Bye"`
then `@quit` shows nothing of "Bye" (`quit1.out`, `quit6.out`, `quit9.out`, `quit10.out`),
while `"A^Bye "` shows `] Bye` (`quit7.out`) and with `@buffer_mode 0` the text is shown
(`quit2.out`). Switching windows flushes held text into the grid (`quit3.out`).
Inform 7 stories end their output with a newline, so the corpus never shows this.

R1.18. **Clearing the screen loses text that was never dumped** (`erase1.out`,
`restart1.out`: "Restarting now" is never shown). There is no dump before an erase.

### 1.5 End of input and exit

R1.19. If stdin is at end of file when a line (or a new key line, or a file name) is
needed, dumb-frotz exits **immediately with status 0**, after the input dump (so the
output ends with the input line and no newline) and without any further dump
(`read1.out`: `> Next>` then end; every corpus transcript ends with `> >`, or
`> > ` for the final question, `> Loki > `, followed by the recipe's own newline).

R1.20. A last stdin line without a newline terminator is treated as end of file: it is
not used (`eofpartial.out`: "abc" with no newline is ignored, the program exits at that
read).

### 1.6 Other things written to stdout or stderr

R1.21. `@sound_effect 1` writes `[HIGH-PITCHED BEEP]\n` and `@sound_effect 2` writes
`[LOW-PITCHED BEEP]\n` to **stdout immediately**, not through the grid, so they appear
before any not-yet-dumped text (`streams.out`). Other effect numbers print nothing.

R1.22. Fatal errors write `\nFatal error: MESSAGE\n` to **stderr** and exit with status
1 without dumping the grid (`errors.out`: "Division by zero"; `overflow.out`: "Text
buffer overflow"). Runtime messages are on stderr too, e.g.
`DUMB-FROTZ: unknown escape char: y` / `Enter \help to see the list` (`input.out`).

R1.23. Ordering of the two streams in a combined capture: stdout is block-buffered (the
recipe redirects it to a file), stderr is not, so stderr text appears before stdout text
not yet flushed (`overflow.out`: the error precedes the `-R` message). The corpus has no
stderr output, so only stdout matters for parity.

---

## 2. Screen geometry and header

R2.1. Header values seen by a story (`header.out`, `-w 1000`, default height):

| Byte(s) | Value | Note |
|---|---|---|
| $01 Flags 1 | story's value OR $80 | $00 becomes $80 (`header.out`); $FF stays $FF (`header_patched.out`, made by `patchflags.sh`) |
| $10 Flags 2 | story's value AND $FE57 | $FFFF becomes $FE57 (`header_patched.out`): clears pictures $08, mouse $20, sound $80, menus $100; keeps transcript $01, fixed $02, redraw $04, undo $10, colors $40. Inform 7 stories have $0050, which is kept |
| $1E interpreter number | 1 | `-I` changes it |
| $1F interpreter version | 70 ('F') | |
| $20 screen height (lines) | 240 | |
| $21 screen width (chars) | 232 | = 1000 mod 256 |
| $22 width in units (word) | 232 | |
| $24 height in units (word) | 240 | |
| $26, $27 font width, height | 1, 1 | |
| $2C, $2D default background, foreground | 0, 0 | |
| $32, $33 standard revision | 1, 0 | |

The rest of the header is the story's own (bytes listed in `header.out`). The header
extension table is untouched (`flags2.out`: 3 0 0 0). Inform 7's status line uses the
width 232, so its right-hand text ends near column 230 (corpus `cases/Chapter8.txt`).

R2.2. The lower window's cursor starts at row 1, column 1 (`header.out`: after 28 lines,
`@get_cursor` gives row 29).

R2.3. Word wrapping: text is wrapped at word boundaries to width W, buffered or not
(`wrap.out`): a line of exactly W characters followed by a newline takes one row; a space
that falls at the end of a row is dropped, as are spaces that would start the next row;
a word that does not fit moves whole to the next row.

R2.4. A single run of 199 or more non-space characters printed with buffering on is a
fatal "Text buffer overflow" (`buflimit.out`: 198 is fine; `overflow.out`).

---

## 3. Windows

R3.1. `@split_window n` makes rows 1..n the upper window **without clearing them**: lower
text already there stays until overwritten (`upper.out`: `LoweRow2`, `split2.out`). If the
lower cursor is inside the new upper window it moves to row n+1, column 1 (`upper.out`:
"Lower 3" goes to row 4; `split2.out`). `@split_window 0` and shrinking leave the lower
cursor where it is (`upper.out`, `split2.out`).

R3.2. `@set_window 1` selects the upper window; `@set_cursor row col` positions within it
(1-based). Text there overwrites cells in place. `@get_cursor` reports rows relative to
the top of the current window (`split2.out`: lower cursor on screen row 6 under a 4-row
split reports row 2).

R3.3. Upper-window newlines (`upperfeed.out`, an edge case not used by Inform 7): nine
lines printed from row 1 of a 3-row upper window leave rows 1..3 as `u7 u8 u9`, and
they do not count toward intermediate dumps (R1.14).

R3.4. `@erase_window 1`: blanks the upper window. `@erase_window 0`: blanks the lower
window and puts its cursor at its top-left. `@erase_window -1`: unsplits and blanks the
whole screen, cursor to row 1 (`upper.out`, `upper_s.out` shows the screens).
`@erase_window -2`: blanks the whole screen, keeps the split (`upper.out`).
`@erase_line 1`: blanks from the cursor to the end of the row (`upper.out`: "abcdef"
erased from column 3 leaves "ab"). `@restart` clears the screen (R1.18; corpus
`cases/LBW.txt` after "restart": the whole opening is shown again because the rewritten
rows are new after the clear).

R3.5. The lower window scrolls only its own rows; upper rows stay (`more1.out`: "Status"
stays on row 1 while rows 4..10 scroll).

---

## 4. Styles, characters, encoding

R4.1. `@set_text_style` (bold, italic, fixed, reverse) and `@set_colour` change nothing
in the output (`styles.out`); reverse matters only for newness (R1.3).

R4.2. Output encoding is **ISO 8859-1 bytes** (`unicode.out`, see the bytes with `od`):
- ZSCII 155..223 print as their Latin-1 characters (ä = $E4, ... ¿ = $BF; `@'e` = $E9);
  ZSCII extra characters with no Latin-1 form (`@oe`) print as `?`; undefined ZSCII codes
  such as 251 print `?`.
- `@print_unicode c` prints byte c for 160 <= c <= 255 and for printable ASCII, and `?`
  for c > 255. `-P` made no difference in this test (`unicode_P.out`).
- ZSCII/Unicode 9 (tab) prints one space; ZSCII 11 prints two spaces; 13 is a newline;
  0, 24 and 127 print nothing.
R4.3. `@check_unicode`: 3 for A (65) and é (233); 0 for α (945) and 中 (20013)
(`header.out`).
R4.4. `@set_font` returns the previous font for 1, 0 (unavailable) for 2, 3, 4, 5, and
for 0 returns the current font (1) (`header.out`).
R4.5. The corpus contains only ASCII (checked: no byte outside 32..126 in any Z
transcript).

---

## 5. Input details

R5.1. Line input: the story's buffer receives the line **lower-cased**; spaces, leading
and trailing, are kept (`input2.out`: `  two  spaces  `). The terminating character
returned is 13. The text buffer's maximum length (byte 0) was **not enforced**
(`input2.out`: 26 characters returned into a buffer declared for 10). The screen echo
keeps the typed case (R1.5).

R5.2. Preloaded input: characters already in the buffer are taken as typed; the line
read from stdin is appended (`input.out`: "abc" + "xyz" = "abcxyz"); type `}`.

R5.3. Timed input never times out when stdin is a file (`input.out`: the timer routine
never runs; `T`/`t` type characters). The runtime help explains that time is only
"advanced" by `\w`/`\t` escapes or real time ("speed factor 1").

R5.4. Lines starting with or containing `\` are runtime escapes (`help.out`), for example
`\\` backslash, `\[` escape (27), `\<` `\>` `\^` `\.` cursor keys (131, 132, 129, 130 as
`@read_char` codes, `input.out`). An unknown escape prints a stderr message and the rest
of that line is discarded (`input.out`). No corpus script contains a backslash, a tab, a
CR, or a non-ASCII byte.

---

## 6. Save, restore, undo, restart, transcript

R6.1. `@save` and `@restore` first make a non-input dump (R1.15), then write
`Please enter a filename [DEFAULT]: ` to stdout (no newline) and read one stdin line as
the file name. DEFAULT is `story.sav` at first, then the last name given (`save.out`).
The next dump continues on the same output line, like after an input line. At end of
file the program exits with status 0 (R1.19). `@save` returns 1 on success, 0 if the
file cannot be written; `@restore` returns 2 in the restored game, 0 if the file is
missing (`save.out`). The save format is not specified here (not observable in output).

R6.2. `@output_stream 2` prompts the same way with default `story.scr` and copies the
story's text (without dumb-frotz's line prefixes) to the file (`streams.out`). The
transcript is word wrapped at **80 columns**, whatever `-w` says: a word that would pass
column 80 begins a new line and the spaces before it are dropped, except spaces just
before the player's input, which are kept if they fit; the input then wraps as a word
does (PunyInform's tests, below in section 9: `test1` and `test-fullscore`).
`@output_stream 3` and `-1`/`1` work as the standard says (`streams.out`).

R6.3. `@save_undo` returns 1, and 2 when returned to by `@restore_undo`; `@restore_undo`
returns 0 when nothing is saved. At least 25 levels are kept by default (`undo.out`);
`-u 3` keeps 3 (`undo_u3.out`). Undo does not rewind the random number generator
(`random3.out`).

R6.4. `@restart` clears the screen (R3.4) and reseeds the random generator as at start
(R7.2), so a restarted game sees the same random numbers again (`random3.out`).
`@verify` succeeds; `@piracy` branches as genuine (`save.out`).

---

## 7. Random numbers

R7.1. **Generator.** A 32-bit state A (unsigned, arithmetic modulo 2^32). Each draw:

    A = 0x015A4E35 * A + 1
    r = (A >> 16) & 0x7FFF

and `@random range` (range > 0) returns `r % range + 1`.

R7.2. **Seeding at start.** A = time() & 0x7FFF, that is, the low 15 bits of the Unix
time. With the recipe's fixed time 1735689600 ($67748580), **A = 1408**, and the first
draws of `@random 32767` are 28847 24377 9681 9789 1073 10437 14454 4474 20189 2629
(`random1.out`). Checked with a time() shim set to 10 other values (0, 32767, 32768,
65535, 65536, 1000000, 2147483647, ...): A = time & 0x7FFF matched each time, and
time & 0xFFFF did not (`rngsim.c`, `fixtime_any.c`). A brute-force search over all 2^32
states (`rngsearch.c`) found only 1408 and 1408 + 2^31 (bit 31 never reaches the
output). `-s N` sets A = N (`random1.inf` with `-s 1` gives 347 131 10983 ...).

R7.3. **`@random 0`** reseeds exactly as at start (A = time & 0x7FFF) and returns 0
(`random1.out`, `random2.out`: the sequence restarts at 28847). `@restart` does the
same (R6.4).

R7.4. **`@random -n`** (returns 0):
- n < 1000: **counter mode**: the k-th following draw (k = 1, 2, ...) yields
  c = ((k - 1) mod n) + 1, and `@random range` returns `(c - 1) % range + 1`. So with
  n = 5 and range 10: 1 2 3 4 5 1 2 ...; with n = 999 and range 10: 1..10, 1, 2, ...,
  and the next draws with range 32767 give 13 14 15 ... (`random2.out`).
- n >= 1000: A = n, and draws use R7.1 (n = 1408 continues exactly as the startup
  sequence; n = 32768 for `@random -32768`).
`rngmodel.c` is an independent implementation of R7.1..R7.4 whose output is identical to
`random2.out`.

R7.5. Nothing else observed consumes random numbers.

---

## 8. Other behavior a story can trigger

R8.1. Object 0 in `get_parent`, `get_child`, `test_attr`, `get_prop`, `insert_obj`:
no message, results 0/false, execution continues (`errors2.out`). `print_obj 0` printed
three spaces in that story (memory-dependent; not relied upon). Calling address 0
returns 0. Division by zero is fatal (R1.22).

R8.1a. `print_obj` of an object whose short name is empty (no Z-characters, or a name
length of 0) prints `object#N`, N the object's number, in Version 3 and Version 5
alike; so does the Version 3 status line (`v3_status.out`).

R8.2. `@verify` succeeds and `@piracy` branches (R6.4).

---

## 9. Validation

1. **Rebuilt corpus equals recordings.** `validate/runall.sh` rebuilt all 536 Z stories
   from `~/recap/auto/Z/*-fmt/CASE.inf` and replayed them as the recipe does: all 536
   outputs are byte-identical to `tests/Quiddity.Compiler.Tests/Data/play/{basic,cases}`.
2. **Simulator.** `validate/sim.py` takes only (a) the true screen contents at each dump,
   from a run with `-R cn -R ln` (whole screen, row numbers; no compression), and (b) the
   script, and applies sections 1 and 3 (newness from cell changes, rows min(N)..C,
   row 1 first, blank-row rules, input line formatting, end of input, the screen clear
   at RESTART) to predict the default output. Result (`validate/simall.sh`):
   **536 of 536 transcripts predicted exactly.** The 10 intermediate dumps in the corpus
   (in BIP-AdaptiveText, BIP-RegExp2, BIP-TableSort, ConcealControl, ConcealExperiment,
   FastRouteFinding1) all occur at the count R1.14 predicts where it can be measured
   (4; the other 6 follow a full-screen scroll, which hides the count).
3. **Small screens.** `validate/height.sh H` replays 30 stories (all Z cases with
   `--S.txt` scripts plus long and unusual ones) at -h 20 and -h 7. The simulator
   predicts 29 of 30 at -h 20 and 27 of 30 at -h 7, and every intermediate dump whose
   line-feed count can be measured (160 at -h 20, about 1,290 at -h 7) occurs exactly at
   (lower height - 1). The failures are limits of the simulator's reconstruction of the
   screen, not of the rules: Chapter9's boxed quotation makes a multi-row upper window,
   which the simulator (assuming rows 2..H scroll) cannot model; in Chapter14 and
   Chapter17 at -h 7, identical repeated lines in a 6-row window make the scroll amount
   between two snapshots ambiguous, so the simulator misjudges which rows are new. At
   H = 240 all of these are predicted exactly.
4. **PunyInform's tests.** Its 58 test programs (`tests/Quiddity.Compiler.Tests/Data/punyinform`,
   from the release `upstream/inform6-libraries` pins), compiled for Versions 3 and 5 and
   played with their command scripts (`tools/ephemeris/capture-punyinform.sh`): Ephemeris
   prints the same output and writes the same transcript file for all 116 (`PunyInformCases`).
   114 of the transcripts are PunyInform's own expected transcripts apart from the banner.
5. **Unusual corpus lines explained by hand:** `> >  ` (row 1 blank: Dialogue,
   OpeningBeatAgain); `> > ` and `> >    Cricket History Museum` (final-question prompt
   `"> "`: C9ScenesPastTenseActions, Chapter12, NegativeUnitLiterals, LBW); `> Loki > `
   and `> Surt >    Burning: ...` (story prompt "Loki >", status line with right-hand
   text at width 232: Chapter8); the reprint of the whole opening after a boxed
   quotation (Chapter9 lines 71-90: rows 2-3 of a new 3-row upper window change, so
   everything from row 2 to the cursor is printed); the repeated line 242 of
   BIP-AdaptiveText (intermediate dump after 239 lines, row 1 re-shown at the final
   dump); LBW's RESTART (screen cleared, all rows new); `** take boots` lines (Inform's
   "Use command line echoing", not the interpreter).

---

## 10. Uncertain or not settled

- Whether a blank written over a new cell clears its new flag (R1.9a only says that
  blank new cells don't count).
- Text to the right of the cursor on an input row (the input line prints up to the
  cursor; whether anything beyond is shown elsewhere was not tested).
- Upper-window newline and wrapping behavior beyond R3.3; `@set_cursor` in the lower
  window; cursor positions beyond the window.
- The default number of undo levels (at least 25).
- What a dump does when the cursor row is above some new row (not reachable by Inform 7).
- An intermediate dump whose N is empty (only blank lines printed): assumed to print
  nothing and restart the count.
- The default save/transcript file names when the story file has another name (always
  `story.sav` / `story.scr` here); the save file format.
- `-P` showed no effect; `print_obj 0` output is memory-dependent.
- Block size of stdout buffering for the stderr/stdout interleaving (R1.23).

---

## 11. Version 3

Version 3 stories (`inform6 -v3`; PunyInform's usual target) differ as follows.

R11.1. **Header.** Flags 1 is the story's own with bit 5 (screen splitting available)
set; if the story's bit 0 is set, dumb-frotz stops with `Fatal error: Byte swapped story
file`. Flags 2 has bits 3 and 4 cleared. The standard revision is 1.0, and nothing from
$1E on is written (`v3_header.out`).

R11.2. **Line types are off.** The runtime settings say `Line-Type display OFF`, and
lines are printed with no type character or the space after it: an ordinary line is the
row's text alone, and the input line is the row's text up to the cursor. With `-R ln` a
line is the row number, a space, then the text (`v3_status.out`, `v3_input.out`,
`v3_upper.out`).

R11.3. **Status line.** Row 1 is the status line, drawn when the story reads a line and
at `@show_status`. From column 1 it shows a space and the short name of the object in
the first global; on the right, from a width of 55, `Score: S` padded to 16 characters
then `Moves: M` starting 30 columns from the right edge, or `Time: HH:MM am` (hours
right aligned in 2, on a 12-hour clock where 0 is 12, pm from 12) starting 20 columns
from the right. Below a width of 55 they are `S: S` padded to 7 then `M: M`, or the time,
both starting 15 columns from the right (`v3_status.out`, `v3_status_w80.out`,
`v3_narrow.out`, `v3_time.out`, `v3_time_w40.out`). Score and moves are signed 16-bit
numbers; hours are taken as unsigned, and minutes are printed as C's `%02d` would print a
signed number (`-5`, `1000`). A name that reaches the right-hand text, a width below 20,
or a short-form number of 5 or more characters makes dumb-frotz stop responding, so no
rule is recorded for them; Ephemeris cuts the name short. If the first global is 0, the
name read is what lies where object 0's entry would be (`v3_noloc.out`).

R11.4. **Windows.** The upper window begins at row 2, below the status line, and can be
at most H - 1 rows. `@split_window` with a nonzero height clears the upper window. The
lower window's cursor starts on the bottom row, H, and the lower window is
H - 1 - (upper window height) rows, which sets the intermediate dump count of R1.14
(`v3_upper.out`, `v3_dumps.out`: a dump after every 4 line feeds at -h 6).

R11.5. **Input.** `sread` shows the status line, then reads a line. The text buffer's
maximum length is byte 0 minus 1, though dumb-frotz does not enforce it; the text is
stored from byte 1 followed by a 0 byte, and the parse buffer is always filled
(`v3_input.out`).

R11.6. **Save and restore** prompt as in R6.1, and branch rather than store; a restored
game continues from the save's branch (`v3_save.out`). Restart begins again as in R6.4
(`v3_restart.out`).
