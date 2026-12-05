// A program which uses the NuGet package Quiddity as any other would, for tools/test-nuget.sh:
// it compiles and builds stories with the resources the package installs beside it, and
// exits with 1 if anything is not as it should be. Run it with its Internal folder
// read-only, so that compiling a kit again would fail.

using Quiddity;

var failures = 0;
void Check(bool condition, string what)
{
    Console.WriteLine((condition ? "ok:     " : "FAILED: ") + what);
    if (!condition) failures++;
}

var context = new CompilationContext();

var bad = context.Compile(Story.FromSource("The Lab is a room. The Lab is a door.\n"));
Check(!bad.Succeeded && bad.InformSix is null, "a story with a problem fails");
var problem = bad.Problems.Count == 1 ? bad.Problems[0] : null;
Check(problem is { Severity: ProblemSeverity.Problem, Code: "PM_KindsIncompatible", Location: { File: "Source/story.ni", Line: 1 } },
    "its problem is reported as a record: " + problem);

const string lab = "\"Lab\" by \"Tester\"\n\nThe Lab is a room. A beaker is in the Lab.\n";
var glulx = context.Build(Story.FromSource(lab));
Check(glulx.Succeeded && glulx.StoryFile is [(byte)'G', (byte)'l', (byte)'u', (byte)'l', ..], "a Glulx story file is built");
Check(!glulx.Output.Contains("-build-kit", StringComparison.Ordinal), "no kit is compiled for it");

var z = new CompilationContext(new CompilationOptions { Format = StoryFormat.ZMachine, Release = true }).Build(Story.FromSource(lab));
Check(z.Succeeded && z.StoryFile is [8, ..] && z.Blorb is { Length: > 0 }, "a Z-machine story file and Blorb are built for release");
Check(!z.Output.Contains("-build-kit", StringComparison.Ordinal), "no kit is compiled for it");

if (failures > 0)
{
    Console.WriteLine(glulx.Output);
    Console.WriteLine(z.Output);
}
return failures == 0 ? 0 : 1;
