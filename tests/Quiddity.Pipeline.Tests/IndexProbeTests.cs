using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using Quiddity.Arch;
using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Index;
using Quiddity.Literate;
using Quiddity.Words;

namespace Quiddity.Pipeline.Tests;

/// <summary>
/// The index module against upstream's internal index tests (<c>inform7/Tests/Test
/// Internals/Index-*</c>, copied into <c>tests/GoldenMaster/inform7/Test Internals</c>).
/// Each case is a story whose source asks <c>inform7</c> to write one index element,
/// or the EPS map, for its Inter tree. The index runs only inside <c>inform7</c>, so the
/// probe in <c>Data/index/index-probe.c</c> (which is <c>inform7</c> with the Indexing
/// API wrapped) recorded, for each case, what the index reads: the tree, as textual
/// Inter; the source location of every word; the source files and the extensions they
/// belong to; and the settings for source links. These are packed in
/// <c>Data/index/index-internals.br</c>. The test reads them into the C# port, makes the
/// same call, and compares the result with the blessed output (or, where upstream's
/// blessed output is stale, with the reference build's, in <c>NAME--reference.txt</c>).
/// </summary>
public sealed class IndexProbeTests
{
    private static readonly string Cases = Path.Combine(InterRunner.GoldenMaster, "inform7", "Test Internals");

    private static readonly string Internal = Path.Combine(InterRunner.RepositoryRoot, "upstream", "Internal");

    private static readonly Lazy<Dictionary<string, byte[]>> Internals =
        new(() => ReadArchive(Path.Combine(InterRunner.DataDirectory, "index", "index-internals.br")));

    private static readonly Lazy<Dictionary<string, byte[]>> WebsiteArchive =
        new(() => ReadArchive(Path.Combine(InterRunner.DataDirectory, "index", "index-website.br")));

    /// <summary>
    /// The cases in a group: <c>Map</c> (the HTML map), <c>MapLayout</c> (the spatial
    /// layout, and the EPS map) or <c>Elements</c> (the rest), which run as separate test
    /// classes so that they can run in parallel.
    /// </summary>
    public static TheoryData<string> CaseNames(string group)
    {
        var data = new TheoryData<string>();
        foreach (var file in Directory.GetFiles(Cases, "Index-*.txt").OrderBy(f => f, StringComparer.Ordinal))
        {
            var name = Path.GetFileNameWithoutExtension(file);
            if (name.Contains("--")) continue;
            var caseGroup = name.StartsWith("Index-Map-", StringComparison.Ordinal) ? "Map"
                : name.StartsWith("Index-MapLayout-", StringComparison.Ordinal) ||
                  name.StartsWith("Index-MapEPS-", StringComparison.Ordinal) ? "MapLayout"
                : "Elements";
            if (caseGroup == group) data.Add(name);
        }
        return data;
    }

    [Theory]
    [MemberData(nameof(CaseNames), "Elements")]
    public void InternalTestCase(string name) => Check(name);

    internal static void Check(string name)
    {
        var reference = Path.Combine(Cases, name + "--reference.txt");
        var expected = InterRunner.ReadText(File.Exists(reference) ? reference : Path.Combine(Cases, name + "--I.txt"));
        var story = InterRunner.ReadText(Path.Combine(Cases, name + ".txt"));
        var m = Regex.Match(story, @"Test (index|eps) \(internal\) with (.*)\.");
        Assert.True(m.Success, "the case asks for no index test");
        var actual = Run(name, m.Groups[1].Value == "eps", m.Groups[2].Value);
        AssertSame(expected, actual);
    }

