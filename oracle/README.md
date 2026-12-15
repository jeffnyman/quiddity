# Modular C Oracle

This directory holds the reference toolchain as ordinary modular C: each tool's single tangled file from `upstream/src/` split into a shared header and one `.c` file per upstream module, built with CMake.

Its job is to be the **oracle** for the C# port. It behaves exactly like the upstream compiler (verified byte for byte), but unlike the tangled originals, which arrive as one enormous file per tool, it can be read module by module and instrumented with dump points. That's what let each layer of the C# port be compared against it in isolation, before the next layer was started.

It's also, as a side benefit, a complete Inform 10.2 that builds from plain C with CMake.

## Layout

```
oracle/
  CMakeLists.txt         builds inform7, inter, inbuild, inblorb, and inform6
  build.sh               CMake build plus staging (resources and kits)
  regenerate.sh          re-split every tool from upstream/src
  split.cs               the splitter (a .NET 10 file-based program)
  modgraph.cs            derives the module dependency graph from a tool's split
  inform7/               inform7.h plus one .c per module: foundation.c, literate.c,
                         words.c, syntax.c, ..., if.c, multimedia.c, index.c,
                         main.c (the tool's own chapters), tangled.c (see below)
  inter/  inbuild/  inblorb/   the same, for each of the other tools
```

Inform 6 is already plain modular C, so CMake builds it directly from `upstream/src/inform6/`.

Each tool keeps its own copy of the modules it shares with other tools (`foundation`, `literate`, `words`, and so on). The copies aren't interchangeable: inweb numbers enumerations and text literals across the whole program, so the same module tangles slightly differently in each tool.

## How the Split Works

`split.cs` reads a tangled file and sorts every top-level construct into one of two places:

- **The header** (`<tool>.h`) keeps everything that isn't a definition, in its original order: includes, macros, types, prototypes, and conditional blocks. Each global variable that moves out leaves an `extern` declaration in its place.
- **The module files** receive every function definition and global variable definition, assigned to the module whose `.w` source the code came from (read from the `#line` directives), in their original order.

A few details matter for getting it right:

- **`__FILE__` and `__LINE__` are preserved exactly.** Every moved block is preceded by a `#line` directive giving its original position, and the header picks up again with one after each removal. Upstream writes `__FILE__` into the Inform 6 it generates (in `#OrigSource` lines), so without this the output wouldn't match.
- **Macro-generated definitions.** Top-level calls such as `DECLARE_CLASS(parse_node)`, `MAKE_ANNOTATION_FUNCTIONS` and `COMPILE_WRITER` expand to function definitions that the single-file original never needed to declare. They move to their module like any other definition, and the header declares what they define through `QUIDDITY_DECLARE_*` macros written at the top of each header, which mirror the signatures in upstream's macro definitions. If upstream ever changes those macros, the mirrors in `split.cs` have to change with them.
- **Program-wide generated code** (`tangled.c`). inweb emits the text-literal globals (`TL_IS_*`), Preform's internal variables (`*_NTMV`), and their registration functions (`Inweb_InC_register_*`) without `#line` directives of their own, so they're collected in `tangled.c` rather than credited to whichever module happened to come before them.
- **Conditional compilation.** A definition inside `#ifdef` blocks is moved together with the equivalent `#if` conditions.
- **Accounting.** The splitter checks that every line of the tangled file ends up in exactly one place, and stops with an error on any construct it doesn't recognize.

The split is deterministic: running `regenerate.sh` on an unchanged snapshot reproduces these files exactly. `regenerate.sh` needs the .NET 10 SDK, and works on Windows or in WSL.

## Building and Verifying

On Linux (including WSL), with CMake 3.20 or later and `clang`:

```sh
oracle/build.sh [output-dir]                                  # default: oracle/build (git-ignored)
upstream/check.sh <output-dir> <reference-tree> [count|all]   # parity against the reference build
```

`build.sh` produces the same layout as `upstream/build.sh`, and both share `upstream/stage.sh` for installing resources and building kits.

The compiler flags match upstream's makefiles. The modular build reports two `-Wreturn-type` warnings per tool that the single-file build doesn't. When a function ends with a call to `internal_error`, clang can only see that the error handler never returns if the handler's body is in the same translation unit. The compiled code isn't affected otherwise, as the parity check confirms.

## Module Graph

`modgraph.cs` reads one tool's split and reports which modules depend on which, separating hard dependencies from grammar references, opaque structure pointers, and hooks. Its output, and the porting order taken from it, are in [`docs/architecture/module-graph.md`](../docs/architecture/module-graph.md).

## Editing

The files here are generated, but they're meant to be worked with: adding dump points for layer-by-layer comparison is the whole reason the oracle exists. Keep any instrumentation in a form you can reapply after a regeneration (as patches, say, or guarded by a macro), because moving to a new upstream commit regenerates these files from scratch.
