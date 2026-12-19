// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

namespace Quiddity.Cosm;

/// <summary>
/// Serves Inform's pages (the manuals, a project's Index, and the images they share) to the
/// IDE's browser views over HTTP on the loopback address, so that every platform's browser
/// engine (WebView2, WKWebView, WebKitGTK) sees the same ordinary web pages, rather than
/// local files, which each engine restricts in its own way.
///
/// The pages refer to their images through the Inform apps' own scheme
/// (<c>inform:/doc_images/...</c>), which no browser engine can be taught to load here, so
/// each page is rewritten as it is served to find them on this server, as are the pictures some
/// pages link as local files (<c>file://...</c>, as inblorb's report on a release shows its
/// cover), which a page served over HTTP cannot load; and a small script is
/// put ahead of the page's own, giving them the apps' <c>window.Project</c>, whose calls (such
/// as <c>pasteCode</c>, behind the manuals' paste buttons) come back to the IDE as messages.
/// Every address begins with a secret, so that no other program on the machine can read
/// the project's files through it.
/// </summary>
public sealed partial class PageServer : IDisposable
{
    private readonly TcpListener listener = new(IPAddress.Loopback, 0);
    private readonly string secret = Convert.ToHexStringLower(System.Security.Cryptography.RandomNumberGenerator.GetBytes(16));
    private readonly Dictionary<string, string> roots = new(StringComparer.Ordinal);
    private readonly CancellationTokenSource stopping = new();
    private readonly Lock gate = new();

    public PageServer()
    {
        listener.Start();
        _ = Task.Run(AcceptAsync);
    }

    /// <summary>The size pages are shown at, in percent: set on each as it is served.</summary>
    public int Zoom { get; set; } = 100;

    /// <summary>
    /// The script which shows a page at a size, in percent: zoomed, and narrowed by as much,
    /// so that, as with a browser's own zoom, it still fits the view and its text rewraps.
    /// </summary>
    public static string ZoomScript(int percent)
    {
        var culture = System.Globalization.CultureInfo.InvariantCulture;
        var width = percent == 100 ? "" : (10000.0 / percent).ToString("0.###", culture) + "vw";
        return string.Create(culture, $"(function (s) {{ s.zoom = \"{percent}%\"; s.width = \"{width}\"; }})(document.documentElement.style);");
    }

    /// <summary>The address of the server: <c>http://127.0.0.1:PORT/SECRET/</c>.</summary>
    public Uri Base => new($"http://127.0.0.1:{((IPEndPoint)listener.LocalEndpoint).Port}/{secret}/");

    /// <summary>Serves a folder under a name: its files are then at <c>Base/name/...</c>.</summary>
    public void Mount(string name, string folder)
    {
        lock (gate) roots[name] = Path.GetFullPath(folder);
    }

    /// <summary>The address of a file of a mounted folder, by its path within it.</summary>
    public Uri Address(string name, string page) => new(Base, name + "/" + page.TrimStart('/'));

    /// <summary>The mounted folder and path within it of an address of this server; null if it is not one.</summary>
    public (string Name, string Page)? Find(Uri address)
    {
        if (!Base.IsBaseOf(address)) return null;
        var relative = Uri.UnescapeDataString(Base.MakeRelativeUri(address).OriginalString);
        var hash = relative.IndexOfAny(['#', '?']);
        if (hash >= 0) relative = relative[..hash];
        var slash = relative.IndexOf('/', StringComparison.Ordinal);
        return slash < 0 ? null : (relative[..slash], relative[(slash + 1)..]);
    }

    private async Task AcceptAsync()
    {
        while (!stopping.IsCancellationRequested)
        {
            TcpClient client;
            try
            {
                client = await listener.AcceptTcpClientAsync(stopping.Token).ConfigureAwait(false);
            }
            catch (Exception e) when (e is OperationCanceledException or ObjectDisposedException or SocketException)
            {
                return;
            }
            _ = Task.Run(() => ServeAsync(client));
        }
    }

