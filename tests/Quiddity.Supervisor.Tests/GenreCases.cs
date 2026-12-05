using System.Security.Cryptography;
using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Supervisor.Tests;

/// <summary>
/// The genres and their services (supervisor Chapters 4 and 5) through the <c>inbuild</c>
/// command line: the cases in <c>Data/genres/cases.txt</c>, each run in-process in a
/// fixture directory laid out as <c>Data/genres/record.sh</c> describes, and compared
/// with the reference build's <c>inbuild</c> run there (<c>Data/genres/expected</c>):
/// standard output and standard error, the exit code, and the files the run leaves in
/// the fixture's projects and nests. Kits are built by running <c>quiddity-inter</c>
/// in-process where the reference ran its <c>inter</c>.
/// </summary>
public sealed class GenreCases
{
    private static readonly string Genres = Path.Combine(InbuildRunner.DataDirectory, "genres");

    private static readonly Lazy<string> Fixture = new(MakeFixture);

    public static TheoryData<string> Cases()
    {
        var data = new TheoryData<string>();
        foreach (var line in File.ReadAllLines(Path.Combine(Genres, "cases.txt")))
            if (line.Length > 0 && !line.StartsWith('#'))
                data.Add(line.Split('\t')[0]);
        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void MatchesReference(string name)
    {
        var line = File.ReadAllLines(Path.Combine(Genres, "cases.txt")).First(l => l.Split('\t')[0] == name);
        var args = line.Split('\t').Skip(1).ToArray();
        var fix = Fixture.Value;
        ResetWorkingFiles(fix);

        string actual;
        try
        {
            var (exit, stdout, stderr) = Run(fix, args);
            actual = "--- stdout\n" + stdout + "--- stderr\n" + stderr + $"exit {exit}\n--- files\n" + Files(fix);
        }
        finally
        {
            if (args.Contains("-repair")) CopyInternal(fix);
        }
        var expected = InbuildRunner.ReadText(Path.Combine(Genres, "expected", name + ".txt"));
        if (expected != actual)
        {
            var dump = Path.Combine(Path.GetTempPath(), "quiddity-genres-actual");
            Directory.CreateDirectory(dump);
            File.WriteAllText(Path.Combine(dump, name + ".txt"), actual);
        }
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Runs <c>inbuild</c> as installed at <c>inbuild</c>, with shell commands quoted as on
    /// the reference platform; a command running <c>bin/inter</c> runs
    /// <c>quiddity-inter</c> in-process instead, writing to the same streams, as a child
    /// process of the reference's <c>inbuild</c> does.
    /// </summary>
    internal static (int Exit, string Stdout, string Stderr) Run(string workingDirectory, string[] args)
    {
        var stdout = Streams.NewInMemory();
        var stderr = Streams.NewInMemory();
        var f = new FoundationModule(stdout, stderr, InbuildTool.InbuildTool.Identity)
        {
            PlatformName = "linux",
            WorkingDirectory = workingDirectory,
        };
        f.Shell.CommandQuoteCharacter = '\'';
        f.Shell.Executor = command => RunInter(command, workingDirectory, stdout, stderr);
        var code = InbuildTool.InbuildTool.Run(f, args, Pathnames.FromText(Str.Literal("inbuild")));
        return (code, Text(stdout), Text(stderr));
    }

    private static string Text(TextStream s) => Encoding.UTF8.GetString(Streams.AsUtf8String(s));

    private static int RunInter(string command, string workingDirectory, TextStream stdout, TextStream stderr)
    {
        var words = ShellWords(command);
        if (words.Count == 0 || words[0] != "bin/inter")
            throw new InvalidOperationException("unexpected shell command: " + command);
        var o = Streams.NewInMemory();
        var e = Streams.NewInMemory();
        var f = new FoundationModule(o, e, InterTool.InterTool.Identity) { PlatformName = "linux", WorkingDirectory = workingDirectory };
        var pathToInter = Pathnames.FromText(Str.NewFromWideString(
            InbuildRunner.Slashed(Path.Combine(InbuildRunner.RepositoryRoot, "upstream", "src", "inter"))));
        var code = InterTool.InterTool.Run(f, words.Skip(1).ToList(), pathToInter);
        Streams.Copy(stdout, o);
        Streams.Copy(stderr, e);
        return code;
    }

    /// <summary>The words of a command as the shell would split them, with single quotes respected.</summary>
    private static List<string> ShellWords(string command)
    {
        var words = new List<string>();
        var word = new StringBuilder();
        bool inWord = false, quoted = false;
        foreach (var c in command)
        {
            if (quoted)
            {
                if (c == '\'') quoted = false;
                else word.Append(c);
            }
            else if (c == '\'') { quoted = true; inWord = true; }
            else if (c == ' ')
            {
                if (inWord) words.Add(word.ToString());
                word.Clear();
                inWord = false;
            }
            else { word.Append(c); inWord = true; }
        }
        if (inWord) words.Add(word.ToString());
        return words;
    }

    /// <summary>The path, size and MD5 of every file in the fixture's projects and nests, sorted as C sorts.</summary>
    internal static string Files(string fix)
    {
        var lines = new List<string>();
        foreach (var top in new[] { "projects", "nest", "newnest" })
        {
            var dir = Path.Combine(fix, top);
            if (!Directory.Exists(dir)) continue;
            foreach (var file in Directory.GetFiles(dir, "*", SearchOption.AllDirectories))
            {
                var bytes = File.ReadAllBytes(file);
                var rel = Path.GetRelativePath(fix, file).Replace('\\', '/');
                lines.Add(rel + " " + bytes.Length + " " + Convert.ToHexStringLower(MD5.HashData(bytes)));
            }
        }
        lines.Sort((a, b) => CompareBytes(a, b));
        var sb = new StringBuilder();
        foreach (var l in lines) sb.Append(l).Append('\n');
        return sb.ToString();
    }

    /// <summary>Lines compared byte by byte in UTF-8, as <c>LC_ALL=C sort</c> compares them.</summary>
    private static int CompareBytes(string a, string b)
    {
        var x = Encoding.UTF8.GetBytes(a);
        var y = Encoding.UTF8.GetBytes(b);
        for (var i = 0; i < Math.Min(x.Length, y.Length); i++)
            if (x[i] != y[i]) return x[i] - y[i];
        return x.Length - y.Length;
    }

    private static string MakeFixture()
    {
        var fix = Path.Combine(Path.GetTempPath(), "quiddity-genres-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(fix);
        CopyInternal(fix);
        Directory.CreateDirectory(Path.Combine(fix, "inbuild", "Tangled"));
        File.Copy(Path.Combine(InbuildRunner.RepositoryRoot, "upstream", "src", "inbuild", "Syntax.preform"),
            Path.Combine(fix, "inbuild", "Tangled", "Syntax.preform"));
        CopyDirectory(Path.Combine(InbuildRunner.GoldenMaster, "inbuild", "Zoo"), Path.Combine(fix, "Zoo"));
        Directory.CreateDirectory(Path.Combine(fix, "bin"));
        return fix;
    }

    /// <summary>A fresh copy of upstream's resources at <c>inform7/Internal</c>, with the English Preform grammar installed.</summary>
    internal static void CopyInternal(string fix)
    {
        var internalDir = Path.Combine(fix, "inform7", "Internal");
        if (Directory.Exists(internalDir)) Directory.Delete(internalDir, true);
        CopyDirectory(Path.Combine(InbuildRunner.RepositoryRoot, "upstream", "Internal"), internalDir);
        File.Copy(Path.Combine(InbuildRunner.RepositoryRoot, "upstream", "src", "inform7", "Syntax.preform"),
            Path.Combine(internalDir, "Extensions", "Graham Nelson", "English Language.i7xd", "Materials", "Languages",
                "English", "Syntax.preform"));
    }

    private static void ResetWorkingFiles(string fix)
    {
        foreach (var top in new[] { "projects", "nest", "newnest" })
        {
            var dir = Path.Combine(fix, top);
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }
        CopyDirectory(Path.Combine(Genres, "fixtures", "projects"), Path.Combine(fix, "projects"));
        CopyDirectory(Path.Combine(Genres, "fixtures", "nest"), Path.Combine(fix, "nest"));
    }

    internal static void CopyDirectory(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var file in Directory.GetFiles(from))
            File.Copy(file, Path.Combine(to, Path.GetFileName(file)));
        foreach (var dir in Directory.GetDirectories(from))
            CopyDirectory(dir, Path.Combine(to, Path.GetFileName(dir)));
    }
}
