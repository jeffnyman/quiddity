# Status

Here's where Quiddity stands, how it got here, and how it's checked. If you just want to use it, [USING.md](USING.md) is the place to go.

## The Short Version

The port is complete. Every module of Inform's compiler, and every tool in the chain from source text to released story, has been ported to C#. Against upstream's own test corpus, its output is byte-identical to the reference build's: the problem messages, the Inter, the Inform 6, the Index, the documentation, Inform 6's story files, and inblorb's Blorb files.

On top of that port, Quiddity has its own interpreter (Ephemeris), an IDE (Cosm), a VS Code extension, a language server, and a .NET library. Releases are marked as pre-releases while the version of Inform that Quiddity follows (10.2.0, build 6Y13) is itself in beta.

## How It Got Here

The work went in three phases.

1. **Extraction.** Inform is a literate program: its source is written as prose and code interleaved, and a tool called inweb turns that into the C that's actually compiled. The first step was to capture that generated C, along with everything else a build needs, so the reference compiler could be built without inweb at all. That's `upstream/`.
2. **Modular C.** The generated C arrives as one enormous file per tool. The second step split it into a file per module, built with CMake. That gave a reference build that can be instrumented (probes can call any upstream function directly) and compared against layer by layer. That's `oracle/`, and it's also a complete Inform 10.2 that builds from plain C.
3. **The C# port.** The compiler was then ported module by module, bottom up, in the order set out in [docs/architecture/module-graph.md](docs/architecture/module-graph.md). Each module was verified against the reference before the next one began. The conventions the port follows are in [docs/architecture/porting-conventions.md](docs/architecture/porting-conventions.md).

The scope covers the whole command-line path from source text to a released story: compiling (`inform7`, `inter`, `inbuild`), assembling (Inform 6), and packaging (`inblorb`). Once that matched, the work turned to making the compiler useful outside the command line: making it safe to run more than once in a process, putting a library around it, and then building the interpreter, the language server, the editor extension, and the IDE.

## What's Checked, and Against What

Everything here is checked against the output of the reference build, at a fixed upstream commit (see [NOTICE](NOTICE)), using upstream's own test cases wherever they exist:

- **The compiler.** All 1,020 of Inform's problem-message tests produce the same problems, word for word. Every story in Inform's test cases and its 480 documentation examples compiles to the same Inter and Inform 6. The Index and the generated documentation match too.
- **Inform 6.** All 302 of upstream's Inform 6 test cases pass, and Inform 6 compiles every story the compiler's tests make (more than 1,200 of them) to the same story file.
- **inblorb.** Its tests pass, and the whole chain, run in one process by `quiddity-inbuild`, makes the same files the reference tools do.
- **Ephemeris.** Its Glulx side is a port of Glulxe and CheapGlk, the interpreter and Glk library that upstream's own tests play stories with. Its Z-machine side (versions 3, 5 and 8) is derived from Rezrov, and writes its output as upstream's test interpreter does. Between them, they play every story in the corpus (624 playthroughs, plus 462 of the documentation's examples) to the same transcript as the reference interpreters. Inform 7 never makes version 3, so PunyInform's own tests check it: each of its 58 test programs is compiled for versions 3 and 5 by Quiddity's Inform 6, and played to the same output and the same transcript file as upstream's test interpreter gives.
- **The test matcher.** intest, Inform's test runner, compares a test's transcript with its blessed one turn by turn. Its matcher is ported too, and on all 2,190 comparisons of its own corpus, it reports exactly what intest does.

When Inform moves on, Quiddity follows by moving to a new reference commit and re-recording every reference output; [docs/upstream-updates.md](docs/upstream-updates.md) describes how.

## Built on Top

- **The library** (`src/Quiddity.Embedding`, the [Quiddity](https://www.nuget.org/packages/Quiddity) NuGet package) runs the compiler, the chain, and the interpreter in-process. Upstream's global state became per-run state, so several compilations can run at once.
- **The `quiddity` command** (`src/Quiddity.Command`) makes, builds, releases, plays, tests and checks projects and Inform 6 programs from a terminal, with a verb for each, and plays any story in the terminal. Given upstream's flags, it's the compiler.
- **Ephemeris** (`src/Quiddity.Ephemeris`) plays stories a turn at a time, with Glk's windows, pictures, sounds, timers and hyperlinks, and can snapshot and restore a session.
- **The language server** (`quiddity-lsp`) gives editors the compiler's problems, an outline, go to definition, hover, and completion (and for Inform 6 programs, Inform 6's errors, definitions, hover and completion), along with building, playing, testing and the rest.
- **The VS Code extension** ([editors/vscode](editors/vscode)) is a full Inform environment in VS Code: building and releasing, the manuals and the Index, extensions, playing with pictures and sounds, tests, and the Skein.
- **Cosm** (`src/Quiddity.Cosm`) is a desktop IDE that does all of that in its own process. It begins new projects and Inform 6 programs, and it opens Inform 6 programs too, with their errors marked as you type, definitions, hover and completion, and compiling and playing them.
- **The Inform 6 libraries.** The Inform 6 Library and PunyInform come with Quiddity, unmodified, and Inform 6 programs that include either are given them, in Cosm, the language server and the library alike. A weekly job brings in new releases of both.
- **The Index** can be copied for any web browser, and it's also available as data, which is what go to definition, hover and completion are built on, in the language server and in Cosm alike. The browser copy has an Explore page made from that data, with a search over everything and the map. Directory extensions can add sections of their own to the data and the Explore page.

All of it runs on Windows, Linux (x64 and ARM64), and Macs with Apple silicon, where Cosm, the Homebrew formula and the extension with the Homebrew tools have been tried. Intel Macs aren't supported: Cosm won't open on one, and Homebrew won't install the tools.

## What's Not Done Yet

- **Signing.** Nothing is signed, so systems hold back the downloads the first time (see [USING.md](USING.md#unsigned-downloads)).
- **References.** Go to definition and hover find where things are defined, not what a particular word refers to. Knowing that a given "it" means the beaker would need the compiler to record its parse of every sentence.
- **The Index as data** is still marked experimental, and may change.
