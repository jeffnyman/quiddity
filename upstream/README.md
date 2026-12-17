# Upstream Snapshot

Inform is a literate program. Its source is written as prose and code woven together, and a tool called inweb "tangles" that into the C that actually gets compiled. This directory holds a self-contained snapshot of that tangled C, plus the resources the compiler reads at run time. With it, you can build and run the reference `inform7`, `inter`, `inbuild`, `inblorb` and `inform6` without inweb, intest, or any upstream checkout at all.

It's the baseline everything else in Quiddity is measured against. Nothing here is edited by hand: `extract.sh` regenerates the whole snapshot.

## Contents

| Path | What it is |
|---|---|
| `src/inform7/inform7.c` | Tangled C for the compiler, including the `foundation` and `literate` modules from inweb. |
| `src/inform7/Syntax.preform` | The Preform grammar, generated while tangling from the `<nonterminal> ::=` definitions in the sources. |
| `src/inform7/inform7_clib.c`, `.h` | The runtime library for the C code-generation target, also generated while tangling. |
| `src/inter/inter.c`, `src/inter/Syntax.preform` | Tangled C for `inter`, and its (small) Preform grammar. |
| `src/inter/Pipelines/` | Pipeline files `inter` loads from beside its own executable. |
| `src/inbuild/inbuild.c`, `src/inbuild/Syntax.preform` | Tangled C for `inbuild`, and its Preform grammar. |
| `src/inblorb/inblorb.c` | Tangled C for `inblorb`. |
| `src/inform6/` | The Inform 6 compiler: plain C, copied as is, with its `licence.txt`. |
| `inform6-libraries/` | The Inform 6 libraries Quiddity includes for Inform 6 programs, each unmodified from a release: the Inform 6 Library (`standard/`) and PunyInform (`punyinform/`), with their licenses. `libraries.json` records the release each came from. `extract.sh` doesn't touch them: `tools/inform6-libraries/update.py` brings in new releases, and a weekly workflow runs it and opens a pull request when there's one. |
| `src/glulxe/`, `src/cheapglk/` | The Glulx interpreter and the Glk library that upstream's tests play Glulx stories with (`inform6/Tests/Assistants/dumb-glulx`), copied as is with their MIT licenses: the sources that Ephemeris ports. Only the files ported are copied. |
| `Internal/` | The compiler's run-time resources: built-in extensions, kit sources, HTML templates, pipelines, and other files (tracked upstream files only). |
| `resources/` | What upstream builds the Inform apps from (tracked upstream files only): the manuals Writing with Inform and The Recipe Book with their examples, the Advice pages, the Outcome Pages shown when a build fails, images for the manuals and the index, two sample projects, and the change logs. `inbuild` turns the manuals, Outcome Pages and Advice pages into HTML; the tests check that Quiddity's `quiddity-inbuild` does so byte for byte. |
| `PROVENANCE` | The exact upstream commits the snapshot was taken from. |

The `#line` directives in the tangled C point back to the literate source (the `.w` files) each line came from. Paths inside the Inform repository are kept exactly as tangled (for example `inter/final-module/...`). That matters more than it might seem: they set `__FILE__`, and upstream writes `__FILE__` into the code it generates, so changing them would change the output. Paths into inweb are recorded as `inweb/...`.

## Building

On Linux (including WSL), with `clang` or `cc`:

```sh
upstream/build.sh [output-dir]        # default: upstream/build (git-ignored)
```

This compiles the five tools into `<output-dir>/bin/`, installs the generated files into a copy of `Internal/`, and builds the seven kits (24 compiled kit files) with `inbuild` and `inter`. The compiler flags follow upstream's makefiles.

To compile a story with the result:

```sh
<output-dir>/bin/inform7 -internal <output-dir>/Internal -format=Inform6/32 -source story.txt -o auto.inf
<output-dir>/bin/inform6 -wE2G auto.inf story.ulx
```

## Verifying

```sh
upstream/check.sh <output-dir> <reference-tree> [count|all]
```

This compares the snapshot build against the original reference build. It checks every compiled kit byte for byte, and then, for a sample of upstream's own test cases (or all of them), the generated Inform 6 source and the resulting Glulx story file, or, for cases that are expected to fail, the problem messages.

## Regenerating

[docs/upstream-updates.md](../docs/upstream-updates.md) describes the whole procedure for moving to new upstream commits. For the snapshot itself: build a reference tree (inweb, intest, and inform checked out side by side at the new commits and built with their `scripts/first.sh`), check out the Inform 6 repository at the commit matching Inform's bundled copy, then:

```sh
upstream/extract.sh <reference-tree> <inform6-repo>
```

Then rebuild, rerun `check.sh` with `all`, and update `NOTICE` and the reference table in the project documentation.

## Upstream Quirks Worked Around Here

The snapshot build reproduces these rather than fixing them. They're candidates for simplifying in Quiddity:

- `inter` loads pipelines from `Pipelines/` beside its executable, while `inform7` loads them from `Internal/Pipelines`. The two sets overlap.
- When `inbuild` runs `inter` to build a kit, it passes no `-internal`, so `inter` falls back to the relative path `inform7/Internal`. That's why the kit build runs from a directory where that path resolves.
- Compiled kits record the paths of their source files, so kits have to be built with the same relative paths as upstream to be byte-identical.
- `inbuild` exits successfully even when a kit fails to build, so `build.sh` checks the kit files directly.
