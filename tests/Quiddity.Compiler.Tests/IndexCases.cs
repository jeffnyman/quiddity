using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// Compiles a sample of upstream's test cases (35 of <c>Test Cases</c> and
/// <c>Test Basic</c>, chosen to cover the world model, actions, scenes, kinds, tables,
/// dialogue, extensions and Basic Inform) without <c>-no-index</c>, so that the whole
/// index is written, and compares what the compiler prints and every file it writes in
/// the project (the index, <c>Build/auto.inf</c>, <c>Build/Problems.html</c> and the
/// project's <c>.gitignore</c>) with the reference build's. The recordings in
/// <c>Data/index/basic</c> and <c>Data/index/cases</c> begin with <c>--- format F</c>,
/// the format the case's <c>For:</c> line asks for, and end with <c>--- files</c> and
/// one line for each file: its SHA-256 hash and its path within the project. The full
/// files are not kept.
/// </summary>
/// <remarks>
/// Two of these files record paths: <c>Index/Headings.xml</c> the paths of the source
/// files read, and <c>Release.blurb</c> those of the project, its materials folder and
/// the resources used. The paths of resources are as given with <c>-internal</c>, so the
/// runs give <c>-internal inform7/Internal</c> from the staging root, as the reference's
/// did. The reference's project was at <c>/tmp/qcase/NAME/Example.inform</c>: the
/// directory holding the project made here is replaced by <c>/tmp/qcase/NAME</c> in these
/// two files before they are hashed.
///
/// <c>Index/index.json</c>, the Index as data, is Quiddity's own and is not in the
/// recordings. It is checked against the pages instead: every place it gives in the
/// project's source, of anything but a rule, must be the target of one of the pages'
/// <c>source:</c> links. The pages do not link every rule (in Chapter4, an "Every
/// turn:" rule has none, in the reference as here), so a rule's place must instead be a
/// line holding the rule's preamble (which may follow other sentences on that line). The pages link what an extension makes to
/// the extension's documentation, so a place in an extension need only be a line of that
/// extension; nothing made by Inform's own extensions has a place.
///
/// Its map is checked against the World page: the rooms of the page's map, which it
/// draws level by level from the top, each row from north to south and from west to
/// east, are the map's rooms in that order of their positions, with the same colors; and
/// the exits each room's details list are the map's exits from that room, as they word them.
/// </remarks>
public sealed partial class IndexCases
{
    private static readonly string Corpus = Path.Combine(Staging.RepositoryRoot, "tests", "GoldenMaster", "inform7");

    private static readonly string References = Path.Combine(AppContext.BaseDirectory, "Data", "index");

    public static TheoryData<string> AllCases()
    {
        var data = new TheoryData<string>();
        var names = new[] { "basic", "cases" }.SelectMany(set => Directory.GetFiles(Path.Combine(References, set), "*.txt")
            .Select(Path.GetFileNameWithoutExtension).Order(StringComparer.Ordinal).Select(file => set + "/" + file));
        foreach (var name in Shards.Select(names)) data.Add(name);
        return data;
    }

