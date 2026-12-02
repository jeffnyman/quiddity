# Quiddity

Quiddity is a port of the [Inform 7](https://github.com/ganelson/inform) toolchain to C# on .NET.

The aim is a compiler that produces exactly the same output as Inform 7, built as an ordinary .NET solution: no literate-programming tools, no global state, and an architecture that can be embedded in editors, language servers, and other hosts.

## Status

Early. The work proceeds in three phases:

1. **Extraction.** Capture the C source that Inform's literate-programming tools generate, so the reference compiler can be built without them.
2. **Modular C.** Split that C into per-module files, giving a reference build that can be instrumented and compared against layer by layer.
3. **C# port.** Port the compiler module by module, each verified byte for byte against the reference before the next begins.

The scope covers the full command-line path from source text to a released story file: compiling (`inform7`, `inter`, `inbuild`), assembling (Inform 6), and packaging (`inblorb`).

Phases 1 and 2 are complete (`upstream/` and `oracle/`). Phase 3 has begun with the `foundation` module; the porting order is set out in [docs/architecture/module-graph.md](docs/architecture/module-graph.md).

## Building

With the .NET 10 SDK:

```sh
dotnet build
dotnet test
```

The reference toolchain in `upstream/` and `oracle/` builds on Linux (or WSL); see the README in each.

## Inform 10.2 as Plain C

A side benefit of the extraction: `oracle/` builds a complete Inform 10.2 toolchain (`inform7`, `inter`, `inbuild`, `inblorb`, and `inform6`) from ordinary modular C with CMake, without inweb, intest, or any other literate-programming tool:

```sh
oracle/build.sh [output-dir]
```

This build is upstream Inform, not Quiddity: its output is verified byte for byte against the standard build at the reference commit (see [NOTICE](NOTICE)), and it will not receive Quiddity's own changes. It is kept as the reference that the C# port is tested against, and is offered as is to anyone who wants to build Inform from plain C.

## Why the Name?

See [Why "Quiddity"?](docs/whence.md) and [Received According to the Receiver](docs/meditation.md).

## License

Quiddity is a derivative of Inform 7, Inweb, and Inform 6, by Graham Nelson and others, and is distributed under the [Artistic License 2.0](LICENSE). See [NOTICE](NOTICE) for attribution and the exact upstream versions it follows.
