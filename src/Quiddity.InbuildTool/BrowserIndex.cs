// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace Quiddity.InbuildTool;

/// <summary>
/// A copy of a project's Index which any web browser can show, with no Inform app around
/// it: the work of <c>inbuild -browser-index</c>, which upstream does not have.
/// </summary>
/// <remarks>
/// The compiler writes the Index for the Inform apps, and its pages lean on them: images
/// are <c>inform:/doc_images/...</c> and the like, which only an app can find; links to
/// the source are <c>source:story.ni#line12</c>, to the manuals <c>inform:/wi_3_2.html</c>
/// and to an extension's documentation <c>inform://Extensions/Documentation/...</c>; and
/// the paste buttons call the app through <c>window.Project</c>. The copy leaves the
/// compiler's own Index as it is, and in its pages points each of those at an ordinary
/// file: the images it uses, copied beside it; a page for each source file, by line; the
/// project's extension pages, copied and changed the same way; and a copy of the manuals,
/// changed the same way and shared by every project, which is made the first time it is
/// needed. A small script stands in for <c>window.Project</c>: a paste button copies its
/// text, to be pasted into the source.
/// </remarks>
public static partial class BrowserIndex
{
    /// <summary>The name of the copy, in the project's materials folder.</summary>
    public const string FolderName = "Browser Index";

    /// <summary>The reports of the Index, in the order the apps show them.</summary>
    private static readonly string[] Reports =
        ["Welcome", "Contents", "Actions", "Kinds", "Phrasebook", "Rules", "Scenes", "World"];

    /// <summary>The image families of Inform's Imagery folder, referred to as <c>inform:/family/...</c>.</summary>
    private static readonly string[] ImageFamilies =
        ["doc_images", "map_icons", "scene_icons", "bg_images", "outcome_images"];

    private static readonly Regex ImageLink = new(
        @"inform:/(" + string.Join("|", ImageFamilies) + @")/([^""'\s>)]+)", RegexOptions.CultureInvariant);

    /// <summary>An image named with no family, as the manuals' scripts name some: one of the doc_images.</summary>
    private static readonly Regex BareImageLink = new(
        @"inform:/([A-Za-z0-9_]+\.(?:png|jpg|gif))", RegexOptions.CultureInvariant);