    private async Task ServeAsync(TcpClient client)
    {
        using (client)
        {
            try
            {
                var stream = client.GetStream();
                var request = await ReadRequestAsync(stream).ConfigureAwait(false);
                if (request is null) return;
                var (status, type, body) = Respond(request);
                var head = $"HTTP/1.1 {(int)status} {status}\r\nContent-Type: {type}\r\nContent-Length: {body.Length}\r\n" +
                           "Cache-Control: no-store\r\nConnection: close\r\n\r\n";
                await stream.WriteAsync(Encoding.ASCII.GetBytes(head)).ConfigureAwait(false);
                await stream.WriteAsync(body).ConfigureAwait(false);
            }
            catch (Exception e) when (e is IOException or SocketException or ObjectDisposedException)
            {
            }
        }
    }

    /// <summary>The path of a GET request, read up to the end of its headers.</summary>
    private static async Task<string?> ReadRequestAsync(NetworkStream stream)
    {
        var buffer = new byte[8192];
        var length = 0;
        while (length < buffer.Length)
        {
            var read = await stream.ReadAsync(buffer.AsMemory(length)).ConfigureAwait(false);
            if (read == 0) return null;
            length += read;
            if (buffer.AsSpan(0, length).IndexOf("\r\n\r\n"u8) >= 0) break;
        }
        var line = Encoding.ASCII.GetString(buffer, 0, length).Split("\r\n")[0].Split(' ');
        return line is ["GET", var target, ..] ? target : null;
    }

