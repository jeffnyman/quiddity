using Quiddity;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// Quiddity's public API, <see cref="CompilationContext"/> (see <c>CHANGES-FROM-UPSTREAM.md</c>),
/// with stories given as source text. Its builds of projects are checked against the
/// reference in <see cref="ChainCases"/>.
/// </summary>
public sealed class EmbeddingTests
{
    private const string Lab = "\"Lab\" by \"Tester\"\n\nThe Lab is a room. A beaker is in the Lab.\n";

    private static CompilationContext Context(StoryFormat format = StoryFormat.Glulx) => new(new CompilationOptions
    {
        InternalDirectory = Staging.Slashed(Path.Combine(Staging.Root, "inform7", "Internal")),
        Format = format,
    });

    private static T Shared<T>(Func<T> run)
    {
        Staging.TestKitsLock.EnterReadLock();
        try
        {
            return run();
        }
        finally
        {
            Staging.TestKitsLock.ExitReadLock();
        }
    }

    [Fact]
    public void CompilesSourceText()
    {
        var result = Shared(() => Context().Compile(Story.FromSource(Lab)));
        Assert.True(result.Succeeded, result.Output);
        Assert.Equal(0, result.ExitCode);
        Assert.Contains("has successfully been translated", result.Output, StringComparison.Ordinal);
        Assert.NotNull(result.InformSix);
        Assert.StartsWith("!% ", result.InformSix, StringComparison.Ordinal);
        Assert.Contains("Global story_tense", result.InformSix, StringComparison.Ordinal);
        Assert.NotNull(result.ProblemsReport);
    }

    [Fact]
    public void ReportsProblems()
    {
        var result = Shared(() => Context().Compile(Story.FromSource("The Lab is a room. The Lab is a door.\n")));
        Assert.False(result.Succeeded);
        Assert.NotEqual(0, result.ExitCode);
        Assert.Contains("Translation failed: 1 problem found", result.Output, StringComparison.Ordinal);
        Assert.Null(result.InformSix);
        Assert.NotNull(result.ProblemsReport);

        var problem = Assert.Single(result.Problems);
        Assert.Equal(ProblemSeverity.Problem, problem.Severity);
        Assert.NotNull(problem.Code);
        Assert.StartsWith("PM_", problem.Code, StringComparison.Ordinal);
        Assert.Equal(new ProblemLocation("source text", "Source/story.ni", 1), problem.Location);

        var build = Shared(() => Context().Build(Story.FromSource("The Lab is a room. The Lab is a door.\n")));
        Assert.False(build.Succeeded);
        Assert.Null(build.StoryFile);
        Assert.Null(build.InformSix);
        Assert.Equal(result.Problems, build.Problems);
    }

    [Fact]
    public void LocatesProblemsInTheSource()
    {
        const string source = "\"Lantern\" by \"A. Tester\"\n\nThe Cellar is a room.\n\n" +
            "The brass lantern is in the Attic of the Cellar of the Moon on Tuesday.\nThe lantern is a kind of value.\n";
        var result = Shared(() => Context().Compile(Story.FromSource(source)));
        var problem = Assert.Single(result.Problems);
        Assert.Equal([6, 5], problem.Locations.Select(l => l.Line));
        Assert.All(problem.Locations, l => Assert.Equal("source text", l.Description));
        Assert.StartsWith("You wrote ''The lantern is a kind of value' (source text, line 6)', but that seems to say",
            problem.Message, StringComparison.Ordinal);
        Assert.Contains("Translation failed: 1 problem found", result.Output, StringComparison.Ordinal);

        Assert.Empty(Shared(() => Context().Compile(Story.FromSource(Lab))).Problems);
    }

