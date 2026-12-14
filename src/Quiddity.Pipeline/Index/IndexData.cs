// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Pipeline;
using Quiddity.Words;

namespace Quiddity.Index;

/// <summary>
/// The Index as data: what its pages show about a story's kinds, instances, actions and
/// rules, each with where it was made, written as <c>index.json</c> beside the pages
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
public static class IndexData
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

    /// <summary>The place a package's word number names, or null if it has none or is not in a file.</summary>
    private static void Place(Utf8JsonWriter w, IndexSession session, InterPackage pack, string key)
    {
        var at = unchecked((int)Metadata.ReadOptionalNumeric(pack, Str.Literal(key)));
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