    /// <summary>
    /// A whole index mini-website, as <c>inform7</c> makes it for a project: here, for
    /// the story of upstream's test case <c>Chapter7</c> (a map of 21 rooms, with doors,
    /// regions, backdrops and a scene), compiled by the probe with
    /// <c>-format=Inform6/32 -fixtime -rng</c>. Every page, and every page of details,
    /// must be as <c>inform7</c> wrote it.
    /// </summary>
    [Fact]
    public void Website()
    {
        const string name = "Chapter7";
        var archive = WebsiteArchive.Value;
        var output = Streams.NewInMemory();
        var f = new FoundationModule(output, output, InterTool.InterTool.Identity) { PlatformName = "linux" };
        var index = StartModules(f, archive, name, out var tree);
        var dir = InterRunner.ScratchDirectory();
        index.PathIndex = () => Pathnames.FromText(Str.NewFromWideString(InterRunner.Slashed(dir)));
        var calls = Encoding.UTF8.GetString(archive[name + "/calls.txt"]).Trim();
        Assert.StartsWith("website ", calls);
        var session = Indexing.OpenSession(index, tree);
        Indexing.Localise(session, EnglishIndexTxt());
        Indexing.GenerateIndexWebsite(session, Str.NewFromWideString(calls["website ".Length..]));
        Indexing.CloseSession(session);
        Assert.Equal("", Encoding.UTF8.GetString(Streams.AsUtf8String(output)));

        foreach (var (folder, sub) in new[] { ("Index", dir), ("Details", Path.Combine(dir, "Details")) })
        {
            var expected = archive.Keys.Where(k => k.StartsWith(name + "-" + folder + "/", StringComparison.Ordinal))
                .Select(k => k[(name.Length + folder.Length + 2)..]).OrderBy(k => k, StringComparer.Ordinal).ToList();
            var actual = Directory.GetFiles(sub).Select(p => Path.GetFileName(p)).OrderBy(k => k, StringComparer.Ordinal).ToList();
            Assert.Equal(expected, actual);
            foreach (var leaf in expected)
                AssertSame(Encoding.UTF8.GetString(archive[name + "-" + folder + "/" + leaf]),
                    InterRunner.ReadText(Path.Combine(sub, leaf)), leaf);
        }
    }

    private static Filename EnglishIndexTxt() =>
        Filenames.FromText(Str.NewFromWideString(InterRunner.Slashed(Path.Combine(
            Internal, "Extensions", "Graham Nelson", "English Language.i7xd", "Materials", "Languages",
            "English", "Index.txt"))));

    private static void AssertSame(string expected, string actual, string? what = null)
    {
        if (expected == actual) return;
        var e = expected.Split('\n');
        var a = actual.Split('\n');
        for (var i = 0; i < Math.Min(e.Length, a.Length); i++)
            Assert.True(e[i] == a[i], $"line {i + 1} differs:\nexpected: {e[i]}\nactual:   {a[i]}");
        Assert.Equal(e.Length, a.Length);
    }

    /// <summary>
    /// Does what <c>inform7</c>'s internal test does: writes <c>1. LABEL</c>, then the
    /// element (or the EPS map), then a blank line.
    /// </summary>
    private static string Run(string name, bool eps, string label)
    {
        var output = Streams.NewInMemory();
        var f = new FoundationModule(output, output, InterTool.InterTool.Identity) { PlatformName = "linux" };
        var index = StartModules(f, Internals.Value, name, out var tree);
        var session = Indexing.OpenSession(index, tree);
        Indexing.Localise(session, EnglishIndexTxt());
        var OUT = Streams.NewInMemory();
        f.WriteTo(OUT, "1. %s\n", label);
        if (eps) Indexing.GenerateEpsMap(session, null, OUT);
        else Indexing.GenerateOneElement(session, OUT, Str.NewFromWideString(label));
        f.WriteTo(OUT, "\n");
        Indexing.CloseSession(session);
        return Encoding.UTF8.GetString(Streams.AsUtf8String(OUT));
    }

