# Quiddity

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
- `InstallExtension`, `UninstallExtension` and `ModerniseExtension` change a project's extensions as the Inform apps do: first reporting, as an HTML page, what would be done, then, once confirmed, doing it.
- A story is an `.inform` project on disk, or source text alone, which is compiled in a temporary project.
- A context can be used from several threads at once.
- A program which compiles again and again, such as an editor or a language server, compiles about a fifth quicker with server garbage collection: `<ServerGarbageCollection>true</ServerGarbageCollection>` in its project file.

Inform's built-in resources (Basic Inform, the Standard Rules, English and the kits, already compiled) come with the package, and are copied beside your program as `Internal` when it is built or published. `CompilationOptions.InternalDirectory` can name another copy.

Quiddity is derived from Inform 7 by Graham Nelson, and from Inform 6, by Graham Nelson, maintained by David Kinder and Andrew Plotkin, under the Artistic License 2.0: see `NOTICE` and `LICENSE` in the package, and `CHANGES-FROM-UPSTREAM.md` for how it differs from Inform. Source, issues and command-line tools: [github.com/jeffnyman/quiddity](https://github.com/jeffnyman/quiddity).