    [Fact]
    public void FindsExtensionsInTheLegacyExtensionsArea()
    {
        var nest = Path.Combine(Path.GetTempPath(), "quiddity-legacy-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(Path.Combine(nest, "Extensions", "A Tester"));
            File.WriteAllText(Path.Combine(nest, "Extensions", "A Tester", "Beakers.i7x"),
                "Beakers by A Tester begins here.\n\nA beaker is a kind of container.\n\nBeakers ends here.\n");
            var story = Story.FromSource(Lab.Replace("A beaker is", "Include Beakers by A Tester.\n\nThe flask is a beaker. It is", StringComparison.Ordinal));

            // Without the area the extension is not found
            Assert.False(Shared(() => Context().Compile(story)).Succeeded);

            // From an external nest it is found quietly; from the legacy area, with upstream's warning
            var external = Shared(() => new CompilationContext(Context().Options with { ExternalDirectory = Staging.Slashed(nest) }).Compile(story));
            Assert.True(external.Succeeded, external.Output);
            Assert.Empty(external.Problems);
            var legacy = Shared(() => new CompilationContext(Context().Options with { LegacyExtensionsDirectory = Staging.Slashed(nest) }).Compile(story));
            Assert.True(legacy.Succeeded, legacy.Output);
            var warning = Assert.Single(legacy.Problems);
            Assert.Equal(ProblemSeverity.Warning, warning.Severity);
            Assert.Contains("was included from an external location", warning.Message, StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(nest, true);
        }
    }

    [Fact]
    public void CompilesHeadingsReadFromAFileBeneathOtherHeadings()
    {
        // Upstream halts here: the file's chapters and sections are placed beneath the Part,
        // two levels below the top, but their indentation counts only one (see CHANGES-FROM-UPSTREAM.md)
        var folder = Path.Combine(Path.GetTempPath(), "quiddity-see-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(Path.Combine(folder, "T.inform", "Source"));
            Directory.CreateDirectory(Path.Combine(folder, "T.materials", "Source"));
            File.WriteAllText(Path.Combine(folder, "T.inform", "uuid.txt"), "6A2D51A4-0000-4000-8000-000000000002\n");
            File.WriteAllText(Path.Combine(folder, "T.inform", "Source", "story.ni"),
                "\"T\" by \"Tester\"\n\nVolume 1 - World\n\nBook 1 - Places\n\nThe Hall is a room.\n\n" +
                "Part 2 - Things (see \"things.i7\")\n\nBook 2 - More\n\nVolume 2 - Testing\n\nTest me with \"look\".\n");
            File.WriteAllText(Path.Combine(folder, "T.materials", "Source", "things.i7"),
                "Part 2 - Things\n\nChapter 1 - Small\n\nSection 1 - Pebble\n\nA pebble is in the Hall.\n\n" +
                "Section 2 - Grain\n\nA grain is in the Hall.\n\nChapter 2 - Large\n\nA boulder is in the Hall.\n");
            var result = Shared(() => Context().Compile(Story.FromProject(Staging.Slashed(Path.Combine(folder, "T.inform")))));
            Assert.True(result.Succeeded, result.Output);
            Assert.Empty(result.Problems);
            Assert.Contains("4 things", result.Output, StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    [Fact]
    public void BuildsStoryFilesAtOnce()
    {
        // Two runs at once, one for each virtual machine
        BuildResult? glulx = null, z = null;
        Shared(() =>
        {
            Parallel.Invoke(
                () => glulx = Context().Build(Story.FromSource(Lab)),
                () => z = Context(StoryFormat.ZMachine).Build(Story.FromSource(Lab)));
            return 0;
        });
        Assert.True(glulx!.Succeeded, glulx.Output);
        Assert.Equal("Glul"u8.ToArray(), glulx.StoryFile![..4]);
        Assert.Null(glulx.Blorb);
        Assert.True(z!.Succeeded, z.Output);
        Assert.Equal(8, z.StoryFile![0]);
    }

    [Fact]
    public void ReportsProgress()
    {
        var compiling = new Recorder();
        var result = Shared(() => Context().Compile(Story.FromSource(Lab), compiling));
        Assert.True(result.Succeeded, result.Output);
        var percents = compiling.Seen.Select(p => p.Percent!.Value).ToList();
        Assert.Equal(percents.Order(), percents);
        Assert.Equal(percents.Distinct(), percents);
        Assert.Equal(new CompilationProgress("Finishing work", 100), compiling.Seen[^1]);
        Assert.Contains(compiling.Seen, p => p.Stage == "Generating code");

        // Every percentage the compiler prints (fewer: it prints a change of 3 or more) is reported
        var printed = System.Text.RegularExpressions.Regex.Matches(result.Output, @"^\+\+ (\d+)% \((.*)\)$",
                System.Text.RegularExpressions.RegexOptions.Multiline)
            .Select(m => new CompilationProgress(m.Groups[2].Value, int.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture)))
            .ToList();
        Assert.NotEmpty(printed);
        Assert.All(printed, p => Assert.Contains(p, compiling.Seen));

        var building = new Recorder();
        var build = Shared(() => Context().Build(Story.FromSource(Lab), building));
        Assert.True(build.Succeeded, build.Output);
        var tools = building.Seen.Where(p => p.Percent is null).Select(p => p.Stage).ToList();
        Assert.Equal(["Translating the source text", "Compiling the Inform 6 code"], tools);
        Assert.Contains(new CompilationProgress("Finishing work", 100), building.Seen);
    }

    [Fact]
    public void CarriesTheIndex()
    {
        var result = Shared(() => Context().Compile(Story.FromSource(Lab)));
        Assert.NotNull(result.Index);
        Assert.Contains("Welcome.html", result.Index.Keys);
        Assert.Contains("Headings.xml", result.Index.Keys);
        Assert.Contains(result.Index.Keys, k => k.StartsWith("Details/", StringComparison.Ordinal));
        Assert.Contains("beaker", result.Index["World.html"], StringComparison.Ordinal);

        var unindexed = Shared(() => new CompilationContext(Context().Options with { Index = false }).Compile(Story.FromSource(Lab)));
        Assert.True(unindexed.Succeeded, unindexed.Output);
        Assert.Null(unindexed.Index);

        var failed = Shared(() => Context().Compile(Story.FromSource("The Lab is a room. The Lab is a door.\n")));
        Assert.Null(failed.Index);

        var build = Shared(() => Context().Build(Story.FromSource(Lab)));
        Assert.NotNull(build.Index);
        Assert.Contains("Welcome.html", build.Index.Keys);
    }

#pragma warning disable QUIDDITY001 // Inform 6's names are experimental
    [Fact]
    public void KnowsWhereAnInform6ProgramDefinesItsNames()
    {
        var folder = Directory.CreateTempSubdirectory("quiddity-i6-");
        try
        {
            var main = Path.Combine(folder.FullName, "story.inf");
            var included = Path.Combine(folder.FullName, "extra.h");
            File.WriteAllText(main, "Constant Story \"Lab\";\nInclude \"extra\";\nGlobal score_kept = 0;\nArray scores --> 4;\n" +
                "Attribute shiny;\nProperty weight;\nClass Box with weight 1;\nBox crate \"crate\" has shiny, with heft 3;\n" +
                "[ Main; score_kept = Helper(crate.heft); ];\n[ TakeSub; ];\nVerb 'take' * noun -> Take;\n" +
                "[ Later; <Take crate>; return ##Take; ];\n");
            File.WriteAllText(included, "! Extra\nConstant LIMIT = 10;\n[ Helper x; return x + LIMIT; ];\n");
            var result = new CompilationContext().CheckInform6(main);
            Assert.True(result.Succeeded, result.Output);
            var known = result.Inform6Definitions;
            Assert.NotNull(known);

            // Each defined where it was, in the file included too; the compiler's own names left out
            Assert.Equal(
            [
                "Constant Story story.inf:1", "Constant LIMIT extra.h:2 = 10", "Routine Helper extra.h:3",
                "GlobalVariable score_kept story.inf:3", "Array scores story.inf:4", "Attribute shiny story.inf:5",
                "Property weight story.inf:6", "Class Box story.inf:7", "Object crate story.inf:8",
                "IndividualProperty heft story.inf:8", "Routine Main story.inf:9", "Routine TakeSub story.inf:10",
                "Action Take story.inf:11", "Routine Later story.inf:12",
            ], known.Symbols.Select(s => $"{s.Kind} {s.Name} {Path.GetFileName(s.Place.File)}:{s.Place.Line}{(s.Value is { } v ? $" = {v}" : "")}"));
            Assert.Equal([Path.GetFullPath(main), Path.GetFullPath(included)], known.Files);
            // The library's kinds are Inform 6's
            Assert.Equal(Enum.GetNames<Quiddity.Inform6.Inform6SymbolKind>(), Enum.GetNames<Inform6DefinitionKind>());

            // Found by name, in any case, but not in strings or comments
            const string line = "[ Main; score_kept = helper(crate.heft); print \"crate\"; ! crate\n";
            string Named(int at) => string.Join(", ", known.At(line, at).Select(n => $"{n.Definition.Name} {n.Start}-{n.End}"));
            Assert.Equal("Main 2-6", Named(2));
            Assert.Equal("Main 2-6", Named(6));
            Assert.Equal("Helper 21-27", Named(24));
            Assert.Equal("crate 28-33", Named(30));
            Assert.Equal("heft 34-38", Named(35));
            Assert.Equal("", Named(line.IndexOf("\"crate", StringComparison.Ordinal) + 2));
            Assert.Equal("", Named(line.LastIndexOf("crate", StringComparison.Ordinal) + 1));

            // Actions from ## and grammar lines, and their routines by name
            Assert.Equal("Take", string.Join(", ", known.At("    return ##Take;", 14).Select(n => n.Definition.Name)));
            Assert.Equal("Take", string.Join(", ", known.At("Verb 'take' * noun -> Take;", 23).Select(n => n.Definition.Name)));
            Assert.Equal("TakeSub", string.Join(", ", known.At("TakeSub();", 3).Select(n => n.Definition.Name)));
            Assert.Equal("an action (its routine is TakeSub)", Inform6Definitions.Describe(known.Symbols.Single(s => s.Name == "Take")));
            Assert.Equal("a constant, 10", Inform6Definitions.Describe(known.Symbols.Single(s => s.Name == "LIMIT")));

            // Completion: the names that begin with what is typed, actions after ##
            Assert.Equal(["scores", "score_kept"], known.Complete("    sco", 7).Select(c => c.Definition.Name));
            Assert.Equal(4, known.Complete("    sco", 7)[0].Start);
            Assert.Equal(["Take"], known.Complete("    <##", 7).Select(c => c.Definition.Name));
            Assert.Empty(known.Complete("    print \"sco", 14));

            // A program with an error still has the names defined, as far as Inform 6 read it
            var broken = new CompilationContext().CheckInform6(main, sourceText: path =>
                path == Path.GetFullPath(main) ? "Include \"extra\";\n[ Main; x = ; ];\n[ After; ];\n" : null);
            Assert.False(broken.Succeeded);
            Assert.Equal(["LIMIT", "Helper", "Main", "After"], broken.Inform6Definitions?.Symbols.Select(s => s.Name));

            // And one stopped by a fatal error, as far as it got
            var stopped = new CompilationContext().CheckInform6(main, sourceText: path =>
                path == Path.GetFullPath(main) ? "Constant ONE = 1;\nInclude \"nowhere\";\n" : null);
            Assert.Equal(["ONE"], stopped.Inform6Definitions?.Symbols.Select(s => s.Name));
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }
#pragma warning restore QUIDDITY001

    [Fact]
    public void ChecksInform6ProgramsForTheirErrorsAndWarnings()
    {
        var folder = Directory.CreateTempSubdirectory("quiddity-i6-");
        try
        {
            var main = Path.Combine(folder.FullName, "story.inf");
            var included = Path.Combine(folder.FullName, "extra.h");
            File.WriteAllText(main, "Include \"extra\";\n\n[ Main unused;\n    print \"Hello.^\";\n    x = 1;\n];\n");
            File.WriteAllText(included, "! Extra\n[ Extra;\n    print 1 +;\n];\n");
            var result = new CompilationContext().CheckInform6(main);
            Assert.False(result.Succeeded);
            string[] Found(CompilationResult r) => [.. r.Problems.Select(p =>
                $"{p.Severity} {Path.GetFileName(p.Location?.File)}:{p.Location?.Line} {p.Message}")];
            // Each where it lies, in the file included too, with nothing written beside the program
            Assert.Equal(
            [
                "Problem extra.h:3 Missing operand for \"+\"",
                "Problem story.inf:5 '=' applied to undeclared variable",
                "Problem story.inf:5 Expected expression with side-effects but found <constant>",
                "Warning story.inf:3 Local variable \"unused\" declared but not used",
                "Warning extra.h:2 Routine \"Extra\" declared but not used",
            ], Found(result));
            // As inform6 prints them too
            Assert.Contains("line 5: Error:  '=' applied to undeclared variable", result.Output, StringComparison.Ordinal);
            Assert.Equal(["extra.h", "story.inf"], folder.GetFiles().Select(f => f.Name).Order(StringComparer.Ordinal));

            // The text an editor has, unsaved, in place of what is on the disk
            var edited = new CompilationContext().CheckInform6(main, sourceText: path =>
                path == Path.GetFullPath(included) ? "[ Extra; return 0; ];\n" :
                path == Path.GetFullPath(main) ? "Include \"extra\";\n[ Main; print \"Hello.^\"; Extra(); ];\n" : null);
            Assert.True(edited.Succeeded, edited.Output);
            Assert.Empty(edited.Problems);

            // A file which cannot be found stops the compiler, at the line which includes it
            var missing = new CompilationContext().CheckInform6(main, sourceText: path =>
                path == Path.GetFullPath(main) ? "Include \"nowhere\";\n[ Main; ];\n" : null);
            var fatal = Assert.Single(missing.Problems);
            Assert.StartsWith("Fatal error: Couldn't open source file", fatal.Message, StringComparison.Ordinal);
            Assert.Equal(("story.inf", 1), (fatal.Location?.Description, fatal.Location?.Line));
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [Fact]
    public void CreatesProjects()
    {
        var folder = Directory.CreateTempSubdirectory("quiddity-new-");
        try
        {
            // A title line, the author and a room, which compiles at once; and a new IFID
            var story = Story.CreateProject(folder.FullName, "The \"Lost\" Key: A Tale?", "Jeff Nyman");
            var bundle = Path.Combine(folder.FullName, "The Lost Key A Tale.inform");
            Assert.Equal(bundle, story.ProjectPath);
            Assert.Equal("\"The 'Lost' Key: A Tale?\" by Jeff Nyman\n\nThe Starting Room is a room.\n",
                File.ReadAllText(Path.Combine(bundle, "Source", "story.ni")));
            Assert.Matches("^[0-9A-F]{8}-[0-9A-F]{4}-[0-9A-F]{4}-[0-9A-F]{4}-[0-9A-F]{12}\n$", File.ReadAllText(Path.Combine(bundle, "uuid.txt")));
            var compiled = Shared(() => Context().Compile(story));
            Assert.True(compiled.Succeeded, compiled.Output);

            // No author, or a story of its own; and nothing made over what is there
            Story.CreateProject(folder.FullName, "Plain");
            Assert.Equal("\"Plain\"\n\nThe Starting Room is a room.\n", File.ReadAllText(Path.Combine(folder.FullName, "Plain.inform", "Source", "story.ni")));
            Story.CreateProject(folder.FullName, "Given", "Ignored", "The Lab is a room.\n");
            Assert.Equal("The Lab is a room.\n", File.ReadAllText(Path.Combine(folder.FullName, "Given.inform", "Source", "story.ni")));
            Assert.Throws<IOException>(() => Story.CreateProject(folder.FullName, "Plain"));
            Assert.Throws<ArgumentException>(() => Story.CreateProject(folder.FullName, "???"));

            Assert.Equal("A B", Story.ProjectName("  A   <B>.. "));
            Assert.Equal("", Story.ProjectName("*:|"));
        }
        finally
        {
            folder.Delete(true);
        }
    }

    [Fact]
    public void BuildsInform6ProgramsIntoStoryFiles()
    {
        var folder = Directory.CreateTempSubdirectory("quiddity-i6-");
        try
        {
            var main = Path.Combine(folder.FullName, "hello.inf");
            File.WriteAllText(main, "[ Main; print \"Hello.^\"; ];\n");

            // Written where inform6 writes it: beside the program, named after it
            var built = new CompilationContext().BuildInform6(main);
            Assert.True(built.Succeeded, built.Output);
            var z5 = Path.Combine(folder.FullName, "hello.z5");
            Assert.Equal(z5, built.StoryFilePath);
            Assert.Equal(File.ReadAllBytes(z5), built.StoryFile);
            Assert.Equal(5, built.StoryFile![0]);

            // The program's own !% lines choose its virtual machine, and so the extension
            File.WriteAllText(main, "!% -G\n[ Main; ];\n");
            var glulx = new CompilationContext().BuildInform6(main);
            Assert.Equal(Path.Combine(folder.FullName, "hello.ulx"), glulx.StoryFilePath);
            Assert.True(glulx.StoryFile.AsSpan(0, 4).SequenceEqual("Glul"u8));

            // Or switches given, and a place of the caller's choosing
            File.WriteAllText(main, "[ Main; ];\n");
            var chosen = Path.Combine(folder.FullName, "elsewhere.dat");
            var v8 = new CompilationContext().BuildInform6(main, ["-v8"], chosen);
            Assert.Equal(chosen, v8.StoryFilePath);
            Assert.Equal(8, File.ReadAllBytes(chosen)[0]);

            // A program with errors writes nothing, and leaves alone what an earlier build wrote
            File.Delete(z5);
            var broken = new CompilationContext().BuildInform6(main, sourceText: path =>
                path == Path.GetFullPath(main) ? "[ Main; x = ; ];\n" : null);
            Assert.False(broken.Succeeded);
            Assert.Null(broken.StoryFile);
            Assert.Null(broken.StoryFilePath);
            Assert.NotEmpty(broken.Problems);
            Assert.False(File.Exists(z5));
            Assert.Equal(["elsewhere.dat", "hello.inf", "hello.ulx"], folder.GetFiles().Select(f => f.Name).Order(StringComparer.Ordinal));
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

#pragma warning disable QUIDDITY001 // the Index as data is experimental
    [Fact]
    public void CarriesTheIndexAsData()
    {
        const string source = "\"Lab\" by \"Tester\"\n\nThe Lab is a room.\nA beaker is a kind of container.\n" +
            "The red beaker is a beaker in the Lab.\n\nTo polish (item - a thing):\n\tsay \"Polished.\"\n\n" +
            "Instead of taking the red beaker: say \"Fragile.\"\n";
        var result = Shared(() => Context().Compile(Story.FromSource(source)));
        Assert.True(result.Succeeded, result.Output);
        var data = result.IndexData;
        Assert.NotNull(data);

        var beaker = Assert.Single(data.Kinds, k => k.Name == "beaker");
        Assert.Equal("container", beaker.Superkind);
        Assert.Equal(4, beaker.Place?.Line);
        Assert.EndsWith("story.ni", beaker.Place?.File, StringComparison.Ordinal);
        var red = Assert.Single(data.Instances, i => i.Name == "red beaker");
        Assert.Equal(("beaker", "Lab", 5), (red.Kind, red.Within, red.Place?.Line));
        Assert.Equal(7, Assert.Single(data.Phrases, p => p.Name == "polish (thing)").Place?.Line);
        Assert.Equal(10, Assert.Single(data.Rules, r => r.Preamble == "Instead of taking the red beaker").Place?.Line);
        Assert.Contains(data.Lexicon, t => t is { Name: "red beaker", PartOfSpeech: "object" });

        // What Inform's own extensions make has no place
        Assert.Null(Assert.Single(data.Actions, a => a.Name == "taking").Place);
        Assert.Contains(data.Items, i => i.Name == "Lab" && i.Place?.Line == 3);

        var unindexed = Shared(() => new CompilationContext(Context().Options with { Index = false }).Compile(Story.FromSource(source)));
        Assert.Null(unindexed.IndexData);
        Assert.Null(StoryIndex.Parse("{\"version\": 2}"));
        Assert.Null(StoryIndex.Parse("not JSON"));
    }

    [Fact]
    public void ExtensionsAddSectionsToTheIndexAsData()
    {
        var folder = Path.Combine(Path.GetTempPath(), "quiddity-sections-" + Guid.NewGuid().ToString("N"));
        try
        {
            var extension = Path.Combine(folder, "Story.materials", "Extensions", "Jeff Nyman", "Lab Tools.i7xd");
            Directory.CreateDirectory(Path.Combine(extension, "Source"));
            Directory.CreateDirectory(Path.Combine(extension, "Materials", "Data"));
            File.WriteAllText(Path.Combine(extension, "extension_metadata.json"),
                "{ \"is\": { \"type\": \"extension\", \"title\": \"Lab Tools\", \"author\": \"Jeff Nyman\", \"version\": \"1\" } }\n");
            File.WriteAllText(Path.Combine(extension, "Source", "Lab Tools.i7x"),
                "Version 1 of Lab Tools by Jeff Nyman begins here.\n\nA reagent is a kind of thing.\nA volatile reagent is a kind of reagent.\n" +
                "Mixing is an action applying to one thing. Understand \"mix [something]\" as mixing.\n" +
                "Carry out mixing: say \"You mix [the noun].\"\n\nLab Tools ends here.\n");
            File.WriteAllText(Path.Combine(extension, "Materials", "Data", "index-sections.json"), """
                // What Lab Tools adds to the Index
                {
                  "sections": [
                    { "title": "Reagents", "about": "What can be mixed.",
                      "show": [ { "instancesOf": "reagent" }, { "kindsOf": "reagent" } ] },
                    { "title": "Made here",
                      "show": [ { "madeHere": true, "category": "actions" }, { "category": "actions", "name": "Mixing" } ] },
                    { "show": [] },
                    { "title": "Odd",
                      "show": [ { "category": "spells", "name": "x" }, { "category": "tables", "name": "Table of Nothing" }, { "what": 1 } ] },
                  ],
                }
                """);
            Directory.CreateDirectory(Path.Combine(folder, "Story.inform", "Source"));
            File.WriteAllText(Path.Combine(folder, "Story.inform", "uuid.txt"), "12345678-1234-1234-1234-123456789ABC\n");
            File.WriteAllText(Path.Combine(folder, "Story.inform", "Source", "story.ni"),
                "\"Lab\" by \"Tester\"\n\nInclude Lab Tools by Jeff Nyman.\n\nThe Lab is a room. The acid is a reagent in the Lab.\n" +
                "The ether is a volatile reagent in the Lab. The bench is a supporter in the Lab.\n");
            var result = Shared(() => Context().Compile(Story.FromProject(Staging.Slashed(Path.Combine(folder, "Story.inform")))));
            Assert.True(result.Succeeded, result.Output);
            var data = result.IndexData;
            Assert.NotNull(data);
            var part = Assert.Single(data.Extensions ?? []);
            Assert.Equal("Lab Tools by Jeff Nyman", part.Extension);
            Assert.EndsWith(Path.Combine("Lab Tools-v1.i7xd", "Materials", "Data", "index-sections.json"), part.File, StringComparison.Ordinal);

            // Each section's entries, in the order it shows them, each leading to the item it names
            string Shown(IndexedSection section) => string.Join(", ", section.Entries.Select(e =>
                $"{e.Category} {e.Name}" + (data.ItemOf(e)?.Name == e.Name ? "" : " (lost)")));
            Assert.Equal(["Reagents", "Made here", "Odd"], part.Sections.Select(s => s.Title));
            Assert.Equal("What can be mixed.", part.Sections[0].About);
            Assert.Equal("instances acid, instances ether, kinds volatile reagent", Shown(part.Sections[0]));
            Assert.Equal("actions mixing", Shown(part.Sections[1]));
            Assert.Empty(part.Sections[2].Entries);

            // And what couldn't be made of it
            Assert.Equal(4, part.Problems.Count);
            Assert.Equal("Section 3 has no \"title\".", part.Problems[0]);
            Assert.StartsWith("Section \"Odd\" names no category of the Index: \"spells\".", part.Problems[1], StringComparison.Ordinal);
            Assert.Equal("Section \"Odd\" names nothing in tables called \"Table of Nothing\".", part.Problems[2]);
            Assert.StartsWith("Section \"Odd\" shows something it doesn't say how to find:", part.Problems[3], StringComparison.Ordinal);

            // A story whose extensions declare nothing has no part for them
            var plain = Shared(() => Context().Compile(Story.FromSource("The Lab is a room.\n")));
            Assert.Null(plain.IndexData?.Extensions);
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    [Fact]
    public void CarriesTheMapInTheIndexData()
    {
        const string source = "\"Lab\" by \"Tester\"\n\nThe Lab is a room. The Store is north of the Lab.\n" +
            "The Attic is above the Store.\nThe oak door is a door. The oak door is east of the Lab and west of the Garden.\n" +
            "The Wing is a region. The Store and the Attic are in the Wing.\n";
        var result = Shared(() => Context().Compile(Story.FromSource(source)));
        Assert.True(result.Succeeded, result.Output);
        var map = result.IndexData?.Map;
        Assert.NotNull(map);
        var rooms = map.Rooms.ToDictionary(r => r.Name);
        Assert.Equal(["Attic", "Garden", "Lab", "Store"], rooms.Keys.Order(StringComparer.Ordinal));
        var (lab, store, attic, garden) = (rooms["Lab"], rooms["Store"], rooms["Attic"], rooms["Garden"]);

        // Laid out as the directions say: north, up, and east through the door
        Assert.Equal((lab.X, lab.Y + 1, lab.Z), (store.X, store.Y, store.Z));
        Assert.Equal((store.X, store.Y, store.Z + 1), (attic.X, attic.Y, attic.Z));
        Assert.Equal((lab.X + 1, lab.Y, lab.Z), (garden.X, garden.Y, garden.Z));
        Assert.True(lab.Start);
        Assert.False(store.Start);
        Assert.Equal(3, lab.Place?.Line);

        // A region's rooms share its color; others are light grey
        Assert.Equal(("Wing", "Wing"), (store.Region, attic.Region));
        Assert.Equal(store.Color, attic.Color);
        Assert.Equal("#D3D3D3", lab.Color);
        Assert.NotEqual(lab.Color, store.Color);

        // Exits, with the doors on the way and where they were made
        Assert.Equal(["north to Store at 3", "east to Garden via oak door at 5"],
            lab.Exits.Select(e => $"{e.Direction} to {e.To}{(e.Door is null ? "" : " via " + e.Door)} at {e.Place?.Line}"));
        Assert.Equal(["west to Lab via oak door"], garden.Exits.Select(e => $"{e.Direction} to {e.To} via {e.Door}"));
        Assert.Equal(["south to Lab", "up to Attic"], store.Exits.Select(e => $"{e.Direction} to {e.To}"));
    }

    [Fact]
    public void FindsTheLongestNameAndPhrasesByTheirFixedWords()
    {
        static IndexedPlace At(int line) => new("/story.ni", line);
        var index = new StoryIndex(1,
            Kinds: [new IndexedKind("beaker", "beakers", "container", At(4))],
            Instances: [new IndexedInstance("beaker stand", "supporter", "Lab", At(6)), new IndexedInstance("Lab", "room", null, At(3))],
            Actions: [new IndexedAction("taking", false, null)],
            Rulebooks: [], Rules: [],
            Phrases:
            [
                new IndexedPhrase("polish (thing) carefully", "Defined in the source: Miscellaneous", At(9)),
                new IndexedPhrase("shine of (thing) ... number", null, At(12)),
                new IndexedPhrase("say (value)", null, null),
            ],
            Scenes: [], Tables: [], Variables: [], Properties: [], Relations: [],
            Lexicon: [new IndexedTerm("beaker", "kind", At(4)), new IndexedTerm("shiny", "adjective", At(15))]);
        var definitions = new StoryDefinitions(index);

        string[] Names(string line, int character) => [.. definitions.At(line, character).Select(f =>
            $"{f.Item.Name}@{f.Item.Place?.Line}:{line[f.Start..f.End]}")];

        const string line = "Instead of taking the beaker stand, polish the beaker carefully.";
        // The longest name, from any of its words, and not a shorter one inside it
        Assert.Equal(["beaker stand@6:beaker stand"], Names(line, line.IndexOf("beaker", StringComparison.Ordinal) + 2));
        Assert.Equal(["beaker stand@6:beaker stand"], Names(line, line.IndexOf("stand", StringComparison.Ordinal)));
        // A lexicon entry is left out where something else of the name is
        Assert.Equal(["beaker@4:beaker"], Names("A beaker is here.", 4));
        Assert.Equal(["shiny@15:shiny"], Names("if it is shiny", 10));
        // Built in, with no place
        Assert.Equal(["taking@:taking"], Names(line, line.IndexOf("taking", StringComparison.Ordinal)));
        // A phrase of the source, from its fixed words but not its values
        var polish = line.IndexOf("polish", StringComparison.Ordinal);
        Assert.Equal(["polish (thing) carefully@9:polish the beaker carefully"], Names(line, polish + 1));
        Assert.Equal(["polish (thing) carefully@9:polish the beaker carefully"], Names(line, line.IndexOf("carefully", StringComparison.Ordinal)));
        Assert.Equal(["beaker@4:beaker"], Names(line, line.LastIndexOf("beaker", StringComparison.Ordinal)));
        Assert.Equal(["shine of (thing) ... number@12:shine of the Lab"], Names("let N be the shine of the Lab;", 13));
        // Nothing, between words or past the line
        Assert.Empty(Names(line, line.IndexOf(", ", StringComparison.Ordinal) + 1));
        Assert.Empty(Names("say \"Hello.\"", 1));

        Assert.Equal("a kind of container", StoryDefinitions.Describe(index.Kinds[0]));
        Assert.Equal("a supporter, in Lab", StoryDefinitions.Describe(index.Instances[0]));
        Assert.Equal("an adjective", StoryDefinitions.Describe(index.Lexicon[1]));
    }

    [Fact]
    public void CompletesNamesAndPhrasesFromTheWordsTyped()
    {
        static IndexedPlace At(int line) => new("/story.ni", line);
        var index = new StoryIndex(1,
            Kinds: [new IndexedKind("beaker", "beakers", "container", At(4))],
            Instances: [new IndexedInstance("red beaker", "beaker", "Lab", At(5)), new IndexedInstance("Lab", "room", null, At(3))],
            Actions: [], Rulebooks: [], Rules: [],
            Phrases:
            [
                new IndexedPhrase("polish (thing) carefully", null, At(9)),
                new IndexedPhrase("shine of (thing) ... number", null, At(12)),
                new IndexedPhrase("(number) + (number) ... number", null, null),
                new IndexedPhrase("say \"[number in words]\"", null, null),
                new IndexedPhrase("now (condition)", null, null),
            ],
            Scenes: [], Tables: [], Variables: [], Properties: [], Relations: [],
            Lexicon: [new IndexedTerm("red beaker", "object", At(5))]);
        var definitions = new StoryDefinitions(index);

        string[] Offered(string line) => [.. definitions.Complete(line, line.Length)
            .Select(c => $"{c.Label}={string.Concat(c.Parts.Select(p => p.IsBlank ? $"<{p.Text}>" : p.Text))}@{c.Start}").Order(StringComparer.Ordinal)];

        // A name of several words, from the words typed so far, replacing them all
        Assert.Equal(["red beaker=red beaker@9"], Offered("Take the red b"));
        Assert.Equal(["red beaker=red beaker@9"], Offered("Take the r"));
        Assert.Equal(["beaker=beaker@9"], Offered("Take the be"));
        // Phrases with blanks for their values, but not those beginning with a value or quoted text
        Assert.Equal(["polish (thing) carefully=polish <thing> carefully@1"], Offered("\tpol"));
        Assert.Equal(["shine of (thing) ... number=shine of <thing>@13"], Offered("let N be the sh"));
        Assert.Equal(["now (condition)=now <condition>@1"], Offered("\tno"));
        // Nothing in quoted text, or before any word is begun
        Assert.Empty(Offered("say \"The red b"));
        Assert.Empty(Offered("Take the "));
    }
#pragma warning restore QUIDDITY001

    [Fact]
    public void CanBeCancelled()
    {
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        Assert.ThrowsAny<OperationCanceledException>(() => Context().Compile(Story.FromSource(Lab), cancellationToken: cancelled.Token));
        Assert.ThrowsAny<OperationCanceledException>(() => Context().Build(Story.FromSource(Lab), cancellationToken: cancelled.Token));

        // Cancelled midway through translating, and midway through a build, in a project
        // on disk which can then be deleted, so that nothing was left open
        var temporary = Path.Combine(Path.GetTempPath(), "quiddity-cancel-" + Guid.NewGuid().ToString("N"));
        try
        {
            foreach (var when in new[] { "Drawing inferences", "Generating code", "Compiling the Inform 6 code" })
            {
                var project = MakeProject(temporary, Lab);
                using var source = new CancellationTokenSource();
                var progress = new Recorder(p => { if (p.Stage == when) source.Cancel(); });
                Assert.ThrowsAny<OperationCanceledException>(() => Shared(() => when.StartsWith("Compiling", StringComparison.Ordinal)
                    ? Context().Build(Story.FromProject(project), progress, source.Token)
                    : (CompilationResult)Context().Compile(Story.FromProject(project), progress, source.Token)));
                Assert.DoesNotContain(progress.Seen, p => p.Stage == "Finishing work" && !when.StartsWith("Compiling", StringComparison.Ordinal));
                Directory.Delete(project, true);
            }
        }
        finally
        {
            if (Directory.Exists(temporary)) Directory.Delete(temporary, true);
        }

        // The context is still good for a run which is not cancelled
        Assert.True(Shared(() => Context().Compile(Story.FromSource(Lab))).Succeeded);
    }

    [Fact]
    public void InstallsExtensions()
    {
        var temporary = Path.Combine(Path.GetTempPath(), "quiddity-extensions-" + Guid.NewGuid().ToString("N"));
        try
        {
            var project = MakeProject(temporary, "Include Locksmith by Emily Short.\n\nThe Lab is a room.\n");
            var story = Story.FromProject(project);
            var locksmith = Staging.Slashed(Path.Combine(Staging.RepositoryRoot, "tests", "GoldenMaster", "inform7", "Extensions",
                "Emily Short", "Locksmith.i7x"));
            var installed = Path.Combine(temporary, "Story.materials", "Extensions", "Emily Short", "Locksmith-v14.i7x");

            var asked = Context().InstallExtension(story, locksmith);
            Assert.True(asked.Succeeded, asked.Output);
            Assert.NotNull(asked.Report);
            Assert.Contains("<html", asked.Report, StringComparison.OrdinalIgnoreCase);
            Assert.False(File.Exists(installed));

            var done = Context().InstallExtension(story, locksmith, confirmed: true);
            Assert.True(done.Succeeded, done.Output);
            Assert.NotNull(done.Report);
            Assert.True(File.Exists(installed));

            var removed = Context().UninstallExtension(story, Staging.Slashed(installed), confirmed: true);
            Assert.True(removed.Succeeded, removed.Output);
            Assert.False(File.Exists(installed));

            Assert.Throws<ArgumentException>(() => Context().InstallExtension(Story.FromSource(Lab), locksmith));
        }
        finally
        {
            if (Directory.Exists(temporary)) Directory.Delete(temporary, true);
        }
    }

    [Fact]
    public void ArgumentsAreChecked()
    {
        Assert.Throws<ArgumentException>(() => Story.FromProject(""));
        Assert.Throws<ArgumentNullException>(() => Story.FromSource(null!));
        Assert.Throws<ArgumentNullException>(() => Context().Compile(null!));
    }

    /// <summary>A project on disk, <c>Story.inform</c> in <paramref name="directory"/>, with the given source text.</summary>
    private static string MakeProject(string directory, string source)
    {
        var project = Path.Combine(directory, "Story.inform");
        Directory.CreateDirectory(Path.Combine(project, "Source"));
        File.WriteAllText(Path.Combine(project, "Source", "story.ni"), source);
        File.WriteAllText(Path.Combine(project, "uuid.txt"), "12345678-1234-1234-1234-123456789ABC\n");
        return Staging.Slashed(project);
    }

    /// <summary>Records progress as it is reported, on the thread reporting it (unlike <see cref="Progress{T}"/>).</summary>
    private sealed class Recorder(Action<CompilationProgress>? also = null) : IProgress<CompilationProgress>
    {
        public List<CompilationProgress> Seen { get; } = [];

        public void Report(CompilationProgress value)
        {
            lock (Seen) Seen.Add(value);
            also?.Invoke(value);
        }
    }
}
