using System.Security.Cryptography;

namespace Quiddity.Pipeline.Tests;

/// <summary>
/// Builds the standard kits from their sources with <c>-build-kit</c>, as upstream's
/// build does, and compares each binary with the reference build's (whose sizes and
/// SHA-256 hashes are recorded in <c>Data/kits/reference-kits.tsv</c>). Compiled kits
/// record the paths of their source files exactly as given, so each build runs from a
/// directory where the kit is at <c>inform7/Internal/Extensions/...</c>, named by a
/// relative path, as upstream's makefile names it.
/// </summary>
[Collection("Working directory")]
public sealed class KitBuilds
{
    private static readonly string Extensions = Path.Combine(InterRunner.RepositoryRoot, "upstream", "Internal", "Extensions", "Graham Nelson");

    private static readonly Dictionary<string, (long Size, string Sha256)> Reference = LoadReference();

    private static Dictionary<string, (long, string)> LoadReference()
    {
        var result = new Dictionary<string, (long, string)>();
        foreach (var line in File.ReadAllLines(Path.Combine(InterRunner.DataDirectory, "kits", "reference-kits.tsv")))
        {
            var cols = line.Split('\t');
            result[cols[0]] = (long.Parse(cols[1], System.Globalization.CultureInfo.InvariantCulture), cols[2]);
        }
        return result;
    }

    /// <summary>The extension holding each kit.</summary>
    private static string ExtensionOf(string kit) => kit switch
    {
        "Architecture16Kit" or "Architecture32Kit" or "BasicInformKit" => "Basic Inform",
        "EnglishLanguageKit" => "English Language",
        _ => "Standard Rules",
    };

    /// <summary>All 24 kit builds: seven kits, each for its architectures, in normal and debugging forms.</summary>
    public static TheoryData<string, string> Kits()
    {
        var data = new TheoryData<string, string>();
        foreach (var name in Reference.Keys.Order(StringComparer.Ordinal))
        {
            var cut = name.LastIndexOf("-arch-", StringComparison.Ordinal);
            data.Add(name[..cut], name[(cut + 6)..]);
        }
        return data;
    }

    [Theory]
    [MemberData(nameof(Kits))]
    public void MatchesReference(string kit, string arch)
    {
        var scratch = InterRunner.ScratchDirectory();
        var internalDir = Path.Combine(scratch, "inform7", "Internal");
        CopyDirectory(Path.Combine(InterRunner.RepositoryRoot, "upstream", "Internal", "Inweb"), Path.Combine(internalDir, "Inweb"));
        var relative = "inform7/Internal/Extensions/Graham Nelson/" + ExtensionOf(kit) + ".i7xd/Materials/Inter/" + kit;
        var kitDir = Path.Combine(scratch, relative);
        CopyDirectory(Path.Combine(Extensions, ExtensionOf(kit) + ".i7xd", "Materials", "Inter", kit), kitDir);

        var saved = Environment.CurrentDirectory;
        int exit;
        string output;
        try
        {
            Environment.CurrentDirectory = scratch;
            (exit, output) = InterRunner.Run("-architecture", arch, "-build-kit", relative);
        }
        finally
        {
            Environment.CurrentDirectory = saved;
        }
        Assert.Equal("", output);
        Assert.Equal(0, exit);
        var built = File.ReadAllBytes(Path.Combine(kitDir, "arch-" + arch + ".interb"));
        var (size, sha) = Reference[kit + "-arch-" + arch];
        Assert.Equal(size, built.LongLength);
        Assert.Equal(sha, Convert.ToHexStringLower(SHA256.HashData(built)));
    }

    /// <summary>
    /// Upstream's <c>[Kit]</c> recipe: building the kit with architecture 16 must fail
    /// with the blessed errors. Like upstream's recipe, this runs from a directory where
    /// the case is at <c>inter/Tests/Kits</c> and the tool's resources at
    /// <c>inform7/Internal</c>, the <c>inter</c> tool's default.
    /// </summary>
    [Theory]
    [InlineData("BadKit")]
    public void Kit(string name)
    {
        var scratch = InterRunner.ScratchDirectory();
        CopyDirectory(Path.Combine(InterRunner.RepositoryRoot, "upstream", "Internal", "Inweb"),
            Path.Combine(scratch, "inform7", "Internal", "Inweb"));
        var corpus = Path.Combine(InterRunner.GoldenMaster, "inter", "Kits");
        CopyDirectory(Path.Combine(corpus, "_kits", name), Path.Combine(scratch, "inter", "Tests", "Kits", "_kits", name));

        var saved = Environment.CurrentDirectory;
        int exit;
        string output;
        try
        {
            Environment.CurrentDirectory = scratch;
            (exit, output) = InterRunner.Run("-architecture", "16", "-build-kit", "inter/Tests/Kits/_kits/" + name);
        }
        finally
        {
            Environment.CurrentDirectory = saved;
        }
        Assert.NotEqual(0, exit);
        Assert.Equal(InterRunner.ReadText(Path.Combine(corpus, "_Results_Ideal", name + ".txt")), output);
    }

    private static void CopyDirectory(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var file in Directory.GetFiles(from))
            if (!file.EndsWith(".interb", StringComparison.Ordinal))
                File.Copy(file, Path.Combine(to, Path.GetFileName(file)));
        foreach (var dir in Directory.GetDirectories(from))
            CopyDirectory(dir, Path.Combine(to, Path.GetFileName(dir)));
    }
}
