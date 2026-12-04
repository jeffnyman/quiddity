using System.Security.Cryptography;
using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// The resources a run of the compiler reads, staged as the reference build's were:
/// <c>upstream/Internal</c> copied to <c>inform7/Internal</c> under a temporary root, with
/// the grammar file generated for <c>inform7</c> placed in the English Language bundle
/// (as <c>upstream/stage.sh</c> does), and then the 24 standard kits built from that
/// root with <c>inbuild -tools bin -internal inform7/Internal -build -contents-of</c> each
/// of the three extensions' <c>Materials/Inter</c>, each <c>inter</c> it runs being a
/// fresh in-process run of <c>quiddity-inter</c>.
/// </summary>
/// <remarks>
/// Each kit must be built by a run of its own, as upstream's makefile builds them: the
/// pipeline module numbers some constants with a counter global to the run, so kits
/// built by the compiler itself, several in one run, differ from the reference's (as
/// they would with upstream's compiler). The kits made are checked against the sizes and
/// SHA-256 hashes recorded from the reference build (<c>Data/kits.tsv</c>).
/// </remarks>
internal static class Staging
{
    public static readonly string RepositoryRoot = FindRepositoryRoot();

    private static readonly Lazy<string> RootPath = new(Stage);

    /// <summary>
    /// The root of the staging: it holds <c>inform7/Internal</c>, and as
    /// <c>inform7/Tests/Extensions</c> a copy of the extensions of upstream's test corpus
    /// (<c>tests/GoldenMaster/inform7/Extensions</c>), so that a run made from it can give
    /// <c>-external inform7/Tests</c> as the reference's runs did: the path reaches the
    /// generated code of a project using one of those extensions' kits.
    /// </summary>
    public static string Root => RootPath.Value;

    /// <summary>The staged <c>Internal</c> directory, written with <c>/</c>.</summary>
    public static string Internal => Slashed(Path.Combine(Root, "inform7", "Internal"));

    public const string Uuid = "D3A3A3B6-1C51-4E2A-9F0E-6A4C5B7D8E9F";

    private static string Stage()
    {
        var root = Path.Combine(Path.GetTempPath(), "quiddity-staged-" + Environment.ProcessId);
        if (Directory.Exists(root)) Directory.Delete(root, true);
        Directory.CreateDirectory(Path.Combine(root, "bin"));
        var internalDir = Path.Combine(root, "inform7", "Internal");
        CopyTree(Path.Combine(RepositoryRoot, "upstream", "Internal"), internalDir);
        File.Copy(Path.Combine(RepositoryRoot, "upstream", "src", "inform7", "Syntax.preform"),
            Path.Combine(internalDir, "Extensions", "Graham Nelson", "English Language.i7xd", "Materials", "Languages",
                "English", "Syntax.preform"));
        CopyTree(Path.Combine(RepositoryRoot, "tests", "GoldenMaster", "inform7", "Extensions"),
            Path.Combine(root, "inform7", "Tests", "Extensions"));
        BuildKits(root);
        CheckKits(internalDir);
        return root;
    }

    private static void BuildKits(string root)
    {
        var saved = Environment.CurrentDirectory;
        try
        {
            Environment.CurrentDirectory = root;
            foreach (var ext in new[] { "Standard Rules", "Basic Inform", "English Language" })
            {
                var stdout = Streams.NewInMemory();
                var stderr = Streams.NewInMemory();
                var f = new FoundationModule(stdout, stderr, InbuildTool.InbuildTool.Identity) { PlatformName = "linux" };
                f.Shell.CommandQuoteCharacter = '\'';
                f.Shell.Executor = command => RunInter(command, stdout, stderr);
                var code = InbuildTool.InbuildTool.Run(f,
                    ["-tools", "bin", "-internal", "inform7/Internal", "-build", "-contents-of",
                        "inform7/Internal/Extensions/Graham Nelson/" + ext + ".i7xd/Materials/Inter"],
                    Pathnames.FromText(Str.Literal("inbuild")));
                if (code != 0)
                    throw new InvalidOperationException("building the kits of " + ext + " failed:\n" + Utf8(stdout) +
                        Utf8(stderr));
            }
        }
        finally
        {
            Environment.CurrentDirectory = saved;
        }
    }

    /// <summary>A command <c>inbuild</c> runs, <c>bin/inter</c>: run here in-process, afresh.</summary>
    private static int RunInter(string command, TextStream stdout, TextStream stderr)
    {
        var words = ShellWords(command);
        if (words.Count == 0 || words[0] != "bin/inter")
            throw new InvalidOperationException("unexpected shell command: " + command);
        var o = Streams.NewInMemory();
        var e = Streams.NewInMemory();
        var f = new FoundationModule(o, e, InterTool.InterTool.Identity) { PlatformName = "linux" };
        var pathToInter = Pathnames.FromText(Str.NewFromWideString(
            Slashed(Path.Combine(RepositoryRoot, "upstream", "src", "inter"))));
        var code = InterTool.InterTool.Run(f, words.Skip(1).ToList(), pathToInter);
        Streams.Copy(stdout, o);
        Streams.Copy(stderr, e);
        return code;
    }

