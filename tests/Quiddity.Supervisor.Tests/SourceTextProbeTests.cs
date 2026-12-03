using System.Text;
using Quiddity.Foundation;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Supervisor.Tests;

/// <summary>
/// The supervisor module's Chapter 6 (source text, headings, inclusions, control
/// structures, the options file and the grammar of virtual machines), checked against
/// <c>Data/sourcetext/sourcetext-probe.c</c>: each case in <c>Data/sourcetext/cases.txt</c>
/// runs inbuild in-process with the case's arguments, as the probe runs upstream's
/// inbuild, and then dumps the syntax trees, heading trees, headings and extensions as
/// the probe does at exit. Standard output (with the dump) and standard error (with the
/// exit code) are compared with what the probe wrote, in <c>Data/sourcetext/expected</c>
/// (compressed with gzip).
/// </summary>
[Collection("Working directory")]
public sealed class SourceTextProbeTests
{
    private static readonly string Data = Path.Combine(InbuildRunner.DataDirectory, "sourcetext");

    private static readonly string Inform7Tests = Path.Combine(InbuildRunner.GoldenMaster, "inform7");

    public static TheoryData<string> Cases()
    {
        var data = new TheoryData<string>();
        foreach (var line in CaseLines()) data.Add(line[0]);
        return data;
    }

    private static IEnumerable<string[]> CaseLines() =>
        InbuildRunner.ReadText(Path.Combine(Data, "cases.txt")).Split('\n')
            .Where(l => l.Length > 0 && l[0] != '#')
            .Select(l => l.Split('\t'));