    [Theory]
    [MemberData(nameof(AllCases))]
    public void MatchesReference(string name)
    {
        var cut = name.IndexOf('/', StringComparison.Ordinal);
        var set = name[..cut];
        var caseName = name[(cut + 1)..];
        var expected = Staging.ReadText(Path.Combine(References, set, caseName + ".txt"));
        const string formatLine = "--- format ";
        var end = expected.IndexOf('\n', StringComparison.Ordinal);
        Assert.StartsWith(formatLine, expected, StringComparison.Ordinal);
        var format = expected[formatLine.Length..end];
        expected = expected[(end + 1)..];

        // The reference's recordings here were made after those in Data/compiles, so that
        // kits of the test corpus's extensions built then (as "(Building ...)" shows) were
        // already built: a run is made first, and discarded, to build them in the same way.
        var compiled = Path.Combine(AppContext.BaseDirectory, "Data", "compiles", set, caseName + ".txt");
        const string building = "\n(Building ";
        var warmUp = File.Exists(compiled) &&
            Staging.ReadText(compiled).Contains(building, StringComparison.Ordinal) &&
            !expected.Contains(building, StringComparison.Ordinal);

        var directory = set == "basic" ? "Test Basic" : "Test Cases";
        var (source, basic) = Staging.SourceOf(Staging.ReadText(Path.Combine(Corpus, directory, caseName + ".txt")));
        var project = Staging.MakeProject(Path.Combine(Path.GetTempPath(), "quiddity-index", set, caseName), source);
        var args = new List<string>();
        if (basic) args.Add("-basic");
        foreach (var option in Staging.CommonOptions())
        {
            if (option == "-no-index") continue;
            if (option.StartsWith("-format=", StringComparison.Ordinal)) args.Add("-format=" + format);
            else if (option == Staging.Internal) args.Add("inform7/Internal");
            else args.Add(option);
        }
        // Upstream's recipe gives -log nothing unless the debugging log is to be shown.
        args.AddRange(["-log", "nothing", "-project", Staging.Slashed(project)]);
        if (warmUp)
        {
            Staging.RunCompiler(args);
            project = Staging.MakeProject(Path.GetDirectoryName(project)!, source);
        }
        var actual = new StringBuilder(Staging.RunCompiler(args));
        actual.Append("--- files\n");
        var work = Staging.Slashed(Path.GetDirectoryName(project)!);
        var referenceWork = "/tmp/qcase/" + caseName;
        foreach (var file in Directory.GetFiles(project, "*", SearchOption.AllDirectories)
                     .Select(f => Staging.Slashed(Path.GetRelativePath(project, f)))
                     .Where(f => !f.StartsWith("Source/", StringComparison.Ordinal) && f != "uuid.txt" &&
                                 f != "Index/index.json")
                     .Order(StringComparer.Ordinal))
        {
            var bytes = File.ReadAllBytes(Path.Combine(project, file));
            if (file is "Index/Headings.xml" or "Release.blurb")
                bytes = Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(bytes)
                    .Replace(work, referenceWork, StringComparison.Ordinal));
            actual.Append(Convert.ToHexStringLower(SHA256.HashData(bytes))).Append(' ').Append(file).Append('\n');
        }
        Assert.Equal(expected, actual.ToString());
        PlacesAreLinkedFromThePages(project);
        MapIsTheWorldPages(project);
    }

    [GeneratedRegex("href=\"source:([^\"?#]*)(?:\\?[^\"#]*)?#line([0-9]+)\"")]
    private static partial Regex SourceLink();

    /// <summary>Every place in the project's source in the Index as data is the target of a link in its pages.</summary>
    private static void PlacesAreLinkedFromThePages(string project)
    {
        var index = Path.Combine(project, "Index");
        var links = new HashSet<(string, int)>();
        foreach (var page in Directory.GetFiles(index, "*.html", SearchOption.AllDirectories))
            foreach (Match m in SourceLink().Matches(File.ReadAllText(page)))
                links.Add((m.Groups[1].Value, int.Parse(m.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture)));

        using var data = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(index, "index.json")));
        var root = data.RootElement;
        var items = new[] { "kinds", "instances", "actions", "rulebooks", "rules", "phrases", "scenes", "tables",
                "variables", "properties", "relations", "lexicon" }
            .SelectMany(category => root.GetProperty(category).EnumerateArray().Select(item => (category, item)))
            .Concat(root.GetProperty("rulebooks").EnumerateArray()
                .SelectMany(book => book.GetProperty("rules").EnumerateArray().Select(item => ("rules", item))))
            .Concat(root.GetProperty("scenes").EnumerateArray()
                .SelectMany(scene => scene.GetProperty("ends").EnumerateArray().Select(item => ("scene ends", item))))
            .Concat(root.GetProperty("map") is { ValueKind: JsonValueKind.Object } map
                ? map.GetProperty("rooms").EnumerateArray().Select(item => ("rooms", item))
                    .Concat(map.GetProperty("rooms").EnumerateArray()
                        .SelectMany(room => room.GetProperty("exits").EnumerateArray().Select(item => ("exits", item))))
                : []);
        foreach (var (category, item) in items)
        {
            if (item.GetProperty("place") is not { ValueKind: JsonValueKind.Object } place) continue;
            var file = Staging.Slashed(place.GetProperty("file").GetString()!);
            var line = place.GetProperty("line").GetInt32();
            var what = item.TryGetProperty("name", out var name) ? name.ToString() : item.GetProperty("direction").ToString();
            var where = $"{category}: {what} at {file} line {line}";
            Assert.False(file.Contains("/inform7/Internal/", StringComparison.Ordinal), where + " is built in");
            if (!file.StartsWith(Staging.Slashed(project) + "/Source/", StringComparison.Ordinal))
            {
                Assert.InRange(line, 1, File.ReadAllLines(file).Length);
                continue;
            }
            if (category == "rules")
            {
                var text = string.Join(' ', File.ReadAllLines(file)[line - 1].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
                if (item.GetProperty("preamble").GetString() is { } preamble)
                    Assert.True(text.Contains(preamble, StringComparison.OrdinalIgnoreCase),
                        $"{where} is '{text}', not the rule's preamble '{preamble}'");
                continue;
            }
            Assert.True(links.Any(l => l.Item2 == line && (file == l.Item1 || file.EndsWith("/" + l.Item1, StringComparison.Ordinal))),
                where + " has no link in the Index");
        }
    }

    [GeneratedRegex("class=\"indexmaproom\"[^>]*title=\"([^\"]*)\">\\s*<tr>\\s*<td [^>]*bgcolor=\"([^\"]*)\"")]
    private static partial Regex MapRoom();

    [GeneratedRegex("<p class=\"tightin1\"><img border=0 src=inform:/map_icons/e_arrow[a-z_]*\\.png>&nbsp;(.*?)(?:&nbsp;<a href=\"source:|</p>)")]
    private static partial Regex ExitLine();

    /// <summary>The map in the Index as data is the map the World page draws, and its exits are those the rooms' details list.</summary>
    private static void MapIsTheWorldPages(string project)
    {
        var world = Path.Combine(project, "Index", "World.html");
        using var data = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(project, "Index", "index.json")));
        if (data.RootElement.GetProperty("map") is not { ValueKind: JsonValueKind.Object } map)
        {
            Assert.False(File.Exists(world) && File.ReadAllText(world).Contains("class=\"indexmaproom\"", StringComparison.Ordinal),
                "the World page draws rooms, but the data has no map");
            return;
        }
        var page = File.ReadAllText(world);
        static string Decoded(string html) => System.Net.WebUtility.HtmlDecode(html);
        var rooms = map.GetProperty("rooms").EnumerateArray().Select(r => new
        {
            Name = r.GetProperty("name").GetString()!,
            X = r.GetProperty("x").GetInt32(),
            Y = r.GetProperty("y").GetInt32(),
            Z = r.GetProperty("z").GetInt32(),
            Color = r.GetProperty("color").GetString(),
            Exits = r.GetProperty("exits").EnumerateArray().Select(e =>
            {
                var (direction, to, door) = (e.GetProperty("direction").GetString(), e.GetProperty("to").GetString(), e.GetProperty("door").GetString());
                return to is null ? $"{direction} to {door} (a door)" : door is null ? $"{direction} to {to}" : $"{direction} to {to} via {door}";
            }).ToList(),
        }).ToList();

        // The map the page draws, of two rooms or more, in the order it draws them
        var begins = page.IndexOf("WORLD WRITE MAP BEGINS", StringComparison.Ordinal);
        if (begins >= 0)
        {
            var ends = page.IndexOf("WORLD WRITE MAP ENDS", begins, StringComparison.Ordinal);
            var drawn = MapRoom().Matches(page[begins..ends]).Select(m => $"{Decoded(m.Groups[1].Value)} {m.Groups[2].Value}");
            var placed = rooms.OrderByDescending(r => r.Z).ThenByDescending(r => r.Y).ThenBy(r => r.X).Select(r => $"{r.Name} {r.Color}");
            Assert.Equal(drawn, placed);
        }
        else Assert.True(rooms.Count < 2, "the World page draws no map of these rooms");

        // Each room's details: the room alone on a map of its own, then its exits
        var listed = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        foreach (var part in page.Split("<a name=wo_").Skip(1))
            if (MapRoom().Match(part) is { Success: true } room)
                listed.TryAdd(Decoded(room.Groups[1].Value), [.. ExitLine().Matches(part).Select(m =>
                {
                    // Without what it says of the way back
                    var text = Decoded(m.Groups[1].Value);
                    var but = text.IndexOf(" (but ", StringComparison.Ordinal);
                    return but < 0 ? text : text[..but];
                })]);
        foreach (var room in rooms.Where(r => rooms.Count(o => o.Name == r.Name) == 1))
        {
            Assert.True(listed.TryGetValue(room.Name, out var exits), $"{room.Name} has no details on the World page");
            Assert.Equal(exits, room.Exits);
        }
    }
}
