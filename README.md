# Quiddity

<p align="center">
  <a href="https://github.com/jeffnyman/quiddity/actions/workflows/ci.yml"><img src="https://img.shields.io/github/actions/workflow/status/jeffnyman/quiddity/ci.yml?branch=main&style=for-the-badge&label=ci" alt="CI"></a>
  <a href="https://www.nuget.org/packages/Quiddity"><img src="https://img.shields.io/nuget/v/Quiddity?style=for-the-badge&label=nuget" alt="NuGet"></a>
  <a href="https://open-vsx.org/extension/jeffnyman/quiddity"><img src="https://img.shields.io/open-vsx/v/jeffnyman/quiddity?style=for-the-badge&label=open%20vsx" alt="Open VSX"></a>
</p>

Quiddity is a port of the [Inform 7](https://github.com/ganelson/inform) toolchain to C# on .NET.

The aim is a compiler that produces exactly the same output as Inform 7, built as an ordinary .NET solution: no literate-programming tools, no global state, and an architecture that can be embedded in editors, language servers, and other hosts.

## Status

The work proceeds in three phases:

1. **Extraction.** Capture the C source that Inform's literate-programming tools generate, so the reference compiler can be built without them.
2. **Modular C.** Split that C into per-module files, giving a reference build that can be instrumented and compared against layer by layer.
3. **C# port.** Port the compiler module by module, each verified byte for byte against the reference before the next begins.

The scope covers the full command-line path from source text to a released story file: compiling (`inform7`, `inter`, `inbuild`), assembling (Inform 6), and packaging (`inblorb`).

Phases 1 and 2 are complete (`upstream/` and `oracle/`). Phase 3 has ported every module and tool, in the order set out in [docs/architecture/module-graph.md](docs/architecture/module-graph.md). Against upstream's own test corpus, the compiler's problem messages, Inter, Inform 6, index and documentation output, Inform 6's story files, and inblorb's Blorb files are all byte-identical to the reference build's.

Ephemeris (`src/Quiddity.Ephemeris`), Quiddity's own interpreter, is under way, for the story files Inform makes. Its Glulx part, a port of the Glulxe interpreter and the CheapGlk library that upstream's tests play stories with, plays every Glulx story of the corpus to the same transcript as the reference interpreter. Its Z-machine part (versions 5 and 8), derived from the Rezrov interpreter, does the same for every Z-machine story, writing its output as upstream's test interpreter does.

The matcher of intest, Inform's test runner, is ported too (`src/Quiddity.Intest`): it compares a test's transcript with its blessed one turn by turn, and shows the words that changed, as intest does. Judged by it, every playthrough of the corpus matches its blessed transcript; on all 2,190 comparisons of its own corpus, it reports exactly what intest reports.

## Cosm, the IDE

Cosm (`src/Quiddity.Cosm`) is Quiddity's own IDE for Inform 7, an Avalonia application which runs the whole toolchain in its own process: it edits a project's source (including headings kept in files of their own), builds and releases it, shows the Results, the Index and the manuals, plays the story with Ephemeris, keeps its Skein and Transcript, runs its tests, and manages, opens and begins extensions. Its panels can be closed, resized and placed as the author likes. It is a prototype, checked on Windows and on Linux but not yet on macOS; [docs/cosm/design.md](docs/cosm/design.md) describes it.

Each [release](https://github.com/jeffnyman/quiddity/releases) has Cosm for each system, with Inform's resources and manuals:

- **Windows:** `cosm-<version>-setup.exe` installs it for you alone, with no administrator rights, and puts it in the Start menu. To uninstall it, use Settings > Apps.
- **macOS** (Apple silicon): `cosm-<version>-osx-arm64.dmg` holds `Cosm.app`; drag it to Applications.
- **Linux:** on Debian, Ubuntu and the distributions made from them, `sudo apt install ./cosm_<version>_<arch>.deb` installs it with what it needs (WebKitGTK, GTK and GStreamer), and puts it in the desktop's menus. For other distributions, `cosm-<version>-linux-<arch>.tar.gz` holds the same program, with a README listing what to install.

Cosm is not signed yet, so the first time:

- **Windows** may stop the installer with "Windows protected your PC". To run it anyway, choose **More info**, then **Run anyway**. A browser may also hold the download first, as one not often downloaded; keep it from its list of downloads.
- **macOS** will not open the app at first, saying that Apple could not check it. Try opening it once, then go to System Settings > Privacy & Security, where Cosm is listed with **Open Anyway**; choose that and confirm. (On macOS 14 and earlier, Control-click the app and choose Open instead.) Or take the mark of the download off the app with `xattr -dr com.apple.quarantine /Applications/Cosm.app`.

To run it from a clone instead:

```sh
dotnet run --project src/Quiddity.Cosm -- path/to/Story.inform
```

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

## Using the Tools

Each upstream tool has a Quiddity counterpart under its own name: `quiddity` (for `inform7`), `quiddity-inter`, `quiddity-inbuild`, `quiddity-inform6` and `quiddity-inblorb`. They take upstream's command-line options. `quiddity-inbuild` runs the whole chain, from source text to story file or release, calling the other tools within the one process.

Prebuilt copies of `quiddity-inbuild`, for Windows, Linux (x64 and ARM64) and macOS (Apple Silicon), are attached to each [release](https://github.com/jeffnyman/quiddity/releases). Each is a native executable, needing no .NET installation, with Inform's resources and compiled kits beside it: unpack it and run `quiddity-inbuild` as below. `tools/package.sh` makes one for the platform it runs on.

The executables are not signed, so the system may hold back a downloaded copy. On macOS, run `xattr -dr com.apple.quarantine .` in the unpacked folder before running `quiddity-inbuild`. On Windows, SmartScreen may warn about it; `Get-ChildItem -Recurse | Unblock-File`, in PowerShell in the unpacked folder, clears the mark of the download. The `README.txt` in each copy says the same.

On a Mac, or on Linux, [Homebrew](https://brew.sh) can install Quiddity instead, from [the tap](https://github.com/jeffnyman/homebrew-tap). It builds `quiddity-inbuild` and `quiddity-lsp` on your machine, puts them on your PATH, and keeps them up to date with `brew upgrade`, and macOS doesn't hold them back the first time they run. The VS Code extension finds `quiddity-lsp` there.

```
brew install jeffnyman/tap/quiddity
```

### Trying It Out

With the .NET 10 SDK, build the tools from the root of this repository:

```sh
dotnet build -c Release
```

This puts `quiddity-inbuild` in `src/Quiddity.InbuildTool/bin/Release/net10.0`, with a copy of Inform's built-in resources (the Standard Rules, kits, templates and so on) beside it, so that it can be run from any directory. Give it a short name. In Bash:

```sh
QI=$PWD/src/Quiddity.InbuildTool/bin/Release/net10.0/quiddity-inbuild
```

or in PowerShell:

```powershell
$QI = "$PWD\src\Quiddity.InbuildTool\bin\Release\net10.0\quiddity-inbuild.exe"
```

The commands below are written for Bash; in PowerShell, write `& $QI` where they have `$QI`. In a directory of your choice, create a project:

```sh
$QI -create Hello.inform
```

This makes the project folder `Hello.inform`, as the Inform application would, with its source text in `Hello.inform/Source/story.ni` and its IFID (the story's unique identifier) in `Hello.inform/uuid.txt`. Edit the source text in any text editor. For example:

```text
"Hello" by "A. Writer"

The Garden is a room. "A small walled garden, overgrown with roses."

A sundial is in the Garden. The description of the sundial is "It reads: 'I count only the sunny hours.'"

Release along with an interpreter.
```

Then compile it:

```sh
$QI -build -project Hello.inform
```

This compiles the source text to Inform 6 (`Hello.inform/Build/auto.inf`) and that to a Glulx story file, `Hello.inform/Build/output.ulx`, which any Glulx interpreter (such as Lectrote, Gargoyle or glulxe) can play. Add `-format=Inform6/16` for a Z-machine story file (`output.z8`) instead. If the source text has problems, they are reported in the output and in `Hello.inform/Build/Problems.html`. The first build also compiles the kits, once.

To release it, as the Inform application's Release button does:

```sh
$QI -release -build -project Hello.inform
```

This also packages a Blorb file and releases what the source asks for into `Hello.materials/Release`: here, `Hello.gblorb` and, because of "Release along with an interpreter", a web page, `play.html`, which plays the story in a browser.

To read the project's Index without an Inform app, in any web browser:

```sh
$QI -build -project Hello.inform -browser-index
```

This writes a copy of the Index into `Hello.materials/Browser Index`; open its `index.html`. The compiler writes the Index for the Inform apps, so in a browser its pictures are missing and its links to the source and the manuals go nowhere. In the copy they work: a link to the source shows that line of it, a link to the manuals opens them, and a paste button copies its text, to paste into the source. The manuals for browsers are made the first time they are needed, and kept for every project. `-browser-index` without `-build` copies the Index the last build wrote.

As with upstream's tools, `-internal` gives other resources to use, and a directory holding `inform7/Internal` is used when run from it.

### Within a Program

The NuGet package [Quiddity](https://www.nuget.org/packages/Quiddity) (`src/Quiddity.Embedding`) runs the same toolchain from .NET code, as a language server or a game engine might, without starting a process. To use it: `dotnet add package Quiddity`.

```csharp
using Quiddity;

var context = new CompilationContext(new CompilationOptions { Format = StoryFormat.Glulx });

var compiled = context.Compile(Story.FromSource("The Lab is a room."));
Console.Write(compiled.Output);       // progress, and any problems, as the tool prints them
var inform6 = compiled.InformSix;     // the generated Inform 6, if translation succeeded

var built = context.Build(Story.FromProject("Hello.inform"));
if (built.Succeeded) File.WriteAllBytes("Hello.ulx", built.StoryFile!);
```

Each problem in the source text also comes back as a record, with the places it refers to:

```csharp
foreach (var problem in compiled.Problems)
    Console.WriteLine(problem);   // Source/story.ni:1: problem PM_KindsIncompatible: You wrote ...
```

`Compile` and `Build` also take an `IProgress<CompilationProgress>`, told the compiler's percentage and stage as upstream's progress bar shows them, and a `CancellationToken`. The results carry the story's index, its HTML pages and `Headings.xml` by path (unless `CompilationOptions.Index` is turned off, which makes compiling quicker). `InstallExtension`, `UninstallExtension` and `ModerniseExtension` change a project's extensions as the Inform apps do, each first reporting what it would do, and then, once confirmed, doing it.

A story file can be played with Quiddity's interpreter, Ephemeris, as an IDE's play pane or Skein plays it. `PlaySession` runs the story on a thread of its own until it waits for input, ends, or runs past an instruction budget; each pause carries what the story did as records (text printed with its style, windows arranged, the status line drawn into a grid), in one window model for both virtual machines, and the input it waits for:

```csharp
var z = new CompilationContext(new CompilationOptions { Format = StoryFormat.ZMachine })
    .Build(Story.FromProject("Hello.inform"));

using var session = PlaySession.Open(z, new PlayOptions { RandomSeed = 1 });
var pause = await session.RunAsync();
Console.Write(pause.MainWindowText());   // the opening text, ending with the prompt

session.SendLine("take beaker");
pause = await session.RunAsync();        // "take beaker\nTaken.\n\n>"

var turns = await PlaySession.ReplayAsync(z.StoryFile!, ["take beaker", "inventory"]);   // as a Skein replays

var snapshot = session.Snapshot();                       // where the story waits now
using var branch = await PlaySession.RestoreAsync(snapshot);   // a new session there
```

Glulx and Z-machine stories, and their Blorbs, can be played; `OpenFile` plays a story built in a project but not released with the pictures and sounds its `manifest.plist` lists, as the Inform apps do, and `GetResource` gives a program each picture or sound to show or play. A Glulx story has Glk's whole window model (buffer, grid, graphics and blank windows), with timers, hyperlinks, clicks, pictures and sounds reported as events and answered by the program (`SendTimer`, `SendHyperlink`, `SendClick`, `SendSoundEnded` and so on). Answering input the story did not ask for throws; `RunAsync` takes a `CancellationToken`, and disposing of the session stops the story. A snapshot of a session waiting for input can be restored to a new, independent session at the same point, as a Skein returns to a point in a thread of commands; it is restored by replaying the story's input from its beginning, which plays the same way because a session's random numbers are always seeded.

A story is a project on disk or source text alone. The package brings Inform's resources, with the kits compiled for both virtual machines, and copies them beside the program as `Internal` when it is built or published; `CompilationOptions.InternalDirectory` can name another copy. (A project in this repository gets the resources by setting the MSBuild property `QuiddityInstallsResources` to `true`, as `quiddity-inbuild` does.) A context can be used from several threads at once, and each run can have its own `WorkingDirectory`. A program which compiles again and again, such as an editor, compiles about a fifth quicker with server garbage collection (`<ServerGarbageCollection>true</ServerGarbageCollection>` in its project file).

`tools/pack-nuget.sh` makes the package, and `tools/test-nuget.sh` tests it as a program using it would. The release workflow does both, and on a version tag publishes the package to nuget.org.

### In an Editor

`quiddity-lsp` is Quiddity's language server, which comes with `quiddity-inbuild` in each release. An editor which speaks the Language Server Protocol runs it, talking to it over its standard input and output, and it gives the editor:

- **Problems as diagnostics.** The compiler's problems and warnings are marked on the lines of the source they refer to, with their codes (such as `PM_KindsIncompatible`), the whole message, and the other places it names. A story in a project (an `.inform` folder) is compiled when it is opened and each time a file of the project is saved, in the project itself, as the Inform apps compile it. A story by itself (a `.ni` file in no project) is compiled from the text in the editor, saved or not, a moment after each change.
- **An outline.** The volumes, books, parts, chapters and sections of a story or an extension, nested, found as the compiler finds headings, with the tables, phrases and rules under each, even in source text which does not yet compile.
- **Go to definition and hover.** From the story's Index, as of its last compilation which succeeded: the longest name around the cursor (a kind, a thing, an action, a named rule, a scene, a table, a variable, a relation, an adjective...) goes to where it was made, and hovering shows what it is ("a beaker, in the Lab") and where. A phrase written in the source is found by its fixed words: `polish the red beaker carefully` goes to `To polish (item - a thing) carefully:`. These are definitions, not references: the text is matched with the names, so nothing knows that a particular "it" means the beaker. Things made by Inform's own extensions are described, but have nowhere to go.
- **Completion.** The names in the story's Index which begin with the words typed, completing all of them: `the red b` offers `red beaker`. Phrases, Inform's own and the story's, are offered as snippets with their values to fill in: `pol` offers `polish (thing)`, which puts in `polish thing` with `thing` ready to be typed over. Nothing is offered inside quoted text.

- **Building.** The request `quiddity/build` builds or releases a project as `quiddity-inbuild -build` does, in the format and with the testing settings of its `Settings.plist`, sending its progress as it goes; it can be cancelled.
- **Extensions.** The request `quiddity/extension` installs an extension into a project, or uninstalls or modernises one there, as the Inform apps do: first reporting, as an HTML page, what would be done, and then, once confirmed, doing it.
- **Playing.** The requests `quiddity/play/open`, `quiddity/play/send` and `quiddity/play/close` play a story file with Ephemeris, a turn at a time, giving what the story did, its windows, text and the input it waits for, as the events of a `PlaySession`, in JSON. `quiddity/play/resource` gives a picture or sound the events name, and `quiddity/play/send` also passes on clicks, changes of the screen's size, and the ends of sounds and changes of volume the story asked to hear of.
- **Replaying.** The request `quiddity/replay` plays a thread of commands from a story's start, with its clock and random numbers fixed, giving what it printed after each, as a Skein replays a thread; `quiddity/play/open` can also play a thread before play goes on.
- **Testing.** The request `quiddity/test` builds a project with predictable random numbers and plays its `Test ... with` scripts, as `test NAME`, giving what the story printed in reply to each.
- **The manuals.** The request `quiddity/documentation` makes *Writing with Inform* and *The Recipe Book* as HTML pages, as the Inform apps show them, from the manuals' sources installed beside the server (as `Resources`), once, into a folder the editor names.

The editor can pass initialization options: `format` (`glulx`, the default, or `zmachine`), `internalDirectory` and `externalDirectory`. Quiddity's extension for Visual Studio Code, in [`editors/vscode`](editors/vscode), runs it: it builds and releases projects, shows the manuals and a project's Index, installs extensions, plays and tests stories, keeps a project's Skein, and adds highlighting, folding and snippets for Inform 7, Inform 6 and Preform.

## Building

With the .NET 10 SDK:

```sh
dotnet build
dotnet test
```

The test projects compare Quiddity's output with the reference build's across upstream's test corpus. `tests/Quiddity.Compiler.Tests` is by far the largest and takes about 45 minutes; `dotnet test tests/<project>` runs one project alone. For a quick check of the compiler, `tools/test-compiler-sample.sh` runs one case in every ten of each of its corpora, a different tenth for each commit, in about five minutes (`tools/test-compiler-sample.sh 20` runs one in twenty). GitHub Actions builds and tests every pull request on Linux and Windows, running the compiler's suite on Linux split across parallel jobs, and runs everything on macOS once a week (see `.github/workflows/ci.yml`).

For a quicker check before each push (a build, the format check, and every test project but the compiler's, in about three minutes), turn on the repository's pre-push hook, once per clone:

```sh
git config core.hooksPath tools/hooks
```

The reference toolchain in `upstream/` and `oracle/` builds on Linux (or WSL); see the README in each.

Quiddity follows upstream by moving to new reference commits and re-recording every reference output, as [docs/upstream-updates.md](docs/upstream-updates.md) describes.

## Inform 10.2 as Plain C

A side benefit of the extraction: `oracle/` builds a complete Inform 10.2 toolchain (`inform7`, `inter`, `inbuild`, `inblorb`, and `inform6`) from ordinary modular C with CMake, without inweb, intest, or any other literate-programming tool:

```sh
oracle/build.sh [output-dir]
```

This build is upstream Inform, not Quiddity: its output is verified byte for byte against the standard build at the reference commit (see [NOTICE](NOTICE)), and it will not receive Quiddity's own changes. It is kept as the reference that the C# port is tested against, and is offered as is to anyone who wants to build Inform from plain C.

## Why the Name?

See [Why "Quiddity"?](docs/whence.md) and [Received According to the Receiver](docs/meditation.md).

## License

Quiddity is a derivative of Inform 7, Inweb, and Inform 6, by Graham Nelson and others (and its interpreter, of Glulxe and CheapGlk, by Andrew Plotkin, under the MIT License, and of Rezrov), and is distributed under the [Artistic License 2.0](LICENSE). See [NOTICE](NOTICE) for attribution and the exact upstream versions it follows.
