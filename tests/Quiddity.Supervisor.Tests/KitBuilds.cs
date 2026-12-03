using System.Security.Cryptography;

namespace Quiddity.Supervisor.Tests;

/// <summary>
/// Builds the 24 standard kits with <c>inbuild</c>, as upstream's build does (see
/// <c>upstream/stage.sh</c>): from a directory holding <c>inform7/Internal</c>,
/// <c>inbuild -tools bin -internal inform7/Internal -build -contents-of</c> each of the
/// three extensions' <c>Materials/Inter</c>, running <c>quiddity-inter</c> in-process
/// where the reference ran its <c>inter</c>. What <c>inbuild</c> prints, and every kit
/// file made, must match the reference build's (recorded by <c>Data/kits/record.sh</c>:
/// its outputs, and the sizes and SHA-256 hashes of the kits in <c>kits.tsv</c>).
/// </summary>
[Collection("Working directory")]
public sealed class KitBuilds
{
    private static readonly string Kits = Path.Combine(InbuildRunner.DataDirectory, "kits");

    [Fact]
    public void AllTwentyFourKitsMatchReference()
    {
        var root = Path.Combine(Path.GetTempPath(), "quiddity-kits-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(root, "bin"));
        GenreCases.CopyInternal(root);
        var saved = Environment.CurrentDirectory;
        try
        {
            Environment.CurrentDirectory = root;
            foreach (var ext in new[] { "Standard Rules", "Basic Inform", "English Language" })
            {
                var (exit, stdout, stderr) = GenreCases.Run(["-tools", "bin", "-internal", "inform7/Internal",
                    "-build", "-contents-of", "inform7/Internal/Extensions/Graham Nelson/" + ext + ".i7xd/Materials/Inter"]);
                var actual = "--- stdout\n" + stdout + "--- stderr\n" + stderr + $"exit {exit}\n";
                var expected = InbuildRunner.ReadText(Path.Combine(Kits, "build-" + ext.Replace(' ', '-') + ".txt"));
                Assert.Equal(expected, actual);
            }
        }
        finally
        {
            Environment.CurrentDirectory = saved;
        }

        var extensions = Path.Combine(root, "inform7", "Internal", "Extensions", "Graham Nelson");
        var built = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var file in Directory.GetFiles(extensions, "*.interb", SearchOption.AllDirectories))
        {
            var bytes = File.ReadAllBytes(file);
            var name = Path.GetFileName(Path.GetDirectoryName(file)) + "-" + Path.GetFileNameWithoutExtension(file);
            built[name] = bytes.Length + "\t" + Convert.ToHexStringLower(SHA256.HashData(bytes));
        }
        var expectedKits = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var line in File.ReadAllLines(Path.Combine(Kits, "kits.tsv")))
        {
            var cut = line.IndexOf('\t', StringComparison.Ordinal);
            expectedKits[line[..cut]] = line[(cut + 1)..];
        }
        Assert.Equal(24, expectedKits.Count);
        Assert.Equal(expectedKits, built);
        Directory.Delete(root, true);
    }
}
