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

    private static Ran Run(string folder, string input, params string[] args)
    {
        var (output, errors) = (new StringWriter(), new StringWriter());
        var console = new CommandConsole(output, errors, folder, new CompilationOptions
        {
            InternalDirectory = Staging.Internal,
            Inform6LibrariesDirectory = Path.Combine(Staging.RepositoryRoot, "upstream", "inform6-libraries"),
        })
        {
            Input = new StringReader(input),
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