    private static void CheckKits(string internalDir)
    {
        var built = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var file in Directory.GetFiles(Path.Combine(internalDir, "Extensions", "Graham Nelson"), "*.interb",
                     SearchOption.AllDirectories))
        {
            var bytes = File.ReadAllBytes(file);
            var name = Path.GetFileName(Path.GetDirectoryName(file)) + "-" + Path.GetFileNameWithoutExtension(file);
            built[name] = bytes.Length + "\t" + Convert.ToHexStringLower(SHA256.HashData(bytes));
        }
        var expected = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var line in File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Data", "kits.tsv")))
        {
            var cut = line.IndexOf('\t', StringComparison.Ordinal);
            expected[line[..cut]] = line[(cut + 1)..];
        }
        foreach (var (name, value) in expected)
            if (!built.TryGetValue(name, out var actual) || actual != value)
                throw new InvalidOperationException("staged kit " + name + " differs from the reference build's");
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

    /// <summary>
    /// The source text of an annotated test case: what follows its first blank line, as
    /// upstream's recipe extracts it (and as <c>awk</c> prints it, each line ending in a
    /// newline). Also whether the case's annotations ask for Basic Inform.
    /// </summary>
    public static (string Source, bool Basic) SourceOf(string caseText)
    {
        var basic = false;
        var body = new StringBuilder();
        var inBody = false;
        var lines = caseText.Split('\n');
        var count = caseText.EndsWith('\n') ? lines.Length - 1 : lines.Length;
        foreach (var line in lines.Take(count))
        {
            if (inBody) body.Append(line).Append('\n');
            else if (line.Length == 0) inBody = true;
            else if (line.StartsWith("Language:", StringComparison.OrdinalIgnoreCase) &&
                line[9..].Trim().Equals("Basic", StringComparison.OrdinalIgnoreCase)) basic = true;
        }
        return (body.ToString(), basic);
    }

    /// <summary>Makes a project laid out as the reference's, returning its path.</summary>
    public static string MakeProject(string work, string source)
    {
        if (Directory.Exists(work)) Directory.Delete(work, true);
        var project = Path.Combine(work, "Example.inform");
        Directory.CreateDirectory(Path.Combine(project, "Source"));
        Directory.CreateDirectory(Path.Combine(project, "Build"));
        File.WriteAllBytes(Path.Combine(project, "Source", "story.ni"), Encoding.UTF8.GetBytes(source));
        File.WriteAllText(Path.Combine(project, "uuid.txt"), Uuid + "\n");
        return project;
    }

    /// <summary>
    /// Runs the compiler in-process with the given arguments, from the staging root, and
    /// returns the transcript's first part.
    /// </summary>
    public static string RunCompiler(List<string> args)
    {
        var root = Root;
        var stdout = Streams.NewInMemory();
        var stderr = Streams.NewInMemory();
        var f = new FoundationModule(stdout, stderr, Cli.InformTool.Identity) { PlatformName = "linux" };
        int code;
        // The working directory belongs to the whole process, so runs are made one at a time.
        lock (WorkingDirectoryLock)
        {
            var saved = Environment.CurrentDirectory;
            try
            {
                Environment.CurrentDirectory = root;
                code = Cli.InformTool.Run(f, args);
            }
            finally
            {
                Environment.CurrentDirectory = saved;
            }
        }
        return Utf8(stdout) + "--- stderr\n" + Utf8(stderr) + "--- exit " + code + "\n";
    }

    /// <summary>Held by any run which sets the working directory, which belongs to the whole process.</summary>
    public static readonly object WorkingDirectoryLock = new();

    /// <summary>
    /// The options upstream's recipe gives <c>inform7</c>, less the project and any
    /// <c>-basic</c> or <c>-require-problem</c>. Runs are made from the staging root, so
    /// <c>-external inform7/Tests</c> is the path the reference's runs gave.
    /// </summary>
    public static List<string> CommonOptions() =>
    [
        "-format=Inform6/32/no-orig-source-directives", "-no-progress", "-no-resource-checking",
        "-fixtime", "-rng", "-sigils",
        "-internal", Internal,
        "-external", "inform7/Tests",
        "-no-index",
    ];

    /// <summary>The first line at which two transcripts differ, for a report.</summary>
    public static string FirstDifference(string expected, string actual)
    {
        var e = expected.Split('\n');
        var a = actual.Split('\n');
        for (var i = 0; i < Math.Max(e.Length, a.Length); i++)
        {
            var el = i < e.Length ? e[i] : "<end>";
            var al = i < a.Length ? a[i] : "<end>";
            if (el != al) return "\tline " + (i + 1) + "\texpected: " + el + "\tactual: " + al;
        }
        return "";
    }

    public static string Utf8(TextStream s) => Encoding.UTF8.GetString(Streams.AsUtf8String(s));

    public static string Slashed(string path) => path.Replace('\\', '/');

    public static string ReadText(string path) => Encoding.UTF8.GetString(File.ReadAllBytes(path));

    private static void CopyTree(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var file in Directory.GetFiles(from)) File.Copy(file, Path.Combine(to, Path.GetFileName(file)));
        foreach (var dir in Directory.GetDirectories(from)) CopyTree(dir, Path.Combine(to, Path.GetFileName(dir)));
    }

    private static string FindRepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "Quiddity.slnx")))
                return dir.FullName;
        throw new DirectoryNotFoundException("could not find the repository root (Quiddity.slnx)");
    }
}
