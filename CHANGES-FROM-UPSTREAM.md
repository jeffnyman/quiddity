# Changes From Upstream

This file documents how Quiddity differs from the standard versions of Inform 7, Inweb, and Inform 6, as required by Section 4 of the Artistic License 2.0. The upstream versions Quiddity follows are listed in [NOTICE](NOTICE).

## Build and Tooling

- **Upstream snapshot without literate tooling.** `upstream/` holds the C source generated from the upstream literate sources, the files generated alongside it, and the compiler's run-time resources. The reference toolchain builds from these with a plain shell script (`upstream/build.sh`) instead of inweb-generated makefiles. The generated C itself is unchanged, except that `#line` paths that were absolute on the build machine are recorded relative to the inweb repository. Compiled kits and generated story output are byte-identical to an upstream build.
- **Modular C.** `oracle/` holds each tool's tangled C split into a shared header and one `.c` file per upstream module, built with CMake (`oracle/build.sh`). Code is moved, not changed; the additions are `extern` declarations for global variables, declarations for functions that upstream macros generate (`QUIDDITY_DECLARE_*`), and `#line` directives that keep every line's original `__FILE__` and `__LINE__`. Output is byte-identical to an upstream build.
- **Flat tool layout.** The snapshot build places all five tools in one `bin/` directory rather than upstream's per-tool `Tangled/` directories, using `inbuild`'s existing `-tools` option.

## C# Port

- **Foundation, in progress.** `src/Quiddity.Foundation` ports inweb's foundation module so far as text streams, formatted output, string manipulation, pattern matching, dictionaries, trees, text file reading, semantic version numbers, the object registry, pathnames and filenames, directory scanning, error messages, the debugging log, locales, command-line parsing, the clock, JSON, methods, HTML and HTML entities, and Markdown (parsing, rendering, and all variations including Inform-flavoured Markdown). Linked lists and LIFO stacks are replaced by .NET's `List<T>` and `Stack<T>`; memory is managed by the .NET garbage collector, which keeps upstream's creation order and allocation IDs only for objects whose order can be observed; and module state lives in per-compilation objects instead of C globals. See [docs/architecture/porting-conventions.md](docs/architecture/porting-conventions.md).
- **File operations.** Copying, deleting, and synchronizing files and directories use .NET's file APIs on every platform, where upstream runs `cp`, `rm` and `rsync` through the shell on POSIX systems.
- **Fatal errors** end the run by throwing an exception that the tool's entry point turns into the same exit code (2, or 1 after a custom internal-error handler), instead of calling `exit` mid-run.

## Behavior

Until parity with the reference compiler is reached, Quiddity's output is intended to be identical to upstream's on Linux, the platform of the reference build. The following differences concern other platforms, or cases where upstream's behavior is unspecified.

- **Paths are written with `/` on every platform.** Upstream's Windows build writes `\`. Quiddity writes paths as the reference build does, so its output does not depend on the host; on Windows it still accepts `\` as a folder separator when reading paths.
- **The platform locale is UTF-8 everywhere.** Upstream's Windows build defaults the shell and console encodings to ISO Latin-1. Either can still be chosen with `-locale`.
- **Case-insensitive file opening** (used when looking for extensions) applies its matching on every platform; upstream skips it on Windows, whose file systems are case-insensitive anyway.
- **Unterminated Markdown link titles.** Upstream's Markdown parser never terminates on a link whose title is not closed, such as `[a](b "c` (verified with the reference build's `foundation-test`, which hangs). Quiddity reports an internal error instead. Since Inform reads extension documentation as Markdown, upstream `inform7` would hang on such documentation.
- **Ties in sorted listings.** Where upstream sorts with `qsort` and names can compare equal ignoring case (directory listings, `-help` output), Quiddity breaks the tie by code point, so the order is always deterministic.
