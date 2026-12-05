using Quiddity.Embedding;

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

        var build = Shared(() => Context().Build(Story.FromSource("The Lab is a room. The Lab is a door.\n")));
        Assert.False(build.Succeeded);
        Assert.Null(build.StoryFile);
        Assert.Null(build.InformSix);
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
    public void ArgumentsAreChecked()
    {
        Assert.Throws<ArgumentException>(() => Story.FromProject(""));
        Assert.Throws<ArgumentNullException>(() => Story.FromSource(null!));
        Assert.Throws<ArgumentNullException>(() => Context().Compile(null!));
    }
}
