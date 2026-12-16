// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Reflection;
using System.Text;
using System.Text.Json.Nodes;

namespace Quiddity.InbuildTool;

public static partial class BrowserIndex
{
    /// <summary>The page exploring the Index as data, beside the Index's own pages.</summary>
    public const string ExplorePageName = "Explore.html";

    private sealed partial class Writer
    {
        /// <summary>
        /// The page exploring the Index as data (<c>index.json</c>): the data itself, held in
        /// the page so that it can be opened from the disk, with each place in it made a link
        /// to its line in the source pages, and the script and style which show it.
        /// </summary>
        public void ExplorePage(string json)
        {
            var data = JsonNode.Parse(json) ?? throw new InvalidDataException("index.json is empty");
            Linked(data);
            // The default encoder escapes <, > and &, so the data cannot end the script it is in
            var text = data.ToJsonString();
            var html = new StringBuilder();
            html.Append("<!DOCTYPE html>\n<html lang=\"en\"><head><meta charset=\"utf-8\">")
                .Append("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">")
                .Append("<title>Explore the Index</title>\n<link rel=\"stylesheet\" href=\"explore.css\">\n</head>\n<body>\n")
                .Append("<main id=\"explore\"><noscript>Exploring the Index needs JavaScript.</noscript></main>\n")
                .Append("<script type=\"application/json\" id=\"quiddity-index\">").Append(text).Append("</script>\n")
                .Append("<script src=\"explore.js\"></script>\n</body></html>\n");
            var page = AddNavigation(AddScript(html.ToString(), ""), "");
            Save(Path.Combine(root, ExplorePageName), page);
            Save(Path.Combine(root, "explore.js"), Asset("explore.js"));
            Save(Path.Combine(root, "explore.css"), Asset("explore.css"));
        }

        /// <summary>
        /// Each place in the data, a file's full path and a line, becomes the file's name, the
        /// line, and a link to the line in the source pages (null if the file is not there).
        /// </summary>
        private void Linked(JsonNode? node)
        {
            switch (node)
            {
                case JsonObject o:
                    foreach (var (key, value) in o.ToList())
                    {
                        if (key == "place" && value is JsonObject place && (string?)place["file"] is { } file && place["line"] is { } line)
                        {
                            var page = SourcePage(file);
                            o[key] = new JsonObject
                            {
                                ["file"] = Path.GetFileName(file),
                                ["line"] = line.DeepClone(),
                                ["href"] = page is null ? null : "Source/" + Escape(page) + "#line" + line.ToJsonString(),
                            };
                        }
                        else Linked(value);
                    }
                    break;
                case JsonArray a:
                    foreach (var item in a) Linked(item);
                    break;
            }
        }

        private static string Asset(string name)
        {
            using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Quiddity.InbuildTool.Explore." + name)
                ?? throw new InvalidOperationException($"the browser Index's {name} is missing from the program");
            using var reader = new StreamReader(stream, Encoding.UTF8);
            return reader.ReadToEnd();
        }
    }
}
