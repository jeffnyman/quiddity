using System.Security.Cryptography;
using System.Text;
using Quiddity.Building;
using Quiddity.Foundation;

namespace Quiddity.Bytecode.Tests;

/// <summary>
/// Verifies the constructs (bytecode Chapters 4 to 6) by reading and writing whole Inter
/// files, as the oracle probe <c>Data/constructs-probe.c</c> does:
/// <list type="bullet">
/// <item>every case in upstream's <c>inter/Tests/Valid</c> is read as text, written as text
/// (which must reproduce the file, as upstream's recipe requires), written as binary (whose
/// bytes must match the oracle's), read back from binary and written as text again;</item>
/// <item>every case in <c>inter/Tests/Invalid</c> is read as text, and the errors must match
/// upstream's blessed output (which the reference build reproduces);</item>
/// <item>the compiled kits for the 32-bit debugging architecture are read as binary, then
/// written as text and as binary, which must match the oracle's output: in full for
/// EnglishLanguageKit, and by length and SHA-256 for the others.</item>
/// </list>
/// </summary>
public sealed class ConstructsProbeTests : IDisposable
{
    private static readonly string RepositoryRoot = FindRepositoryRoot();
    private static readonly string DataDirectory = Path.Combine(RepositoryRoot, "tests", "Quiddity.Bytecode.Tests", "Data", "constructs");
    private static readonly string CorpusDirectory = Path.Combine(RepositoryRoot, "tests", "GoldenMaster", "inter");

    private readonly FoundationModule f;
    private readonly TextStream o;
    private readonly BytecodeModule m;
    private readonly string scratchDirectory;

