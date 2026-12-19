// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using Xunit;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// The Inform 6 libraries Quiddity includes (upstream/inform6-libraries): which a program
/// uses, that the programs a new one begins with compile with them, and that a program is
/// given its library only when nothing says where its includes are.
/// </summary>
public sealed class Inform6LibraryTests
{
    private static readonly string Libraries = Path.Combine(Staging.RepositoryRoot, "upstream", "inform6-libraries");

    private static CompilationContext Context(string? libraries = null) =>
        new(new CompilationOptions { Inform6LibrariesDirectory = libraries ?? Libraries });

    [Fact]
    public void TellsWhichLibraryAProgramUses()
    {
        Assert.Equal(Inform6Library.Standard, Inform6Libraries.Used("Include \"Parser\";\nInclude \"VerbLib\";\n"));
        Assert.Equal(Inform6Library.Standard, Inform6Libraries.Used("  include \"grammar.h\";"));
        Assert.Equal(Inform6Library.PunyInform, Inform6Libraries.Used("Include \"globals.h\";\nInclude \"parser\";\nInclude \"puny.h\";\n"));
        Assert.Null(Inform6Libraries.Used("! Include \"Parser\";\n[ Main; ];\n"));
        Assert.Null(Inform6Libraries.Used("Include \"lamps\";\n"));
    }

    [Theory]
    [InlineData(null, new string[0], ".z5")]
    [InlineData(Inform6Library.Standard, new string[0], ".z5")]
    [InlineData(Inform6Library.Standard, new[] { "-G" }, ".ulx")]
    [InlineData(Inform6Library.PunyInform, new string[0], ".z5")]
    [InlineData(Inform6Library.PunyInform, new[] { "-v3" }, ".z3")]
    public void NewProgramsCompileWithTheirLibrary(Inform6Library? library, string[] arguments, string extension)
    {
        var folder = Directory.CreateTempSubdirectory("quiddity-i6lib-");
        try
        {
            var main = Path.Combine(folder.FullName, "lantern.inf");
            File.WriteAllText(main, Inform6Libraries.NewProgram("The \"Brass\" Lantern", "Jeff Nyman", library));
            var built = Context().BuildInform6(main, arguments);
            Assert.True(built.Succeeded, built.Output);
            Assert.Empty(built.Problems);
            Assert.Equal(Path.Combine(folder.FullName, "lantern" + extension), built.StoryFilePath);
        }
        finally
        {
            folder.Delete(true);
        }
    }

    [Theory]
    [InlineData(Inform6Library.Standard, new string[0])]
    [InlineData(Inform6Library.Standard, new[] { "-G" })]
    [InlineData(Inform6Library.PunyInform, new string[0])]
    [InlineData(Inform6Library.PunyInform, new[] { "-v3" })]
    public async Task NewProgramsPlay(Inform6Library library, string[] arguments)
    {
        var folder = Directory.CreateTempSubdirectory("quiddity-i6lib-");
        try
        {
            var main = Path.Combine(folder.FullName, "lantern.inf");
            File.WriteAllText(main, Inform6Libraries.NewProgram("Lantern", "Jeff Nyman", library));
            var built = Context().BuildInform6(main, arguments);
            Assert.True(built.Succeeded, built.Output);
            using var session = PlaySession.Open(built.StoryFile!, new PlayOptions { WorkingDirectory = folder.FullName });
            var turns = await session.PlayCommandsAsync(["look"]);
            var opening = turns[0].Pause.MainWindowText();
            Assert.Contains("An Interactive Fiction by Jeff Nyman", opening, StringComparison.Ordinal);
            Assert.Contains("Starting Room", opening, StringComparison.Ordinal);
            Assert.Contains("An empty room.", turns[1].Pause.MainWindowText(), StringComparison.Ordinal);
        }
        finally
        {
            folder.Delete(true);
        }
    }

    [Fact]
    public async Task Version3StoriesShowAStatusLine()
    {
        var folder = Directory.CreateTempSubdirectory("quiddity-i6lib-");
        try
        {
            var main = Path.Combine(folder.FullName, "lantern.inf");
            File.WriteAllText(main, Inform6Libraries.NewProgram("Lantern", "Jeff Nyman", Inform6Library.PunyInform));
            var built = Context().BuildInform6(main, ["-v3"]);
            Assert.True(built.Succeeded, built.Output);
            using var session = PlaySession.Open(built.StoryFile!, new PlayOptions { WorkingDirectory = folder.FullName, Width = 80 });
            var turns = await session.PlayCommandsAsync(["look"]);

            // The status line is the grid window's first row, the whole width in reverse video,
            // and it is shown again before each command is read
            foreach (var turn in turns)
            {
                var status = turn.Pause.Events.OfType<GridTextWritten>().Last(g => g.Y == 0);
                Assert.Equal(" Starting Room".PadRight(50) + "Score: 0        Moves: " + (turn == turns[0] ? "0" : "1"), status.Text.TrimEnd());
                Assert.Equal(80, status.Text.Length);
                Assert.True(status.Style.Reverse);
            }

            var arranged = turns[0].Pause.Events.OfType<WindowsArranged>().Last();
            Assert.Equal(1, arranged.Root!.First!.Height);
        }
        finally
        {
            folder.Delete(true);
        }
    }

