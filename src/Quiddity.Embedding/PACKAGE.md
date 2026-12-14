# Quiddity

[![CI](https://img.shields.io/github/actions/workflow/status/jeffnyman/quiddity/ci.yml?branch=main&style=for-the-badge&label=ci)](https://github.com/jeffnyman/quiddity/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/Quiddity?style=for-the-badge&label=nuget)](https://www.nuget.org/packages/Quiddity)

Quiddity is a port of the [Inform 7](https://ganelson.github.io/inform-website/) toolchain to C#: the compiler, Inform 6, and the tools which build a story into a Glulx or Z-machine story file and a Blorb. It matches Inform 10.2 byte for byte. This package runs the toolchain within a .NET program, as a language server, an editor or a game engine might, without starting a process.

To use it: `dotnet add package Quiddity`.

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

- `Compile` returns what the compiler printed, each problem as a record (its code, message and places in the source), and the Inform 6 generated.
- `Build` also returns the story file, and, with `Release = true`, the Blorb.
- Both take an `IProgress<CompilationProgress>`, told the compiler's percentage and stage, and a `CancellationToken`.
- The results carry the story's index (its HTML pages and `Headings.xml`), unless `CompilationOptions.Index` is off, which makes compiling quicker.
- `IndexData` gives the same information as data: the story's kinds, instances, actions, rulebooks and rules, phrases, scenes, tables, variables, properties, relations and lexicon, each with the file and line where it was made. It is experimental, and using it gives the warning `QUIDDITY001`.
- `InstallExtension`, `UninstallExtension` and `ModerniseExtension` change a project's extensions as the Inform apps do: first reporting, as an HTML page, what would be done, then, once confirmed, doing it.
- `WriteBrowserIndex` writes a copy of a built project's Index which any web browser can show, its images and its links to the source, the manuals and extensions' documentation all working there, into the project's `.materials/Browser Index`.
- `MakeDocumentation` makes the manuals the Inform apps show, Writing with Inform and The Recipe Book, as HTML pages, from the Markdown of a documentation set, as upstream's build makes them for the apps.
- The Inform apps keep a project's settings in its `Settings.plist`, which the compiler does not read: `ProjectSettings.Of(project).Options(options)` gives options which build it as the apps would, in its story format and with predictable random numbers (`-rng`) if it asks for them, or (`forTesting: true`) for testing. `settings.Save(project)` writes them back, as the apps keep them: changing settings where the file has them, and keeping the rest of the file.
- A story is an `.inform` project on disk, or source text alone, which is compiled in a temporary project.
- A context can be used from several threads at once.
- A program which compiles again and again, such as an editor or a language server, compiles about a fifth quicker with server garbage collection: `<ServerGarbageCollection>true</ServerGarbageCollection>` in its project file.

A story file can then be played with Quiddity's interpreter, Ephemeris, as an IDE's play pane or Skein plays it. The story runs on a thread of its own, and stops at each pause: when it waits for input, ends, or runs past an instruction budget. A pause carries what the story did since the last one (text printed with its style, windows arranged, a status line drawn) as records, and the input it waits for.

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

- `Open` takes a story file (`.ulx`, `.gblorb`, `.z5`, `.z8` or `.zblorb`), or a `BuildResult`. Glulx stories are played with Glulxe on a full Glk library: several windows of every kind, styles, timers, hyperlinks, clicks, pictures and sounds (reported as events naming the Blorb resource, for the program to show or play; `GetResource` gives the resource itself). `OpenFile` opens a story file on disk; a story built in a project but not released (`Build/output.ulx` in an `.inform` folder) is played with the pictures and sounds the project's `manifest.plist` lists from its materials folder, bound into a Blorb as a release would bind them.
- `PlayOptions` sets the screen's size (and, for Glulx graphics, a character cell's size in pixels), a random seed and a fixed clock for reproducible play, a working directory for saved games and transcripts, and an instruction budget per turn, which stops a story caught in a loop.
- The events (`TextPrinted`, `GridTextWritten`, `WindowsArranged` and the rest) are immutable records in one window model for both virtual machines, and serialize as JSON.
- Answering input that was not asked for throws, as does running a story that waits for an answer. Besides lines and keys, a program answers with hyperlinks, clicks, file names, the timer (which goes off only when the program says), a sound or volume change finished, a redraw and a resize. `SoundPlayed` and `SoundVolumeChanged` say whether the story asked to hear when the sound or the change is done; a host need not tell it otherwise. `RunAsync` takes a `CancellationToken`; disposing of the session stops the story.
- `Snapshot` captures a session waiting for input, and `RestoreAsync` opens a new, independent session at that point, by replaying the story's input from its beginning. A session given no random seed chooses one, so replays play the same way; a Glulx story that reads the clock does so only with a fixed clock.

What a story printed can be judged against what is expected of it as Inform's own test runner, intest, judges it:

```csharp
var match = TranscriptMatcher.Match(actual, expected);
if (!match.Matches) Console.Write(match.Report);
// Discrepancy on turn 2 (reply to "i"):
//     You are carrying:
//       a <inserted:red >ball

foreach (var piece in TranscriptMatcher.Differences("a ball", "a red ball"))
    Console.WriteLine($"{piece.Kind}: {piece.Text}");   // Same "a ", Added "red ", Same "ball"
```

- `Match` takes a transcript turn by turn, a turn beginning with each command a test script echoes (`>[2] i`), and reports each turn that differs, with what changed marked; two Inform banners always match, so a story built on another day still matches.
- `Differences` compares two texts a word at a time, as intest shows them, for a program to mark what changed; it gives nothing if the two match.

A project's Skein, the tree of everything played in it that the Inform apps keep in its `Skein.skein`, can be read, grown, edited and written:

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

- The file is read as the Windows and Mac apps (and Zoom before them) write it, and written as the Windows app writes it. A test command's reply is split into its steps, each a node, as the Windows app shows it.
- A node can be blessed (`Expected = Result`), labeled, and marked as the winning one, from which a release's walkthrough is made; and the Skein edited as the Windows app edits it: `Edit`, `InsertBefore`, `InsertAfter`, `Branch`, `RemoveSingle`, `Move`, `Copy`, `Lock`, `Unlock` and `Trim`.
- `Status` compares a node's latest reply with what is expected of it as the Windows app does, without a final prompt and white space at either end which both share.

Inform's built-in resources (Basic Inform, the Standard Rules, English and the kits, already compiled) come with the package, and are copied beside your program as `Internal` when it is built or published. `CompilationOptions.InternalDirectory` can name another copy. `ExternalDirectory` names a further folder of extensions (upstream's `-external`), and `LegacyExtensionsDirectory` the shared folder Inform apps before 10.1 installed extensions into (upstream's `-deprecated-external`: its extensions are found, but a build that uses one warns that it belongs in the project's materials folder).

Quiddity is derived from Inform 7 by Graham Nelson, and from Inform 6, by Graham Nelson, maintained by David Kinder and Andrew Plotkin, under the Artistic License 2.0: see `NOTICE` and `LICENSE` in the package, and `CHANGES-FROM-UPSTREAM.md` for how it differs from Inform. Source, issues and command-line tools: [github.com/jeffnyman/quiddity](https://github.com/jeffnyman/quiddity).
