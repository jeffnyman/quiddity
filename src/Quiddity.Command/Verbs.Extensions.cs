// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Net;
using System.Text.RegularExpressions;

namespace Quiddity.Command;

internal static partial class Verbs
{
    // extension

    public static int Extension(IReadOnlyList<string> args, CommandConsole console, CancellationToken cancellationToken)
    {
        if (args.Count == 0 || args[0].StartsWith('-'))
            throw new UsageException("Say what to do with an extension: install, uninstall, modernize or test.");
        var action = args[0];
        var rest = args.Skip(1).ToList();
        return action switch
        {
            "install" or "uninstall" or "modernize" => ChangeExtension(action, rest, console),
            "test" => TestExtension(rest, console, cancellationToken),
            _ => throw new UsageException($"There's no \"extension {action}\": it can be install, uninstall, modernize or test."),
        };
    }

    /// <summary>
    /// Installs, uninstalls or modernizes an extension in a project, as the Inform apps do: says
    /// what would be done, asks whether to go ahead (unless told to with --yes), and does it.
    /// </summary>
    private static int ChangeExtension(string action, IReadOnlyList<string> args, CommandConsole console)
    {
        var a = Arguments.Parse(args, ["yes"], []);
        NoPassedOn(a);
        if (a.Positional.Count == 0) throw new UsageException($"Say which extension to {action}.");
        if (a.Positional.Count > 2) throw new UsageException("Give an extension and, at most, a project.");
        var target = Target.Resolve(a.Positional.Count == 2 ? a.Positional[1] : null, console.WorkingDirectory, TargetKind.Project);
        var extension = action == "install"
            ? Path.GetFullPath(a.Positional[0], console.WorkingDirectory)
            : InstalledExtension(a.Positional[0], target, console);
        if (action == "install" && !File.Exists(extension) && !Directory.Exists(extension))
            return console.Fail($"There's no extension at {Shown(console, extension)}.");

        var context = new CompilationContext(ProjectSettings.Of(target.Path).Options(console.BaseOptions));
        var story = Story.FromProject(target.Path);
        ExtensionResult Run(bool confirmed) => action switch
        {
            "install" => context.InstallExtension(story, extension, confirmed),
            "uninstall" => context.UninstallExtension(story, extension, confirmed),
            _ => context.ModerniseExtension(story, extension, confirmed),
        };

        var asked = Run(false);
        var question = asked.Report is { } page ? ConfirmButton().Match(page) : Match.Empty;
        var go = a.Has("yes");
        // Told to go ahead, only what was done is said, unless it can't be done
        if (!go || !asked.Succeeded || !question.Success)
            WriteReport(asked.Report is { } shown ? ClickBelow().Replace(ConfirmButton().Replace(shown, ""), "") : null, asked.Output, console);
        if (!asked.Succeeded || !question.Success) return asked.Succeeded ? Program.Succeeded : Program.StoryFailed;
        if (!go)
        {
            console.Output.WriteLine();
            console.Output.Write(ReportText(question.Groups["text"].Value) + "? [y/N] ");
            console.Output.Flush();
            var answer = console.Input.ReadLine();
            if (answer is null) console.Output.WriteLine();
            go = answer?.Trim().ToLowerInvariant() is "y" or "yes";
            if (!go)
            {
                console.Output.WriteLine(answer is null ? "Nothing was changed: give --yes to go ahead without being asked." : "Nothing was changed.");
                return Program.Succeeded;
            }
        }
        var done = Run(true);
        if (!a.Has("yes")) console.Output.WriteLine();
        WriteReport(done.Report, done.Output, console);
        return done.Succeeded ? Program.Succeeded : Program.StoryFailed;
    }

