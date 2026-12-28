// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using Quiddity.Command;
using Xunit;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// The <c>quiddity</c> command's verbs, each run in a folder of its own as if from a terminal
/// there, with its input piped: making, building, checking, testing, releasing and playing a
/// project and an Inform 6 program, and what it says when it's used wrongly.
/// </summary>
public sealed class CommandTests
{
    private const string Tower = "\"Bell Tower\" by \"Tester\"\n\n" +
        "The Starting Room is a room. \"A dusty room. A ladder leads up.\"\n" +
        "The Belfry is up from the Starting Room. \"A great bronze bell hangs here.\"\n" +
        "The bell is scenery in the Belfry. Instead of pushing the bell: say \"BONG!\"\n\n" +
        "Test me with \"up / push bell / down\".\n";

    /// <summary>What a run of the command printed, and its exit code.</summary>
    private sealed record Ran(int Code, string Output, string Errors);

    private static Ran Run(string folder, string input, params string[] args) => Run(folder, input, null, args);

    /// <summary>Runs the command, keeping the manuals for browsers in the folder, and noting the pages it opens.</summary>
    private static Ran Run(string folder, string input, List<string>? opened, params string[] args)
    {
        var (output, errors) = (new StringWriter(), new StringWriter());
        var console = new CommandConsole(output, errors, folder, new CompilationOptions
        {
            InternalDirectory = Staging.Internal,
            Inform6LibrariesDirectory = Path.Combine(Staging.RepositoryRoot, "upstream", "inform6-libraries"),
        })
        {
            Input = new StringReader(input),
            ResourcesDirectory = Path.Combine(Staging.RepositoryRoot, "upstream", "resources"),
            ManualsFolder = Path.Combine(folder, "Browser Manuals"),
            Open = page => opened?.Add(page),
        };
        Staging.TestKitsLock.EnterReadLock();
        try
        {
            var code = Quiddity.Command.Program.Run(args, console);
            return new Ran(code, output.ToString().Replace("\r\n", "\n"), errors.ToString().Replace("\r\n", "\n"));
        }
        finally
        {
            Staging.TestKitsLock.ExitReadLock();
        }
    }