    public ConstructsProbeTests()
    {
        o = Streams.NewInMemory();
        f = new FoundationModule(o, o, new ToolIdentity("inter", "inter", "", "", "")) { PlatformName = "linux" };
        m = new BytecodeModule(f);
        _ = new BuildingModule(m);
        scratchDirectory = Path.Combine(Path.GetTempPath(), "quiddity-constructs-probe-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(scratchDirectory);
    }

    public void Dispose() => Directory.Delete(scratchDirectory, true);

    private static TextStream T(string s) => Str.NewFromWideString(s);

    private static Filename FileAt(string path) => Filenames.FromText(T(path.Replace('\\', '/')));

    public static TheoryData<string> ValidCases() => CasesIn(Path.Combine(CorpusDirectory, "Valid"));

    public static TheoryData<string> InvalidCases() => CasesIn(Path.Combine(CorpusDirectory, "Invalid"));

    private static TheoryData<string> CasesIn(string directory)
    {
        var data = new TheoryData<string>();
        foreach (var file in Directory.GetFiles(directory, "*.intert").Order(StringComparer.Ordinal))
            data.Add(Path.GetFileNameWithoutExtension(file));
        return data;
    }

    [Theory]
    [MemberData(nameof(ValidCases))]
    public void ValidCaseRoundTripsAsTheOracleDoes(string name)
    {
        var source = File.ReadAllBytes(Path.Combine(CorpusDirectory, "Valid", name + ".intert"));
        var I = InterTree.New(m);
        TextualInter.Read(I, FileAt("inter/Tests/Valid/" + name + ".intert"), source);
        f.WriteTo(o, "== text\n");
        var text = Streams.NewInMemory();
        TextualInter.Write(text, I, null);
        f.WriteTo(o, "%S", text);
        // Upstream's recipe for valid cases: the Inter written must be the Inter read.
        Assert.Equal(Encoding.UTF8.GetString(source), Encoding.UTF8.GetString(Streams.AsUtf8String(text)));

        f.WriteTo(o, "== binary\n");
        var B = Path.Combine(scratchDirectory, "probe.interb");
        BinaryInter.Write(FileAt(B), I);
        HexDump(B);

        f.WriteTo(o, "== again\n");
        var J = InterTree.New(m);
        BinaryInter.Read(J, FileAt(B));
        TextualInter.Write(o, J, null);

        Compare(Path.Combine(DataDirectory, "valid", name + ".txt"));
    }

    /// <summary>
    /// A crafted file using every construct which can be read from text, read and written
    /// as for a valid case. Upstream does not reproduce it exactly when it writes it back
    /// (some values are written in another notation, and some lines are lost), and the port
    /// must do the same.
    /// </summary>
    [Fact]
    public void CraftedConstructsRoundTripAsTheOracleDoes()
    {
        var source = File.ReadAllBytes(Path.Combine(DataDirectory, "crafted", "constructs.intert"));
        var I = InterTree.New(m);
        TextualInter.Read(I, FileAt("crafted/constructs.intert"), source);
        f.WriteTo(o, "== text\n");
        TextualInter.Write(o, I, null);
        f.WriteTo(o, "== binary\n");
        var B = Path.Combine(scratchDirectory, "probe.interb");
        BinaryInter.Write(FileAt(B), I);
        HexDump(B);
        f.WriteTo(o, "== again\n");
        var J = InterTree.New(m);
        BinaryInter.Read(J, FileAt(B));
        TextualInter.Write(o, J, null);
        Compare(Path.Combine(DataDirectory, "crafted", "constructs-oracle.txt"));
    }

    /// <summary>A crafted file with errors which each construct's reader or verifier reports.</summary>
    [Fact]
    public void CraftedErrorsAreThoseOfTheOracle()
    {
        var source = File.ReadAllBytes(Path.Combine(DataDirectory, "crafted", "errors.intert"));
        var I = InterTree.New(m);
        TextualInter.Read(I, FileAt("crafted/errors.intert"), source);
        Compare(Path.Combine(DataDirectory, "crafted", "errors-oracle.txt"));
    }

    [Theory]
    [MemberData(nameof(InvalidCases))]
    public void InvalidCaseGivesUpstreamErrors(string name)
    {
        var source = File.ReadAllBytes(Path.Combine(CorpusDirectory, "Invalid", name + ".intert"));
        var I = InterTree.New(m);
        TextualInter.Read(I, FileAt("inter/Tests/Invalid/" + name + ".intert"), source);
        Compare(Path.Combine(CorpusDirectory, "Invalid", "_Results_Ideal", name + ".txt"));
    }

    public static TheoryData<string> Kits()
    {
        var data = new TheoryData<string>();
        foreach (var file in Directory.GetFiles(Path.Combine(DataDirectory, "kits"), "*.interb").Order(StringComparer.Ordinal))
            data.Add(Path.GetFileNameWithoutExtension(file));
        return data;
    }

    [Theory]
    [MemberData(nameof(Kits))]
    public void CompiledKitIsReadAndWrittenAsTheOracleDoes(string kit)
    {
        var I = InterTree.New(m);
        BinaryInter.Read(I, FileAt(Path.Combine(DataDirectory, "kits", kit + ".interb")));
        var text = Streams.NewInMemory();
        TextualInter.Write(text, I, null);
        var textBytes = Streams.AsUtf8String(text);
        var B = Path.Combine(scratchDirectory, kit + ".interb");
        BinaryInter.Write(FileAt(B), I);
        var binaryBytes = File.ReadAllBytes(B);
        Assert.Equal("", Encoding.UTF8.GetString(Streams.AsUtf8String(o)));

        var expected = File.ReadAllLines(Path.Combine(DataDirectory, "kits-oracle.tsv"))
            .Select(line => line.Split('\t')).Single(fields => fields[0] == kit);
        var full = Path.Combine(DataDirectory, "kits", kit + ".intert");
        if (File.Exists(full)) Assert.Equal(File.ReadAllText(full), Encoding.UTF8.GetString(textBytes));
        Assert.Equal(int.Parse(expected[1]), textBytes.Count(b => b == '\n'));
        Assert.Equal(expected[2], Convert.ToHexStringLower(SHA256.HashData(textBytes)));
        Assert.Equal(int.Parse(expected[3]), binaryBytes.Length);
        Assert.Equal(expected[4], Convert.ToHexStringLower(SHA256.HashData(binaryBytes)));
    }

    private void HexDump(string path)
    {
        var bytes = File.ReadAllBytes(path);
        var n = 0;
        foreach (var b in bytes)
        {
            f.WriteTo(o, "%02x", (int)b);
            if (++n % 32 == 0) f.WriteTo(o, "\n");
        }
        if (n % 32 != 0) f.WriteTo(o, "\n");
        f.WriteTo(o, "(%d bytes)\n", n);
    }

    private void Compare(string oraclePath)
    {
        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(oraclePath));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(o));
        var expectedLines = expected.Split('\n');
        var actualLines = actual.Split('\n');
        for (var i = 0; i < Math.Min(expectedLines.Length, actualLines.Length); i++)
            Assert.True(expectedLines[i] == actualLines[i], $"line {i + 1}:\nexpected <{expectedLines[i]}>\nactual   <{actualLines[i]}>");
        Assert.Equal(expected, actual);
    }

    private static string FindRepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "Quiddity.slnx")))
                return dir.FullName;
        throw new DirectoryNotFoundException("could not find the repository root (Quiddity.slnx)");
    }
}