    [Fact]
    public void FindsTheProgramsOwnFilesFirst()
    {
        var folder = Directory.CreateTempSubdirectory("quiddity-i6lib-");
        try
        {
            // A grammar.h of the program's own (the library's, with more) is found before the library's
            var main = Path.Combine(folder.FullName, "own.inf");
            File.WriteAllText(main, Inform6Libraries.NewProgram("Own", "", Inform6Library.Standard));
            File.WriteAllText(Path.Combine(folder.FullName, "grammar.h"),
                File.ReadAllText(Path.Combine(Libraries, "standard", "grammar.h")) + "\nInclude \"lamps\";\n");
            File.WriteAllText(Path.Combine(folder.FullName, "lamps.h"), "Constant LAMPS;\n");
            var checkedOwn = Context().CheckInform6(main);
            Assert.True(checkedOwn.Succeeded, checkedOwn.Output);
#pragma warning disable QUIDDITY001 // The files the program read
            var read = checkedOwn.Inform6Definitions!.Files.Select(Path.GetFullPath).ToList();
#pragma warning restore QUIDDITY001
            Assert.Contains(Path.Combine(folder.FullName, "grammar.h"), read, StringComparer.OrdinalIgnoreCase);
            Assert.Contains(Path.Combine(folder.FullName, "lamps.h"), read, StringComparer.OrdinalIgnoreCase);
            Assert.Contains(Path.GetFullPath(Path.Combine(Libraries, "standard", "parser.h")), read, StringComparer.OrdinalIgnoreCase);
        }
        finally
        {
            folder.Delete(true);
        }
    }

    [Fact]
    public void GivesNoLibraryWhenAnIncludePathIsGiven()
    {
        var folder = Directory.CreateTempSubdirectory("quiddity-i6lib-");
        try
        {
            var main = Path.Combine(folder.FullName, "given.inf");
            var program = Inform6Libraries.NewProgram("Given", "", Inform6Library.Standard);
            File.WriteAllText(main, program);
            Assert.True(Context().CheckInform6(main).Succeeded);

            // By the caller, by the program's own !% lines, or with no libraries to give
            Assert.False(Context().CheckInform6(main, ["+include_path=nowhere"]).Succeeded);
            File.WriteAllText(main, "!% +include_path=nowhere\n" + program);
            Assert.False(Context().CheckInform6(main).Succeeded);
            File.WriteAllText(main, program);
            Assert.False(Context(Path.Combine(folder.FullName, "none")).CheckInform6(main).Succeeded);

            // The editor's text of the program, not the file's, says which library it uses
            File.WriteAllText(main, "[ Main; ];\n");
            Assert.True(Context().CheckInform6(main, sourceText: path => path == main ? program : null).Succeeded);
        }
        finally
        {
            folder.Delete(true);
        }
    }

    [Fact]
    public void SaysFirstWhyTheLibraryFailsForEarlyVersions()
    {
        var folder = Directory.CreateTempSubdirectory("quiddity-i6lib-");
        try
        {
            var main = Path.Combine(folder.FullName, "early.inf");
            var program = Inform6Libraries.NewProgram("Early", "", Inform6Library.Standard);
            File.WriteAllText(main, program);
            // From a switch, or from the program's own !% lines; and for no other version or library
            foreach (var (text, arguments, version) in new[] { (program, new[] { "-v3" }, 3), (program, new[] { "-v4" }, 4), ("!% -v3\n" + program, [], 3) })
            {
                File.WriteAllText(main, text);
                var checkedProgram = Context().CheckInform6(main, arguments);
                Assert.False(checkedProgram.Succeeded);
                Assert.True(checkedProgram.Problems.Count > 1);
                Assert.Equal(CompilationContext.StandardLibraryVersionProblem(version), checkedProgram.Problems[0].Message);
                Assert.Empty(checkedProgram.Problems[0].Locations);
            }
            File.WriteAllText(main, program);
            Assert.Empty(Context().CheckInform6(main, ["-v5"]).Problems);
            File.WriteAllText(main, Inform6Libraries.NewProgram("Early", "", Inform6Library.PunyInform));
            Assert.Empty(Context().CheckInform6(main, ["-v3"]).Problems);
            File.WriteAllText(main, "[ Main; @save_undo sp; ];\n");
            Assert.DoesNotContain(Context().CheckInform6(main, ["-v3"]).Problems,
                p => p.Message.StartsWith("The Inform 6 Library", StringComparison.Ordinal));
        }
        finally
        {
            folder.Delete(true);
        }
    }
}