    private (HttpStatusCode Status, string Type, byte[] Body) Respond(string target)
    {
        var path = target.Split('?', '#')[0];
        var prefix = "/" + secret + "/";
        if (!path.StartsWith(prefix, StringComparison.Ordinal)) return NotFound();
        var rest = Uri.UnescapeDataString(path[prefix.Length..]);
        // A picture a page links as a local file, and nothing else
        if (rest.StartsWith(LocalPicture, StringComparison.Ordinal))
        {
            var picture = rest[LocalPicture.Length..];
            var kind = Path.GetExtension(picture).ToLowerInvariant();
            return kind is ".jpg" or ".jpeg" or ".png" or ".gif" && Path.IsPathFullyQualified(picture) && File.Exists(picture)
                ? (HttpStatusCode.OK, ContentType(kind), File.ReadAllBytes(picture))
                : NotFound();
        }
        var slash = rest.IndexOf('/', StringComparison.Ordinal);
        if (slash < 0) return NotFound();
        string? root;
        lock (gate) roots.TryGetValue(rest[..slash], out root);
        if (root is null) return NotFound();
        var file = Path.GetFullPath(Path.Combine(root, rest[(slash + 1)..]));
        // Never outside the folder served
        if (!file.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal) || !File.Exists(file)) return NotFound();
        var extension = Path.GetExtension(file).ToLowerInvariant();
        if (extension is ".html" or ".htm")
            return (HttpStatusCode.OK, "text/html; charset=utf-8", Encoding.UTF8.GetBytes(Rewrite(File.ReadAllText(file), rest[..slash] is not ("play" or "skein"), rest[..slash] is not ("play" or "skein" or "i6" or "i6docs"))));
        return (HttpStatusCode.OK, ContentType(extension), File.ReadAllBytes(file));
    }

    private static (HttpStatusCode, string, byte[]) NotFound() =>
        (HttpStatusCode.NotFound, "text/plain", "Not found"u8.ToArray());

    /// <summary>A page as served: its images found on this server, and the apps' hooks and its size ahead of its own scripts.</summary>
    /// <param name="inform">Whether it is one of Inform's own pages (the manuals, the Index, the Results, the extension pages), whose dark design gets <see cref="InformDarkFixes"/>.</param>
    private string Rewrite(string html, bool zoom, bool inform)
    {
        html = ImageReference().Replace(html, m => m.Groups[1].Value + "/" + secret + "/imagery/" + m.Groups[2].Value + "/");
        html = LocalPictureReference().Replace(html, m =>
        {
            // file:///C:/... names a drive on Windows, file:///home/... a folder elsewhere
            var local = Uri.UnescapeDataString(m.Groups[2].Value);
            if (local.Length > 2 && local[0] == '/' && local[2] == ':') local = local[1..];
            return m.Groups[1].Value + "/" + secret + "/" + LocalPicture + Uri.EscapeDataString(local);
        });
        var head = HeadTag().Match(html);
        var at = head.Success ? head.Index + head.Length : 0;
        // Ahead of the page's own styles, which win but for these, which are made to outrank them
        var fixes = inform && DarkDesign().IsMatch(html)
            ? "<style>@media (prefers-color-scheme: dark) { :root:root { " + InformDarkFixes + " } }</style>"
            : "";
        // The play pane sizes its text itself, and measures it: zoom would upset its measures
        return html.Insert(at, fixes + "<script>" + BridgeScript + (zoom ? ZoomScript(Zoom) : "") + "</script>");
    }

    /// <summary>
    /// The apps' hooks, as the pages call them: each sends a message to the IDE through
    /// the browser view's <c>invokeCSharpAction</c>.
    /// </summary>
    private const string BridgeScript = """
        (function () {
          function send(message) {
            if (typeof invokeCSharpAction === "function") { invokeCSharpAction(JSON.stringify(message)); }
          }
          window.Project = { selectView: function () {} };
          ["pasteCode", "createNewProject", "install", "uninstall", "modernise", "confirmAction", "openFile", "test"].forEach(function (call) {
            window.Project[call] = function () {
              send({ type: "project", call: call, args: Array.prototype.map.call(arguments, String) });
            };
          });
        })();
        """;

    [GeneratedRegex("""(["'=(])inform:/(doc_images|map_icons|scene_icons|bg_images|outcome_images)/""", RegexOptions.CultureInvariant)]
    private static partial Regex ImageReference();

    // Served under a name no mount can have, as mounts are single words
    private const string LocalPicture = "local picture/";

    [GeneratedRegex("""(["'=(])file://((?:/?[A-Za-z]:)?/[^"'\s>)]+?\.(?:jpe?g|png|gif))(?=["'\s>)])""", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase)]
    private static partial Regex LocalPictureReference();

    /// <summary>
    /// Colors that put right Inform's dark design where it is hard to read, as the VS Code
    /// extension does (INFORM_DARK_FIXES in editors/vscode/src/common/pages.ts, which says
    /// what each is for): the banner of a manual page, dark gray so its white arrows show,
    /// with its running head light; banner links and index letters hovered over; the code
    /// of examples; and the RB and WI cues beside examples.
    /// </summary>
    private const string InformDarkFixes =
        "--documentation-duplex-paper-colour: #333333; " +
        "--documentation-nav-background-colour: #e0e0e0; " +
        "--documentation-nav-active-link-colour: #ff8080; " +
        "--index-dull-blue-colour: #a8c4ff; " +
        "--example-see-also-colour: #505050;";

    [GeneratedRegex(@"prefers-color-scheme\s*:\s*dark", RegexOptions.CultureInvariant)]
    private static partial Regex DarkDesign();

    [GeneratedRegex("<head[^>]*>", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex HeadTag();

    private static string ContentType(string extension) => extension switch
    {
        ".css" => "text/css; charset=utf-8",
        ".js" => "text/javascript; charset=utf-8",
        ".png" => "image/png",
        ".jpg" or ".jpeg" => "image/jpeg",
        ".gif" => "image/gif",
        ".svg" => "image/svg+xml",
        ".xml" => "text/xml; charset=utf-8",
        ".txt" => "text/plain; charset=utf-8",
        _ => "application/octet-stream",
    };

    public void Dispose()
    {
        stopping.Cancel();
        listener.Stop();
        stopping.Dispose();
    }
}
