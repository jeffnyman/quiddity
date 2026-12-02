using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Foundation.Tests;

/// <summary>
/// The SPDX licence data and ePub construction, compared with the same calls made to
/// upstream's foundation in the oracle build (<c>Data/epub-licences-probe.c</c>).
/// </summary>
public sealed class EpubAndLicenceTests
{
    private static readonly string DataDirectory =
        Path.Combine(GoldenMaster.RepositoryRoot, "tests", "Quiddity.Foundation.Tests", "Data");

    private static FoundationModule NewFoundation() => new(Streams.NewInMemory(), Streams.NewInMemory());

    [Fact]
    public void LicencesMatchTheOracle()
    {
        var f = NewFoundation();
        var rows = File.ReadAllLines(Path.Combine(DataDirectory, "licences-oracle.tsv"), Encoding.UTF8)
            .Select(line => line.Split('\t'))
            .ToArray();
        Assert.Equal(648, rows.Count(r => r[0] == "L"));
        foreach (var r in rows.Where(r => r[0] == "L"))
        {
            var l = f.LicenceData.FromSpdxId(Str.NewFromWideString(r[1]));
            Assert.NotNull(l);
            Assert.Equal(r[1], l.SpdxId.ToString());
            Assert.Equal(r[2], l.Name.ToString());
            Assert.Equal(r[3] == "1", l.Deprecated);
        }
        foreach (var r in rows.Where(r => r[0] == "F"))
        {
            var l = f.LicenceData.FromSpdxId(Str.NewFromWideString(r[1]));
            Assert.Equal(r[2], l is null ? "-" : l.SpdxId.ToString());
        }
    }

    [Fact]
    public void EbooksMatchTheOracle()
    {
        var root = Directory.CreateTempSubdirectory("quiddity-epub-");
        try
        {
            var f = NewFoundation();
            f.Time.Fix();
            var commands = new StringBuilder();
            f.Shell.Executor = command =>
            {
                commands.Append(command).Append('\n');
                return 0;
            };
            var rootPath = Pathnames.FromText(Str.NewFromWideString(root.FullName))!;
            BuildBooks(f, rootPath);

            var expectedRoot = Path.Combine(DataDirectory, "epub-oracle");
            var expectedFiles = Directory.GetFiles(expectedRoot, "*", SearchOption.AllDirectories)
                .Select(p => Path.GetRelativePath(expectedRoot, p).Replace('\\', '/'))
                .Where(p => p != "commands.txt")
                .Order(StringComparer.Ordinal)
                .ToArray();
            var actualFiles = Directory.GetFiles(root.FullName, "*", SearchOption.AllDirectories)
                .Select(p => Path.GetRelativePath(root.FullName, p).Replace('\\', '/'))
                .Order(StringComparer.Ordinal)
                .ToArray();
            Assert.Equal(expectedFiles, actualFiles);
            foreach (var file in expectedFiles)
                Assert.True(
                    File.ReadAllBytes(Path.Combine(expectedRoot, file)).AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(root.FullName, file))),
                    $"{file} differs");

            // The oracle ran in the directory holding the books, with debugger mode
            // printing the commands instead of running them.
            var prefix = Streams.NewInMemory();
            f.WriteTo(prefix, "%p/", rootPath);
            var quote = char.ConvertFromUtf32((int)Shell.QuoteCharacter);
            var expectedCommands = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(expectedRoot, "commands.txt")))
                .Replace("debugger mode suppressing shell command: ", "")
                .Replace("'", quote);
            Assert.Equal(expectedCommands, commands.ToString().Replace(prefix.ToString(), ""));
        }
        finally
        {
            root.Delete(true);
        }
    }

    private static Filename F(string s) => Filenames.FromText(Str.NewFromWideString(s))!;

    private static TextStream T(string s) => Str.NewFromWideString(s);

    private static void BuildBooks(FoundationModule f, Pathname root)
    {
        var epub = f.Epub;

        // A book with a cover, CSS, volumes, chapters, marks and images.
        var b = epub.New(T("A Test Book"), "pre-");
        Epub.AttachMetadata(b, "creator", T("Anon & Co."));
        Epub.AttachMetadata(b, "title", T("The Test Book"));
        Epub.UseCssThroughout(b, F("styles/main.css"));
        var oebps = epub.BeginConstruction(b, Pathnames.Down(root, T("book1")), F("images/cover.png"))!;
        Epub.NoteImage(b, F("images/cover.png"));
        Epub.NoteImage(b, F("art.JPG"));
        Epub.NoteImage(b, F("diagram.svg"));
        Epub.NoteImage(b, F("anim.gif"));
        epub.NotePage(b, Filenames.In(oebps, T("front-matter.html")), T("Front Matter"), T("text"));
        var p1 = epub.NotePage(b, Filenames.In(oebps, T("vol 1.html")), T("Volume One"), T(""));
        var v1 = Epub.StartsVolume(b, p1, T("Volume One"));
        Epub.UseCss(v1, F("css/vol1.css"));
        var p2 = epub.NotePage(b, Filenames.In(oebps, T("ch1.html")), T("Chapter 1"), T(""));
        var c1 = Epub.StartsChapter(b, p2, T("Chapter 1: Beginnings"), T("ch1.html#start"));
        Epub.SetMarkInChapter(c1, T("First mark"), T("ch1.html#m1"));
        Epub.SetMarkInChapter(c1, T("Second mark"), T("ch1.html#m2"));
        epub.NotePage(b, Filenames.In(oebps, T("ch1-s1.html")), T("Section 1.1"), T(""));
        var p3 = epub.NotePage(b, Filenames.In(oebps, T("ch2.html")), T("Chapter 2"), T(""));
        Epub.StartsChapter(b, p3, T("Chapter 2"), T("ch2.html"));
        var p4 = epub.NotePage(b, Filenames.In(oebps, T("vol2.html")), T("Volume Two"), T(""));
        Epub.StartsVolume(b, p4, T("Volume Two"));
        var p5 = epub.NotePage(b, Filenames.In(oebps, T("ch3.html")), T("Chapter 3"), T(""));
        Epub.StartsChapter(b, p5, T("Chapter 3"), T("ch3.html"));
        epub.NotePage(b, Filenames.In(oebps, T("index.html")), T("Index"), T("index"));
        epub.NotePage(b, Filenames.In(oebps, T("afterword.html")), T("Afterword"), T(""));
        epub.EndConstruction(b);

        // A flat book with no prefix.
        var b2 = epub.New(T("Flat édition"), "");
        Epub.AttachMetadata(b2, "date", T("1999-12-31"));
        Epub.AttachMetadata(b2, "identifier", T("flat-id"));
        Epub.AttachMetadata(b2, "language", T("fr"));
        var o2 = epub.BeginConstruction(b2, Pathnames.Down(root, T("book2")), null)!;
        epub.NotePage(b2, Filenames.In(o2, T("one.html")), T("One"), T(""));
        epub.NotePage(b2, Filenames.In(o2, T("index.html")), T("Index"), T(""));
        epub.NotePage(b2, Filenames.In(o2, T("cover.xhtml")), T("Cover"), T("cover"));
        epub.NotePage(b2, Filenames.In(o2, T("two words.html")), T("Two"), T(""));
        epub.EndConstruction(b2);
    }
}
