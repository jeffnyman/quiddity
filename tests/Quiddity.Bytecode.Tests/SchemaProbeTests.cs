using System.Text;
using Quiddity.Arch;
using Quiddity.Building;
using Quiddity.Foundation;

namespace Quiddity.Bytecode.Tests;

/// <summary>
/// Replays the schema corpus (<c>Data/schemas-corpus.txt</c>: the schema texts parsed by
/// real runs of inter building every kit and of inform7 compiling fifteen test stories,
/// harvested by <c>Data/schemas-harvest.c</c>, followed by crafted texts) as
/// <c>Data/schemas-probe.c</c> does against the oracle, and compares the transcript
/// with the oracle's (<c>Data/schemas-oracle.txt</c>) byte for byte.
/// </summary>
public sealed class SchemaProbeTests
{
    private static readonly string DataDirectory =
        Path.Combine(FindRepositoryRoot(), "tests", "Quiddity.Bytecode.Tests", "Data");

    private readonly TextStream output;
    private readonly FoundationModule f;
    private readonly ArchModule arch;
    private readonly BytecodeModule m;
    private readonly BuildingModule b;
    private readonly ParsingSchemas schemas;

    public SchemaProbeTests()
    {
        output = Streams.NewInMemory();
        f = new FoundationModule(output, output, new ToolIdentity("inter", "inter", "", "", ""));
        arch = new ArchModule(f);
        m = new BytecodeModule(f);
        b = new BuildingModule(m);
        schemas = b.Schemas;
    }

    private sealed record CorpusRecord(char Kind, int Line, uint[] File, uint[] Text);

    private static List<CorpusRecord> ReadCorpus(string path)
    {
        var data = File.ReadAllBytes(path);
        var records = new List<CorpusRecord>();
        var i = 0;
        while (i < data.Length)
        {
            var nl = Array.IndexOf(data, (byte)'\n', i);
            var header = Encoding.ASCII.GetString(data, i, nl - i).Split(' ');
            int line = int.Parse(header[2]), fl = int.Parse(header[3]), tl = int.Parse(header[4]);
            i = nl + 1;
            var file = Decode(data, i, fl);
            i += fl;
            var text = Decode(data, i, tl);
            i += tl + 1;
            records.Add(new CorpusRecord(header[1][0], line, file, text));
        }
        return records;
    }

    private static uint[] Decode(byte[] data, int start, int length)
    {
        var codes = new List<uint>();
        foreach (var r in Encoding.UTF8.GetString(data, start, length).EnumerateRunes()) codes.Add((uint)r.Value);
        return [.. codes];
    }

    private static TextStream ToText(uint[] codes)
    {
        var T = Str.New();
        foreach (var c in codes) Streams.PutC(c, T);
        return T;
    }

    private static ulong Fnv(TextStream T)
    {
        var h = 14695981039346656037UL;
        foreach (var b in Streams.AsUtf8String(T))
        {
            h ^= b;
            h *= 1099511628211UL;
        }
        return h;
    }

    private void ReportSchema(TextStream cap, string label, InterSchema? sch)
    {
        if (sch is null)
        {
            f.WriteTo(cap, "%s: none\n", label);
            return;
        }
        f.WriteTo(cap, "%s: mid_case=%d dereference_mode=%d\n", label, sch.MidCase ? 1 : 0, sch.DereferenceMode ? 1 : 0);
        InterSchemas.Log(f, f.DebugLog, sch);
        if (sch.ParsingErrors is not null)
        {
            foreach (var err in sch.ParsingErrors)
            {
                f.WriteTo(cap, "error: %S", err.Message);
                if (Provenance.IsSomewhere(err.Provenance))
                    f.WriteTo(cap, " (line %d)", Provenance.GetLine(err.Provenance));
                f.WriteTo(cap, "\n");
            }
        }
    }

    private string Replay(List<CorpusRecord> corpus)
    {
        var transcript = new StringBuilder();
        int N = 0, withErrors = 0;
        foreach (var record in corpus)
        {
            var prov = Provenance.Nowhere();
            if (record.File.Length > 0) prov = Provenance.AtFileAndLine(ToText(record.File), record.Line);

            var cap = Str.New();
            Streams.EnableDebugging(cap);
            var saveDL = f.DebugLog;
            f.DebugLog = cap;
            var workings = N % 211 == 5;
            if (workings) f.DebuggingLog.SetAspect(schemas.SchemaCompilationDetailsDA, true);
            var errors = false;
            if (record.Kind == 'T')
            {
                var sch = schemas.FromText(ToText(record.Text), prov);
                ReportSchema(cap, "schema", sch);
                if (sch.ParsingErrors is not null) errors = true;
            }
            else if (record.Kind == 'S')
            {
                var sch = schemas.BackEnd(ToText(record.Text), true, 0, null, Provenance.Nowhere());
                ReportSchema(cap, "schema", sch);
                if (sch.ParsingErrors is not null) errors = true;
            }
            else
            {
                var W = new uint[record.Text.Length + 1];
                record.Text.CopyTo(W, 0);
                schemas.FromInlinePhraseDefinition(new WideText(W, 0), out var head, out var tail, prov);
                ReportSchema(cap, "head", head);
                ReportSchema(cap, "tail", tail);
                if (head?.ParsingErrors is not null) errors = true;
                if (tail?.ParsingErrors is not null) errors = true;
            }
            if (workings) f.DebuggingLog.SetAspect(schemas.SchemaCompilationDetailsDA, false);
            f.DebugLog = saveDL;

            transcript.Append($"{N} {record.Kind} {Fnv(cap):x16}\n");
            if (errors) withErrors++;
            if (N < 40 || N % 97 == 0 || errors || workings)
            {
                transcript.Append(Encoding.UTF8.GetString(Streams.AsUtf8String(cap)));
                transcript.Append("----\n");
            }
            N++;
        }
        transcript.Append($"{N} records, {withErrors} with errors\n");
        return transcript.ToString();
    }

