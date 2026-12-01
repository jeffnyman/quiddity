# Changes From Upstream

This file documents how Quiddity differs from the standard versions of Inform 7, Inweb, and Inform 6, as required by Section 4 of the Artistic License 2.0. The upstream versions Quiddity follows are listed in [NOTICE](NOTICE).

## Build and Tooling

- **Upstream snapshot without literate tooling.** `upstream/` holds the C source generated from the upstream literate sources, the files generated alongside it, and the compiler's run-time resources. The reference toolchain builds from these with a plain shell script (`upstream/build.sh`) instead of inweb-generated makefiles. The generated C itself is unchanged, except that `#line` paths that were absolute on the build machine are recorded relative to the inweb repository. Compiled kits and generated story output are byte-identical to an upstream build.
- **Flat tool layout.** The snapshot build places all five tools in one `bin/` directory rather than upstream's per-tool `Tangled/` directories, using `inbuild`'s existing `-tools` option.

## Behavior

_None yet._ Until parity with the reference compiler is reached, Quiddity's output is intended to be identical to upstream's.
