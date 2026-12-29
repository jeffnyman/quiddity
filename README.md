<h1 align="center">
  <img src="assets/quiddity-title.png" width="380" alt="Quiddity">
</h1>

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

<p align="center">
  <img src="assets/quiddity-logo.png" width="180" alt="The Quiddity Q">
</p>

## What's Here

- **The `quiddity` command.** One command for stories in a terminal: `quiddity new`, `build`, `release`, `play`, `test` and `check`, for Inform 7 projects and Inform 6 programs, plus `extension`, `index --browser` and `docs`. `quiddity play` plays a story right in the terminal.
- **The toolchain.** Each of Inform's command-line tools has a Quiddity counterpart that takes the same options: `quiddity-inbuild`, `quiddity-inter`, `quiddity-inform6` and `quiddity-inblorb`, and `quiddity` itself is the compiler, `inform7`, when it's given upstream's flags. `quiddity-inbuild` runs the whole chain, from source text to a released story, in one process.
- **Cosm, the IDE.** A desktop IDE for Inform 7 that runs the whole toolchain in its own process. It starts new projects, and it opens, checks, builds and plays Inform 6 programs too. More on it below.
- **The VS Code extension.** [Quiddity for Visual Studio Code](editors/vscode) gives you Inform 7 and Inform 6 in VS Code: problems as you write, building and releasing, the manuals and the Index, playing and testing, and the Skein.
- **The language server.** `quiddity-lsp` gives any editor that speaks the Language Server Protocol the compiler's problems, an outline, go to definition, hover, and completion, and Inform 6's errors, definitions, hover and completion for Inform 6 programs. The VS Code extension uses it, and it works in editors like Neovim too.
- **The library.** The [Quiddity](https://www.nuget.org/packages/Quiddity) NuGet package runs all of this from .NET code, without starting a process.
- **Ephemeris, the interpreter.** It plays Glulx and Z-machine stories (versions 3, 5 and 8, so Inform 6's version 3 stories, PunyInform's favorite, play too), and it's what Cosm, the extension, and the library play stories with.
- **The Inform 6 libraries.** The [Inform 6 Library](https://gitlab.com/DavidGriffith/inform6lib) and [PunyInform](https://github.com/johanberntsson/PunyInform) come with Quiddity, unmodified, so an Inform 6 program that includes either one just works, in Cosm, the extension and the library alike. A weekly job brings in each new release. Cosm also comes with the Inform 6 Programmer's Guide and the Inform Designer's Manual (fourth edition), shown in its Documentation tab while an Inform 6 program is open.

[USING.md](USING.md) shows how to use each of these, and [STATUS.md](STATUS.md) says where the project stands and how it's tested.

## Getting It

Each [release](https://github.com/jeffnyman/quiddity/releases) has:

- **Cosm** for Windows (an installer), macOS on Apple silicon (a disk image), and Linux (a `.deb` and a tarball).
- **The tools** (`quiddity`, `quiddity-inbuild` and `quiddity-lsp`) for Windows, Linux (x64 and ARM64) and macOS on Apple silicon. Each is a native program that doesn't need .NET installed, and comes with Inform's resources and compiled kits beside it, along with the Inform 6 libraries.

On a Mac, Quiddity needs Apple silicon. Intel Macs aren't supported: Cosm won't open on one, and Homebrew won't install the tools.

Which do you need? If you want an app to write, build and play stories in, Cosm is all you need: it has everything inside it, so you don't need the tools as well. The tools are for working from the command line (`quiddity build`, `quiddity play` and the rest) or in another editor, such as VS Code with the extension (which uses `quiddity-lsp`), or Neovim.

On a Mac with Apple silicon or on Linux, you can install the tools with [Homebrew](https://brew.sh) instead:

```sh
brew install jeffnyman/tap/quiddity
```

The VS Code extension is on the [Visual Studio Marketplace](https://marketplace.visualstudio.com/items?itemName=jeffnyman.quiddity) and [Open VSX](https://open-vsx.org/extension/jeffnyman/quiddity), and the library is on [NuGet](https://www.nuget.org/packages/Quiddity) (`dotnet add package Quiddity`).

The downloads are signed, and notarized for macOS (see [USING.md](USING.md#signed-downloads)).

Releases are marked as pre-releases while the version of Inform that Quiddity follows (10.2.0, build 6Y13) is itself in beta.

## Cosm, the IDE

Cosm (`src/Quiddity.Cosm`) is Quiddity's own IDE for Inform 7. It's an Avalonia application, and it runs everything in its own process. You can start a new project (or begin one from an example in the manuals), edit a project's source (including headings kept in files of their own, with hover, go to definition and completion), build and release it, read the Results, the Index and the manuals, play the story, keep its Skein and Transcript, run its tests, and manage extensions.

Cosm works with Inform 6 programs too: it starts them, with either of the libraries Quiddity includes, marks their errors as you type, and builds and plays them. I didn't try to copy the layout of the Inform apps: the panels can be closed, resized and rearranged as you like.

All this being said, Cosm is still a prototype. It's been checked on Windows, Linux, and a Mac with Apple silicon. [docs/cosm/design.md](docs/cosm/design.md) describes how it's put together.

<table>
  <tr>
    <td width="50%" valign="top"><a href="assets/screenshots/cosm-overview.png"><img src="assets/screenshots/thumbs/cosm-overview.png" alt="The source, with a heading kept in a file of its own, the project's extensions, and a build's Results"></a><br>The source, with a heading kept in a file of its own, the project's extensions, and a build's Results</td>
    <td width="50%" valign="top"><a href="assets/screenshots/cosm-story.png"><img src="assets/screenshots/thumbs/cosm-story.png" alt="Playing the story, pictures and all, in the Story tab"></a><br>Playing the story, pictures and all, in the Story tab</td>
  </tr>
</table>

[SCREENSHOTS.md](SCREENSHOTS.md) has more: the Skein, the Transcript, tests, extensions, the Index, the manuals, and another layout.

## In VS Code

The [VS Code extension](editors/vscode) covers much of the same ground from inside VS Code, with the language server adding the compiler's problems as you write, as well as go to definition, hover, and completion.

<table>
  <tr>
    <td width="50%" valign="top"><a href="assets/screenshots/vscode-overview.png"><img src="assets/screenshots/thumbs/vscode-overview.png" alt="The source with its outline, and the Index beside it"></a><br>The source with its outline, and the Index beside it</td>
    <td width="50%" valign="top"><a href="assets/screenshots/vscode-hover.png"><img src="assets/screenshots/thumbs/vscode-hover.png" alt="Hovering over a name says what it is and where it was made"></a><br>Hovering over a name says what it is and where it was made</td>
  </tr>
</table>

[SCREENSHOTS.md](SCREENSHOTS.md#in-vs-code) has the rest: completion, problems, playing, the Skein, tests, the manuals and extensions.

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
- **AvaloniaEdit**, by Eli Arbel and the AvaloniaUI contributors, carrying on AvalonEdit by the SharpDevelop Team, under the MIT License. It's Cosm's editor. Quiddity keeps a copy in `vendor/AvaloniaEdit` with changes proposed upstream but not yet released, and that copy stays under the MIT License.

[NOTICE](NOTICE) has the full attribution and the exact upstream versions Quiddity follows. [CHANGES-FROM-UPSTREAM.md](CHANGES-FROM-UPSTREAM.md) documents how Quiddity differs from them, as the Artistic License asks.
