// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Platform.Storage;

namespace Quiddity.Cosm;

/// <summary>
/// Shows a project's extensions, as the Inform apps and the VS Code extension do: the pages
/// which building a project writes into its <c>.materials/Extensions/Reserved/Documentation</c>,
/// listing the extensions it has and uses, with each one's documentation, and buttons to
/// install, uninstall and modernise them, and to test an extension's examples and cases.
/// <para>
/// Those buttons, and Install Extension, work in two steps, as in the apps: what would be done
/// is first reported, as a page shown here, and done only once the page's own button confirms
/// it. The reports are served from a folder of the IDE's own, beside the pages they link to.
/// </para>
/// </summary>
public sealed partial class ExtensionsPane : DockPanel, IDisposable
{
    private readonly PageServer server;
    private readonly Window owner;
    private readonly Func<bool> isBuilding;
    private readonly Func<Task<bool>> build;
    private readonly Action<string, int> showSource;
    private readonly Action<string> say;
    private readonly string reports = Path.Combine(Path.GetTempPath(), "cosm-reports-" + Guid.NewGuid().ToString("N"));
    private readonly Dictionary<string, (string? Action, string? Extension)> reported = new(StringComparer.Ordinal);
    private readonly Button home = new() { Content = "Extensions in this Project" };
    private readonly Button installFile = new() { Content = "Install Extension..." };
    private readonly Button installFolder = new() { Content = "Install Extension Folder..." };
    private readonly TextBlock notice = new() { VerticalAlignment = VerticalAlignment.Center, Opacity = 0.75 };
    private string? project;
    private string? shownReport;
    private bool working;
    private readonly Func<CompilationOptions> baseOptions;

    /// <summary>Raised when an extension has been installed, uninstalled or modernised.</summary>
    public event Action? ExtensionsChanged;

