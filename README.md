# Quiddity

Quiddity is a port of the [Inform 7](https://github.com/ganelson/inform) toolchain to C# on .NET.

The aim is a compiler that produces exactly the same output as Inform 7, built as an ordinary .NET solution: no literate-programming tools, no global state, and an architecture that can be embedded in editors, language servers, and other hosts.

## Status

The work proceeds in three phases:

1. **Extraction.** Capture the C source that Inform's literate-programming tools generate, so the reference compiler can be built without them.
2. **Modular C.** Split that C into per-module files, giving a reference build that can be instrumented and compared against layer by layer.
3. **C# port.** Port the compiler module by module, each verified byte for byte against the reference before the next begins.

The scope covers the full command-line path from source text to a released story file: compiling (`inform7`, `inter`, `inbuild`), assembling (Inform 6), and packaging (`inblorb`).

Phases 1 and 2 are complete (`upstream/` and `oracle/`). Phase 3 has ported every module and tool, in the order set out in [docs/architecture/module-graph.md](docs/architecture/module-graph.md). Against upstream's own test corpus, the compiler's problem messages, Inter, Inform 6, index and documentation output, Inform 6's story files, and inblorb's Blorb files are all byte-identical to the reference build's.

## Using the Tools

Each upstream tool has a Quiddity counterpart under its own name: `quiddity` (for `inform7`), `quiddity-inter`, `quiddity-inbuild`, `quiddity-inform6` and `quiddity-inblorb`. They take upstream's command-line options.

To go from source text to a story file in one step, run `quiddity-inbuild` from a directory holding the compiler's resources at `inform7/Internal`, as upstream's tools expect. Make that directory as `upstream/stage.sh` does: copy `upstream/Internal`, then add the English grammar, `upstream/src/inform7/Syntax.preform`, as `Extensions/Graham Nelson/English Language.i7xd/Materials/Languages/English/Syntax.preform` within it. Then:

```sh
quiddity-inbuild -internal inform7/Internal -build -project Story.inform
quiddity-inbuild -internal inform7/Internal -release -build -project Story.inform
```

The first builds any kits that are out of date, compiles the project to Inform 6, and compiles that to `Build/output.ulx` (or `.z8`, with `-format=Inform6/16`). The second also packages a Blorb file, `Build/output.gblorb` (or `.zblorb`), and releases whatever the source asks for into the materials folder. Each tool runs within the one process. The Blorb file is copied into the release folder too, under the story's title, as the Inform application would copy it, so a release along with an in-browser interpreter is complete. Together, the two commands do from the command line what the Inform application does when it compiles and releases.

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
