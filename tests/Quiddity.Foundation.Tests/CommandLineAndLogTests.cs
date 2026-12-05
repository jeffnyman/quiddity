using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Foundation.Tests;

public sealed class CommandLineTests
{
    private static FoundationModule NewFoundation() =>
        new(Streams.NewInMemory(), Streams.NewInMemory(), new ToolIdentity("probe", "probe", "1.2.3", "Name", "1 January 2026"));

    private sealed record Seen(List<string> Switches, List<string> Barewords);

    private static (int Result, Seen Seen) Read(FoundationModule f, params string[] args)
    {
        var seen = new Seen([], []);
        var result = f.CommandLine.Read(args,
            (id, value, arg) => seen.Switches.Add($"{id}:{value}:{arg}"),
            (n, text) => seen.Barewords.Add($"{n}:{text}"));
        return (result, seen);
    }

    [Fact]
    public void SwitchesAndBarewords()
    {
        var f = NewFoundation();
        f.CommandLine.DeclareSwitch(100, "go", 1, "go");
        f.CommandLine.DeclareSwitch(101, "to", 2, "to X");
        f.CommandLine.DeclareBooleanSwitch(102, "loud", 1, "be loud", false);
        f.CommandLine.DeclareNumericalSwitch(103, "count", 1, "count");
        f.CommandLine.DeclareTextualSwitch(104, "name", 1, "name");
        var (result, seen) = Read(f, "-go", "--to", "Paris", "jam", "-no-loud", "-count=7", "-count=-2", "-name=Fred", "marmalade");
        Assert.Equal(CommandLine.NoCommandClsub, result);
        // As upstream, the next argument is passed even to a switch which takes none.
        Assert.Equal(["100:-1:--to", "101:-1:Paris", "102:0:-count=7", "103:7:-count=-2", "103:-2:-name=Fred", "104:-1:Fred"], seen.Switches);
        Assert.Equal(["0:jam", "1:marmalade"], seen.Barewords);
    }

    [Fact]
    public void FoundationSwitches()
    {
        var f = NewFoundation();
        var (result, _) = Read(f, "-version");
        Assert.Equal(CommandLine.NoClsub, result);
        Assert.Equal("probe version 1.2.3 'Name' (1 January 2026)\n", f.StdOut.ToString());

        var (fixedResult, _) = Read(f, "-fixtime");
        Assert.Equal(CommandLine.NoCommandClsub, fixedResult);
        Assert.True(f.Time.Fixed);
        Assert.Equal(new DateTime(2016, 4, 28, 11, 0, 0), f.Time.Present);
    }

    [Fact]
    public void UnknownSwitchIsFatal()
    {
        var f = NewFoundation();
        var e = Assert.Throws<FatalErrorException>(() => Read(f, "-nonsense"));
        Assert.Equal(2, e.ExitCode);
        Assert.Equal("probe: fatal error: unknown command line switch: -nonsense\n", f.StdErr.ToString());
    }

    [Fact]
    public void MissingArgumentIsFatal()
    {
        var f = NewFoundation();
        f.CommandLine.DeclareSwitch(101, "to", 2, "to X");
        Assert.Throws<FatalErrorException>(() => Read(f, "-to"));
        Assert.Equal("probe: fatal error: no argument X for -to X\n", f.StdErr.ToString());
    }