    /// <param name="server">The server of the IDE's pages, on which the extension pages are mounted as <c>extensions</c>, and the reports as <c>reports</c>.</param>
    /// <param name="owner">The window its dialogs belong to.</param>
    /// <param name="isBuilding">Whether the project is being built, when it cannot be changed.</param>
    /// <param name="build">Builds the project; true if it built.</param>
    /// <param name="showSource">Shows a line of a file.</param>
    /// <param name="say">Says how something went, in a line of the IDE's status.</param>
    /// <param name="baseOptions">The options every run starts from, as the IDE's settings make them.</param>
    public ExtensionsPane(PageServer server, Window owner, Func<bool> isBuilding, Func<Task<bool>> build,
        Action<string, int> showSource, Action<string> say, Func<CompilationOptions> baseOptions)
    {
        this.baseOptions = baseOptions;
        this.server = server;
        this.owner = owner;
        this.isBuilding = isBuilding;
        this.build = build;
        this.showSource = showSource;
        this.say = say;
        Directory.CreateDirectory(reports);
        server.Mount("reports", reports);
        home.Click += async (_, _) => await ShowHomeAsync();
        installFile.Click += async (_, _) => await InstallChosenAsync(false);
        installFolder.Click += async (_, _) => await InstallChosenAsync(true);
        var bar = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 6,
            Margin = new Thickness(8, 6),
            Children = { home, installFile, installFolder, notice },
        };
        SetDock(bar, Dock.Top);
        Children.Add(bar);
        Children.Add(View);
        View.NavigationStarted += (_, e) =>
            shownReport = e.Request is { } to && server.Find(to) is ("reports", var page) ? page : null;
    }

    /// <summary>The view the pages are shown in.</summary>
    public NativeWebView View { get; } = new();

    /// <summary>The folder of a project's extension pages.</summary>
    public static string PagesOf(string project) =>
        Path.Combine(Path.ChangeExtension(Path.TrimEndingDirectorySeparator(project), ".materials"), "Extensions", "Reserved",
            "Documentation");

    /// <summary>Shows the extensions of a project.</summary>
    public void Load(string folder)
    {
        project = folder;
        server.Mount("extensions", PagesOf(folder));
        ShowHome(false);
    }

    /// <summary>Shows the list of the project's extensions, if it has been written: when the project is built.</summary>
    /// <param name="building">Whether to build the project, if it has never been built, to write it.</param>
    private void ShowHome(bool building)
    {
        if (project is null) return;
        if (File.Exists(Path.Combine(PagesOf(project), "Extensions.html")))
        {
            notice.Text = "";
            View.Navigate(server.Address("extensions", "Extensions.html"));
        }
        else
        {
            notice.Text = building ? "" : "The list of the project's extensions is written when it is built.";
        }
    }

    private async Task ShowHomeAsync()
    {
        if (project is null) return;
        if (!File.Exists(Path.Combine(PagesOf(project), "Extensions.html")) && !await build()) return;
        ShowHome(true);
    }

    /// <summary>Shows the pages again after a build has written them anew, unless a report is shown.</summary>
    public void Reload()
    {
        if (shownReport is null) ShowHome(false);
    }

    // Links

    /// <summary>
    /// Follows a link into the project's extension pages, if it is one, showing the page:
    /// <c>inform:/Extensions/Reserved/Documentation/...</c>, as the pages link to each other;
    /// <c>inform://Extensions/Documentation/Author/Title.html</c>, as the Index links to an
    /// extension's documentation, now in <c>Author/Title-vN/</c>; or the path of a page, as
    /// the reports link to one. True if it was such a link.
    /// </summary>
    public bool Follow(string href)
    {
        if (project is null) return false;
        if (!ExtensionsLink().IsMatch(href) && !Path.IsPathFullyQualified(href) && !href.StartsWith("file:", StringComparison.OrdinalIgnoreCase))
            return false;
        var page = PageOf(href);
        if (page is null)
        {
            if (!ExtensionsLink().IsMatch(href)) return false;
            say("That extension's documentation is written when the project is built.");
            return true;
        }
        var hash = href.IndexOf('#', StringComparison.Ordinal);
        View.Navigate(new Uri(server.Address("extensions", page) + (hash >= 0 ? href[hash..] : "")));
        return true;
    }

    /// <summary>The page of the extension pages a link names, relative to their folder, if it is one of them.</summary>
    private string? PageOf(string href)
    {
        var root = PagesOf(project!);
        var link = href;
        try
        {
            link = Uri.UnescapeDataString(href);
        }
        catch (UriFormatException)
        {
        }
        var hash = link.IndexOf('#', StringComparison.Ordinal);
        if (hash >= 0) link = link[..hash];
        string? file = null;
        var materials = MaterialsLink().Match(link);
        var index = IndexLink().Match(link);
        if (materials.Success)
            file = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(root))!, materials.Groups[1].Value);
        else if (index.Success)
            file = IndexPage(root, index.Groups[1].Value, index.Groups[2].Value);
        else if (link.StartsWith("file:", StringComparison.OrdinalIgnoreCase) && Uri.TryCreate(link, UriKind.Absolute, out var uri))
            file = uri.LocalPath;
        else if (Path.IsPathFullyQualified(link))
            file = link;
        if (file is null) return null;
        var page = Path.GetRelativePath(root, Path.GetFullPath(file));
        return page.StartsWith("..", StringComparison.Ordinal) || Path.IsPathRooted(page) || !File.Exists(file)
            ? null
            : page.Replace('\\', '/');
    }

    /// <summary>The front page of an extension's documentation: Author/Title-vN/index.html, or Author/Title/index.html.</summary>
    private static string? IndexPage(string root, string author, string title)
    {
        var folder = Path.Combine(root, author);
        if (!Directory.Exists(folder)) return null;
        var found = Directory.EnumerateDirectories(folder).Select(Path.GetFileName).FirstOrDefault(e =>
            string.Equals(e, title, StringComparison.OrdinalIgnoreCase) ||
            e!.StartsWith(title + "-v", StringComparison.OrdinalIgnoreCase));
        return found is null ? null : Path.Combine(folder, found, "index.html");
    }

    /// <summary>
    /// Where a link to an example's page of its own (eg_1.html, or eg_1.html#egA) should go,
    /// when that page was not written: an extension whose documentation is in one file has
    /// its examples on the pages of their sections, each beneath an anchor egA, egB and so
    /// on, but its pages still link to eg_N.html, as upstream's do. Null if the link is to no
    /// such page, or there is a page to go to.
    /// </summary>
    public Uri? ExampleAddress(Uri request)
    {
        if (project is null || server.Find(request) is not ("extensions", var page)) return null;
        var root = PagesOf(project);
        if (File.Exists(Path.Combine(root, page))) return null;
        var m = ExamplePage().Match(page);
        if (!m.Success) return null;
        var folder = m.Groups[1].Value;
        var hash = request.Fragment.TrimStart('#');
        var insignia = hash.StartsWith("eg", StringComparison.Ordinal) && hash.Length > 2 ? hash[2..]
            : int.TryParse(m.Groups[2].Value, out var n) ? Lettered(n) : m.Groups[2].Value;
        var anchor = new Regex($"\\bid=[\"']?eg{Regex.Escape(insignia)}[\"'\\s>]");
        var where = Path.Combine(root, folder);
        if (!Directory.Exists(where)) return null;
        var found = Directory.EnumerateFiles(where, "*.html").FirstOrDefault(f => anchor.IsMatch(File.ReadAllText(f)));
        return found is null ? null : new Uri(server.Address("extensions", folder + Path.GetFileName(found)) + "#eg" + insignia);
    }

    /// <summary>The letters of the Nth example: A to Z, then 2A to 2Z, and so on.</summary>
    private static string Lettered(int n)
    {
        var p = 1;
        while (n > 26)
        {
            p++;
            n -= 26;
        }
        return (p > 1 ? p.ToString(System.Globalization.CultureInfo.InvariantCulture) : "") + (char)(64 + n);
    }

    /// <summary>
    /// The file a <c>source:</c> link of the pages names. The path is as the build was given
    /// it, so the project's own extensions may be named relative to the folder the project is
    /// in, beside its .materials folder.
    /// </summary>
    public string SourceFile(string link)
    {
        if (Path.IsPathRooted(link) || project is null) return link;
        var beside = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(project))!, link));
        return File.Exists(beside) ? beside : Path.GetFullPath(Path.Combine(project, link));
    }

    // The pages' calls

    /// <summary>A call of the pages' <c>window.Project</c> which this pane answers; false if it is not one.</summary>
    public bool Call(string call, string[] args)
    {
        switch (call)
        {
            case "install" or "uninstall" or "modernise" when args.Length > 0 && args[0].Length > 0:
                _ = ChangeAsync(call, args[0], false);
                return true;
            case "confirmAction":
                if (shownReport is not null && reported.TryGetValue(shownReport, out var asked) &&
                    asked is { Action: { } action, Extension: { } extension })
                    _ = ChangeAsync(action, extension, true);
                return true;
            case "openFile" when args.Length > 0:
                _ = OpenAsync(args[0]);
                return true;
            case "test" when args.Length > 1:
                _ = TestAsync(args[0], args[1], args.Length > 2 && args[2].Length > 0 ? args[2] : "all");
                return true;
        }
        return false;
    }

    /// <summary>Opens a file the pages name at its first line, or shows a folder in the system's file manager.</summary>
    private async Task OpenAsync(string path)
    {
        if (Directory.Exists(path))
        {
            await owner.Launcher.LaunchDirectoryInfoAsync(new DirectoryInfo(path));
        }
        else if (File.Exists(path))
        {
            showSource(path, 1);
        }
    }

    private async Task InstallChosenAsync(bool folder)
    {
        if (project is null) return;
        string? chosen;
        if (folder)
        {
            var picked = await owner.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                Title = "Install an extension folder (.i7xd)",
                AllowMultiple = false,
            });
            chosen = picked is [var f] ? f.TryGetLocalPath() : null;
        }
        else
        {
            var picked = await owner.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Install an extension (.i7x, or a zip)",
                AllowMultiple = false,
                FileTypeFilter = [new FilePickerFileType("Inform extensions") { Patterns = ["*.i7x", "*.zip"] }],
            });
            chosen = picked is [var f] ? f.TryGetLocalPath() : null;
        }
        if (chosen is not null) await ChangeAsync("install", chosen, false);
    }

    /// <summary>
    /// Installs, uninstalls or modernises an extension in the project, and shows the report:
    /// what would be done, with a button to confirm it, or, once confirmed, what was done.
    /// </summary>
    private async Task ChangeAsync(string action, string extension, bool confirmed)
    {
        if (project is null) return;
        if (working || isBuilding())
        {
            say("The project is busy: try again once it is built.");
            return;
        }
        working = true;
        var folder = project;
        try
        {
            var context = new CompilationContext(ProjectSettings.Of(folder).Options(baseOptions() with
            {
                WorkingDirectory = Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(folder)),
            }));
            var story = Story.FromProject(folder);
            var result = await Task.Run(() => action switch
            {
                "install" => context.InstallExtension(story, extension, confirmed),
                "uninstall" => context.UninstallExtension(story, extension, confirmed),
                _ => context.ModerniseExtension(story, extension, confirmed),
            });
            if (result.Report is not null) ShowReport(result.Report, confirmed ? null : action, confirmed ? null : extension);
            if (confirmed && result.Succeeded) ExtensionsChanged?.Invoke();
            else if (!result.Succeeded) say($"Quiddity could not {action} the extension: " + Tail(result.Output, "inbuild failed"));
        }
        catch (Exception e) when (e is IOException or InvalidOperationException or UnauthorizedAccessException or ArgumentException)
        {
            say($"Quiddity could not {action} the extension: " + e.Message);
        }
        finally
        {
            working = false;
        }
    }

    /// <summary>
    /// Tests, blesses, reblesses or curses an extension's examples and test cases, as the links
    /// of its documentation's testing page ask, and shows intest's report.
    /// </summary>
    private async Task TestAsync(string extension, string command, string testCase)
    {
        if (project is null) return;
        var action = command.TrimStart('-') switch
        {
            "test" => ExtensionTestAction.Test,
            "bless" => ExtensionTestAction.Bless,
            "rebless" => ExtensionTestAction.Rebless,
            "curse" => ExtensionTestAction.Curse,
            _ => (ExtensionTestAction?)null,
        };
        if (action is null) return;
        if (working || isBuilding())
        {
            say("The project is busy: try again once it is built.");
            return;
        }
        working = true;
        var what = testCase == "all" ? "all the cases" : testCase;
        var verb = command.TrimStart('-');
        say((verb == "test" ? "Testing " : verb.TrimEnd('e') + "ing ") + what + "...");
        try
        {
            var folder = project;
            var context = new CompilationContext(ProjectSettings.Of(folder).Options(baseOptions() with
            {
                WorkingDirectory = Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(folder)),
            }));
            var result = await Task.Run(() => context.TestExtension(Path.GetFullPath(extension), action.Value, testCase));
            if (result.Report is not null)
            {
                ShowReport(result.Report, null, null);
                say(result.Succeeded ? $"Done: {what}." : $"Done, with failures: {what}.");
            }
            else
            {
                say($"Quiddity could not {verb} {what}: " + Tail(result.Output, "intest failed"));
            }
        }
        catch (Exception e) when (e is IOException or InvalidOperationException or UnauthorizedAccessException or ArgumentException)
        {
            say($"Quiddity could not {verb} {what}: " + e.Message);
        }
        finally
        {
            working = false;
        }
    }

    /// <summary>Shows a report, remembering the change its button would confirm, if any.</summary>
    private void ShowReport(string html, string? action, string? extension)
    {
        var page = $"report-{reported.Count + 1}.html";
        File.WriteAllText(Path.Combine(reports, page), html);
        reported[page] = (action, extension);
        View.Navigate(server.Address("reports", page));
    }

    private static string Tail(string output, string otherwise)
    {
        var text = string.Join('\n', output.Trim().Split('\n').TakeLast(8)).Trim();
        return text.Length > 0 ? text : otherwise;
    }

    public void Dispose()
    {
        try
        {
            Directory.Delete(reports, true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }

    [GeneratedRegex(@"^inform:/+Extensions/", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ExtensionsLink();

    [GeneratedRegex(@"^inform:/Extensions/(.+)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex MaterialsLink();

    [GeneratedRegex(@"^inform://Extensions/Documentation/([^/]+)/([^/]+)\.html$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex IndexLink();

    [GeneratedRegex(@"^(.*/)?eg_([^/]+)\.html$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ExamplePage();
}
