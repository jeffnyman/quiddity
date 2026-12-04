using System.Security.Cryptography;
using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// Runs the whole chain of tools, from source text to Blorb, as <c>quiddity-inbuild -build</c>
/// does without <c>-tools</c>: each of <c>inform7</c>, <c>inform6</c> and <c>inblorb</c> run
/// in-process. The cases are the projects in <c>Data/chain</c> (a <c>story.ni</c>, and the
/// options for inbuild, one a line), and each is compared with what upstream's
/// <c>inbuild</c> made of it, recorded by <c>tools/chain/capture-chain.sh</c> in
/// <c>Data/chain-references</c>: what it prints, its exit code, and a hash of every file
/// in the project and its materials folder except the index and the debugging log. As for
/// the reference, runs are made from the staging root, with <c>-internal inform7/Internal</c>
/// and the project at <c>chain/CASE/Story.inform</c>, since paths reach the generated
/// code; the root's own path, which reaches the commands printed, is written as
/// <c>&lt;root&gt;</c> in the transcript and in every file but a story file, Blorb or
/// picture. The clock reads 2025-01-01 00:00:00 UTC throughout. Where Quiddity
/// deliberately differs from upstream (the Z-machine's Inform 6 switch, and the copy of the
/// Blorb file into the release folder), the reference was recorded through wrappers which
/// make upstream's tools do the same: see <c>tools/chain</c>.
/// </summary>
public sealed class ChainCases
{
    private static readonly string Cases = Path.Combine(AppContext.BaseDirectory, "Data", "chain");

    private static readonly string References = Path.Combine(AppContext.BaseDirectory, "Data", "chain-references");

    private const long FixedTime = 1735689600;

    private static readonly string[] BinaryExtensions = [".ulx", ".z5", ".z8", ".gblorb", ".zblorb", ".jpg", ".png"];

    public static TheoryData<string> AllCases()
    {
        var data = new TheoryData<string>();
        foreach (var dir in Directory.GetDirectories(Cases).Order(StringComparer.Ordinal)) data.Add(Path.GetFileName(dir));
        return data;
    }

    [Theory]
    [MemberData(nameof(AllCases))]
    public void MatchesReference(string name)
    {
        var expected = Staging.ReadText(Path.Combine(References, name + ".txt"));
        Assert.Equal(expected, Run(name));
    }

    private static string Run(string name)
    {
        var root = Staging.Slashed(Staging.Root);
        var work = Path.Combine(Staging.Root, "chain", name);
        if (Directory.Exists(work)) Directory.Delete(work, true);
        var project = Path.Combine(work, "Story.inform");
        Directory.CreateDirectory(Path.Combine(project, "Source"));
        File.Copy(Path.Combine(Cases, name, "story.ni"), Path.Combine(project, "Source", "story.ni"));
        File.WriteAllText(Path.Combine(project, "uuid.txt"), Staging.Uuid + "\n");

        var args = new List<string> { "-internal", "inform7/Internal" };
        args.AddRange(File.ReadAllLines(Path.Combine(Cases, name, "options")).Where(l => l.Length > 0));
        args.AddRange(["-build", "-project", "chain/" + name + "/Story.inform"]);

        var output = Streams.NewInMemory();
        var f = new FoundationModule(output, output, InbuildTool.InbuildTool.Identity) { PlatformName = "linux" };
        f.Shell.CommandQuoteCharacter = '\'';
        var present = DateTimeOffset.FromUnixTimeSeconds(FixedTime).UtcDateTime;
        int code;
        lock (Staging.WorkingDirectoryLock)
        {
            var saved = Environment.CurrentDirectory;
            try
            {
                Environment.CurrentDirectory = Staging.Root;
                code = InbuildTool.InbuildTool.Run(f, args, Pathnames.FromText(Str.NewFromWideString(root + "/inbuild")),
                    configureTools: tools =>
                    {
                        tools.PrepareFoundation = g => g.Time.Begin(DateTime.SpecifyKind(present, DateTimeKind.Unspecified));
                        tools.PrepareInform6 = i6 =>
                        {
                            i6.Time = () => FixedTime;
                            i6.LocalOffset = _ => 0;
                        };
                    });
            }
            finally
            {
                Environment.CurrentDirectory = saved;
            }
        }

        var transcript = new StringBuilder();
        transcript.Append(Normalize(Staging.Utf8(output), root));
        transcript.Append("--- exit ").Append(code).Append('\n');
        transcript.Append("--- files\n");
        var files = new List<string>();
        foreach (var top in new[] { "Story.inform", "Story.materials" })
        {
            var dir = Path.Combine(work, top);
            if (!Directory.Exists(dir)) continue;
            foreach (var file in Directory.GetFiles(dir, "*", SearchOption.AllDirectories))
                files.Add(Staging.Slashed(Path.GetRelativePath(work, file)));
        }
        foreach (var file in files.Order(StringComparer.Ordinal))
        {
            if (file.StartsWith("Story.inform/Index/", StringComparison.Ordinal) ||
                file == "Story.inform/Build/Debug log.txt") continue;
            var bytes = File.ReadAllBytes(Path.Combine(work, file));
            if (!BinaryExtensions.Contains(Path.GetExtension(file))) bytes = Normalize(bytes, root);
            transcript.Append(file).Append('\t').Append(Convert.ToHexStringLower(SHA256.HashData(bytes))).Append('\n');
        }
        return transcript.ToString();
    }

    private static string Normalize(string text, string root) => text.Replace(root, "<root>", StringComparison.Ordinal);

    private static byte[] Normalize(byte[] bytes, string root)
    {
        var from = Encoding.UTF8.GetBytes(root);
        var to = "<root>"u8;
        var result = new List<byte>(bytes.Length);
        var span = bytes.AsSpan();
        while (true)
        {
            var at = span.IndexOf(from);
            if (at < 0) break;
            result.AddRange(span[..at]);
            result.AddRange(to);
            span = span[(at + from.Length)..];
        }
        result.AddRange(span);
        return [.. result];
    }
}
