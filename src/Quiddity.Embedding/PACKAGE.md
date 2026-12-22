# Quiddity

[![CI](https://img.shields.io/github/actions/workflow/status/jeffnyman/quiddity/ci.yml?branch=main&style=for-the-badge&label=ci)](https://github.com/jeffnyman/quiddity/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/Quiddity?style=for-the-badge&label=nuget)](https://www.nuget.org/packages/Quiddity)

Quiddity is a port of the [Inform 7](https://ganelson.github.io/inform-website/) toolchain to C#: the compiler, Inform 6, and the tools that build a story into a Glulx or Z-machine story file and a Blorb. It matches Inform 10.2 byte for byte. This package runs all of it inside your .NET program, the way a language server, an editor or a game engine might, without starting a process. It also brings Quiddity's own interpreter, so your program can play the stories it builds.

```sh
dotnet add package Quiddity
```

## Compiling and Building

```csharp
using Quiddity;

var context = new CompilationContext(new CompilationOptions { Format = StoryFormat.Glulx });

// Translate source text to Inform 6, reporting any problems
var compiled = context.Compile(Story.FromSource("The Lab is a room."));
foreach (var problem in compiled.Problems)
    Console.WriteLine(problem);   // Source/story.ni:1: problem PM_KindsIncompatible: You wrote ...

// Build a project all the way to a story file
var built = context.Build(Story.FromProject("Hello.inform"));
if (built.Succeeded) File.WriteAllBytes("Hello.ulx", built.StoryFile!);
```

- `Compile` gives you what the compiler printed, each problem as a record (its code, its message, and the places in the source it refers to), and the generated Inform 6.
- `Build` also gives you the story file and, with `Release = true`, the Blorb.
- Both take an `IProgress<CompilationProgress>`, which is told the compiler's percentage and stage, and a `CancellationToken`.
- A story is either an `.inform` project on disk or source text by itself, which is compiled in a temporary project. `Story.CreateProject` makes a new project on disk, as the Inform apps do: its `story.ni` (a title line and a room, or source you give) and a `uuid.txt` with a new IFID.
- A context can be used from several threads at once.
- If your program compiles again and again, like an editor or a language server, it'll compile about a fifth quicker with server garbage collection: `<ServerGarbageCollection>true</ServerGarbageCollection>` in its project file.

### The Index, Extensions and the Manuals

- **The Index.** The results carry the story's Index (its HTML pages and `Headings.xml`). Turning off `CompilationOptions.Index` makes compiling a little quicker.
- **The Index as data.** `IndexData` gives the same information as records: the story's kinds, instances, actions, rulebooks and rules, phrases, scenes, tables, variables, properties, relations and lexicon, each with the file and line where it was made, and the map: each room's place on the World page's grid, its region and color, and its exits. `Extensions` has the sections the story's directory extensions declare in `Materials/Data/index-sections.json`, each entry leading to its item through `ItemOf`. `StoryDefinitions` looks names up in it: what's named at a place in a line of source, and what might complete the words typed there. That's what Quiddity's language server and its IDE, Cosm, build go to definition, hover and completion on. Both are experimental for now, so using it gives the warning `QUIDDITY001`.
- **The Index in a browser.** `WriteBrowserIndex` writes a copy of a built project's Index that any web browser can show, with its images and its links to the source, the manuals and the extensions' documentation all working, into the project's `.materials/Browser Index`, along with a page that explores the Index as data: a search over everything, and the map.
- **Extensions.** `InstallExtension`, `UninstallExtension` and `ModerniseExtension` change a project's extensions as the Inform apps do: first reporting, as an HTML page, what they'd do, and then, once confirmed, doing it.
- **The manuals.** `MakeDocumentation` makes the manuals the Inform apps show, *Writing with Inform* and *The Recipe Book*, as HTML pages from the Markdown of a documentation set, just as upstream's build makes them for the apps.
- **Inform 6 programs.** `CheckInform6` compiles an Inform 6 program (an `.inf` file) with Quiddity's port of Inform 6, the way `inform6` would from the program's own folder, and throws the story file away. You get what it printed, and its errors and warnings as `Problem`s, each with its file and line. You can give it switches (such as `-G`, or `+include_path=` for a library), and the text of any file as an editor has it, unsaved, in place of what's on the disk. Its `Inform6Definitions` (experimental, like the Index as data) are the names the program defines, each with its kind and the file and line that defines it, with lookups for an editor: the name at a place in a line, and the names that begin with what's typed. `BuildInform6` compiles it the same way but keeps the story file, if there are no errors: it's written where `inform6` would write it, beside the program and named after it (`story.z5`, `story.ulx`), unless you say where. You get its bytes and path in the `BuildResult`. A program that includes the Inform 6 Library or PunyInform gets the copy the package includes (copied beside your program as `Inform6Libraries`), unless an include path is given, and `Inform6Libraries.NewProgram` gives the text of a new program for either library, or none.
- **Project settings.** The Inform apps keep a project's settings in its `Settings.plist`, which the compiler itself doesn't read. `ProjectSettings.Of(project).Options(options)` gives you options that build the project as the apps would: in its story format, and with predictable random numbers (`-rng`) if it asks for them, or (`forTesting: true`) for testing. `settings.Save(project)` writes them back the way the apps keep them, changing only the settings the file has and keeping the rest of it.

## Playing

You can play a story file with Quiddity's interpreter, Ephemeris, the way an IDE's play pane or Skein would. The story runs on its own thread and stops at each pause: when it waits for input, ends, or runs past an instruction budget. A pause carries what the story did since the last one (text printed with its style, windows arranged, a status line drawn) as records, along with the input it's waiting for.

```csharp
var build = new CompilationContext(new CompilationOptions { Format = StoryFormat.ZMachine })
    .Build(Story.FromSource("The Lab is a room. A beaker is in the Lab."));

using var session = PlaySession.Open(build, new PlayOptions { RandomSeed = 1 });
var pause = await session.RunAsync();
Console.Write(pause.MainWindowText());      // the banner, then "Lab ... You can see a beaker here. >"

session.SendLine("take beaker");
pause = await session.RunAsync();
Console.Write(pause.MainWindowText());      // "take beaker\nTaken.\n\n>"

// Or replay a list of commands from the start, as a Skein does
var turns = await PlaySession.ReplayAsync(build.StoryFile!, ["take beaker", "inventory"]);

// Or take a snapshot where the story waits, and open new sessions there
var snapshot = session.Snapshot();
using var branch = await PlaySession.RestoreAsync(snapshot);
```

- **What plays.** `Open` takes a story file (`.ulx`, `.gblorb`, `.z3`, `.z5`, `.z8` or `.zblorb`), or a `BuildResult`. `OpenFile` opens a story file on disk. A story that was built in a project but not released (`Build/output.ulx` in an `.inform` folder) plays with the pictures and sounds its project's `manifest.plist` lists, bound into a Blorb just as a release would bind them.
- **Glk.** Glulx stories are played with Glulxe on a full Glk library: several windows of every kind, styles, timers, hyperlinks, clicks, pictures and sounds. Pictures and sounds are reported as events naming the Blorb resource, for your program to show or play, and `GetResource` gives you the resource itself.
- **Options.** `PlayOptions` sets the screen's size (and, for Glulx graphics, a character cell's size in pixels), a random seed and a fixed clock for reproducible play, a working directory for saved games and transcripts, and an instruction budget per turn, which stops a story that's caught in a loop.
- **Events.** The events (`TextPrinted`, `GridTextWritten`, `WindowsArranged` and the rest) are immutable records in one window model for both virtual machines, and they serialize as JSON.
- **Answering.** Besides lines and keys, your program can answer with hyperlinks, clicks, file names, the timer (which goes off only when your program says so), a sound or volume change finished, a redraw, and a resize. `SoundPlayed` and `SoundVolumeChanged` tell you whether the story asked to hear when the sound or the change is done; if it didn't, you don't need to tell it. Answering input the story didn't ask for throws, as does running a story that's waiting for an answer.
- **Stopping.** `RunAsync` takes a `CancellationToken`, and disposing of the session stops the story.
- **Snapshots.** `Snapshot` captures a session that's waiting for input, and `RestoreAsync` opens a new, independent session at that point, by replaying the story's input from the beginning. A session given no random seed chooses one, so replays play the same way; a Glulx story that reads the clock does so only with a fixed clock.

## Testing

You can judge what a story printed against what's expected of it, the same way Inform's own test runner, intest, judges it:

```csharp
var match = TranscriptMatcher.Match(actual, expected);
if (!match.Matches) Console.Write(match.Report);
// Discrepancy on turn 2 (reply to "i"):
//     You are carrying:
//       a <inserted:red >ball

foreach (var piece in TranscriptMatcher.Differences("a ball", "a red ball"))
    Console.WriteLine($"{piece.Kind}: {piece.Text}");   // Same "a ", Added "red ", Same "ball"
```

- `Match` takes a transcript turn by turn, where a turn begins with each command a test script echoes (`>[2] i`), and reports each turn that differs, with what changed marked. Two Inform banners always match, so a story built on another day still matches.
- `Differences` compares two texts a word at a time, as intest shows them, so your program can mark what changed. It gives nothing if the two match.
- `ProjectTests` runs a project's tests as Cosm and the `quiddity` command do: `ProjectTests.Of(project)` finds the tests its `Test ... with` sentences make, `RunAsync` plays one from the story's start (built with predictable random numbers, and played with `ProjectTests.PlayOptions(storyFile)`, which fixes the clock and random numbers), and `Judge` compares what it printed with what's expected, kept in the project's `.materials/Tests/NAME.txt`, recording it the first time.

## The Skein

A project's Skein is the tree of everything played in it, which the Inform apps keep in its `Skein.skein`. You can read it, grow it, edit it and write it:

```csharp
var skein = Skein.Load(projectFolder);              // an empty Skein if there is none
var node = skein.Root;
foreach (var turn in await PlaySession.ReplayAsync(story, ["north", "test me"], options))
{
    if (turn.Command is not null) node = skein.Child(node, turn.Command);
    node = skein.Played(node, SkeinText.ReplyTo(turn.Command, turn.Pause.MainWindowText()));
}
Console.WriteLine(node.Status);                      // Unplayed, Unblessed, Matches or Differs
skein.Save(projectFolder);
```

- The file is read the way the Windows and Mac apps (and Zoom before them) write it, and written the way the Windows app writes it. A test command's reply is split into its steps, each a node of its own, as the Windows app shows it.
- A node can be blessed (`Expected = Result`), labeled, and marked as the winning one, which a release's walkthrough is made from. The Skein can be edited the way the Windows app edits it: `Edit`, `InsertBefore`, `InsertAfter`, `Branch`, `RemoveSingle`, `Move`, `Copy`, `Lock`, `Unlock` and `Trim`.
- `Status` compares a node's latest reply with what's expected of it, the way the Windows app does, leaving out a final prompt, and white space at either end, when both share it.

## Resources

Inform's built-in resources (Basic Inform, the Standard Rules, English, and the kits, already compiled) come with the package, and they're copied beside your program as `Internal` when it's built or published. `CompilationOptions.InternalDirectory` can name a different copy. `ExternalDirectory` names a further folder of extensions (upstream's `-external`). `LegacyExtensionsDirectory` names the shared folder that Inform apps before 10.1 installed extensions into (upstream's `-deprecated-external`): its extensions are found, but a build that uses one warns that it belongs in the project's materials folder.

## License

Quiddity is distributed under the Artistic License 2.0. It's derived from Inform 7 by Graham Nelson, and from Inform 6, by Graham Nelson, maintained by David Kinder and Andrew Plotkin. Its interpreter is ported from Glulxe and CheapGlk, by Andrew Plotkin (MIT License), and derived from Rezrov. `NOTICE` and `LICENSE` in the package have the details, and `CHANGES-FROM-UPSTREAM.md` documents how Quiddity differs from Inform.

The source, issues and command-line tools are at [github.com/jeffnyman/quiddity](https://github.com/jeffnyman/quiddity).
