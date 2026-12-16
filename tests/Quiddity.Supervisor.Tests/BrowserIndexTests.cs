using System.Text.Json.Nodes;
using Quiddity.InbuildTool;

namespace Quiddity.Supervisor.Tests;

/// <summary>
/// <c>inbuild -browser-index</c>, Quiddity's own (see <c>CHANGES-FROM-UPSTREAM.md</c>): a
/// copy of a project's Index which a web browser can show, its links to the Inform apps
/// changed into links to ordinary files.
/// </summary>
[Collection(nameof(BrowserIndexTests))]
public sealed class BrowserIndexTests
{
    private static readonly string Internal = Path.Combine(InbuildRunner.RepositoryRoot, "upstream", "Internal");

    private static readonly string Resources = Path.Combine(InbuildRunner.RepositoryRoot, "upstream", "resources");

    /// <summary>An Index page with each kind of link the apps answer, as the compiler writes them.</summary>
    private const string Page = """
        <html><head><title>Kinds</title>
        <script>function project() { return window.Project; }
        function pasteCode(code) { var p = project(); p.selectView('source'); p.pasteCode(code); }
        function swap(img) { img.src = 'inform:/doc_images/extraclose.png'; }</script>
        <style>.x { background: url('inform:/doc_images/ovoid.png'); }</style></head>
        <body>
        <img src=inform:/doc_images/paste.png> <img src="inform:/map_icons/blank_square.png">
        <a href="source:story.ni#line3">Hall</a>
        <a href="source:{THINGS}#line2">pebble</a>
        <a href=inform:/wi_3_2.html>manual</a>
        <a href='inform://Extensions/Documentation/Graham%20Nelson/Basic%20Inform.html'>BI</a>
        <a href="javascript:pasteCode('The cage is open.')">paste</a>
        <a href=Details/0_A.html>details</a>
        </body></html>
        """;

    [Fact]
    public void LinksToTheAppsBecomeLinksToFiles()
    {
        WithProject(project =>
        {
            Directory.CreateDirectory(Path.Combine(project.Index, "Details"));
            var details = "<html><head></head><body><a href=\"../Kinds.html\">back</a> <img src=inform:/doc_images/help.png></body></html>";
            File.WriteAllText(Path.Combine(project.Index, "Details", "0_A.html"), details);

            // With no sources of the manuals, a manual link goes nowhere
            BrowserIndex.ResourcesFolder = Path.Combine(project.Directory, "no resources");
            var (exit, output) = Run(project);
            Assert.True(exit == 0, output);
            Assert.Contains("Wrote the Index for browsers", output, StringComparison.Ordinal);

            var copy = Path.Combine(project.Materials, BrowserIndex.FolderName);
            var kinds = File.ReadAllText(Path.Combine(copy, "Kinds.html"));
            Assert.DoesNotContain("inform:", kinds, StringComparison.Ordinal);
            Assert.DoesNotContain("source:", kinds, StringComparison.Ordinal);
            Assert.Contains("<head><script src=\"quiddity-browser.js\"></script>", kinds, StringComparison.Ordinal);
            Assert.Contains("<a href=\"Source/story.ni.html#line3\">", kinds, StringComparison.Ordinal);
            Assert.Contains("<a href=\"Source/things.i7.html#line2\">", kinds, StringComparison.Ordinal);
            Assert.Contains("<a href=#>manual</a>", kinds, StringComparison.Ordinal);
            Assert.Contains("href='Extensions/Graham%20Nelson/Basic%20Inform-v10_2_0/index.html'", kinds, StringComparison.Ordinal);
            Assert.Contains("img.src = 'images/doc_images/extraclose.png'", kinds, StringComparison.Ordinal);
            Assert.Contains("url('images/doc_images/ovoid.png')", kinds, StringComparison.Ordinal);
            Assert.Contains("<a href=\"Welcome.html\">Welcome</a>", kinds, StringComparison.Ordinal);
            // With no Index as data, nothing to explore
            Assert.DoesNotContain("Explore", kinds, StringComparison.Ordinal);
            Assert.False(File.Exists(Path.Combine(copy, BrowserIndex.ExplorePageName)));
            // The Index's own links between its pages are left as they are
            Assert.Contains("<a href=Details/0_A.html>", kinds, StringComparison.Ordinal);

            var inner = File.ReadAllText(Path.Combine(copy, "Details", "0_A.html"));
            Assert.Contains("<script src=\"../quiddity-browser.js\">", inner, StringComparison.Ordinal);
            Assert.Contains("src=../images/doc_images/help.png", inner, StringComparison.Ordinal);
            Assert.Contains("<a href=\"../Welcome.html\">Welcome</a>", inner, StringComparison.Ordinal);

            Assert.Contains("<tr id=\"line3\"><td class=\"n\">3</td><td>The Hall is a room.</td></tr>",
                File.ReadAllText(Path.Combine(copy, "Source", "story.ni.html")), StringComparison.Ordinal);
            Assert.True(File.Exists(Path.Combine(copy, "Extensions", "Graham Nelson", "Basic Inform-v10_2_0", "index.html")));
            Assert.Contains("window.Project", File.ReadAllText(Path.Combine(copy, "quiddity-browser.js")), StringComparison.Ordinal);
            Assert.Contains("url=Welcome.html", File.ReadAllText(Path.Combine(copy, "index.html")), StringComparison.Ordinal);

            // The compiler's own Index is left as it was
            Assert.Equal(Page.Replace("{THINGS}", project.Things, StringComparison.Ordinal),
                File.ReadAllText(Path.Combine(project.Index, "Kinds.html")));
        });
    }