    /// <summary>
    /// Starts the modules the index needs, as <c>inform7</c> has them, with the source
    /// locations, extensions and link settings the probe recorded, and reads the tree.
    /// </summary>
    private static IndexModule StartModules(FoundationModule f, Dictionary<string, byte[]> archive, string name,
        out InterTree tree)
    {
        string Text(string entry) => Encoding.UTF8.GetString(archive[entry]);

        var nonterminals = new HtmlNonterminals();
        var words = new WordsModule(f, nonterminals.Register);
        var html = new HtmlModule(f, words, nonterminals)
        {
            InternalPath = () => Pathnames.FromText(Str.NewFromWideString(InterRunner.Slashed(Internal))),
        };
        var literate = new LiterateModule(f);
        var arch = new ArchModule(f);
        var bytecode = new BytecodeModule(f);
        var building = new BuildingModule(bytecode);
        var pipeline = new PipelineModule(building, arch, literate);
        var index = new IndexModule(pipeline) { Html = html, IfModulePresent = true };

        // The source files, and the extensions they belong to
        var files = new Dictionary<int, SourceFile>();
        var extensions = new Dictionary<SourceFile, IndexedExtension>();
        foreach (var line in Text(name + "/files.txt").Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var fields = line.Split('|');
            var sf = new SourceFile { Name = Filenames.FromText(Str.NewFromWideString(fields[1])) };
            files[int.Parse(fields[0])] = sf;
            if (fields[2] == "1")
            {
                var begin = Str.NewFromWideString(fields[4]);
                var end = Str.NewFromWideString(fields[5]);
                extensions[sf] = new IndexedExtension(fields[3] == "1",
                    OUT => f.WriteTo(OUT, "%S", begin), OUT => f.WriteTo(OUT, "%S", end));
            }
        }
        index.ExtensionOfSource = sf => sf is not null && extensions.TryGetValue(sf, out var E) ? E : null;

        // The source location of every word
        var runs = new List<(int First, int Last, int File, int Line)>();
        foreach (var line in Text(name + "/words.txt").Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var n = line.Split(' ').Select(int.Parse).ToArray();
            runs.Add((n[0], n[1], n[2], n[3]));
        }
        index.WordLocation = wn =>
        {
            foreach (var (first, last, file, lineNumber) in runs)
                if (wn >= first && wn <= last)
                    return new SourceLocation(file >= 0 ? files[file] : null, lineNumber);
            throw new InvalidOperationException($"no location recorded for word {wn}");
        };

        // Settings for source links
        foreach (var line in Text(name + "/settings.txt").Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            if (line.StartsWith("abbreviation ", StringComparison.Ordinal))
                f.Html.SetLinkAbbreviationPath(Pathnames.FromText(Str.NewFromWideString(line["abbreviation ".Length..])));
            if (line.StartsWith("case ", StringComparison.Ordinal) && line != "case 0")
                InternalErrorException.Raise("source link cases are not recorded");
        }

        tree = InterTree.New(bytecode);
        TextualInter.Read(tree, Filenames.FromText(Str.Literal("tree.intert")), archive[name + "/tree.intert"]);
        return index;
    }

    /// <summary>
    /// Reads the probe's records: a Brotli stream of entries, each a line <c>NAME
    /// LENGTH</c> followed by that many bytes, or a line <c>NAME =OTHER</c> for an entry
    /// identical to an earlier one.
    /// </summary>
    private static Dictionary<string, byte[]> ReadArchive(string file)
    {
        using var input = new BrotliStream(File.OpenRead(file), CompressionMode.Decompress);
        using var buffer = new MemoryStream();
        input.CopyTo(buffer);
        var data = buffer.ToArray();
        var entries = new Dictionary<string, byte[]>();
        var p = 0;
        while (p < data.Length)
        {
            var eol = Array.IndexOf(data, (byte)'\n', p);
            var header = Encoding.UTF8.GetString(data, p, eol - p);
            p = eol + 1;
            var space = header.LastIndexOf(' ');
            var entryName = header[..space];
            var rest = header[(space + 1)..];
            if (rest.StartsWith('='))
            {
                entries[entryName] = entries[rest[1..]];
                continue;
            }
            var length = int.Parse(rest);
            entries[entryName] = data[p..(p + length)];
            p += length;
        }
        return entries;
    }
}

/// <summary>The internal index tests of the HTML map (see <see cref="IndexProbeTests"/>).</summary>
public sealed class IndexMapProbeTests
{
    [Theory]
    [MemberData(nameof(IndexProbeTests.CaseNames), "Map", MemberType = typeof(IndexProbeTests))]
    public void InternalTestCase(string name) => IndexProbeTests.Check(name);
}

/// <summary>The internal index tests of the spatial layout and the EPS map (see <see cref="IndexProbeTests"/>).</summary>
public sealed class IndexMapLayoutProbeTests
{
    [Theory]
    [MemberData(nameof(IndexProbeTests.CaseNames), "MapLayout", MemberType = typeof(IndexProbeTests))]
    public void InternalTestCase(string name) => IndexProbeTests.Check(name);
}