    [Fact]
    public void SwitchesCanBeReadFromAFile()
    {
        var dir = Directory.CreateTempSubdirectory("quiddity-cl-");
        try
        {
            var path = Path.Combine(dir.FullName, "settings.txt");
            File.WriteAllText(path, "# comment\n\n-go\n  -to   Rome  \n");
            var f = NewFoundation();
            f.CommandLine.DeclareSwitch(100, "go", 1, "go");
            f.CommandLine.DeclareSwitch(101, "to", 2, "to X");
            f.CommandLine.AlsoReadFile(Filenames.FromText(Str.NewFromWideString(path.Replace('\\', '/'))));
            var (_, seen) = Read(f);
            Assert.Equal(["100:-1:", "101:-1:Rome"], seen.Switches);
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    [Fact]
    public void Subcommands()
    {
        var f = NewFoundation();
        f.CommandLine.BeginSubcommand(7, "compile");
        f.CommandLine.DeclareSwitch(100, "fast", 1, "go fast");
        f.CommandLine.EndSubcommand();
        var (result, seen) = Read(f, "compile", "-fast", "story");
        Assert.Equal(7, result);
        Assert.Equal(["100:-1:story"], seen.Switches);
        Assert.Equal(["0:story"], seen.Barewords);
    }
}

public sealed class DebuggingLogTests
{
    [Fact]
    public void AspectsFromTheCommandLine()
    {
        var f = new FoundationModule(Streams.NewInMemory(), Streams.NewInMemory());
        var log = f.DebuggingLog;
        Assert.False(log.AspectSwitchedOn(DebuggingLog.MemoryUsageDA));
        Assert.True(log.AspectSwitchedOn(DebuggingLog.DebuggingLogInclusionsDA));
        Assert.True(log.SetAspectFromCommandLine(Str.NewFromWideString("memory-usage"), true));
        Assert.True(log.AspectSwitchedOn(DebuggingLog.MemoryUsageDA));
        Assert.True(log.SetAspectFromCommandLine(Str.NewFromWideString("no-memory-usage"), true));
        Assert.False(log.AspectSwitchedOn(DebuggingLog.MemoryUsageDA));
        Assert.True(log.SetAspectFromCommandLine(Str.NewFromWideString("text files"), true));
        Assert.True(log.AspectSwitchedOn(DebuggingLog.TextFilesDA));
        Assert.False(log.SetAspectFromCommandLine(Str.NewFromWideString("frogs"), true));
        Assert.Equal("No such debugging log aspect as 'frogs'.\n(Try running -log list for a list of the valid aspects.)\n", f.StdOut.ToString());
    }

    [Fact]
    public void LoggingGoesToTheLogOnlyWhenOpen()
    {
        var f = new FoundationModule(Streams.NewInMemory(), Streams.NewInMemory(), new ToolIdentity("probe", "probe", "", "", ""));
        f.Log("lost %d\n", 1);
        var dl = Streams.NewInMemory();
        f.DebugLog = dl;
        f.LogIf(DebuggingLog.ShellUsageDA, "not logged\n");
        f.DebuggingLog.SetAspect(DebuggingLog.ShellUsageDA, true);
        f.LogIf(DebuggingLog.ShellUsageDA, "logged %d\n", 2);
        Assert.Equal("logged 2\n", dl.ToString());
    }

    [Fact]
    public void LogFileIsWrittenInLatin1()
    {
        var dir = Directory.CreateTempSubdirectory("quiddity-log-");
        try
        {
            var f = new FoundationModule(Streams.NewInMemory(), Streams.NewInMemory(), new ToolIdentity("probe", "probe", "", "", ""));
            var file = Filenames.In(Pathnames.FromText(Str.NewFromWideString(dir.FullName.Replace('\\', '/'))), Str.NewFromWideString("log.txt"));
            f.DebuggingLog.DebugLogFilename = file;
            Assert.True(f.DebuggingLog.Open());
            f.Log("caf%w\n", "é");
            f.End();
            Assert.Equal(
                Encoding.Latin1.GetBytes("Debugging log of probe\ncafé\n\n\nThat concludes the debugging log from this run.\nIts contents were as follows -\n\nIncluded:\n  (nothing)\nOmitted:\n  debugging-log-inclusions  shell-usage  memory-usage  text-files\n"),
                File.ReadAllBytes(file.ToString()));
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }
}

public sealed class TimeAndLocaleTests
{
    [Theory]
    [InlineData(2016, 27, 3)]
    [InlineData(2024, 31, 3)]
    [InlineData(2025, 20, 4)]
    [InlineData(2038, 25, 4)]
    public void EasterSunday(int year, int day, int month)
    {
        Time.Easter(year, out var d, out var m);
        Assert.Equal((day, month), (d, m));
    }

    [Fact]
    public void Locales()
    {
        var l = new Locales();
        Assert.Equal(TextEncoding.Utf8, l.Get(Foundation.Locales.ConsoleLocale));
        Assert.True(l.SetLocales("console=iso-latin1,shell=UTF-8"));
        Assert.Equal(TextEncoding.IsoLatin1, l.Get(Foundation.Locales.ConsoleLocale));
        Assert.Equal(TextEncoding.Utf8, l.Get(Foundation.Locales.ShellLocale));
        Assert.False(l.SetLocales("console"));
        Assert.False(l.SetLocales("printer=utf-8"));
        Assert.False(l.SetLocales("console=ebcdic"));
    }
}

public sealed class DirectoryTests
{
    [Fact]
    public void ListingIsSortedCaseInsensitivelyAndMarksDirectories()
    {
        var f = new FoundationModule(Streams.NewInMemory(), Streams.NewInMemory());
        var dir = Directory.CreateTempSubdirectory("quiddity-dir-");
        try
        {
            File.WriteAllText(Path.Combine(dir.FullName, "banana.txt"), "");
            File.WriteAllText(Path.Combine(dir.FullName, "Apple.txt"), "");
            File.WriteAllText(Path.Combine(dir.FullName, ".hidden"), "");
            Directory.CreateDirectory(Path.Combine(dir.FullName, "cherry"));
            var p = Pathnames.FromText(Str.NewFromWideString(dir.FullName.Replace('\\', '/')));
            Assert.Equal(["Apple.txt", "banana.txt", "cherry/"], Directories.Listing(f, p).Select(t => t.ToString()));
            Assert.True(Directories.Exists(f, p));
            Assert.True(TextFiles.Exists(f, Filenames.In(p, Str.NewFromWideString("Apple.txt"))));
            Assert.False(TextFiles.Exists(f, Filenames.In(p, Str.NewFromWideString("cherry"))));
            Assert.False(TextFiles.Exists(f, Filenames.In(p, Str.NewFromWideString("durian"))));

            Assert.Equal(0, Directories.DeleteContents(f, p, Str.NewFromWideString(".txt")));
            Assert.Equal(["cherry/"], Directories.Listing(f, p).Select(t => t.ToString()));
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    [Fact]
    public void ReadingAMissingFileReportsTheMessage()
    {
        var f = new FoundationModule(Streams.NewInMemory(), Streams.NewInMemory(), new ToolIdentity("probe", "probe", "", "", ""));
        var missing = Filenames.FromText(Str.NewFromWideString("no/such/file.txt"));
        Assert.Equal(0, TextFiles.Read(f, missing, false, "can't read", false, (_, _, _) => { }, null, 0));
        Assert.Equal("probe: no/such/file.txt: can't read\n", f.StdErr.ToString());
        Assert.Throws<FatalErrorException>(() => TextFiles.Read(f, missing, false, "can't read", true, (_, _, _) => { }, null, 0));
    }
}