    [Fact]
    public void TheIndexAsDataIsExploredOnAPageOfItsOwn()
    {
        WithProject(project =>
        {
            var story = Path.Combine(project.Directory, "Demo.inform", "Source", "story.ni");
            string Place(string file, int line) => new JsonObject { ["file"] = file, ["line"] = line }.ToJsonString();
            const string odd = "</script><b>odd & \"quoted\"</b>";
            var data = $$$"""
                {"version":1,"kinds":[{"name":"room","plural":"rooms","superkind":"object","place":null}],
                "instances":[{"name":"Hall","kind":"room","within":null,"place":{{{Place(story, 3)}}}},
                {"name":"pebble","kind":"thing","within":"Hall","place":{{{Place(project.Things, 3)}}}},
                {"name":{{{JsonValue.Create(odd).ToJsonString()}}},"kind":"thing","within":null,"place":{{{Place(Path.Combine(project.Directory, "gone.ni"), 1)}}}}],
                "actions":[],"rulebooks":[],"rules":[],"phrases":[],"scenes":[],"tables":[],"variables":[],
                "properties":[],"relations":[],"lexicon":[],
                "map":{"rooms":[{"name":"Hall","region":null,"x":0,"y":0,"z":0,"color":"#D3D3D3","start":true,
                "exits":[{"direction":"north","to":null,"door":"oak door","place":{{{Place(story, 3)}}}}],"place":{{{Place(story, 3)}}}}]}}
                """;
            File.WriteAllText(Path.Combine(project.Index, "index.json"), data);
            var (exit, output) = Run(project);
            Assert.True(exit == 0, output);

            var copy = Path.Combine(project.Materials, BrowserIndex.FolderName);
            var page = File.ReadAllText(Path.Combine(copy, BrowserIndex.ExplorePageName));
            Assert.True(File.Exists(Path.Combine(copy, "explore.js")));
            Assert.True(File.Exists(Path.Combine(copy, "explore.css")));
            Assert.Contains("<a href=\"Explore.html\">Explore</a>", page, StringComparison.Ordinal);
            Assert.Contains("<a href=\"Explore.html\">Explore</a>", File.ReadAllText(Path.Combine(copy, "Kinds.html")), StringComparison.Ordinal);

            // The data is in the page, which nothing in it can end early
            const string opening = "<script type=\"application/json\" id=\"quiddity-index\">";
            var start = page.IndexOf(opening, StringComparison.Ordinal) + opening.Length;
            var text = page[start..page.IndexOf("</script>", start, StringComparison.Ordinal)];
            var held = JsonNode.Parse(text)!;
            Assert.Equal(odd, (string?)held["instances"]![2]!["name"]);

            // Each place a link to its line in the source pages, or to nothing if the file isn't there
            static string? Linked(JsonNode? place) => place?.ToJsonString();
            Assert.Equal("""{"file":"story.ni","line":3,"href":"Source/story.ni.html#line3"}""", Linked(held["instances"]![0]!["place"]));
            Assert.Equal("""{"file":"things.i7","line":3,"href":"Source/things.i7.html#line3"}""", Linked(held["instances"]![1]!["place"]));
            Assert.Equal("""{"file":"gone.ni","line":1,"href":null}""", Linked(held["instances"]![2]!["place"]));
            Assert.Null(held["kinds"]![0]!["place"]);
            var room = held["map"]!["rooms"]![0]!;
            Assert.Equal("Source/story.ni.html#line3", (string?)room["place"]!["href"]);
            Assert.Equal("Source/story.ni.html#line3", (string?)room["exits"]![0]!["place"]!["href"]);
            Assert.Contains("<tr id=\"line3\"><td class=\"n\">3</td><td>A pebble is in the Hall.</td></tr>",
                File.ReadAllText(Path.Combine(copy, "Source", "things.i7.html")), StringComparison.Ordinal);
        });
    }