    [Fact]
    public void CorpusMatchesOracle()
    {
        var corpus = ReadCorpus(Path.Combine(DataDirectory, "schemas-corpus.txt"));
        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(DataDirectory, "schemas-oracle.txt")));
        var actual = Replay(corpus);
        AssertSameLines(expected, actual);
    }

    private static void AssertSameLines(string expected, string actual)
    {
        if (expected != actual)
        {
            var e = expected.Split('\n');
            var a = actual.Split('\n');
            for (var i = 0; i < Math.Min(e.Length, a.Length); i++)
                Assert.True(e[i] == a[i], $"line {i + 1}: expected <{e[i]}> but got <{a[i]}>");
        }
        Assert.Equal(expected, actual);
    }

    private static bool HalfOpen(InterSchemaNode? isn)
    {
        for (; isn is not null; isn = isn.NextNode)
        {
            if (isn.Unclosed || isn.Unopened) return true;
            if (HalfOpen(isn.ChildNode)) return true;
        }
        return false;
    }

    /// <summary>
    /// Compiles a selection of the corpus into functions of one tree, as the probe's
    /// emission mode does: every 20th record harvested from the kits, and every crafted
    /// record of kind T which parses without errors, is not mid-case and has no half-open
    /// block; and compares the errors and the tree, written as textual Inter.
    /// </summary>
    [Fact]
    public void EmissionMatchesOracle()
    {
        var corpus = ReadCorpus(Path.Combine(DataDirectory, "schemas-corpus.txt"));
        var I = InterTree.New(m);
        LargeScale.BeginNewTree(I);
        LargeScale.MakeArchitecturalDefinitions(I, arch.Architectures.FromCodename(Str.Literal("32d")));
        LargeScale.EnsureConnectorsPackage(I);
        var P = LargeScale.GenericSubmodule(I, LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("functions")));
        var crafted = Str.Literal("crafted.i6t");
        var N = 0;
        foreach (var record in corpus)
        {
            var file = ToText(record.File);
            var isCrafted = Str.Eq(file, crafted);
            if (record.Kind == 'T' && ((!isCrafted && N % 20 == 0) || isCrafted))
            {
                var prov = Provenance.Nowhere();
                if (record.File.Length > 0) prov = Provenance.AtFileAndLine(file, record.Line);
                var cap = Str.New();
                Streams.EnableDebugging(cap);
                var saveDL = f.DebugLog;
                f.DebugLog = cap;
                var sch = schemas.FromText(ToText(record.Text), prov);
                if (sch.ParsingErrors is null && !sch.MidCase && !HalfOpen(sch.NodeTree))
                {
                    f.WriteTo(f.StdOut, "emitting %d\n", N);
                    var name = Str.New();
                    f.WriteTo(name, "fn%d", N);
                    var fn = Packaging.Function(I, InterNames.ExplicitlyNamed(name, P), null);
                    Produce.FunctionBody(I, out var save, fn);
                    var finder = IdentifierFinders.CommonNamesOnly();
                    var VH = Holsters.New(Holsters.InterVoidVhmode);
                    EmitInterSchemas.Emit(I, VH, sch, finder, null, null, null);
                    Produce.EndFunctionBody(I);
                    Packaging.Exit(I, save);
                    if (sch.ParsingErrors is not null)
                        foreach (var err in sch.ParsingErrors)
                            f.WriteTo(f.StdOut, "error: %S\n", err.Message);
                }
                f.DebugLog = saveDL;
            }
            N++;
        }
        TextualInter.Write(f.StdOut, I, null);

        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(DataDirectory, "schemas-emit-oracle.txt")));
        AssertSameLines(expected, Encoding.UTF8.GetString(Streams.AsUtf8String(output)));
    }

    /// <summary>
    /// Three texts make upstream dereference a null pointer, and the reference build
    /// crash; the port fails at the same point with a null reference.
    /// </summary>
    [Theory]
    [InlineData("read x;", false)]
    [InlineData("*!1", true)]
    [InlineData("-*1", true)]
    public void TextsWhichCrashUpstreamFailAlike(string text, bool abbreviated)
    {
        Assert.Throws<NullReferenceException>(() =>
            schemas.BackEnd(Str.Literal(text), abbreviated, 0, null, Provenance.Nowhere()));
    }

    private static string FindRepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "Quiddity.slnx")))
                return dir.FullName;
        throw new DirectoryNotFoundException("could not find the repository root (Quiddity.slnx)");
    }
}
