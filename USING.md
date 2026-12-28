# Using Quiddity

There are a few ways in, depending on what you want to do:

- [Cosm](#cosm), if you want an IDE for writing stories.
- [The command line](#the-command-line), if you want to make, build, play and test stories from a terminal or a script.
- [The library](#within-a-program), if you want to compile or play stories from your own .NET code.
- [The language server](#in-an-editor), if you want Inform 7 in an editor.

They all run the same port of the compiler, so they all make the same stories. First, though, a word about what you download.

## Signed Downloads

From 0.11.0 on, Quiddity's programs are signed, so your system knows where they came from.

- **macOS:** Cosm and the tools are signed with a Developer ID and notarized by Apple, so they open like any other downloaded app.
- **Windows:** Cosm's installer and the tools are signed. Windows can still say "Windows protected your PC" for a while, until enough people have run the signed programs for SmartScreen to know them. If it does, choose **More info**, and you'll see Jeff Nyman as the publisher; then choose **Run anyway**.
- **Linux** doesn't hold anything back.

Releases before 0.11.0 aren't signed. On macOS, run `xattr -dr com.apple.quarantine .` in the unpacked folder of one of those, or `xattr -dr com.apple.quarantine /Applications/Cosm.app` for the app; on Windows, run `Get-ChildItem -Recurse | Unblock-File` in PowerShell there.

If you install the tools with Homebrew, none of this applies: Homebrew builds them on your machine.

## Cosm

Each [release](https://github.com/jeffnyman/quiddity/releases) has Cosm for each system, with Inform's resources and manuals included:

- **Windows:** `cosm-<version>-setup.exe` installs it just for you, with no administrator rights needed, and puts it in the Start menu. To uninstall it, use Settings > Apps.
- **macOS** (Apple silicon only, since Intel Macs aren't supported): `cosm-<version>-osx-arm64.dmg` holds `Cosm.app`. Drag it to Applications, in the Finder: some other file managers, such as Path Finder, don't follow the disk image's link to Applications.
- **Linux:** on Debian, Ubuntu, and the distributions built on them, `sudo apt install ./cosm_<version>_<arch>.deb` installs it along with what it needs (WebKitGTK, GTK and GStreamer) and adds it to your desktop's menus. For other distributions, `cosm-<version>-linux-<arch>.tar.gz` has the same program, with a README that lists what to install.

You can also run it from a clone of this repository:

```sh
dotnet run --project src/Quiddity.Cosm -- path/to/Story.inform
```

To start something new, choose **New...**, then **Inform 7 Project...** or **Inform 6 Program...**, and give it a title, an author and a folder (Cosm remembers the last ones you gave). A new project begins with its title, its author and a room, so it builds right away. A new Inform 6 program is a single `.inf` file: either one that prints its title and stops, or a story with a room that uses one of the two Inform 6 libraries Quiddity includes, the Inform 6 Library or PunyInform (see below). The manuals' links that start a new project from an example work too.

Once a project has been built, the editor knows what the story's names mean. Rest the pointer on one to see what it is and where it was made. Press F12 (or Ctrl-click, Cmd-click on a Mac) to go there. Press Ctrl+Space to complete the names and phrases that begin with what you've typed. These work the way the language server's do, described [below](#in-an-editor).

Cosm opens Inform 6 programs too. Choose **Open...**, then **Inform 6 Program...**, and pick the program's main `.inf` file (or name it on the command line, `cosm path/to/story.inf`). Inform 6 checks the program a moment after each change, saved or not, and its errors and warnings are underlined where they lie, in the program or in the files it includes, which are listed beside it. Hover, F12 and Ctrl+Space work from the names the program defines. **Build** compiles it, and the story file is written beside the program, as `inform6` would write it; the Results list the errors and warnings, each linked to its line. **Play** compiles it and plays the story in the Story tab. The program's `!%` lines are followed, and you can give Inform 6 more switches in IDE Settings, such as `-v8`.

You don't need to install a library for Inform 6 programs. Quiddity includes two, unmodified: the [Inform 6 Library](https://gitlab.com/DavidGriffith/inform6lib) (`Parser`, `VerbLib` and `Grammar`) and [PunyInform](https://github.com/johanberntsson/PunyInform), a smaller library meant for older and smaller machines. A program that includes either one is given Quiddity's copy, after its own folder, so a file of the program's own with the same name still wins. If you'd rather use a library of your own, give an `+include_path=` in IDE Settings, or on the program's `!%` lines, and Quiddity leaves the include path alone. A weekly job checks each library for a new release and brings it in, so each Quiddity release carries the newest of both. The Inform 6 Library needs version 5 of the Z-machine or later (or Glulx): built for version 3 or 4, a program using it fails with a long list of errors, so Quiddity says why at the top. Ephemeris plays version 3 story files, PunyInform's favorite, as well as versions 5 and 8, with the status line drawn above the story.

While an Inform 6 program is open, Cosm's **Documentation** tab lists the Inform 6 references it comes with in place of Inform 7's manuals: the Inform 6 Programmer's Guide, which covers the language, the compiler and the Inform 6 Library, and the Inform Designer's Manual (fourth edition, 2001), Graham Nelson's classic tutorial. **All Documentation**, above the page, goes back to the list. PunyInform's own manual and guides are linked there too; they're on GitHub, so they open in your web browser.

## The Command Line

`quiddity` is the command for working with stories from a terminal. It has a verb for each thing you'd do with one:

| Verb | What it does |
|---|---|
| `quiddity new` | Makes an Inform 7 project, or an Inform 6 program, plain or using the Inform 6 Library or PunyInform |
| `quiddity build` | Builds a project or program to its story file |
| `quiddity release` | Builds a project for release, as the Inform app's Release button does |
| `quiddity play` | Plays a project, a program or any story file, right in the terminal |
| `quiddity test` | Runs a project's tests, the ones its `Test me with ...` sentences make |
| `quiddity check` | Reports problems without making a story file |
| `quiddity extension` | Installs, uninstalls, modernizes or tests an extension, as Cosm's Extensions tab does |
| `quiddity index --browser` | Writes a project's Index for a web browser, and opens it |
| `quiddity docs` | Opens the manuals in a web browser |

`quiddity help` lists them, and `quiddity help build` (or any other verb) says what a verb's options are.

The releases have `quiddity` (along with `quiddity-inbuild` and `quiddity-lsp`) for Windows, Linux (x64 and ARM64) and macOS (Apple silicon only). Each is a native program with Inform's resources and compiled kits beside it, so you just unpack it and run it. `tools/package.sh` makes the same thing for whatever platform you run it on. On a Mac with Apple silicon or on Linux, Homebrew can install them instead, and keep them up to date with `brew upgrade`:

```sh
brew install jeffnyman/tap/quiddity
```

### Trying It Out

If you'd rather build the tools yourself, you'll need the .NET 10 SDK. From the root of this repository:

```sh
dotnet build -c Release
```

That puts `quiddity` in `src/Quiddity.Command/bin/Release/net10.0`, with a copy of Inform's built-in resources (the Standard Rules, the kits, the templates and so on) beside it, so you can run it from any directory. It helps to give it a short name. In Bash:

```sh
alias quiddity=$PWD/src/Quiddity.Command/bin/Release/net10.0/quiddity
```

Or in PowerShell:

```powershell
Set-Alias quiddity "$PWD\src\Quiddity.Command\bin\Release\net10.0\quiddity.exe"
```

In a directory of your choice, make a project:

```sh
quiddity new Hello
```

That makes the project folder `Hello.inform`, just as the Inform app would, with its source text in `Hello.inform/Source/story.ni` and its IFID (the story's unique identifier) in `Hello.inform/uuid.txt`. You can edit the source text in any text editor. For example:

```text
"Hello" by "A. Writer"

The Garden is a room. "A small walled garden, overgrown with roses."

A sundial is in the Garden. The description of the sundial is "It reads: 'I count only the sunny hours.'"

Test me with "x sundial".

Release along with an interpreter.
```

Then build it:

```sh
quiddity build
```

With no project named, `quiddity` uses the project you're in, or the only one in the current folder. This compiles the source text to Inform 6 (`Hello.inform/Build/auto.inf`), and that to a Glulx story file, `Hello.inform/Build/output.ulx`, which any Glulx interpreter (such as Lectrote, Gargoyle or glulxe) can play. Add `--format zmachine` if you want a Z-machine story file (`output.z8`) instead. To make that the project's own setting, choose it in Cosm's Project Settings, which keeps it in the project's `Settings.plist`, where `quiddity` reads it. If the source text has problems, they're listed one to a line, with the file and line of each, and they're in `Hello.inform/Build/Problems.html` too. The first build also compiles the kits, but only that once.

To play it, there and then:

```sh
quiddity play
```

That builds the project and plays it in the terminal, with Quiddity's own interpreter. The status line is shown whenever it changes. Saving and restoring ask for a file name. Pictures and sounds can't be shown in a terminal, so if a story has them, a line says so once, and play carries on. You can pipe commands in, too, which is a quick way to try out a walkthrough:

```sh
quiddity play --transcript session.txt < walkthrough.txt
```

`quiddity play` also plays any Glulx or Z-machine story file (versions 3, 5 and 8), or a Blorb of either: `quiddity play Hello.inform/Build/output.ulx`, say.

To run the tests:

```sh
quiddity test
```

That builds the project with predictable random numbers and runs each test from the story's start, as the Inform apps' `test` command does. The first time a test runs, what it printed is recorded as what's expected of it, in `Hello.materials/Tests/me.txt`. After that, each run is compared with it, turn by turn, as Inform's own test tool compares them, and `quiddity` reports each turn that differs. Cosm and VS Code keep tests' expected output in the same place, so all three agree. If a change is one you meant, `quiddity test --accept` makes the latest output what's expected.

To release it, as the Inform app's Release button does:

```sh
quiddity release
```

That packages a Blorb file and releases whatever the source asks for into `Hello.materials/Release`. Here that's `Hello.gblorb` and, because of "Release along with an interpreter," a web page, `play.html`, that plays the story in a browser.

Inform 6 programs work much the same way:

```sh
quiddity new Cave.inf --library punyinform
quiddity play Cave.inf -- -v3
```

Anything after `--` goes to Inform 6 as its own switches, here to make a version 3 story.

Extensions are installed into a project the way the Inform apps install them. `quiddity` shows what the installer would do, and asks before doing it (`--yes` skips the question):

```sh
quiddity extension install Locksmith.i7x
quiddity extension modernize "Locksmith by Emily Short"
quiddity extension test "Locksmith by Emily Short"
```

`modernize` converts an `.i7x` extension to the folder format, `.i7xd`, and `test` runs an `.i7xd` extension's examples and test cases as Inform's own test tool does (`--bless` records what they print as what's expected of them). `quiddity extension uninstall` removes one again.

`quiddity index --browser` writes a copy of the project's Index that works in any web browser (see below) and opens it, and `quiddity docs` opens the manuals, Writing with Inform and The Recipe Book, in your browser.

`quiddity` exits with 0 when all went well, 1 when the story has problems or a test differs, 2 when the command itself was wrong, and 3 when something else failed, such as a file that couldn't be read. Its results go to standard output, and its messages and progress to standard error, so scripts can tell them apart.

### Upstream's Tools

Each of upstream's tools has a Quiddity counterpart under its own name, taking the same command-line options as upstream's: `quiddity-inbuild` (for `inbuild`), `quiddity-inter`, `quiddity-inform6` and `quiddity-inblorb`. Given upstream's flags instead of a verb, `quiddity` is the compiler, upstream's `inform7`: `quiddity -internal ... -source story.ni -o auto.inf`, say. `quiddity-inbuild`, which runs the whole chain within its own process, comes in each release beside `quiddity`, so anything written for upstream's `inbuild` works with it. Built from source, it's in `src/Quiddity.InbuildTool/bin/Release/net10.0`. In Bash:

```sh
QI=$PWD/src/Quiddity.InbuildTool/bin/Release/net10.0/quiddity-inbuild
$QI -create Hello.inform
$QI -build -project Hello.inform
$QI -release -build -project Hello.inform
```

In PowerShell, set `$QI = "$PWD\src\Quiddity.InbuildTool\bin\Release\net10.0\quiddity-inbuild.exe"` and write `& $QI` where these have `$QI`. Add `-format=Inform6/16` for the Z-machine.

### The Index in a Browser

The compiler writes a project's Index for the Inform apps, so if you open it in an ordinary web browser, its pictures are missing and its links to the source and the manuals go nowhere. Quiddity can make a copy that works anywhere:

```sh
quiddity index --browser
```

or, with upstream's tools, `$QI -build -project Hello.inform -browser-index`. This writes the copy into `Hello.materials/Browser Index`. `quiddity` opens it for you; with `$QI`, open its `index.html`. In the copy, a link to the source shows that line of it, a link to the manuals opens them, and a paste button copies its text so you can paste it into your source. The manuals for browsers are made the first time they're needed, and then kept for every project. `quiddity index` copies the Index from the last build, as does `-browser-index` without `-build`. The copy also has a page of its own, **Explore**, made from the Index as data: one search box over everything the story made (or everything Inform's own extensions make too), each entry linked to its line of the source, and the map, level by level, where choosing a room shows its exits.

As with upstream's tools, `-internal` names other resources to use, and a directory holding `inform7/Internal` is used if you run from it.

### Sections from Extensions

An extension can add sections of its own to the Index as data, and so to the Explore page. Inform's own Index pages stay exactly as Inform writes them. This works for directory extensions (`.i7xd`), which have a `Materials` folder. The extension declares its sections in `Materials/Data/index-sections.json`. (Inform only allows certain folders inside `Materials`, and `Data` is one of them. Files there only go into a release when a story names them, so this one doesn't.)

```jsonc
// Comments and trailing commas are fine
{
  "sections": [
    { "title": "Reagents", "about": "Everything in the story that can be mixed.",
      "show": [ { "instancesOf": "reagent" }, { "kindsOf": "reagent" } ] },
    { "title": "Lab Tools itself",
      "show": [ { "madeHere": true } ] },
    { "title": "Mixing",
      "show": [ { "category": "actions", "name": "mixing" }, { "category": "rulebooks", "name": "mixing rulebook" } ] }
  ]
}
```

Each section has a `title`, an optional `about`, and a `show` list. Each item in `show` picks out entries of the Index, in this order:

- **`instancesOf`:** every instance of a kind, or of a kind of it, such as everything the story makes that's a reagent.
- **`kindsOf`:** every kind of a kind, not counting the kind itself.
- **`madeHere`:** everything the extension itself makes. Add a `category` to keep to one of them.
- **`category` and `name`:** one entry, by its name (in any case). The categories are `kinds`, `instances`, `actions`, `rulebooks`, `rules`, `phrases`, `scenes`, `tables`, `variables`, `properties`, `relations` and `lexicon`.

The sections are worked out when the story compiles, against what it actually contains, so a section about reagents lists the story's reagents. Nothing an extension declares can stop a story compiling. Anything that can't be used (a section with no title, a category that doesn't exist, a name that names nothing) is listed with the sections, and the Explore page shows it.

## Within a Program

The NuGet package [Quiddity](https://www.nuget.org/packages/Quiddity) (`src/Quiddity.Embedding`) runs the same toolchain from .NET code, the way a language server or a game engine might, without starting a process:

```sh
dotnet add package Quiddity
```

### Compiling and Building

```csharp
using Quiddity;

var context = new CompilationContext(new CompilationOptions { Format = StoryFormat.Glulx });

var compiled = context.Compile(Story.FromSource("The Lab is a room."));
Console.Write(compiled.Output);       // progress, and any problems, as the tool prints them
var inform6 = compiled.InformSix;     // the generated Inform 6, if translation succeeded

var built = context.Build(Story.FromProject("Hello.inform"));
if (built.Succeeded) File.WriteAllBytes("Hello.ulx", built.StoryFile!);
```

A story is either a project on disk or source text by itself. `Story.CreateProject` makes a new project on disk, the way the Inform apps do: its `story.ni` (a title line and a room, or source you give) and a `uuid.txt` with a new IFID. Each problem in the source text also comes back as a record, with the places in the source it refers to:

```csharp
foreach (var problem in compiled.Problems)
    Console.WriteLine(problem);   // Source/story.ni:1: problem PM_KindsIncompatible: You wrote ...
```

`Compile` and `Build` also take an `IProgress<CompilationProgress>`, which is told the percentage and stage as upstream's progress bar shows them, and a `CancellationToken`. A few other things worth knowing:

- **The Index.** The results carry the story's Index: its HTML pages and `Headings.xml`, by path. Turning off `CompilationOptions.Index` makes compiling a bit quicker. `WriteBrowserIndex` writes the copy of the Index for browsers described above.
- **The Index as data.** `IndexData` gives the same information as records: the story's kinds, instances, actions, rules, phrases, scenes, tables, variables, properties, relations and lexicon, each with the file and line where it was made, and the map: each room's place on the World page's grid, its region and color, and its exits. `Extensions` has the sections the story's extensions add (see "Sections from Extensions" above), and `ItemOf` gives the item each of their entries names. `StoryDefinitions` looks names up in it: what's named at a place in a line, and what might complete the words typed there. It's what the language server's and Cosm's go to definition, hover and completion are built on. Both are experimental for now, so using it gives the warning `QUIDDITY001`.
- **Extensions.** `InstallExtension`, `UninstallExtension` and `ModerniseExtension` change a project's extensions the way the Inform apps do: first reporting what they'd do, and then, once confirmed, doing it.
- **Inform 6 programs.** `CheckInform6` compiles an Inform 6 program (an `.inf` file) with Quiddity's port of Inform 6, the way `inform6` would from the program's own folder, and throws the story file away. You get what it printed, and its errors and warnings as `Problem`s, each with its file and line. You can give it switches (such as `-G`, or `+include_path=` for a library), and the text of any file as an editor has it, unsaved, in place of what's on the disk. Its `Inform6Definitions` (experimental, like the Index as data) are the names the program defines, each with its kind and the file and line that defines it, with lookups for an editor: the name at a place in a line, and the names that begin with what's typed. `BuildInform6` compiles it the same way but keeps the story file, if there are no errors: it's written where `inform6` would write it, beside the program and named after it (`story.z5`, `story.ulx`), unless you say where. You get its bytes and path in the `BuildResult`. A program that includes the Inform 6 Library or PunyInform gets the copy Quiddity includes (installed beside your program as `Inform6Libraries`), unless an include path is given, and `Inform6Libraries.NewProgram` gives the text of a new program for either library, or none.
- **Resources.** The package brings Inform's resources, with the kits compiled for both virtual machines, and copies them beside your program as `Internal` when it's built or published. `CompilationOptions.InternalDirectory` can name a different copy. (A project inside this repository gets the resources by setting the MSBuild property `QuiddityInstallsResources` to `true`, as `quiddity-inbuild` does.)
- **Threads.** A context can be used from several threads at once, and each run can have its own `WorkingDirectory`.
- **Speed.** A program that compiles again and again, like an editor, compiles about a fifth quicker with server garbage collection (`<ServerGarbageCollection>true</ServerGarbageCollection>` in its project file).

### Playing

You can play a story file with Ephemeris, Quiddity's interpreter, the way an IDE's play pane or Skein would. A `PlaySession` runs the story on its own thread until it waits for input, ends, or runs past an instruction budget. Each pause carries what the story did as records (text printed with its style, windows arranged, the status line drawn into a grid), in one window model for both virtual machines, along with the input it's waiting for:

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

Some details:

- **What plays.** Glulx and Z-machine stories, and their Blorbs. `OpenFile` plays a story that was built in a project but not released, with the pictures and sounds its `manifest.plist` lists, as the Inform apps do. `GetResource` gives you each picture or sound to show or play.
- **Glk.** A Glulx story gets Glk's whole window model (buffer, grid, graphics and blank windows). Timers, hyperlinks, clicks, pictures and sounds come to you as events, and you answer them (`SendTimer`, `SendHyperlink`, `SendClick`, `SendSoundEnded` and so on). Answering input the story didn't ask for throws.
- **Stopping.** `RunAsync` takes a `CancellationToken`, and disposing of the session stops the story.
- **Snapshots.** A snapshot of a session that's waiting for input can be restored to a new, independent session at the same point, the way a Skein returns to a point in a thread of commands. It's restored by replaying the story's input from the start, which works because a session's random numbers are always seeded.

`tools/pack-nuget.sh` makes the package, and `tools/test-nuget.sh` tests it the way a program using it would. The release workflow does both, and publishes the package to nuget.org on a version tag.

## In an Editor

`quiddity-lsp` is Quiddity's language server. It comes with `quiddity` in each release (and with Homebrew). An editor that speaks the Language Server Protocol runs it and talks to it over its standard input and output. The VS Code extension, [Quiddity for Visual Studio Code](editors/vscode), is the easiest way to use it, but nothing about it is tied to VS Code. It works in Neovim, for example.

Here's what it gives any editor:

- **Problems as diagnostics.** The compiler's problems and warnings are marked on the lines they refer to, with their codes (such as `PM_KindsIncompatible`), the whole message, and the other places it names. A story in a project (an `.inform` folder) is compiled when you open it and each time you save a file of the project, in the project itself, just as the Inform apps compile it. That also keeps the project's Index up to date. A story by itself (a `.ni` file that's in no project) is compiled from the text in the editor, saved or not, a moment after each change.
- **Inform 6's errors and warnings.** An Inform 6 program (an `.inf` file that isn't in a project) is compiled with Quiddity's port of Inform 6, from the text in the editor, saved or not, a moment after each change, as `inform6` would compile it from the program's folder. Its errors and warnings are marked where they lie, in the program or in the files it includes. A change to an included file (`.h`, `.i6` or `.i6h`) compiles every open program again, since any of them might include it. The program's `!%` lines are followed, and the editor can give Inform 6 more switches and paths as the initialization option `inform6Arguments`. A program using the Inform 6 Library or PunyInform gets the copy Quiddity includes, unless an include path is given. Go to definition, hover and completion work in Inform 6 programs and the files they include too, from the names Inform 6 found when it last compiled the program; the outline is left to the editor.
- **An outline.** The volumes, books, parts, chapters and sections of a story or an extension, nested, and found the way the compiler finds headings, with the tables, phrases and rules under each. It works even on source text that doesn't compile yet.
- **Headings in files of their own.** In a project's `story.ni`, the file named by a heading such as `Chapter 7 - Into the Woods (see "woods.i7")` is a document link to `.materials/Source/woods.i7`, and go to definition on the name goes there too. The link's `data` says whether the file exists and, if it doesn't, what it has to begin with (the heading, then a blank line), so an editor can make it; the VS Code extension does.
- **Go to definition and hover.** These come from the story's Index, as of its last compilation that succeeded. Inform's names are often several words long, so the server looks for the longest name around the cursor (a kind, a thing, an action, a named rule, a scene, a table, a variable, a relation, an adjective, and so on). Go to definition takes you to where it was made, and hovering shows what it is ("a beaker, in the Lab") and where. A phrase you've written is found by its fixed words: `polish the red beaker carefully` goes to `To polish (item - a thing) carefully:`. One limit is worth being clear about: these are definitions, not references. The text is matched with the names, so nothing knows that a particular "it" means the beaker. Things made by Inform's own extensions are described, but have nowhere to go.
- **Completion.** The names in the story's Index that begin with the words you've typed, completing all of them: `the red b` offers `red beaker`. Phrases, both Inform's own and yours, are offered as snippets with their values to fill in: `pol` offers `polish (thing)`, which puts in `polish thing` with `thing` ready to type over. Nothing is offered inside quoted text.

Beyond the standard protocol, it has requests of its own, which the VS Code extension uses for everything an IDE does:

- **Building.** `quiddity/build` builds or releases a project as `quiddity-inbuild -build` does, in the format and with the testing settings of its `Settings.plist`, sending its progress as it goes. It can be cancelled.
- **Extensions.** `quiddity/extension` installs an extension into a project, or uninstalls or modernises one there, as the Inform apps do: first reporting, as an HTML page, what it would do, and then, once confirmed, doing it.
- **Playing.** `quiddity/play/open`, `quiddity/play/send` and `quiddity/play/close` play a story file with Ephemeris a turn at a time, giving what the story did (its windows, text and the input it's waiting for) as the events of a `PlaySession`, in JSON. `quiddity/play/resource` gives a picture or sound the events name, and `quiddity/play/send` also passes on clicks, changes of the screen's size, and the ends of sounds and changes of volume the story asked to hear about.
- **Replaying.** `quiddity/replay` plays a thread of commands from the start of a story, with its clock and random numbers fixed, giving what it printed after each, the way a Skein replays a thread. `quiddity/play/open` can also play a thread before play goes on.
- **Testing.** `quiddity/test` builds a project with predictable random numbers and plays its `Test ... with` scripts, as `test NAME`, giving what the story printed in reply to each.
- **The Index in a browser.** `quiddity/browserIndex` writes the copy of a project's Index for browsers.
- **The manuals.** `quiddity/documentation` makes *Writing with Inform* and *The Recipe Book* as HTML pages, as the Inform apps show them, from the manuals' sources installed beside the server, once, into a folder the editor names.

The editor can pass initialization options: `format` (`glulx`, the default, or `zmachine`), `internalDirectory` and `externalDirectory`.