    [Fact]
    public void ImagesAndManualsComeWithTheCopy()
    {
        WithProject(project =>
        {
            BrowserIndex.ResourcesFolder = Resources;
            var manuals = Path.Combine(project.Directory, "manuals");
            BrowserIndex.ManualsFolder = manuals;
            var (exit, output) = Run(project);
            Assert.True(exit == 0, output);

            var kinds = File.ReadAllText(Path.Combine(project.Materials, BrowserIndex.FolderName, "Kinds.html"));
            var link = new Uri(Path.Combine(manuals, "WI_3_2.html")).AbsoluteUri;
            Assert.Contains($"<a href={link}>manual</a>", kinds, StringComparison.Ordinal);
            Assert.True(File.Exists(Path.Combine(manuals, "WI_3_2.html")));
            foreach (var page in Directory.GetFiles(manuals, "*.html"))
                Assert.DoesNotContain("inform:/", File.ReadAllText(page), StringComparison.Ordinal);
            Assert.True(File.Exists(Path.Combine(manuals, "images", "doc_images", "ovoid.png")));
            var images = Path.Combine(project.Materials, BrowserIndex.FolderName, "images");
            Assert.True(File.Exists(Path.Combine(images, "doc_images", "paste.png")));
            Assert.True(File.Exists(Path.Combine(images, "doc_images", "extraclose.png")));
            Assert.True(File.Exists(Path.Combine(images, "map_icons", "blank_square.png")));

            // Made once: a second copy of the Index uses them as they are
            var stamp = File.GetLastWriteTimeUtc(Path.Combine(manuals, "WI_3_2.html"));
            (exit, output) = Run(project);
            Assert.True(exit == 0, output);
            Assert.Equal(stamp, File.GetLastWriteTimeUtc(Path.Combine(manuals, "WI_3_2.html")));
        });
    }

    [Fact]
    public void AProjectNotYetBuiltHasNoIndexToCopy()
    {
        WithProject(project =>
        {
            Directory.Delete(project.Index, true);
            var (exit, output) = Run(project);
            Assert.Equal(1, exit);
            Assert.Contains("could not write the Index for browsers: the project has no Index yet: build it first", output,
                StringComparison.Ordinal);
            Assert.False(Directory.Exists(Path.Combine(project.Materials, BrowserIndex.FolderName)));
        });
    }

    private static (int Exit, string Output) Run(TestProject project) =>
        InbuildRunner.RunIn(project.Directory, "-internal", Internal, "-project", "Demo.inform", "-browser-index");

    private sealed record TestProject(string Directory, string Index, string Materials, string Things);

    /// <summary>
    /// Runs a test on a project, in a new directory, which looks built: an Index holding a
    /// page with each kind of link, and the extension pages a build writes.
    /// </summary>
    private static void WithProject(Action<TestProject> action)
    {
        var directory = Path.Combine(Path.GetTempPath(), "quiddity-browser-" + Guid.NewGuid().ToString("N"));
        var resources = BrowserIndex.ResourcesFolder;
        var manuals = BrowserIndex.ManualsFolder;
        try
        {
            var bundle = Path.Combine(directory, "Demo.inform");
            var materials = Path.Combine(directory, "Demo.materials");
            Directory.CreateDirectory(Path.Combine(bundle, "Source"));
            File.WriteAllText(Path.Combine(bundle, "Source", "story.ni"), "\"Demo\" by Jeff Nyman\n\nThe Hall is a room.\n");
            var things = Path.Combine(materials, "Source", "things.i7");
            Directory.CreateDirectory(Path.GetDirectoryName(things)!);
            File.WriteAllText(things, "Volume 2 - Things\n\nA pebble is in the Hall.\n");
            var pages = Path.Combine(materials, "Extensions", "Reserved", "Documentation", "Graham Nelson", "Basic Inform-v10_2_0");
            Directory.CreateDirectory(pages);
            File.WriteAllText(Path.Combine(pages, "index.html"),
                "<html><head></head><body><img src=\"inform:/doc_images/help.png\"> " +
                "<a href=\"inform:/Extensions/Reserved/Documentation/Extensions.html\">all</a></body></html>");
            var index = Path.Combine(bundle, "Index");
            Directory.CreateDirectory(index);
            var slashed = things.Replace('\\', '/');
            File.WriteAllText(Path.Combine(index, "Kinds.html"), Page.Replace("{THINGS}", slashed, StringComparison.Ordinal));
            File.WriteAllText(Path.Combine(index, "Welcome.html"), "<html><head></head><body>Welcome</body></html>");
            action(new TestProject(directory, index, materials, slashed));
        }
        finally
        {
            BrowserIndex.ResourcesFolder = resources;
            BrowserIndex.ManualsFolder = manuals;
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }
    }
}
