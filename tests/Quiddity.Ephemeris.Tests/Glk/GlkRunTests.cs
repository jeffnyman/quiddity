using Quiddity.Ephemeris.Glk;
using static Quiddity.Ephemeris.Glk.GlkConst;
using static Quiddity.Ephemeris.Tests.Glk.GlkTesting;

namespace Quiddity.Ephemeris.Tests.Glk;

/// <summary>Running a program on the library, and the simple text host.</summary>
public class GlkRunTests
{
    /// <summary>A program that echoes lines back until it reads "quit".</summary>
    private sealed class Echo(GlkLibrary glk) : IGlkUnixProgram
    {
        public IReadOnlyList<GlkunixArgument> Arguments => [];

        public bool StartupCode(GlkunixStartup data) => true;

        public void GlkMain()
        {
            var window = glk.WindowOpen(null, 0, 0, wintype_TextBuffer, 0)!;
            var status = glk.WindowOpen(window, winmethod_Above | winmethod_Fixed, 1, wintype_TextGrid, 0)!;
            glk.SetWindow(status);
            glk.Print("Status");
            glk.SetWindow(window);
            var buffer = new byte[40];
            while (true)
            {
                glk.Print(">");
                glk.RequestLineEvent(window, new Ptr<byte>(buffer), 40, 0);
                var ev = glk.Select();
                var line = System.Text.Encoding.Latin1.GetString(buffer, 0, (int)ev.Val1);
                if (line == "quit")
                    return;
                glk.Print("You said " + line + ".\n");
            }
        }
    }

    [Theory]
    [InlineData("hello\nquit\n", true, GlkRunEnd.Exited, ">hello\nYou said hello.\n>quit\n")]
    [InlineData("hello\nquit\n", false, GlkRunEnd.Exited, ">You said hello.\n>")]
    [InlineData("hello\n", false, GlkRunEnd.InputEnded, ">You said hello.\n>")]
    public void TheTextHostPrintsTheBufferWindowAndReadsLines(string input, bool echo, GlkRunEnd end, string expected)
    {
        var output = new StringWriter { NewLine = "\n" };
        var host = new TextGlkHost(output, new StringReader(input)) { ShowInputEcho = echo };
        var glk = new GlkLibrary(host, new MemoryGlkFileSystem());

        Assert.Equal(end, glk.Run(new Echo(glk), "echo"));
        Assert.Equal(end, glk.End);
        Assert.Equal(expected, output.ToString());
        Assert.Equal("Status", glk.GridRows(2)![0].TrimEnd());
    }

    [Fact]
    public void AHostThatStopsEndsTheRun()
    {
        var host = new RecordingHost();
        var glk = new GlkLibrary(host, new MemoryGlkFileSystem());

        Assert.Equal(GlkRunEnd.Stopped, glk.Run(new Echo(glk), "echo"));
        Assert.Equal("print 1 style 0 link 0: >", host.Log.Single(l => l.StartsWith("print", StringComparison.Ordinal)));
    }

    [Fact]
    public void TheTextHostAsksForFileNamesOnItsOwnStreams()
    {
        var output = new StringWriter { NewLine = "\n" };
        var host = new TextGlkHost(output, new StringReader("game\n"));

        Assert.Equal("game", host.PromptForFile(fileusage_SavedGame, filemode_Write));
        Assert.Null(host.PromptForFile(fileusage_SavedGame, filemode_Read));
        Assert.NotEmpty(output.ToString());
    }
}
