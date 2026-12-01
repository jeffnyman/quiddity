# Changes From Upstream

This file documents how Quiddity differs from the standard versions of Inform 7, Inweb, and Inform 6, as required by Section 4 of the Artistic License 2.0. The upstream versions Quiddity follows are listed in [NOTICE](NOTICE).

## Build and Tooling

- **Upstream snapshot without literate tooling.** `upstream/` holds the C source generated from the upstream literate sources, the files generated alongside it, and the compiler's run-time resources. The reference toolchain builds from these with a plain shell script (`upstream/build.sh`) instead of inweb-generated makefiles. The generated C itself is unchanged, except that `#line` paths that were absolute on the build machine are recorded relative to the inweb repository. Compiled kits and generated story output are byte-identical to an upstream build.
- **Modular C.** `oracle/` holds each tool's tangled C split into a shared header and one `.c` file per upstream module, built with CMake (`oracle/build.sh`). Code is moved, not changed; the additions are `extern` declarations for global variables, declarations for functions that upstream macros generate (`QUIDDITY_DECLARE_*`), and `#line` directives that keep every line's original `__FILE__` and `__LINE__`. Output is byte-identical to an upstream build.
- **Flat tool layout.** The snapshot build places all five tools in one `bin/` directory rather than upstream's per-tool `Tangled/` directories, using `inbuild`'s existing `-tools` option.

## C# Port

- **Foundation, in progress.** `src/Quiddity.Foundation` ports inweb's foundation module so far as text streams, formatted output, string manipulation, pattern matching, dictionaries, trees, text file reading, semantic version numbers, and the object registry. Linked lists and LIFO stacks are replaced by .NET's `List<T>` and `Stack<T>`; memory is managed by the .NET garbage collector, which keeps upstream's creation order and allocation IDs only for objects whose order can be observed; and module state lives in per-compilation objects instead of C globals. See [docs/architecture/porting-conventions.md](docs/architecture/porting-conventions.md). Observable behavior is unchanged.

## Behavior

_None yet._ Until parity with the reference compiler is reached, Quiddity's output is intended to be identical to upstream's.
