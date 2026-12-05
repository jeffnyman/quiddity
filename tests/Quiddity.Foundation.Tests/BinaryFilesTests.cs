using System.Security.Cryptography;
using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Foundation.Tests;

/// <summary>
/// Binary files, image dimensions, sound durations, shell commands, stopwatch
/// timings, C strings, wide strings and literate-programming paths, compared with
/// the results of the same calls made to upstream's foundation in the oracle build
/// (<c>Data/binary-files-probe.c</c>, output in <c>Data/binary-files-oracle.tsv</c>,
/// run over the files in <c>Data/media</c>, which <c>Data/media-gen.py</c> builds).
/// </summary>
public sealed class BinaryFilesTests
{
    private static readonly string DataDirectory =
        Path.Combine(GoldenMaster.RepositoryRoot, "tests", "Quiddity.Foundation.Tests", "Data");

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine(DataDirectory, "binary-files-oracle.tsv"));

    private static readonly string[][] Rows = Lines.Select(line => line.Split('\t').Select(Unescape).ToArray()).ToArray();

    private static string Unescape(string field)
    {
        var sb = new StringBuilder(field.Length);
        for (var i = 0; i < field.Length; i++)
        {
            if (field[i] == '\\' && i + 1 < field.Length)
            {
                i++;
                sb.Append(field[i] switch { 't' => '\t', 'n' => '\n', _ => field[i] });
            }
            else
            {
                sb.Append(field[i]);
            }
        }
        return sb.ToString();
    }

    private static IEnumerable<string[]> Tagged(string tag)
    {
        var rows = Rows.Where(r => r[0] == tag).ToList();
        Assert.NotEmpty(rows);
        return rows;
    }

    private static TextStream T(string s) => Str.NewFromWideString(s);

    private static Filename Media(string name) =>
        Filenames.FromText(T(Path.Combine(DataDirectory, "media", name).Replace('\\', '/')))!;

    private static FoundationModule NewFoundation() => new(Streams.NewInMemory(), Streams.NewInMemory());

    private static string[] Results(bool ok, params uint[] values) =>
        ok ? [ok ? "1" : "0", .. values.Select(v => v.ToString(System.Globalization.CultureInfo.InvariantCulture))] : ["0"];

    private static void CheckReader(string tag, Func<BinaryFile, string[]> read)
    {
        var f = NewFoundation();
        foreach (var r in Tagged(tag))
        {
            using var file = BinaryFiles.OpenForReading(f, Media(r[1]));
            Assert.Equal(r[2..], read(file));
        }
    }

    [Fact]
    public void JpegDimensions() => CheckReader("jpeg", file =>
    {
        bool ok = ImageFiles.GetJpegDimensions(file, out uint w, out uint h);
        return Results(ok, w, h);
    });

    [Fact]
    public void PngDimensions() => CheckReader("png", file =>
    {
        bool ok = ImageFiles.GetPngDimensions(file, out uint w, out uint h);
        return Results(ok, w, h);
    });

    [Fact]
    public void AiffDurations() => CheckReader("aiff", file =>
    {
        bool ok = SoundFiles.GetAiffDuration(file, out uint d, out uint b, out uint c, out uint r);
        return Results(ok, d, b, c, r);
    });

    [Fact]
    public void OggVorbisDurations() => CheckReader("ogg", file =>
    {
        bool ok = SoundFiles.GetOggVorbisDuration(file, out uint d, out uint b, out uint c, out uint r);
        return Results(ok, d, b, c, r);
    });

    [Fact]
    public void MidiInformation() => CheckReader("midi", file =>
    {
        bool ok = SoundFiles.GetMidiInformation(file, out uint t, out uint n);
        return Results(ok, t, n);
    });

    [Fact]
    public void PrimitiveReaders() => CheckReader("read", file =>
    {
        var sb = new StringBuilder();
        for (int i = 0; i < 24; i++)
        {
            uint v = 0;
            ulong big = 0;
            bool ok = (i % 6) switch
            {
                0 => BinaryFiles.ReadInt8(file, out v),
                1 => BinaryFiles.ReadInt16(file, out v),
                2 => BinaryFiles.ReadInt32(file, out v),
                3 => BinaryFiles.ReadInt64(file, out big),
                4 => BinaryFiles.ReadVariableLengthInteger(file, out v),
                _ => BinaryFiles.ReadFloat80(file, out v),
            };
            if (!ok)
            {
                sb.Append("fail");
                break;
            }
            sb.Append(i % 6 == 3 ? big : v).Append(' ');
        }
        return [sb.ToString()];
    });

    [Fact]
    public void SizesAndHashes()
    {
        var f = NewFoundation();
        foreach (var r in Tagged("size"))
            Assert.Equal(long.Parse(r[2]), BinaryFiles.Size(f, Media(r[1])));
        foreach (var r in Tagged("md5"))
        {
            var s = Streams.NewInMemory();
            BinaryFiles.Md5(f, s, Media(r[1]), null);
            Assert.Equal(r[2], s.ToString());
            var bytes = File.ReadAllBytes(Path.Combine(DataDirectory, "media", r[1]));
            Assert.Equal(Convert.ToHexStringLower(MD5.HashData(bytes)), s.ToString());
        }
        foreach (var r in Tagged("md5-masked"))
        {
            var s = Streams.NewInMemory();
            BinaryFiles.Md5(f, s, Media(r[1]), l => l % 3 == 0);
            Assert.Equal(r[2], s.ToString());
        }
    }

    [Fact]
    public void WritingAndCopying()
    {
        var f = NewFoundation();
        var dir = Directory.CreateTempSubdirectory("quiddity-binary-");
        try
        {
            var w = Filenames.FromText(T(Path.Combine(dir.FullName, "write.bin").Replace('\\', '/')))!;
            var w2 = Filenames.FromText(T(Path.Combine(dir.FullName, "copy.bin").Replace('\\', '/')))!;
            using (var file = BinaryFiles.OpenForWriting(f, w))
                foreach (var v in new uint[] { 0, 1, 0x12345678, 0xFFFFFFFF, 0x80000000, 4096 })
                    Assert.True(BinaryFiles.WriteInt32(file, v));
            int size = BinaryFiles.Copy(f, w, w2, false);
            var m = Streams.NewInMemory();
            BinaryFiles.Md5(f, m, w2, null);
            var r = Tagged("write").Single();
            Assert.Equal(r[1..], (string[])[size.ToString(System.Globalization.CultureInfo.InvariantCulture), m.ToString()]);

            var missing = Filenames.FromText(T("/nonexistent/x"))!;
            Assert.Equal(int.Parse(Tagged("copy-missing").Single()[1]), BinaryFiles.Copy(f, missing, w2, true));
            Assert.Equal(long.Parse(Tagged("size-missing").Single()[1]), BinaryFiles.Size(f, missing));
            Assert.Equal(0, BinaryFiles.Delete(f, w));
            Assert.False(File.Exists(w.ToString()));
        }
        finally
        {
            dir.Delete(true);
        }
    }

    [Fact]
    public void SwapsAndRotations()
    {
        foreach (var r in Tagged("swap32"))
        {
            uint v = uint.Parse(r[1]);
            BinaryFiles.SwapBytes32(ref v);
            Assert.Equal(uint.Parse(r[2]), v);
        }
        foreach (var r in Tagged("swap64"))
        {
            ulong v = ulong.Parse(r[1]);
            BinaryFiles.SwapBytes64(ref v);
            Assert.Equal(ulong.Parse(r[2]), v);
        }
        foreach (var r in Tagged("rotate"))
            Assert.Equal(uint.Parse(r[3]), BinaryFiles.Rotate(uint.Parse(r[1]), uint.Parse(r[2])));
    }

    [Fact]
    public void StopwatchTimings()
    {
        foreach (var r in Tagged("timing"))
        {
            var f = NewFoundation();
            long fakeTime = 0;
            f.Time.Clock = () => fakeTime;
            f.DebugLog = Streams.NewInMemory();
            var time = f.Time;
            var all = time.StartStopwatch(null, T("everything"));
            var a = time.StartStopwatch(all, T("parsing"));
            fakeTime += 230000;
            var a1 = time.StartStopwatch(a, T("lexing"));
            fakeTime += 120000;
            time.StopStopwatch(a1);
            var a2 = time.StartStopwatch(a, T("breaking"));
            fakeTime += 120000;
            time.StopStopwatch(a2);
            var a3 = time.StartStopwatch(a, T("alpha"));
            fakeTime += 120000;
            time.StopStopwatch(a3);
            var a4 = time.StartStopwatch(a, T("tiny"));
            fakeTime += 999;
            time.StopStopwatch(a4);
            time.StopStopwatch(a);
            var b = time.StartStopwatch(all, T("compiling"));
            fakeTime += 1500000;
            time.StopStopwatch(b);
            time.ResumeStopwatch(a);
            fakeTime += 70001;
            int pt = time.StopStopwatch(a);
            var c = time.StartStopwatch(all, T("assembling"));
            fakeTime += 15;
            time.StopStopwatch(c);
            fakeTime += 400000;
            int total = time.StopStopwatch(all);
            int depth = int.Parse(r[1]);
            Time.LogTiming(f, all, total * depth);
            Assert.Equal(r[2..], (string[])[total.ToString(System.Globalization.CultureInfo.InvariantCulture),
                pt.ToString(System.Globalization.CultureInfo.InvariantCulture), f.DebugLog.ToString()]);
        }
        Assert.Throws<InternalErrorException>(() =>
        {
            var f = NewFoundation();
            var st = f.Time.StartStopwatch(null, T("x"));
            f.Time.StopStopwatch(st);
            f.Time.StartStopwatch(st, T("y"));
        });
    }

    [Fact]
    public void ShellCommands()
    {
        // Upstream's Shell::run writes to standard output itself, so the probe records
        // its output raw between begin and end lines.
        var expected = new Dictionary<string, string>();
        for (int i = 0; i < Lines.Length; i++)
        {
            if (!Lines[i].StartsWith("shell-begin\t", StringComparison.Ordinal)) continue;
            var name = Lines[i]["shell-begin\t".Length..];
            var sb = new StringBuilder();
            for (i++; Lines[i] != "shell-end"; i++) sb.Append(Lines[i]).Append('\n');
            expected[name] = sb.ToString();
        }
        Assert.Equal(4, expected.Count);

        var stdout = Streams.NewInMemory();
        var f = new FoundationModule(stdout, Streams.NewInMemory());
        f.Errors.EnterDebuggerMode();
        var shell = f.Shell;
        shell.CommandQuoteCharacter = '\'';
        shell.Executor = _ => throw new InvalidOperationException("debugger mode should not run commands");
        shell.Verbose();
        var file = Filenames.FromText(T("dir/It's here.txt"));
        var path = Pathnames.FromText(T("/tmp/a 'b' c"));
        foreach (var (name, expectedOutput) in expected)
        {
            Str.Clear(stdout);
            switch (name)
            {
                case "copy":
                    shell.Copy(file, path, "-f");
                    break;
                case "rm":
                    shell.Rm(file);
                    break;
                case "apply":
                    shell.ApplyS(T("ls -l"), file);
                    break;
                case "redirect":
                    var c = Str.New();
                    Shell.Plain(c, "inform6 ");
                    Shell.QuotePath(c, path, '\'');
                    Shell.QuoteText(c, T("it's"), '\'');
                    Shell.Redirect(c, file, '\'');
                    shell.Run(c);
                    break;
            }
            Assert.Equal(expectedOutput, stdout.ToString());
        }
    }

    [Fact]
    public void ShellRunsCommands()
    {
        var f = NewFoundation();
        int ran = 0;
        f.Shell.Executor = cmd =>
        {
            ran++;
            Assert.Equal("true", cmd);
            return 3;
        };
        Assert.Equal(3, f.Shell.Run(T("true")));
        f.Shell.Executor = _ => 127;
        Assert.Throws<InternalErrorException>(() => f.Shell.Run(T("x")));
        f.Shell.Executor = _ => -1;
        Assert.Throws<InternalErrorException>(() => f.Shell.Run(T("x")));
        Assert.Equal(1, ran);
        Assert.True(Shell.IsWin32UnixCommand("cp -f a b"));
        Assert.False(Shell.IsWin32UnixCommand("C:/bin/inform6 a"));
        Assert.False(Shell.IsWin32UnixCommand("\"C:\\Program Files\\x\" a"));
        Assert.True(Shell.IsWin32UnixCommand("\"x y\" a/b"));
    }

    private static readonly string?[] CStringCases = ["", "a", "ab", "b", "Succeeded", "succeeded", "é", "z"];

    [Fact]
    public void CStringComparisons()
    {
        foreach (var r in Tagged("cstrings"))
        {
            string? a = CStringCases[int.Parse(r[1])], b = CStringCases[int.Parse(r[2])];
            Assert.Equal(r[3] == "1", CStrings.Eq(a, b));
            Assert.Equal(int.Parse(r[4]), CStrings.Cmp(a, b));
        }
        var n = Tagged("cstrings-null").Single();
        Assert.Equal(n[1..], (string[])[CStrings.Cmp(null, "").ToString(), CStrings.Cmp(null, "a").ToString(), CStrings.Cmp("a", null).ToString()]);
        byte[] iso = [(byte)'c', (byte)'a', (byte)'f', 0xE9, (byte)' ', 0xFF, 0x80, 0, (byte)'x'];
        Assert.Equal(Tagged("transcode").Single()[1], Convert.ToHexStringLower(CStrings.TranscodeIsoStringToUtf8(iso)));
    }

    private static readonly string[] WideCases = ["", "a", "ab", "b", "\U00010000", "\uFFFF"];

    private static readonly string[] AtoiCases =
        ["42", "  -17x", "\t\n9", "- 3", "", "abc", "2147483647", "2147483648", "99999999999", "-0", "\r5"];

    [Fact]
    public void WideStrings()
    {
        foreach (var r in Tagged("wide"))
        {
            var a = Wide.CodePoints(WideCases[int.Parse(r[1])]);
            var b = Wide.CodePoints(WideCases[int.Parse(r[2])]);
            Assert.Equal(int.Parse(r[3]), Wide.Cmp(a, b));
            Assert.Equal(int.Parse(r[4]), Wide.Len(a));
        }
        foreach (var r in Tagged("atoi"))
            Assert.Equal(int.Parse(r[2]), Wide.Atoi(Wide.CodePoints(AtoiCases[int.Parse(r[1])])));

        var to = new uint[4];
        Wide.Copy(to, Wide.CodePoints("abc"));
        Assert.Equal([(uint)'a', 'b', 'c', 0], to);
    }

    [Fact]
    public void LiterateProgrammingPaths()
    {
        var f = NewFoundation();
        f.InstallationPathOverride = Pathnames.FromText(T("/opt/inform/inform7"));
        string P(Pathname? p)
        {
            var s = Streams.NewInMemory();
            Pathnames.WriteTo(s, p);
            return s.ToString();
        }
        var r = Tagged("paths").Single();
        var before = P(f.PathToLPResources());
        f.SetPathToLPResources(Pathnames.FromText(T("/lp/res")));
        Assert.Equal(r[1..], (string[])[P(f.PathToInweb()), P(f.PathToInwebPatterns()), P(f.PathToInwebMaterials()), before, P(f.PathToLPResources())]);

        Assert.Throws<InternalErrorException>(() => NewFoundation().PathToLPResources());
    }
}