    /// <summary>
    /// Tests an extension's examples and test cases, or blesses, reblesses or curses them, as the
    /// Inform apps do from its documentation, writing intest's report.
    /// </summary>
    private static int TestExtension(IReadOnlyList<string> args, CommandConsole console, CancellationToken cancellationToken)
    {
        var a = Arguments.Parse(args, ["bless", "rebless", "curse"], []);
        NoPassedOn(a);
        if (a.Positional.Count == 0) throw new UsageException("Say which extension to test.");
        if (a.Positional.Count > 2) throw new UsageException("Give an extension and, at most, one case.");
        var chosen = new[] { "bless", "rebless", "curse" }.Where(a.Has).ToList();
        if (chosen.Count > 1) throw new UsageException("Give only one of --bless, --rebless and --curse.");
        var action = chosen.FirstOrDefault() switch
        {
            "bless" => ExtensionTestAction.Bless,
            "rebless" => ExtensionTestAction.Rebless,
            "curse" => ExtensionTestAction.Curse,
            _ => ExtensionTestAction.Test,
        };
        var given = Path.GetFullPath(a.Positional[0], console.WorkingDirectory);
        string extension;
        if (Directory.Exists(given))
        {
            extension = given;
        }
        else
        {
            var target = Target.Resolve(null, console.WorkingDirectory, TargetKind.Project);
            extension = InstalledExtension(a.Positional[0], target, console);
        }
        if (!extension.EndsWith(".i7xd", StringComparison.OrdinalIgnoreCase) || !Directory.Exists(extension))
            return console.Fail($"Only an extension in directory format (.i7xd) has tests: {Shown(console, extension)} isn't one. " +
                "\"quiddity extension modernize\" converts an .i7x file.");
        var options = console.BaseOptions with { WorkingDirectory = Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(extension)) };
        console.Progress("Testing " + Path.GetFileNameWithoutExtension(extension));
        var result = new CompilationContext(options).TestExtension(extension, action,
            a.Positional.Count == 2 ? a.Positional[1] : "all", cancellationToken);
        console.EndProgress();
        WriteReport(result.Report, result.Output, console);
        // intest succeeds when it has run every case, though some failed; each failure is marked
        var failed = result.Report?.Contains("&#x274C;", StringComparison.Ordinal) == true;
        return result.Succeeded && !failed ? Program.Succeeded : Program.StoryFailed;
    }

    /// <summary>
    /// An extension installed in a project: a path to it, or its name, as "Title by Author" or
    /// "Author/Title", found in the project's materials folder.
    /// </summary>
    private static string InstalledExtension(string given, Target project, CommandConsole console)
    {
        var path = Path.GetFullPath(given, console.WorkingDirectory);
        if (File.Exists(path) || Directory.Exists(path)) return path;
        var folder = Path.Combine(MaterialsOf(project), "Extensions");
        var by = ByAuthor().Match(given);
        var (author, title) = by.Success ? (by.Groups["author"].Value, by.Groups["title"].Value)
            : given.Split('/', '\\') is [var first, var second] ? (first, second) : ("", "");
        if (author.Length > 0 && Directory.Exists(folder))
        {
            var authors = Directory.EnumerateDirectories(folder)
                .Where(d => string.Equals(Path.GetFileName(d), author.Trim(), StringComparison.OrdinalIgnoreCase));
            foreach (var each in authors)
            {
                var found = Directory.EnumerateFileSystemEntries(each).FirstOrDefault(e =>
                    string.Equals(Versioned().Replace(Path.GetFileNameWithoutExtension(e), ""), title.Trim(), StringComparison.OrdinalIgnoreCase) &&
                    Path.GetExtension(e).ToLowerInvariant() is ".i7x" or ".i7xd");
                if (found is not null) return found;
            }
        }
        throw new UsageException($"There's no extension \"{given}\" in {Shown(console, folder)}: give its path, " +
            "or its name, as \"Title by Author\".");
    }

    /// <summary>The version an installed extension's name ends with: Locksmith-v14.i7x.</summary>
    [GeneratedRegex(@"-v\d[\w.]*$")]
    private static partial Regex Versioned();

    [GeneratedRegex(@"^(?<title>.+?)\s+by\s+(?<author>.+)$", RegexOptions.IgnoreCase)]
    private static partial Regex ByAuthor();

    /// <summary>The button of a report that asks to go ahead, and its text.</summary>
    [GeneratedRegex(@"<a href='javascript:project\(\)\.confirmAction\(\)'>\s*<button[^>]*>(?<text>.*?)</button>\s*</a>", RegexOptions.Singleline)]
    private static partial Regex ConfirmButton();

    /// <summary>The paragraph of a report that asks for its button to be clicked, which the question replaces.</summary>
    [GeneratedRegex(@"<p>[^<]*click the button below.*?</p>", RegexOptions.Singleline | RegexOptions.IgnoreCase)]
    private static partial Regex ClickBelow();

    // index

    public static int Index(IReadOnlyList<string> args, CommandConsole console)
    {
        var a = Arguments.Parse(args, ["browser", "no-open"], []);
        NoPassedOn(a);
        if (!a.Has("browser")) throw new UsageException("Say which Index to make: --browser makes one for a web browser.");
        var target = Target.Resolve(a.OneTarget(), console.WorkingDirectory, TargetKind.Project);
        if (!File.Exists(Path.Combine(target.Path, "Index", "Welcome.html")))
            return console.Fail("The project has no Index yet: build it first, with \"quiddity build\".");
        console.Progress("Writing the Index for a browser");
        string page;
        try
        {
            page = new CompilationContext(console.BaseOptions).WriteBrowserIndex(target.Path, console.ResourcesDirectory, console.ManualsFolder);
        }
        catch (InvalidOperationException e)
        {
            console.EndProgress();
            return console.Fail(e.Message);
        }
        console.EndProgress();
        console.Output.WriteLine($"Wrote {Shown(console, page)}");
        if (!a.Has("no-open")) console.Open(page);
        return Program.Succeeded;
    }

    // docs

    public static int Docs(IReadOnlyList<string> args, CommandConsole console)
    {
        var a = Arguments.Parse(args, ["no-open"], []);
        NoPassedOn(a);
        if (a.Positional.Count > 0) throw new UsageException("The docs verb takes no target.");
        console.Progress("Making the manuals for a browser (only the first time)");
        string page;
        try
        {
            page = new CompilationContext(console.BaseOptions).MakeBrowserManuals(console.ResourcesDirectory, console.ManualsFolder);
        }
        catch (InvalidOperationException e)
        {
            console.EndProgress();
            return console.Fail(e.Message);
        }
        console.EndProgress();
        console.Output.WriteLine($"The manuals are at {Shown(console, page)}");
        if (!a.Has("no-open")) console.Open(page);
        return Program.Succeeded;
    }

    // reports

    /// <summary>A report, an HTML page, as text; or what the tools printed, if there's no report.</summary>
    private static void WriteReport(string? report, string output, CommandConsole console)
    {
        var text = report is null ? output.Trim() : ReportText(report, path => Shown(console, path));
        if (text.Length > 0) console.Output.WriteLine(text);
    }

    /// <summary>
    /// An HTML page as plain text: its headings, paragraphs, list items and table rows each on
    /// lines of their own, separated by blank lines, without scripts, styles or tags.
    /// </summary>
    internal static string ReportText(string html, Func<string, string>? shown = null)
    {
        var text = Hidden().Replace(html, "");
        text = PasteButton().Replace(text, "");
        // Words a transcript has lost and gained, which the apps color, marked as wdiff marks them
        text = Changed().Replace(text, m => m.Groups["kind"].Value == "deletion" ? $"[-{m.Groups["text"].Value}-]" : $"{{+{m.Groups["text"].Value}+}}");
        text = Links().Replace(text, link =>
        {
            var (href, inner) = (WebUtility.HtmlDecode(link.Groups["href"].Value), link.Groups["text"].Value);
            // A file or folder to open is shown as its path; buttons to paste are for the apps
            if (OpenFileCall().Match(href) is { Success: true } open)
                return inner + " " + (shown ?? (p => p))(open.Groups["path"].Value);
            if (href.Contains("pasteCode", StringComparison.Ordinal)) return "";
            if (href.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase) ||
                href.StartsWith("inform:", StringComparison.OrdinalIgnoreCase) || href.StartsWith('#'))
                return inner;
            if (href.StartsWith("file:", StringComparison.OrdinalIgnoreCase) && Uri.TryCreate(href, UriKind.Absolute, out var uri))
                href = uri.LocalPath;
            else if (!Uri.IsWellFormedUriString(href, UriKind.Absolute))
                href = Uri.UnescapeDataString(href);
            return inner + " (" + (Uri.IsWellFormedUriString(href, UriKind.Absolute) ? href : (shown ?? (p => p))(href)) + ")";
        });
        // As a browser shows it: runs of white space are one space, and the blocks, rows and cells
        // of tables are laid out on lines of their own; but preformatted text is kept as it is
        var parts = Preformatted().Split(text);
        for (var i = 0; i < parts.Length; i++)
        {
            if (parts[i].StartsWith("<pre", StringComparison.OrdinalIgnoreCase))
            {
                parts[i] = "\n\n" + Tags().Replace(parts[i], "").Trim('\n', '\r') + "\n\n";
                continue;
            }
            var part = Whitespace().Replace(parts[i], " ");
            part = Breaks().Replace(part, "\n");
            part = Rows().Replace(part, "\n");
            part = Blocks().Replace(part, "\n\n");
            part = CellStarts().Replace(part, "");
            part = Cells().Replace(part, "  ");
            part = Tags().Replace(part, "");
            parts[i] = string.Join("\n", part.Split('\n').Select(l => l.Trim(' ')));
        }
        text = WebUtility.HtmlDecode(string.Concat(parts)).Replace('\u00a0', ' ');
        var lines = text.Replace("\r", "").Split('\n').Select(l => l.TrimEnd());
        var kept = new List<string>();
        foreach (var line in lines)
        {
            if (line.Length == 0 && (kept.Count == 0 || kept[^1].Length == 0)) continue;
            kept.Add(line);
        }
        while (kept.Count > 0 && kept[^1].Length == 0) kept.RemoveAt(kept.Count - 1);
        return string.Join("\n", kept);
    }

    [GeneratedRegex(@"<(script|style|head)\b.*?</\1\s*>", RegexOptions.Singleline | RegexOptions.IgnoreCase)]
    private static partial Regex Hidden();

    [GeneratedRegex(@"<a\s[^>]*?href=(['""])(?<href>.*?)\1[^>]*>(?<text>.*?)</a\s*>", RegexOptions.Singleline | RegexOptions.IgnoreCase)]
    private static partial Regex Links();

    [GeneratedRegex(@"<span class=""(?<kind>deletion|insertion)"">(?<text>.*?)</span>", RegexOptions.Singleline)]
    private static partial Regex Changed();

    /// <summary>A button that pastes into the source, which only the apps can do, with the word that follows it.</summary>
    [GeneratedRegex(@"<a\s[^>]*pasteCode.*?</a\s*>(\s*&nbsp;)*(\s*<i>'Include'</i>)?", RegexOptions.Singleline | RegexOptions.IgnoreCase)]
    private static partial Regex PasteButton();

    [GeneratedRegex(@"^javascript:project\(\)\.openFile\([""'](?<path>.*)[""']\)$")]
    private static partial Regex OpenFileCall();

    [GeneratedRegex(@"<br\s*/?>", RegexOptions.IgnoreCase)]
    private static partial Regex Breaks();

    [GeneratedRegex(@"(<pre\b.*?</pre\s*>)", RegexOptions.Singleline | RegexOptions.IgnoreCase)]
    private static partial Regex Preformatted();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();

    [GeneratedRegex(@"( *</?tr\b[^>]*> *)+", RegexOptions.IgnoreCase)]
    private static partial Regex Rows();

    [GeneratedRegex(@"\s*</?(p|div|h[1-6]|li|ul|ol|table|hr|blockquote|pre)\b[^>]*>\s*", RegexOptions.IgnoreCase)]
    private static partial Regex Blocks();

    [GeneratedRegex(@" *<t[dh]\b[^>]*> *", RegexOptions.IgnoreCase)]
    private static partial Regex CellStarts();

    [GeneratedRegex(@" *</t[dh]\s*> *", RegexOptions.IgnoreCase)]
    private static partial Regex Cells();

    [GeneratedRegex(@"<[^>]*>")]
    private static partial Regex Tags();
}