    [Theory]
    [MemberData(nameof(Cases))]
    public void MatchesProbe(string name)
    {
        var parts = CaseLines().First(l => l[0] == name);
        var full = name.EndsWith('+');
        var leaf = full ? name[..^1] : name;

        var scratch = Path.Combine(Path.GetTempPath(), "quiddity-sourcetext-tests", Guid.NewGuid().ToString("N"));
        var work = Path.Combine(scratch, "work");
        CopyDirectory(Path.Combine(InbuildRunner.RepositoryRoot, "upstream", "Internal"),
            Path.Combine(work, "inform7", "Internal"));
        var tangled = Path.Combine(scratch, "inbuild", "Tangled");
        Directory.CreateDirectory(tangled);
        File.Copy(Path.Combine(InbuildRunner.RepositoryRoot, "upstream", "src", "inbuild", "Syntax.preform"),
            Path.Combine(tangled, "Syntax.preform"));
        switch (parts[1])
        {
            case "-":
                break;
            case "bundle":
                CopyDirectory(Path.Combine(Data, "bundles"), work);
                break;
            default:
                File.WriteAllBytes(Path.Combine(work, "story.txt"),
                    StripAnnotations(File.ReadAllBytes(Path.Combine(Inform7Tests, parts[1]))));
                break;
        }
        var args = parts.Skip(2).Select(a => a
            .Replace("@E", InbuildRunner.Slashed(Inform7Tests))
            .Replace("@Z", InbuildRunner.Slashed(Path.Combine(InbuildRunner.GoldenMaster, "inbuild", "Zoo")))
            .Replace("@O", InbuildRunner.Slashed(Path.Combine(Data, "options-nest")))).ToArray();

        var stdout = Streams.NewInMemory();
        var stderr = Streams.NewInMemory();
        var saved = Environment.CurrentDirectory;
        try
        {
            Environment.CurrentDirectory = work;
            var f = new FoundationModule(stdout, stderr, InbuildTool.InbuildTool.Identity) { PlatformName = "linux" };
            f.Shell.CommandQuoteCharacter = '\'';
            SupervisorModule? s = null;
            var code = InbuildTool.InbuildTool.Run(f, args,
                Pathnames.FromText(Str.NewFromWideString(InbuildRunner.Slashed(Path.Combine(scratch, "inbuild")))),
                m => s = m);
            Dump(s!, full);
            f.WriteTo(stderr, "exit %d\n", code);
        }
        finally
        {
            Environment.CurrentDirectory = saved;
            try { Directory.Delete(scratch, true); } catch (IOException) { }
        }

        var root = InbuildRunner.Slashed(InbuildRunner.RepositoryRoot);
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(stdout)).Replace(root, "@ROOT");
        var actualErr = Encoding.UTF8.GetString(Streams.AsUtf8String(stderr)).Replace(root, "@ROOT");
        // What was written is kept, to be compared with the expected files if the test fails.
        var actualDirectory = Path.Combine(Path.GetTempPath(), "quiddity-sourcetext-actual");
        Directory.CreateDirectory(actualDirectory);
        File.WriteAllText(Path.Combine(actualDirectory, leaf + ".txt"), actual);
        File.WriteAllText(Path.Combine(actualDirectory, leaf + "-err.txt"), actualErr);
        AssertSameLines(ReadExpected(leaf + ".txt.gz"), actual);
        AssertSameLines(ReadExpected(leaf + "-err.txt.gz"), actualErr);
    }

    private static string ReadExpected(string leaf)
    {
        using var file = File.OpenRead(Path.Combine(Data, "expected", leaf));
        using var gzip = new System.IO.Compression.GZipStream(file, System.IO.Compression.CompressionMode.Decompress);
        using var buffer = new MemoryStream();
        gzip.CopyTo(buffer);
        return Encoding.UTF8.GetString(buffer.ToArray());
    }

    /// <summary>The story of a test case: the text after its intest annotations, which end at the first blank line.</summary>
    private static byte[] StripAnnotations(byte[] text)
    {
        var lines = Encoding.Latin1.GetString(text).Split('\n');
        var body = false;
        var sb = new StringBuilder();
        for (var i = 0; i < lines.Length; i++)
        {
            if (i == lines.Length - 1 && lines[i].Length == 0) break;
            if (body) sb.Append(lines[i]).Append('\n');
            else if (lines[i].Length == 0) body = true;
        }
        return Encoding.Latin1.GetBytes(sb.ToString());
    }

    // ------------------------------------------------------------------------
    // The dump, as the probe makes it

    private static void Dump(SupervisorModule s, bool fullTrees)
    {
        var f = s.Foundation;
        var OUT = f.StdOut;
        f.DebugLog = OUT; // since summarising a tree writes "..." to the debugging log
        Streams.EnableDebugging(OUT);
        f.WriteTo(OUT, "=== dump\n");
        foreach (var proj in f.Memory.LoopOver<InformProject>())
        {
            f.WriteTo(OUT, "--- project %X\n", proj.AsCopy.Edition.Work);
            f.WriteTo(OUT, "source text read: %d, %d errors\n", proj.AsCopy.SourceTextRead ? 1 : 0,
                proj.AsCopy.ErrorsReadingSourceText.Count);
            foreach (var E in proj.ExtensionsIncluded)
                f.WriteTo(OUT, "included: %X\n", E.AsCopy.Edition.Work);
            DumpTree(s, proj.SyntaxTree, fullTrees);
        }
        foreach (var E in f.Memory.LoopOver<InformExtension>())
        {
            f.WriteTo(OUT, "--- extension %X\n", E.AsCopy.Edition.Work);
            f.WriteTo(OUT, "source text read: %d, read into file: %d, built in: %d, project: %d\n",
                E.AsCopy.SourceTextRead ? 1 : 0, E.ReadIntoFile is not null ? 1 : 0,
                E.LoadedFromBuiltInArea ? 1 : 0, E.ReadIntoProject is not null ? 1 : 0);
            if (E.InclusionSentence is not null)
                f.WriteTo(OUT, "included at: '%W'\n", Node.GetText(E.InclusionSentence));
            Copies.ListAttachedErrors(OUT, E.AsCopy);
            if (E.SyntaxTree is not null && E.ReadIntoProject is null && E.SyntaxTree.RootNode.Down is not null)
                DumpTree(s, E.SyntaxTree, fullTrees);
        }
        foreach (var h in f.Memory.LoopOver<Heading>())
        {
            f.WriteTo(OUT, "H%d: level %d ind %d text '%W' release %d omit %d index %d with %d dialogue %d",
                h.AllocationId, h.Level, h.Indentation, h.HeadingText, h.ForRelease,
                h.OmitMaterial ? 1 : 0, h.IndexDefinitionsMadeUnderThis ? 1 : 0, h.UseWithOrWithout,
                h.HoldsDialogue ? 1 : 0);
            if (h.ForUseWith is not null) f.WriteTo(OUT, " for use with %X", h.ForUseWith);
            if (Wordings.Nonempty(h.InPlaceOfText))
                f.WriteTo(OUT, " in place of '%W'", h.InPlaceOfText);
            if (Wordings.Nonempty(h.ExternalFile))
                f.WriteTo(OUT, " see '%W' loaded %d read %d", h.ExternalFile,
                    h.ExternalFileLoaded ? 1 : 0, h.ExternalFileRead is not null ? 1 : 0);
            if (h.StartLocation.FileOfOrigin is not null)
                f.WriteTo(OUT, " at line %d of %f", h.StartLocation.LineNumber,
                    TextFromFiles.GetFilename(h.StartLocation.FileOfOrigin));
            f.WriteTo(OUT, "\n");
        }
    }

    private static void DumpTree(SupervisorModule s, ParseNodeTree? T, bool fullTrees)
    {
        var f = s.Foundation;
        var OUT = f.StdOut;
        if (T is null)
        {
            f.WriteTo(OUT, "(no tree)\n");
            return;
        }
        if (fullTrees) Node.LogTree(s.Syntax, OUT, T.RootNode);
        else Node.SummariseTree(s.Syntax, OUT, T.RootNode);
        if (T.Headings is HeadingTree HT)
        {
            f.WriteTo(OUT, "heading tree: assembled %d, damaged %d, %d subordinates\n",
                HT.AssembledAtLeastOnce ? 1 : 0, HT.Damaged ? 1 : 0, HT.Subordinates.Count);
            DumpHeadingTree(f, HT.HeadingRoot.ChildHeading, 1);
        }
    }

    private static void DumpHeadingTree(FoundationModule f, Heading? h, int depth)
    {
        for (; h is not null; h = h.NextHeading)
        {
            for (var i = 0; i < depth; i++) f.WriteTo(f.StdOut, "    ");
            f.WriteTo(f.StdOut, "H%d level %d ind %d '%W'\n", h.AllocationId, h.Level, h.Indentation, h.HeadingText);
            DumpHeadingTree(f, h.ChildHeading, depth + 1);
        }
    }

    // ------------------------------------------------------------------------

    private static void AssertSameLines(string expected, string actual)
    {
        var e = expected.Split('\n');
        var a = actual.Split('\n');
        for (var i = 0; i < Math.Min(e.Length, a.Length); i++)
            Assert.True(e[i] == a[i], $"line {i + 1}:\nexpected: {e[i]}\nactual:   {a[i]}");
        Assert.Equal(e.Length, a.Length);
    }

    private static void CopyDirectory(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var file in Directory.GetFiles(from)) File.Copy(file, Path.Combine(to, Path.GetFileName(file)));
        foreach (var dir in Directory.GetDirectories(from)) CopyDirectory(dir, Path.Combine(to, Path.GetFileName(dir)));
    }
}
