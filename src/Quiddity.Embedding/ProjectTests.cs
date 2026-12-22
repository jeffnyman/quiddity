// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text.RegularExpressions;

namespace Quiddity;

/// <summary>A test in a project's source: its name, and the line of its sentence, counting from 0.</summary>
public sealed record ProjectTest(string Name, int Line);

/// <summary>How a test's output compared with what was expected of it.</summary>
public enum TestOutcome
{
    /// <summary>It matched what was expected, as intest judges a match.</summary>
    Passed,

    /// <summary>It differed from what was expected.</summary>
    Differs,

    /// <summary>Nothing was expected yet, so this output was recorded as what is expected.</summary>
    Recorded,
}

/// <summary>
/// The judgement of a test's output: how it compared, the output itself, intest's report of
/// where it differed (empty if it didn't), and the file of what is expected.
/// </summary>
public sealed record TestJudgement(TestOutcome Outcome, string Output, string Report, string ExpectedFile);

/// <summary>
/// A project's tests, as the Inform apps' <c>test</c> command runs them, and as Cosm, the
/// VS Code extension and the <c>quiddity</c> command all find and judge them. Each
/// <c>Test NAME with "..."</c> sentence in the project's <c>story.ni</c> is a test. It is run
/// in a build with predictable random numbers, from the story's start, by sending
/// <c>test NAME</c>, with the clock and the interpreter's random numbers fixed. Its output is
/// compared with what is expected of it, kept in the project's <c>.materials/Tests/NAME.txt</c>.
/// </summary>
public static partial class ProjectTests
{
    /// <summary>The time the clock is fixed at while a test runs: 2025-01-01 00:00:00 UTC.</summary>
    public const long FixedTime = 1735689600;

    /// <summary>The tests a source text defines, in order.</summary>
    public static IReadOnlyList<ProjectTest> Find(string sourceText)
    {
        ArgumentNullException.ThrowIfNull(sourceText);
        var tests = new List<ProjectTest>();
        foreach (Match m in TestSentence().Matches(sourceText))
        {
            var line = 0;
            for (var i = 0; i < m.Index; i++)
                if (sourceText[i] == '\n') line++;
            tests.Add(new ProjectTest(m.Groups[1].Value.Trim(), line));
        }
        return tests;
    }

    /// <summary>The tests of a project on disk, from its <c>Source/story.ni</c>; none if it has no such file.</summary>
    /// <param name="project">The project's <c>.inform</c> folder.</param>
    public static IReadOnlyList<ProjectTest> Of(string project)
    {
        var story = Path.Combine(project, "Source", "story.ni");
        return File.Exists(story) ? Find(File.ReadAllText(story)) : [];
    }

    /// <summary>The file of what a test is expected to print: the project's <c>.materials/Tests/NAME.txt</c>.</summary>
    /// <param name="project">The project's <c>.inform</c> folder.</param>
    /// <param name="test">The test's name.</param>
    public static string ExpectedFile(string project, string test)
    {
        ArgumentException.ThrowIfNullOrEmpty(project);
        ArgumentNullException.ThrowIfNull(test);
        var materials = Path.ChangeExtension(Path.TrimEndingDirectorySeparator(project), ".materials");
        return Path.Combine(materials, "Tests", UnsafeInName().Replace(test, "_") + ".txt");
    }

    /// <summary>How a story built for testing is played to run a test: with the clock and random numbers fixed.</summary>
    /// <param name="storyFile">The story file, in whose folder the story's own files are kept.</param>
    public static PlayOptions PlayOptions(string storyFile) => new()
    {
        FixedTime = FixedTime,
        RandomSeed = 1,
        WorkingDirectory = Path.GetDirectoryName(Path.GetFullPath(storyFile)),
    };

    /// <summary>
    /// Runs a test: plays the story from its start, sends <c>test NAME</c>, and returns what
    /// the story printed in reply, with its line endings made <c>\n</c>.
    /// </summary>
    /// <param name="story">The story file's contents, built with predictable random numbers.</param>
    /// <param name="name">The test's name.</param>
    /// <param name="options">How to play it: <see cref="PlayOptions(string)"/>.</param>
    /// <param name="cancellationToken">Stops the story.</param>
    public static async Task<string> RunAsync(byte[] story, string name, PlayOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(story);
        ArgumentNullException.ThrowIfNull(name);
        var turns = await PlaySession.ReplayAsync(story, ["test " + name], options, cancellationToken).ConfigureAwait(false);
        return SkeinText.Normalize(turns.Count > 1 ? turns[1].Pause.MainWindowText() : "");
    }

    /// <summary>
    /// Compares a test's output with what is expected of it, as intest judges a test, turn by
    /// turn. If nothing is expected yet, the output is recorded as what is expected.
    /// </summary>
    /// <param name="project">The project's <c>.inform</c> folder.</param>
    /// <param name="name">The test's name.</param>
    /// <param name="output">What the test printed, as <see cref="RunAsync"/> returns it.</param>
    public static TestJudgement Judge(string project, string name, string output)
    {
        ArgumentNullException.ThrowIfNull(output);
        var file = ExpectedFile(project, name);
        if (!File.Exists(file))
        {
            Accept(project, name, output);
            return new TestJudgement(TestOutcome.Recorded, output, "", file);
        }
        var expected = SkeinText.Normalize(File.ReadAllText(file));
        if (expected == output) return new TestJudgement(TestOutcome.Passed, output, "", file);
        // Turn by turn, as intest judges it, which forgives a banner of another day
        var match = TranscriptMatcher.Match(output, expected);
        return new TestJudgement(match.Matches ? TestOutcome.Passed : TestOutcome.Differs, output, match.Report.TrimEnd(), file);
    }

    /// <summary>Makes a test's output what is expected of it.</summary>
    /// <param name="project">The project's <c>.inform</c> folder.</param>
    /// <param name="name">The test's name.</param>
    /// <param name="output">What the test printed.</param>
    public static void Accept(string project, string name, string output)
    {
        ArgumentNullException.ThrowIfNull(output);
        var file = ExpectedFile(project, name);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, output);
    }

    /// <summary>A "Test me with ..." sentence, at the start of a line, as the extension finds one.</summary>
    [GeneratedRegex("^[ \\t]*Test[ \\t]+(.+?)[ \\t]+with[ \\t]+\"", RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.ECMAScript)]
    private static partial Regex TestSentence();

    [GeneratedRegex(@"[^\w -]", RegexOptions.ECMAScript)]
    private static partial Regex UnsafeInName();
}
