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

Each upstream tool has a Quiddity counterpart under its own name: `quiddity` (for `inform7`), `quiddity-inter`, `quiddity-inbuild`, `quiddity-inform6` and `quiddity-inblorb`. They take upstream's command-line options. `quiddity-inbuild` runs the whole chain, from source text to story file or release, calling the other tools within the one process.

### Trying It Out

These steps use a Bash shell (on Windows, Git Bash works) and the .NET 10 SDK. First build the tools, from the root of this repository:

```sh
dotnet build -c Release
QI=$PWD/src/Quiddity.InbuildTool/bin/Release/net10.0/quiddity-inbuild
```

Upstream's tools expect the compiler's resources at `inform7/Internal`, below the directory they run from. Make a working directory holding them, adding the English grammar (`Syntax.preform`), which upstream's build generates:

```sh
mkdir -p ~/try/inform7 && cp -r upstream/Internal ~/try/inform7/Internal
cp upstream/src/inform7/Syntax.preform \
  "$HOME/try/inform7/Internal/Extensions/Graham Nelson/English Language.i7xd/Materials/Languages/English/"
cd ~/try
```

A story is a project folder, `Name.inform`, with its source text in `Source/story.ni` and an identifier in `uuid.txt` (the Inform application makes both; any UUID will do):

```sh
mkdir -p Hello.inform/Source
echo "B3D0E7A2-5C1F-4E8B-9A6D-2F4C8E1B7A90" > Hello.inform/uuid.txt
cat > Hello.inform/Source/story.ni <<'EOF'
"Hello" by "A. Writer"

The Garden is a room. "A small walled garden, overgrown with roses."

A sundial is in the Garden. The description of the sundial is "It reads: 'I count only the sunny hours.'"

Release along with an interpreter.
EOF
```

Then compile it:

```sh
$QI -internal inform7/Internal -build -project Hello.inform
```

This compiles the source text to Inform 6 (`Hello.inform/Build/auto.inf`) and that to a Glulx story file, `Hello.inform/Build/output.ulx`, which any Glulx interpreter (such as Lectrote, Gargoyle or glulxe) can play. Add `-format=Inform6/16` for a Z-machine story file (`output.z8`) instead. If the source text has problems, they are reported in the output and in `Hello.inform/Build/Problems.html`.

To release it, as the Inform application's Release button does:

```sh
$QI -internal inform7/Internal -release -build -project Hello.inform
```

This also packages a Blorb file and releases what the source asks for into `Hello.materials/Release`: here, `Hello.gblorb` and, because of "Release along with an interpreter", a web page, `play.html`, which plays the story in a browser.

## Building

With the .NET 10 SDK:

```sh
dotnet build
dotnet test
```

The test projects compare Quiddity's output with the reference build's across upstream's test corpus. `tests/Quiddity.Compiler.Tests` is by far the largest and takes about an hour; `dotnet test tests/<project>` runs one project alone.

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