    private static void InFolder(Action<string> test)
    {
        var folder = Directory.CreateTempSubdirectory("quiddity-command-");
        try
        {
            test(folder.FullName);
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [Fact]
    public void MakesBuildsTestsAndPlaysAProject()
    {
        InFolder(folder =>
        {
            var made = Run(folder, "", "new", "Bell Tower", "--author", "Tester");
            Assert.Equal((0, "Made Bell Tower.inform\n"), (made.Code, made.Output));
            File.WriteAllText(Path.Combine(folder, "Bell Tower.inform", "Source", "story.ni"), Tower);

            // With no target, the only project in the folder
            var built = Run(folder, "", "build");
            Assert.True(built.Code == 0, built.Output + built.Errors);
            Assert.Equal("Built Bell Tower.inform/Build/output.ulx\n", built.Output);

            var check = Run(folder, "", "check", "Bell Tower.inform");
            Assert.Equal((0, "No problems.\n"), (check.Code, check.Output));

            // A test's first run records what's expected, and the next is judged by it
            Assert.Equal("me (line 7 of story.ni)\n", Run(folder, "", "test", "--list").Output);
            var first = Run(folder, "", "test");
            Assert.Equal((0, "test me: recorded as what's expected, in Bell Tower.materials/Tests/me.txt\n"), (first.Code, first.Output));
            var expected = Path.Combine(folder, "Bell Tower.materials", "Tests", "me.txt");
            Assert.Contains("BONG!", File.ReadAllText(expected));
            var passed = Run(folder, "", "test", "me");
            Assert.Equal((0, "test me: passed\n"), (passed.Code, passed.Output));
            File.WriteAllText(expected, File.ReadAllText(expected).Replace("BONG!", "CLANG!"));
            var differs = Run(folder, "", "test", "Bell Tower.inform", "me");
            Assert.Equal(1, differs.Code);
            Assert.StartsWith("test me: differs from what's expected\n", differs.Output);
            var accepted = Run(folder, "", "test", "--accept");
            Assert.Equal((0, "test me: output accepted as what's expected\n"), (accepted.Code, accepted.Output));
            Assert.Contains("BONG!", File.ReadAllText(expected));

            // Played with piped commands, which the story echoes, and with the status line when it changes
            var transcript = Path.Combine(folder, "session.txt");
            var played = Run(folder, "up\npush bell\n", "play", "--seed", "1", "--transcript", "session.txt");
            Assert.True(played.Code == 0, played.Output + played.Errors);
            Assert.Contains("\n>up\n Belfry\n\nBelfry\nA great bronze bell hangs here.\n\n>push bell\nBONG!\n\n>\n", played.Output);
            Assert.StartsWith(" Starting Room\n", played.Output);
            Assert.Contains(">up\n\nBelfry\n", File.ReadAllText(transcript));
            Assert.DoesNotContain(" Belfry\n", File.ReadAllText(transcript));

            var released = Run(folder, "", "release");
            Assert.True(released.Code == 0, released.Output + released.Errors);
            Assert.Equal("Released Bell Tower.materials/Release/Bell Tower.gblorb\n", released.Output);
            Assert.True(File.Exists(Path.Combine(folder, "Bell Tower.materials", "Release", "Bell Tower.gblorb")));

            // The Z-machine, for one build, and its story file played as it is
            var z = Run(folder, "", "build", "--format", "zmachine");
            Assert.Equal((0, "Built Bell Tower.inform/Build/output.z8\n"), (z.Code, z.Output));
            var playedZ = Run(folder, "up\n", "play", "Bell Tower.inform/Build/output.z8", "--seed", "1");
            Assert.Contains("A great bronze bell hangs here.", playedZ.Output);
        });
    }

    [Fact]
    public void InstallsModernizesTestsAndUninstallsAnExtension()
    {
        InFolder(folder =>
        {
            Run(folder, "", "new", "Vault");
            var locksmith = Path.Combine(folder, "Locksmith.i7x");
            File.Copy(Path.Combine(Staging.RepositoryRoot, "tests", "GoldenMaster", "inform7", "Extensions", "Emily Short", "Locksmith.i7x"), locksmith);
            var installed = Path.Combine(folder, "Vault.materials", "Extensions", "Emily Short");

            // Asked, and told no, or not answered, nothing is changed
            var declined = Run(folder, "n\n", "extension", "install", "Locksmith.i7x");
            Assert.Equal(0, declined.Code);
            Assert.Contains("This looks like a valid extension", declined.Output, StringComparison.Ordinal);
            Assert.Contains("Install Locksmith to 'Vault'? [y/N] Nothing was changed.", declined.Output, StringComparison.Ordinal);
            Assert.DoesNotContain("click the button", declined.Output, StringComparison.Ordinal);
            Assert.Contains("Nothing was changed: give --yes", Run(folder, "", "extension", "install", "Locksmith.i7x").Output, StringComparison.Ordinal);
            Assert.False(Directory.Exists(installed));

            var done = Run(folder, "", "extension", "install", "Locksmith.i7x", "Vault.inform", "--yes");
            Assert.Equal(0, done.Code);
            Assert.Contains("the file Vault.materials/Extensions/Emily Short/Locksmith-v14.i7x", done.Output, StringComparison.Ordinal);
            Assert.DoesNotContain("'Include'", done.Output, StringComparison.Ordinal);
            Assert.True(File.Exists(Path.Combine(installed, "Locksmith-v14.i7x")));

            // Named rather than given by path, and confirmed when asked
            var modernized = Run(folder, "y\n", "extension", "modernize", "Locksmith by Emily Short");
            Assert.Equal(0, modernized.Code);
            Assert.Contains("migrated to directory 'Locksmith-v14.i7xd'", modernized.Output, StringComparison.Ordinal);
            Assert.True(Directory.Exists(Path.Combine(installed, "Locksmith-v14.i7xd")));

            var untested = Run(folder, "", "extension", "test", "Emily Short/Locksmith", "Latches");
            Assert.Equal(1, untested.Code);
            Assert.Contains("❌  Latches  translated successfully but no blessed output exists", untested.Output, StringComparison.Ordinal);
            Assert.Equal(0, Run(folder, "", "extension", "test", "Locksmith by Emily Short", "Latches", "--bless").Code);
            var passed = Run(folder, "", "extension", "test", "Locksmith by Emily Short", "Latches");
            Assert.Equal(0, passed.Code);
            Assert.Contains("✅  Latches  passed", passed.Output, StringComparison.Ordinal);
            var blessed = Path.Combine(installed, "Locksmith-v14.i7xd", "Documentation", "Examples", "Latches--I.txt");
            var transcript = File.ReadAllText(blessed);
            File.WriteAllText(blessed, transcript.Replace("bathroom door", "bathroom gate", StringComparison.Ordinal));
            var differs = Run(folder, "", "extension", "test", "Locksmith by Emily Short", "Latches");
            Assert.Equal(1, differs.Code);
            Assert.Contains("bathroom [-gate-]{+door+}", differs.Output, StringComparison.Ordinal);

            Assert.Equal(0, Run(folder, "", "extension", "uninstall", "Locksmith by Emily Short", "--yes").Code);
            Assert.False(Directory.Exists(Path.Combine(installed, "Locksmith-v14.i7xd")));

            Assert.Equal(2, Run(folder, "", "extension", "polish", "Locksmith.i7x").Code);
            Assert.Equal(2, Run(folder, "", "extension", "uninstall", "Nonesuch by Nobody").Code);
            Assert.Equal(2, Run(folder, "", "extension", "test", "Locksmith by Emily Short", "--bless", "--curse").Code);
        });
    }

    [Fact]
    public void WritesTheIndexForABrowserAndOpensTheManuals()
    {
        InFolder(folder =>
        {
            Run(folder, "", "new", "Lantern");
            var opened = new List<string>();
            var unbuilt = Run(folder, "", opened, "index", "--browser");
            Assert.Equal(3, unbuilt.Code);
            Assert.Contains("build it first", unbuilt.Errors, StringComparison.Ordinal);
            Assert.Equal(2, Run(folder, "", "index").Code);

            Assert.Equal(0, Run(folder, "", "build").Code);
            var index = Run(folder, "", opened, "index", "--browser");
            Assert.Equal(0, index.Code);
            Assert.Equal("Wrote Lantern.materials/Browser Index/index.html\n", index.Output);
            var page = Path.Combine(folder, "Lantern.materials", "Browser Index", "index.html");
            Assert.Equal([page], opened);
            var kinds = File.ReadAllText(Path.Combine(folder, "Lantern.materials", "Browser Index", "Kinds.html"));
            Assert.Contains(new Uri(Path.Combine(folder, "Browser Manuals")).AbsoluteUri + "/", kinds, StringComparison.Ordinal);
            Assert.Equal(0, Run(folder, "", opened, "index", "--browser", "--no-open").Code);
            Assert.Single(opened);

            var docs = Run(folder, "", opened, "docs");
            Assert.Equal(0, docs.Code);
            var manuals = Path.Combine(folder, "Browser Manuals", "index.html");
            Assert.True(File.Exists(manuals));
            Assert.Equal(manuals, opened[^1]);
            Assert.Equal(2, Run(folder, "", "docs", "Lantern.inform").Code);
        });
    }

    [Fact]
    public void ReportsProblemsWithTheirPlaces()
    {
        InFolder(folder =>
        {
            Run(folder, "", "new", "Broken");
            var project = Path.Combine(folder, "Broken.inform");
            File.WriteAllText(Path.Combine(project, "Source", "story.ni"), "\"Broken\"\n\nThe Kitchen is a room. The fish is a kind of banana.\n");
            foreach (var verb in new[] { "check", "build" })
            {
                var ran = Run(folder, "", verb, "Broken.inform");
                Assert.Equal(1, ran.Code);
                Assert.StartsWith("Broken.inform/Source/story.ni:3: problem PM_KindOfActualValue: You wrote 'The fish is a kind of banana'", ran.Output);
            }
            // Within the project, it's the project the folder is in
            Assert.Equal(1, Run(Path.Combine(project, "Source"), "", "check").Code);
        });
    }

    [Fact]
    public void MakesBuildsAndPlaysAnInform6Program()
    {
        InFolder(folder =>
        {
            Assert.Equal("Made Cave.inf\n", Run(folder, "", "new", "Cave.inf", "--library", "punyinform").Output);
            var check = Run(folder, "", "check", "Cave.inf");
            Assert.Equal((0, "No problems.\n"), (check.Code, check.Output));
            var built = Run(folder, "", "build", "Cave.inf", "--", "-v3");
            Assert.Equal((0, "Built Cave.z3\n"), (built.Code, built.Output));
            var played = Run(folder, "look\n", "play", "Cave.inf", "--seed", "1", "--", "-v3");
            Assert.True(played.Code == 0, played.Output + played.Errors);
            Assert.Contains("Score: 0", played.Output);
            Assert.Contains("An empty room.", played.Output);

            File.WriteAllText(Path.Combine(folder, "Bad.inf"), "[ Main; print \"Hi\" ]\n");
            var bad = Run(folder, "", "check", "Bad.inf");
            Assert.Equal(1, bad.Code);
            Assert.StartsWith("Bad.inf:1: problem: ", bad.Output);
        });
    }

    [Fact]
    public void SaysWhenItsUsedWrongly()
    {
        InFolder(folder =>
        {
            var frob = Run(folder, "", "frob");
            Assert.Equal((2, "quiddity: There's no verb \"frob\". Try \"quiddity help\".\n"), (frob.Code, frob.Errors));
            Assert.Equal(2, Run(folder, "").Code);
            Assert.Equal(0, Run(folder, "", "help", "play").Code);
            Assert.Equal("quiddity: There's no Inform 7 project in this folder, so one must be given. Try \"quiddity help build\".\n",
                Run(folder, "", "build").Errors);
            Assert.Equal("quiddity: \"--bogus\" isn't an option of this verb. Try \"quiddity help build\".\n",
                Run(folder, "", "build", "--bogus").Errors);
            Run(folder, "", "new", "One");
            Run(folder, "", "new", "Two");
            Assert.Equal("quiddity: There are 2 projects in this folder, so one must be given: One.inform, Two.inform. Try \"quiddity help test\".\n",
                Run(folder, "", "test").Errors);
            Assert.Equal(2, Run(folder, "", "release", "Nowhere.inform").Code);
            Assert.Equal(2, Run(folder, "", "test", "One.inform", "nonesuch").Code);
        });
    }

    [Fact]
    public void FindsAProjectsTests()
    {
        var tests = ProjectTests.Find("\"T\"\n\nTest me with \"x\".\n  test Second One with \"y / z\".\nTesting is fun with \"no\".\n");
        Assert.Equal([new ProjectTest("me", 2), new ProjectTest("Second One", 3)], tests);
        Assert.EndsWith(Path.Combine("A.materials", "Tests", "a_b.txt"), ProjectTests.ExpectedFile(Path.Combine("x", "A.inform"), "a?b"));
    }
}