    private static readonly Regex ManualLink = new(
        @"inform:/((?:wi|rb)_[0-9]+_[0-9]+\.html|R?doc[0-9]+\.html|index\.html)(#[^""'\s>]*)?",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly Regex IndexExtensionLink = new(
        @"inform://Extensions/Documentation/([^/""'\s>]+)/([^/""'\s>]+)\.html(#[^""'\s>]*)?",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly Regex MaterialsExtensionLink = new(
        @"inform:/Extensions/Reserved/Documentation/([^""'\s>#]+)(#[^""'\s>]*)?",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly Regex SourceLink = new(
        @"source:([^""'#>]+)#line([0-9]+)", RegexOptions.CultureInvariant);

    private static readonly Regex Head = new("<head[^>]*>", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly Regex Body = new("<body[^>]*>", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>Where the manuals for browsers are kept, shared by every project; settable for tests.</summary>
    public static string ManualsFolder { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Quiddity", "Browser Manuals");

    /// <summary>
    /// Where the sources of the manuals and Inform's images are: <c>Resources</c> beside the
    /// program; settable for tests.
    /// </summary>
    public static string ResourcesFolder { get; set; } = Path.Combine(AppContext.BaseDirectory, "Resources");

    /// <summary>
    /// Writes the copy of the Index of the project at <paramref name="project"/> (the
    /// <c>.inform</c> folder) into <c>Browser Index</c> in its materials folder,
    /// <paramref name="materials"/>, replacing any copy there, and returns its front page.
    /// </summary>
    /// <param name="makeManuals">
    /// Makes the manuals' pages, as the apps have them, into a folder which exists; or null
    /// for none, when manual links go nowhere.
    /// </param>
    public static string Write(string project, string materials, Action<string>? makeManuals) =>
        Write(project, materials, ResourcesFolder, makeManuals);

    /// <summary>
    /// Writes the copy as <see cref="Write(string, string, Action{string}?)"/> does, with the
    /// sources of the manuals and Inform's images in <paramref name="resources"/>.
    /// </summary>
    public static string Write(string project, string materials, string resources, Action<string>? makeManuals) =>
        Write(project, materials, resources, makeManuals, ManualsFolder);

    /// <summary>
    /// Writes the copy as <see cref="Write(string, string, string, Action{string}?)"/> does, with
    /// the manuals for browsers kept in <paramref name="manualsFolder"/>.
    /// </summary>
    public static string Write(string project, string materials, string resources, Action<string>? makeManuals, string manualsFolder)
    {
        var index = Path.Combine(project, "Index");
        if (!File.Exists(Path.Combine(index, "Welcome.html")))
            throw new InvalidOperationException("the project has no Index yet: build it first");
        var destination = Path.Combine(materials, FolderName);
        var fresh = destination + ".new";
        if (Directory.Exists(fresh)) Directory.Delete(fresh, true);
        Directory.CreateDirectory(fresh);

        var manuals = makeManuals is null ? null : Manuals(resources, makeManuals, manualsFolder);
        var writer = new Writer(fresh, resources, Path.Combine(project, "Source"), manuals,
            Path.Combine(materials, "Extensions", "Reserved", "Documentation"));
        // The Index as data, explored on a page of its own, if the compiler wrote it
        var data = Path.Combine(index, "index.json");
        writer.Exploring = File.Exists(data);
        foreach (var page in Directory.EnumerateFiles(index, "*.html", SearchOption.AllDirectories))
            writer.IndexPage(page, Path.GetRelativePath(index, page));
        if (writer.Exploring) writer.ExplorePage(File.ReadAllText(data));
        writer.Finish();
        File.WriteAllText(Path.Combine(fresh, "index.html"), Redirect("Welcome.html"));

        if (Directory.Exists(destination)) Directory.Delete(destination, true);
        Directory.Move(fresh, destination);
        return Path.Combine(destination, "index.html");
    }

    /// <summary>
    /// The folder of the manuals for browsers, <paramref name="folder"/>, made now if they have
    /// not been for this version and these sources; null if their sources are not in
    /// <paramref name="resources"/>. Their front page is <c>index.html</c>.
    /// </summary>
    /// <param name="resources">The folder holding the manuals' sources (<c>Documentation</c>) and Inform's images.</param>
    /// <param name="makeManuals">Makes the manuals' pages, as the apps have them, into a folder which exists.</param>
    /// <param name="folder">Where the manuals for browsers are kept.</param>
    public static string? Manuals(string resources, Action<string> makeManuals, string folder)
    {
        var set = Path.Combine(resources, "Documentation");
        var manual = Path.Combine(set, "Writing with Inform.md");
        if (!File.Exists(manual)) return null;
        var stamp = (typeof(BrowserIndex).Assembly.GetName().Version?.ToString() ?? "") + " " +
                    File.GetLastWriteTimeUtc(manual).Ticks.ToString(CultureInfo.InvariantCulture);
        var stampFile = Path.Combine(folder, "quiddity-browser-manuals.txt");
        if (File.Exists(stampFile) && File.ReadAllText(stampFile) == stamp) return folder;

        var fresh = folder + ".new";
        if (Directory.Exists(fresh)) Directory.Delete(fresh, true);
        Directory.CreateDirectory(fresh);
        makeManuals(fresh);
        if (!File.Exists(Path.Combine(fresh, "index.html")))
            throw new InvalidOperationException("the manuals could not be made");
        var writer = new Writer(fresh, resources, null, fresh, null);
        foreach (var page in Directory.GetFiles(fresh, "*.html"))
            writer.ManualPage(page);
        writer.Finish();
        File.WriteAllText(Path.Combine(fresh, Path.GetFileName(stampFile)), stamp);
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
        Directory.Move(fresh, folder);
        return folder;
    }

    private static string Redirect(string to) =>
        $"<!DOCTYPE html>\n<html><head><meta charset=\"utf-8\"><meta http-equiv=\"refresh\" content=\"0; url={to}\"><title>Index</title></head>" +
        $"<body><a href=\"{to}\">Index</a></body></html>\n";

    /// <summary>Changes pages for a browser, and copies or writes what they then refer to.</summary>
    private sealed partial class Writer(string root, string resources, string? sourceFolder, string? manuals, string? extensionPages)
    {
        /// <summary>Whether there is a page exploring the Index as data, which the bar links to.</summary>
        public bool Exploring { get; set; }

        private readonly HashSet<string> images = new(StringComparer.Ordinal);
        private readonly Dictionary<string, string> sourcePages = new(StringComparer.Ordinal);
        private readonly HashSet<string> extensionsCopied = new(StringComparer.OrdinalIgnoreCase);
        private readonly Queue<string> extensionsToCopy = new();
        private string[]? manualPages;

        /// <summary>A page of the Index, at <paramref name="relative"/> within it.</summary>
        public void IndexPage(string file, string relative)
        {
            var prefix = Prefix(relative);
            var html = Change(File.ReadAllText(file), prefix);
            html = AddScript(html, prefix);
            html = AddNavigation(html, prefix);
            Save(Path.Combine(root, relative), html);
        }

        /// <summary>A page of the manuals, changed where it is.</summary>
        public void ManualPage(string file) =>
            File.WriteAllText(file, AddScript(Change(File.ReadAllText(file), ""), ""));

        /// <summary>Copies what the pages refer to: extension pages, images, sources, and the script.</summary>
        public void Finish()
        {
            while (extensionsToCopy.TryDequeue(out var page))
            {
                var prefix = Prefix(Path.Combine("Extensions", page));
                var html = Change(File.ReadAllText(Path.Combine(extensionPages!, page)), prefix);
                Save(Path.Combine(root, "Extensions", page), AddScript(html, prefix));
            }
            foreach (var image in images)
            {
                var from = Path.Combine(resources, "Imagery", image);
                if (File.Exists(from)) Copy(from, Path.Combine(root, "images", image));
            }
            Save(Path.Combine(root, "quiddity-browser.js"), Script);
        }

        /// <summary>From a page at <paramref name="relative"/> back up to the root.</summary>
        private static string Prefix(string relative) =>
            string.Concat(Enumerable.Repeat("../", relative.Count(c => c is '/' or '\\')));

        private string Change(string html, string prefix)
        {
            html = ImageLink.Replace(html, m =>
            {
                var image = m.Groups[1].Value + "/" + m.Groups[2].Value;
                images.Add(image);
                return prefix + "images/" + image;
            });
            html = BareImageLink.Replace(html, m =>
            {
                var image = "doc_images/" + m.Groups[1].Value;
                if (!File.Exists(Path.Combine(resources, "Imagery", image))) return m.Value;
                images.Add(image);
                return prefix + "images/" + image;
            });
            html = ManualLink.Replace(html, m =>
            {
                var page = manuals is null ? null : ManualPageNamed(m.Groups[1].Value);
                if (page is null) return "#";
                // Within the manuals, as they link to each other; from elsewhere, where they are
                return (manuals == root ? prefix + page : FileUri(Path.Combine(manuals!, page))) + m.Groups[2].Value;
            });
            html = IndexExtensionLink.Replace(html, m =>
            {
                var page = ExtensionFrontPage(Unescape(m.Groups[1].Value), Unescape(m.Groups[2].Value));
                return page is null ? "#" : prefix + "Extensions/" + Escape(page) + m.Groups[3].Value;
            });
            html = MaterialsExtensionLink.Replace(html, m =>
            {
                var page = ExtensionPage(Unescape(m.Groups[1].Value));
                return page is null ? "#" : prefix + "Extensions/" + Escape(page) + m.Groups[2].Value;
            });
            html = SourceLink.Replace(html, m =>
            {
                var page = SourcePage(Unescape(m.Groups[1].Value));
                return page is null ? "#" : prefix + "Source/" + Escape(page) + "#line" + m.Groups[2].Value;
            });
            return html;
        }

        /// <summary>The page of the manuals a link names, as it is named on disk.</summary>
        private string? ManualPageNamed(string name)
        {
            manualPages ??= Directory.GetFiles(manuals!, "*.html").Select(Path.GetFileName).OfType<string>()
                .Order(StringComparer.Ordinal).ToArray();
            var older = Regex.Match(name, "^(R?)doc([0-9]+)\\.html$", RegexOptions.IgnoreCase);
            if (older.Success)
            {
                // The Nth section of a manual, in reading order
                var book = older.Groups[1].Value.Length > 0 ? "RB_" : "WI_";
                var sections = manualPages.Where(p => p.StartsWith(book, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(p => SectionKey(p)).ToArray();
                var n = int.Parse(older.Groups[2].Value, CultureInfo.InvariantCulture);
                return n >= 1 && n <= sections.Length ? sections[n - 1] : null;
            }
            return manualPages.FirstOrDefault(p => p == name) ??
                   manualPages.FirstOrDefault(p => string.Equals(p, name, StringComparison.OrdinalIgnoreCase));
        }

        private static (int, int) SectionKey(string page)
        {
            var m = Regex.Match(page, "_([0-9]+)_([0-9]+)\\.html$");
            return m.Success
                ? (int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture))
                : (0, 0);
        }

        /// <summary>An extension's front page, Author/Title-vN/index.html or Author/Title/index.html.</summary>
        private string? ExtensionFrontPage(string author, string title)
        {
            if (extensionPages is null) return null;
            var folder = Path.Combine(extensionPages, author);
            if (!Directory.Exists(folder)) return null;
            var match = Directory.GetDirectories(folder)
                .Select(Path.GetFileName).OfType<string>()
                .Where(d => string.Equals(d, title, StringComparison.OrdinalIgnoreCase) ||
                            d.StartsWith(title + "-v", StringComparison.OrdinalIgnoreCase))
                .Order(StringComparer.Ordinal)
                .FirstOrDefault(d => File.Exists(Path.Combine(folder, d, "index.html")));
            return match is null ? null : ExtensionPage(author + "/" + match + "/index.html");
        }

        /// <summary>A page of the project's extension pages, copied with the rest.</summary>
        private string? ExtensionPage(string page)
        {
            if (extensionPages is null) return null;
            var file = Path.GetFullPath(Path.Combine(extensionPages, page));
            var relative = Path.GetRelativePath(extensionPages, file);
            if (relative.StartsWith("..", StringComparison.Ordinal) || Path.IsPathRooted(relative) || !File.Exists(file)) return null;
            relative = relative.Replace('\\', '/');
            if (extensionsCopied.Add(relative))
            {
                if (relative.EndsWith(".html", StringComparison.OrdinalIgnoreCase)) extensionsToCopy.Enqueue(relative);
                else Copy(file, Path.Combine(root, "Extensions", relative));
            }
            return relative;
        }

        /// <summary>The page showing a source file, written the first time it is needed.</summary>
        private string? SourcePage(string path)
        {
            if (sourceFolder is null) return null;
            var file = Path.IsPathRooted(path) ? path : Path.Combine(sourceFolder, path);
            if (!File.Exists(file)) return null;
            file = Path.GetFullPath(file);
            if (sourcePages.TryGetValue(file, out var known)) return known;
            var name = Path.GetFileName(file);
            // A file of a directory extension is named with the extension, as in
            // "Standard Rules - Contents.w"
            for (var folder = Path.GetDirectoryName(file); folder is not null; folder = Path.GetDirectoryName(folder))
            {
                if (folder.EndsWith(".i7xd", StringComparison.OrdinalIgnoreCase))
                {
                    var extension = Path.GetFileNameWithoutExtension(folder);
                    if (!string.Equals(extension + ".i7x", name, StringComparison.OrdinalIgnoreCase)) name = extension + " - " + name;
                    break;
                }
            }
            var page = name + ".html";
            for (var n = 2; sourcePages.ContainsValue(page); n++) page = $"{name} ({n}).html";
            sourcePages[file] = page;
            Save(Path.Combine(root, "Source", page), SourceHtml(name, File.ReadAllLines(file)));
            return page;
        }

        private static string SourceHtml(string name, string[] lines)
        {
            var html = new StringBuilder();
            html.Append("<!DOCTYPE html>\n<html><head><meta charset=\"utf-8\"><title>")
                .Append(WebUtility.HtmlEncode(name))
                .Append("</title>\n<style>\n")
                .Append("body { margin: 0; font-family: Georgia, serif; }\n")
                .Append("h1 { font-size: 1.2em; margin: 0; padding: 0.6em 1em; background: #eee; }\n")
                .Append("table { border-collapse: collapse; width: 100%; }\n")
                .Append("td { padding: 0 0.6em; vertical-align: top; white-space: pre-wrap; }\n")
                .Append("td.n { color: #999; text-align: right; user-select: none; font-family: monospace; }\n")
                .Append("tr:target { background: #fff3b0; }\n")
                .Append("</style></head><body>\n<h1>")
                .Append(WebUtility.HtmlEncode(name))
                .Append("</h1>\n<table>\n");
            for (var i = 0; i < lines.Length; i++)
            {
                var n = (i + 1).ToString(CultureInfo.InvariantCulture);
                html.Append("<tr id=\"line").Append(n).Append("\"><td class=\"n\">").Append(n)
                    .Append("</td><td>").Append(WebUtility.HtmlEncode(lines[i].Replace("\t", "    ", StringComparison.Ordinal)))
                    .Append("</td></tr>\n");
            }
            html.Append("</table>\n</body></html>\n");
            return html.ToString();
        }

        private static string AddScript(string html, string prefix)
        {
            var tag = $"<script src=\"{prefix}quiddity-browser.js\"></script>";
            var head = Head.Match(html);
            return head.Success ? html.Insert(head.Index + head.Length, tag) : tag + html;
        }

        private string AddNavigation(string html, string prefix)
        {
            var bar = new StringBuilder("<div class=\"quiddity-browser-bar\">");
            foreach (var report in Reports)
                bar.Append($"<a href=\"{prefix}{report}.html\">{report}</a>");
            if (Exploring) bar.Append($"<a href=\"{prefix}{ExplorePageName}\">Explore</a>");
            bar.Append("</div>");
            var body = Body.Match(html);
            return body.Success ? html.Insert(body.Index + body.Length, bar.ToString()) : html;
        }

        private static void Save(string file, string text)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, text);
        }

        private static void Copy(string from, string to)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(to)!);
            File.Copy(from, to, true);
        }

        private static string FileUri(string file) => new Uri(Path.GetFullPath(file)).AbsoluteUri;

        private static string Unescape(string s) => Uri.UnescapeDataString(s);

        private static string Escape(string relative) =>
            string.Join('/', relative.Split('/').Select(Uri.EscapeDataString));
    }

    /// <summary>
    /// Stands in for the Inform app around the pages: a paste button copies its text, and the
    /// buttons which would change the project say that they need an app. It also styles the
    /// bar of links to the Index's reports.
    /// </summary>
    private const string Script = """
        (function () {
          function decode(code) {
            return String(code).replace(/\[=0x([0-9A-Fa-f]{4})=\]/g, function (_, hex) {
              return String.fromCharCode(parseInt(hex, 16));
            });
          }
          function say(text) {
            var note = document.createElement("div");
            note.textContent = text;
            note.style.cssText = "position:fixed;bottom:1em;left:50%;transform:translateX(-50%);" +
              "background:#333;color:#fff;padding:0.6em 1em;border-radius:4px;font:14px sans-serif;z-index:9999";
            document.body.appendChild(note);
            setTimeout(function () { note.remove(); }, 2500);
          }
          function copy(text) {
            function fallback() {
              var area = document.createElement("textarea");
              area.value = text;
              document.body.appendChild(area);
              area.select();
              try { document.execCommand("copy"); } catch (e) {}
              area.remove();
            }
            if (navigator.clipboard && navigator.clipboard.writeText) {
              navigator.clipboard.writeText(text).catch(fallback);
            } else {
              fallback();
            }
          }
          var needsApp = function () { say("That needs an Inform app, or Quiddity's IDE."); return false; };
          window.Project = {
            selectView: function () {},
            pasteCode: function (code) { copy(decode(code)); say("Copied: paste it into your source."); },
            install: needsApp, uninstall: needsApp, modernise: needsApp, test: needsApp, openFile: needsApp,
            confirmAction: needsApp
          };
          var style = document.createElement("style");
          style.textContent = ".quiddity-browser-bar{font:14px sans-serif;padding:0.4em 0.6em;background:#eee;" +
            "border-bottom:1px solid #ccc}.quiddity-browser-bar a{margin-right:1em}";
          document.head.appendChild(style);
        })();

        """;
}
