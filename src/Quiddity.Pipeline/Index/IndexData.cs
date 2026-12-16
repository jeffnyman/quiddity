// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Pipeline;
using Quiddity.Words;

namespace Quiddity.Index;

/// <summary>
/// The Index as data: what its pages show about a story's kinds, instances, actions,
/// rules, phrases, scenes, tables, variables, properties, relations and lexicon, each
/// with where it was made, and its map, written as <c>index.json</c> beside the pages
/// (see <c>docs/architecture/index-data.md</c>).
/// </summary>
/// <remarks>
/// It is read in the indexing session, after the pages and the map have been written,
/// from the same metadata of the same Inter tree the pages are written from, and it
/// creates nothing whose allocation could reach them. A place is the file (its full
/// path, as the host names it) and line where something was made, as the Index's own
/// <c>source:</c> links give them. What Inform's own extensions make has none; what other
/// extensions make has one, though the pages link it only to the extension's documentation.
/// </remarks>
public static partial class IndexData
{
    /// <summary>The version of the file's form, which changes when its form does.</summary>
    public const int Version = 1;

    /// <summary>Writes <c>index.json</c> into the project's Index folder.</summary>
    public static void Write(IndexSession session)
    {
        var F = IndexLocations.Filename(session.Module, Str.Literal("index.json"), -1);
        var path = session.F.HostPath(F);
        using var stream = File.Create(path);
        Write(session, stream);
    }

