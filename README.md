# Quiddity

<p align="center">
  <a href="https://github.com/jeffnyman/quiddity/actions/workflows/ci.yml"><img src="https://img.shields.io/github/actions/workflow/status/jeffnyman/quiddity/ci.yml?branch=main&style=for-the-badge&label=ci" alt="CI"></a>
  <a href="https://www.nuget.org/packages/Quiddity"><img src="https://img.shields.io/nuget/v/Quiddity?style=for-the-badge&label=nuget" alt="NuGet"></a>
  <a href="https://open-vsx.org/extension/jeffnyman/quiddity"><img src="https://img.shields.io/open-vsx/v/jeffnyman/quiddity?style=for-the-badge&label=open%20vsx" alt="Open VSX"></a>
</p>

Quiddity is a port of the [Inform 7](https://github.com/ganelson/inform) toolchain to C# on .NET.

The goal is a compiler that produces exactly the same output as Inform 7 does, byte for byte, but built as an ordinary .NET solution. That means no literate-programming tools, no global state, and an architecture you can embed in an editor, a language server, or a game engine. With that in place, Quiddity also rethinks the tools around the compiler: an IDE, an editor extension, a language server, and an interpreter, each usable on its own.

## Why the Name?

*Quiddity* is an old word for the "whatness" of a thing: what it essentially is, as opposed to the accidents of how it happens to be made. That's the whole idea of the project. The compiler moves from literate C into C#, and its accidents (the language, the memory model, the build tooling) are free to change. Its substance (the stories it accepts, the code it generates, the problems it reports) has to arrive intact.

The name has a second life in Clive Barker's fiction, which is where Quiddity's interpreter, Ephemeris, and its IDE, Cosm, get their names. [Why "Quiddity"?](docs/whence.md) tells the whole story, and [Received According to the Receiver](docs/meditation.md) is a longer meditation on what porting a compiler means.

## What's Here

- **The toolchain.** Each of Inform's command-line tools has a Quiddity counterpart: `quiddity` (the compiler, `inform7`), `quiddity-inter`, `quiddity-inbuild`, `quiddity-inform6` and `quiddity-inblorb`. `quiddity-inbuild` runs the whole chain, from source text to a released story, in one process.
- **Cosm, the IDE.** A desktop IDE for Inform 7 that runs the whole toolchain in its own process. More on it below.
- **The VS Code extension.** [Quiddity for Visual Studio Code](editors/vscode) gives you Inform 7 and Inform 6 in VS Code: problems as you write, building and releasing, the manuals and the Index, playing and testing, and the Skein.
- **The language server.** `quiddity-lsp` gives any editor that speaks the Language Server Protocol the compiler's problems, an outline, go to definition, hover, and completion. The VS Code extension uses it, and it works in editors like Neovim too.
- **The library.** The [Quiddity](https://www.nuget.org/packages/Quiddity) NuGet package runs all of this from .NET code, without starting a process.
- **Ephemeris, the interpreter.** It plays Glulx and Z-machine (versions 5 and 8) stories, and it's what Cosm, the extension, and the library play stories with.

[USING.md](USING.md) shows how to use each of these, and [STATUS.md](STATUS.md) says where the project stands and how it's tested.

## Getting It

Each [release](https://github.com/jeffnyman/quiddity/releases) has:

- **Cosm** for Windows (an installer), macOS on Apple silicon (a disk image), and Linux (a `.deb` and a tarball).
- **The tools** (`quiddity-inbuild` and `quiddity-lsp`) for Windows, Linux (x64 and ARM64) and macOS on Apple silicon. Each is a native program that doesn't need .NET installed, and comes with Inform's resources and compiled kits beside it.

On a Mac or on Linux, you can install the tools with [Homebrew](https://brew.sh) instead:

```sh
brew install jeffnyman/tap/quiddity
```

The VS Code extension is on the [Visual Studio Marketplace](https://marketplace.visualstudio.com/items?itemName=jeffnyman.quiddity) and [Open VSX](https://open-vsx.org/extension/jeffnyman/quiddity), and the library is on [NuGet](https://www.nuget.org/packages/Quiddity) (`dotnet add package Quiddity`).

Nothing is signed yet, so your system may hold back what you download the first time. [USING.md](USING.md#unsigned-downloads) says how to get past that.

Releases are marked as pre-releases while the version of Inform that Quiddity follows (10.2.0, build 6Y13) is itself in beta.

## Cosm, the IDE

Cosm (`src/Quiddity.Cosm`) is Quiddity's own IDE for Inform 7. It's an Avalonia application, and it runs everything in its own process. You can edit a project's source (including headings kept in files of their own), build and release it, read the Results, the Index and the manuals, play the story, keep its Skein and Transcript, run its tests, and manage extensions. I didn't try to copy the layout of the Inform apps: the panels can be closed, resized and rearranged as you like.

It's still a prototype. It's been checked on Windows and Linux, but not yet on a Mac. [docs/cosm/design.md](docs/cosm/design.md) describes how it's put together.

Click a picture to see it full size.

<table>
  <tr>
    <td width="50%" valign="top"><a href="assets/screenshots/cosm-overview.png"><img src="assets/screenshots/thumbs/cosm-overview.png" alt="The source, with a heading kept in a file of its own, the project's extensions, and a build's Results"></a><br>The source, with a heading kept in a file of its own, the project's extensions, and a build's Results</td>
    <td width="50%" valign="top"><a href="assets/screenshots/cosm-story.png"><img src="assets/screenshots/thumbs/cosm-story.png" alt="Playing the story, pictures and all, in the Story tab"></a><br>Playing the story, pictures and all, in the Story tab</td>
  </tr>
  <tr>
    <td width="50%" valign="top"><a href="assets/screenshots/cosm-skein.png"><img src="assets/screenshots/thumbs/cosm-skein.png" alt="The Skein: every thread played, colored by whether it does as blessed"></a><br>The Skein: every thread played, colored by whether it does as blessed</td>
    <td width="50%" valign="top"><a href="assets/screenshots/cosm-transcript.png"><img src="assets/screenshots/thumbs/cosm-transcript.png" alt="The Transcript: what the story says now beside what was blessed, the changed words marked"></a><br>The Transcript: what the story says now beside what was blessed, the changed words marked</td>
  </tr>
  <tr>
    <td width="50%" valign="top"><a href="assets/screenshots/cosm-tests.png"><img src="assets/screenshots/thumbs/cosm-tests.png" alt="Tests: each Test ... with script run and compared with what is expected"></a><br>Tests: each <code>Test ... with</code> script run and compared with what is expected</td>
    <td width="50%" valign="top"><a href="assets/screenshots/cosm-extensions.png"><img src="assets/screenshots/thumbs/cosm-extensions.png" alt="Extensions: the project's and Inform's own, a built-in one open read only, and the extension pages"></a><br>Extensions: the project's and Inform's own, a built-in one open read only, and the extension pages</td>
  </tr>
  <tr>
    <td width="50%" valign="top"><a href="assets/screenshots/cosm-index.png"><img src="assets/screenshots/thumbs/cosm-index.png" alt="The Index, as the compiler writes it"></a><br>The Index, as the compiler writes it</td>
    <td width="50%" valign="top"><a href="assets/screenshots/cosm-documentation.png"><img src="assets/screenshots/thumbs/cosm-documentation.png" alt="The manuals, Writing with Inform and The Recipe Book"></a><br>The manuals, <i>Writing with Inform</i> and <i>The Recipe Book</i></td>
  </tr>
  <tr>
    <td width="50%" valign="top"><a href="assets/screenshots/cosm-layout.png"><img src="assets/screenshots/thumbs/cosm-layout.png" alt="Another layout: the source list on the right, the editor above the pages"></a><br>Another layout: the source list on the right, the editor above the pages</td>
  </tr>
</table>

## Building from Source

You'll need the .NET 10 SDK. From the root of the repository:

```sh
dotnet build
dotnet test
```

The tests compare Quiddity's output with the reference build's, across upstream's own test corpus. That's a lot of comparing: `tests/Quiddity.Compiler.Tests` alone takes the better part of an hour. Run one test project with `dotnet test tests/<project>`. For a quick check of the compiler, `tools/test-compiler-sample.sh` runs one case in every ten of each of its corpora (a different tenth for each commit) in about five minutes.

There's also a pre-push hook that builds, checks formatting, and runs every test project but the compiler's, in about three minutes. Turn it on once per clone:

```sh
git config core.hooksPath tools/hooks
```

GitHub Actions builds and tests every pull request on Linux and Windows, splitting the compiler's tests across parallel jobs, and runs everything on macOS once a week.

The reference toolchain in `upstream/` and `oracle/` builds on Linux (or WSL); the README in each explains how. When Inform moves on, Quiddity follows by moving to a new reference commit and re-recording every reference output, as [docs/upstream-updates.md](docs/upstream-updates.md) describes.

## Inform 10.2 as Plain C

A side benefit of the project: `oracle/` builds a complete Inform 10.2 toolchain (`inform7`, `inter`, `inbuild`, `inblorb` and `inform6`) from ordinary modular C with CMake, with no inweb, intest, or any other literate-programming tool involved:

```sh
oracle/build.sh [output-dir]
```

To be clear, this is upstream Inform, not Quiddity. Its output is verified byte for byte against the standard build at the reference commit (see [NOTICE](NOTICE)), and it won't get any of Quiddity's own changes. It's kept as the reference the C# port is tested against, and it's here as is for anyone who wants to build Inform from plain C.

## License

Quiddity is distributed under the [Artistic License 2.0](LICENSE). It's a derivative of other people's work, and here's whose:

- **Inform 7, Inweb and intest**, by Graham Nelson, under the Artistic License 2.0.
- **Inform 6**, by Graham Nelson, maintained by David Kinder and Andrew Plotkin. Inform 6 offers a choice of two licenses, and Quiddity takes it under the Artistic License 2.0.
- **Glulxe and CheapGlk**, by Andrew Plotkin, under the MIT License. Ephemeris's Glulx side is ported from them.
- **Rezrov**, my own interpreter. Ephemeris's Z-machine side is derived from it. Rezrov itself is published under the GPL, but I've made the code used here available under the Artistic License 2.0.

[NOTICE](NOTICE) has the full attribution and the exact upstream versions Quiddity follows. [CHANGES-FROM-UPSTREAM.md](CHANGES-FROM-UPSTREAM.md) documents how Quiddity differs from them, as the Artistic License asks.