    /// <summary>Writes the data, as JSON, to <paramref name="stream"/>.</summary>
    public static void Write(IndexSession session, Stream stream)
    {
        var inv = session.Inv;
        using var w = new Utf8JsonWriter(stream, new JsonWriterOptions
        {
            Indented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        });
        w.WriteStartObject();
        w.WriteNumber("version", Version);

        w.WriteStartArray("kinds");
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.KindNodes))
        {
            var name = Text(pack, "^printed_name");
            if (string.IsNullOrEmpty(name)) continue;
            w.WriteStartObject();
            w.WriteString("name", name);
            w.WriteString("plural", Text(pack, "^index_plural"));
            w.WriteString("superkind", NameOf(Metadata.OptionalSymbol(pack, Str.Literal("^superkind")), "^printed_name"));
            Place(w, session, pack, "^at");
            w.WriteEndObject();
        }
        w.WriteEndArray();

        var within = new Dictionary<InterPackage, string?>();
        if (session.SetOfInstances is { } faux)
            foreach (var I in faux.Instances)
                within[I.Package] = I.Progenitor?.Name?.ToString();
        w.WriteStartArray("instances");
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.InstanceNodes))
        {
            var name = Text(pack, "^name");
            if (string.IsNullOrEmpty(name)) continue;
            w.WriteStartObject();
            w.WriteString("name", name);
            w.WriteString("kind", Text(pack, "^index_kind"));
            w.WriteString("within", within.GetValueOrDefault(pack));
            Place(w, session, pack, "^at");
            w.WriteEndObject();
        }
        w.WriteEndArray();

        w.WriteStartArray("actions");
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.ActionNodes))
        {
            var name = Text(pack, "^name");
            if (string.IsNullOrEmpty(name)) continue;
            w.WriteStartObject();
            w.WriteString("name", name);
            w.WriteBoolean("outOfWorld", Metadata.ReadOptionalNumeric(pack, Str.Literal("^out_of_world")) != 0);
            Place(w, session, pack, "^at");
            w.WriteEndObject();
        }
        w.WriteEndArray();

        w.WriteStartArray("rulebooks");
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.RulebookNodes))
        {
            var name = Text(pack, "^printed_name");
            if (string.IsNullOrEmpty(name)) continue;
            w.WriteStartObject();
            w.WriteString("name", name);
            Place(w, session, pack, "^at");
            w.WriteStartArray("rules");
            foreach (var entry in InterTree.Subpackages(pack, Str.Literal("_rulebook_entry")))
            {
                var rule = Metadata.OptionalSymbol(entry, Str.Literal("^rule"));
                var rulePack = rule is null ? null : InterPackage.Container(rule.DefinitionNode);
                if (rulePack is not null) Rule(w, session, rulePack);
            }
            w.WriteEndArray();
            w.WriteEndObject();
        }
        w.WriteEndArray();

        w.WriteStartArray("rules");
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.RuleNodes))
            Rule(w, session, pack);
        w.WriteEndArray();

        Phrases(w, session);

        w.WriteStartArray("scenes");
        foreach (var scene in Indexing.GetListOfScenes(session))
        {
            w.WriteStartObject();
            w.WriteString("name", Text(scene.Pack, "^name"));
            Place(w, session, scene.Pack, "^at");
            // Ends 0 and 1, beginning and ending, have no names; others are named ends
            w.WriteStartArray("ends");
            for (var i = 2; i < scene.NoEnds; i++)
                if (scene.Ends[i] is { } end)
                {
                    w.WriteStartObject();
                    w.WriteString("name", Text(end.EndPack, "^name"));
                    Place(w, session, end.EndPack, "^at");
                    w.WriteEndObject();
                }
            w.WriteEndArray();
            w.WriteEndObject();
        }
        w.WriteEndArray();

        w.WriteStartArray("tables");
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.TableNodes))
        {
            var name = Text(pack, "^printed_name");
            if (string.IsNullOrEmpty(name)) continue;
            var contribution = InterTree.Subpackages(pack, Str.Literal("_table_contribution")).FirstOrDefault();
            if (contribution is null) continue;
            w.WriteStartObject();
            w.WriteString("name", name);
            w.WriteNumber("rows", Metadata.ReadOptionalNumeric(pack, Str.Literal("^rows")));
            w.WriteStartArray("columns");
            foreach (var usage in InterTree.Subpackages(pack, Str.Literal("_table_column_usage")))
            {
                var val = ConstantInstruction.Constant(Synoptic.GetDefinition(usage, "column_identity"));
                var id = InterValuePairs.IsSymbolic(val) ? InterValuePairs.ToSymbolIn(val, usage) : null;
                w.WriteStringValue(NameOf(id, "^name"));
            }
            w.WriteEndArray();
            Place(w, session, contribution, "^at");
            w.WriteEndObject();
        }
        w.WriteEndArray();

        w.WriteStartArray("variables");
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.VariableNodes))
        {
            if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^indexable")) == 0 ||
                Metadata.ReadOptionalNumeric(pack, Str.Literal("^understood")) != 0) continue;
            var name = Text(pack, "^name");
            if (string.IsNullOrEmpty(name)) continue;
            w.WriteStartObject();
            w.WriteString("name", name);
            w.WriteString("contents", Text(pack, "^contents"));
            Place(w, session, pack, "^at");
            w.WriteEndObject();
        }
        w.WriteEndArray();

        w.WriteStartArray("properties");
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.PropertyNodes))
        {
            var name = Text(pack, "^name");
            if (string.IsNullOrEmpty(name)) continue;
            w.WriteStartObject();
            w.WriteString("name", name);
            w.WriteNull("place");
            w.WriteEndObject();
        }
        w.WriteEndArray();

        w.WriteStartArray("relations");
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.RelationNodes))
        {
            var name = Text(pack, "^name");
            if (string.IsNullOrEmpty(name)) continue;
            w.WriteStartObject();
            w.WriteString("name", name);
            w.WriteString("description", Text(pack, "^description"));
            Place(w, session, pack, "^at");
            w.WriteEndObject();
        }
        w.WriteEndArray();

        w.WriteStartArray("lexicon");
        for (var lex = Indexing.GetLexicon(session).First; lex is not null; lex = lex.SortedNext)
        {
            w.WriteStartObject();
            w.WriteString("name", lex.Lemma?.ToString());
            w.WriteString("partOfSpeech", lex.PartOfSpeech switch
            {
                IndexLexicon.CommonNounTlexe => "kind",
                IndexLexicon.ProperNounTlexe => "object",
                IndexLexicon.AdjectivalPhraseTlexe => "adjective",
                IndexLexicon.EnumeratedConstantTlexe => "value",
                IndexLexicon.MverbTlexe => "meaningless verb",
                IndexLexicon.PrepTlexe => "preposition",
                _ => "verb",
            });
            if (lex.PartOfSpeech == IndexLexicon.AdjectivalPhraseTlexe)
                PlaceOfLink(w, session, Text(lex.LexPackage, "^index_entry"));
            else
                PlaceOfWord(w, session, lex.LinkTo);
            w.WriteEndObject();
        }
        w.WriteEndArray();

        Map(w, session);

        w.WriteEndObject();
    }

    /// <summary>
    /// The map, as the World page draws it: each room, with its region, its place in the
    /// grid the page lays the map out on (x east, y north, z up), its color there, and
    /// its exits, as the room's details list them: each direction with the room it leads
    /// to and any door on the way, and where it was made. Null if the pages drew no map,
    /// as for a story with no rooms.
    /// </summary>
    private static void Map(Utf8JsonWriter w, IndexSession session)
    {
        if (session.SetOfInstances is not { NoRoomFi: > 0 } faux || !session.Calc.SpatialCoordinatesEstablished)
        {
            w.WriteNull("map");
            return;
        }
        w.WriteStartObject("map");
        w.WriteStartArray("rooms");
        foreach (var R in faux.Rooms)
        {
            w.WriteStartObject();
            w.WriteString("name", R.Name?.ToString());
            w.WriteString("region", FauxInstances.RegionOf(R)?.Name?.ToString());
            var P = R.Fimd.Position;
            w.WriteNumber("x", P.X);
            w.WriteNumber("y", P.Y);
            w.WriteNumber("z", P.Z);
            w.WriteString("color", Str.Len(R.Fimd.Colour) > 0 ? "#" + R.Fimd.Colour : null);
            w.WriteBoolean("start", R == faux.StartFauxInstance);
            w.WriteStartArray("exits");
            foreach (var dir in faux.Directions)
            {
                var i = dir.DirectionIndex;
                var to = SpatialMap.RoomExit(R, i, out var door);
                if (to is null && door is null) continue;
                w.WriteStartObject();
                w.WriteString("direction", dir.Name?.ToString());
                w.WriteString("to", to?.Name?.ToString());
                w.WriteString("door", door?.Name?.ToString());
                PlaceOfWord(w, session, R.Fimd.ExitsSetAt[i]);
                w.WriteEndObject();
            }
            w.WriteEndArray();
            Place(w, session, R.Package, "^at");
            w.WriteEndObject();
        }
        w.WriteEndArray();
        w.WriteEndObject();
    }

    private static void Rule(Utf8JsonWriter w, IndexSession session, InterPackage pack)
    {
        w.WriteStartObject();
        var name = Text(pack, "^name");
        w.WriteString("name", string.IsNullOrEmpty(name) ? null : name);
        w.WriteString("preamble", Text(pack, "^preamble"));
        Place(w, session, pack, "^at");
        w.WriteEndObject();
    }

    /// <summary>
    /// The phrases, from the Phrasebook's entries, which the compiler stores as the HTML the
    /// page shows: a phrase's text is that of its entry, and its place is that of its
    /// <c>source:</c> link (which only phrases made in the project's source have).
    /// </summary>
    private static void Phrases(Utf8JsonWriter w, IndexSession session)
    {
        w.WriteStartArray("phrases");
        var pack = InterPackage.FromUrl(session.Tree, Str.Literal("/main/completion/phrases"));
        foreach (var superHeading in InterTree.Subpackages(pack, Str.Literal("_phrasebook_super_heading")))
            foreach (var heading in InterTree.Subpackages(superHeading, Str.Literal("_phrasebook_heading")))
                foreach (var entry in InterTree.Subpackages(heading, Str.Literal("_phrasebook_entry")))
                {
                    var html = Text(entry, "^text") ?? "";
                    var cut = html.IndexOf("</p>", StringComparison.Ordinal);
                    var text = PlainText(cut < 0 ? html : html[..cut]);
                    if (text.Length == 0) continue;
                    w.WriteStartObject();
                    w.WriteString("name", text);
                    w.WriteString("heading", Text(superHeading, "^text") + ": " + Text(heading, "^text"));
                    PlaceOfLink(w, session, cut < 0 ? html : html[..cut]);
                    w.WriteEndObject();
                }
        w.WriteEndArray();
    }

    [GeneratedRegex("<[^>]*>")]
    private static partial Regex Tag();

    [GeneratedRegex("href=\"source:([^\"?#]*)(?:\\?[^\"#]*)?#line([0-9]+)\"")]
    private static partial Regex SourceLink();

    /// <summary>HTML as plain text: tags removed, entities decoded, spaces collapsed.</summary>
    private static string PlainText(string html) =>
        string.Join(' ', System.Net.WebUtility.HtmlDecode(Tag().Replace(html, ""))
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    /// <summary>
    /// The place of the first <c>source:</c> link in some HTML. Its file is as the pages give
    /// it: relative to the project (where the link abbreviation path is), with any initial
    /// <c>Source</c> folder removed.
    /// </summary>
    private static void PlaceOfLink(Utf8JsonWriter w, IndexSession session, string? html)
    {
        var m = html is null ? Match.Empty : SourceLink().Match(html);
        string? file = null;
        if (m.Success)
        {
            var name = Uri.UnescapeDataString(m.Groups[1].Value);
            var abbreviation = session.F.Html.GetLinkAbbreviationPath();
            if (Path.IsPathRooted(name)) file = name;
            else if (abbreviation is not null)
            {
                var project = session.F.HostPath(abbreviation);
                file = new[] { Path.Combine(project, "Source", name), Path.Combine(project, name) }
                    .FirstOrDefault(File.Exists);
            }
        }
        if (file is null)
        {
            w.WriteNull("place");
            return;
        }
        w.WriteStartObject("place");
        w.WriteString("file", Path.GetFullPath(file));
        w.WriteNumber("line", int.Parse(m.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture));
        w.WriteEndObject();
    }

    /// <summary>The place a package's word number names, or null if it has none or is not in a file.</summary>
    private static void Place(Utf8JsonWriter w, IndexSession session, InterPackage pack, string key) =>
        PlaceOfWord(w, session, unchecked((int)Metadata.ReadOptionalNumeric(pack, Str.Literal(key))));

    /// <summary>The place of a word, or null if there is none or it is not in a file.</summary>
    private static void PlaceOfWord(Utf8JsonWriter w, IndexSession session, int at)
    {
        var sl = at > 0 ? session.WordLocation(at) : default;
        var file = sl.FileOfOrigin is null ? null : TextFromFiles.GetFilename(sl.FileOfOrigin);
        // What Inform's own extensions make has no place
        if (file is not null && session.Module.ExtensionOfSource?.Invoke(sl.FileOfOrigin) is { BuiltIn: true })
            file = null;
        if (file is null)
        {
            w.WriteNull("place");
            return;
        }
        w.WriteStartObject("place");
        w.WriteString("file", Path.GetFullPath(session.F.HostPath(file)));
        w.WriteNumber("line", sl.LineNumber);
        w.WriteEndObject();
    }

    private static string? Text(InterPackage? pack, string key) =>
        Metadata.OptionalTextual(pack, Str.Literal(key))?.ToString();

    /// <summary>The name of the package a symbol is defined in.</summary>
    private static string? NameOf(InterSymbol? symbol, string key) =>
        symbol is null ? null : Text(InterPackage.Container(symbol.DefinitionNode), key);
}
