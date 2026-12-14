using System.Text.RegularExpressions;
using Quiddity.Foundation;

namespace Quiddity.Problems.Tests;

/// <summary>
/// The upstream places that internal errors cite. Upstream's <c>internal_error</c> macro
/// passes <c>__FILE__</c> and <c>__LINE__</c>, which the tangled C's <c>#line</c> directives
/// set to the web file and line, and <c>inform7</c>'s problem message quotes them. Quiddity
/// gives them at each call as data; these tests check every one against the modular C in
/// <c>oracle/inform7</c>, so that they cannot drift when the reference commit moves.
/// </summary>
public sealed partial class InternalErrorLocationTests
{
    [Fact]
    public void EveryLocationIsAnUpstreamInternalErrorWithTheSameMessage()
    {
        var upstream = UpstreamSites();
        var checkedCount = 0;
        var wrong = new List<string>();
        foreach (var path in Directory.EnumerateFiles(Path.Combine(GoldenMaster.RepositoryRoot, "src"), "*.cs", SearchOption.AllDirectories))
        {
            if (path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal) ||
                path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal)) continue;
            var text = File.ReadAllText(path);
            foreach (Match m in LocatedCall().Matches(text))
            {
                checkedCount++;
                var site = (m.Groups["file"].Value, int.Parse(m.Groups["line"].Value, System.Globalization.CultureInfo.InvariantCulture));
                var message = m.Groups["message"].Value;
                if (!upstream.TryGetValue(site, out var messages) ||
                    (message.StartsWith('"') && !messages.Contains(message[1..^1]) && !messages.Contains(null)))
                {
                    var line = text.AsSpan(0, m.Index).Count('\n') + 1;
                    wrong.Add($"{Path.GetRelativePath(GoldenMaster.RepositoryRoot, path)}:{line}: {message} at {site.Item1}, {site.Item2}");
                }
            }
        }
        Assert.Empty(wrong);
        Assert.True(checkedCount > 1100, $"only {checkedCount} located internal errors were found");
    }

    [Fact]
    public void TheHandlerIsGivenTheLocation()
    {
        var f = new FoundationModule(Streams.NewInMemory(), Streams.NewInMemory());
        (string Message, string File, int Line)? seen = null;
        f.Errors.InternalHandler = (message, file, line) => seen = (message, file, line);
        f.ExitCodeFor(new InternalErrorException("heading tree failed to verify",
            "inbuild/supervisor-module/Chapter 6/Headings.w", 589));
        Assert.Equal(("heading tree failed to verify", "inbuild/supervisor-module/Chapter 6/Headings.w", 589), seen);
    }

    /// <summary>
    /// Each <c>internal_error</c> in the tangled C, by web file and line, with its message
    /// where it is a literal (null where it is computed).
    /// </summary>
    private static Dictionary<(string, int), HashSet<string?>> UpstreamSites()
    {
        var sites = new Dictionary<(string, int), HashSet<string?>>();
        foreach (var path in Directory.EnumerateFiles(Path.Combine(GoldenMaster.RepositoryRoot, "oracle", "inform7"), "*.c"))
        {
            var lines = File.ReadAllLines(path);
            string? file = null;
            var line = 0;
            for (var i = 0; i < lines.Length; i++)
            {
                var directive = LineDirective().Match(lines[i]);
                if (directive.Success)
                {
                    line = int.Parse(directive.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
                    file = directive.Groups[2].Value;
                    continue;
                }
                if (file is not null)
                {
                    foreach (Match call in InternalErrorCall().Matches(lines[i]))
                    {
                        var rest = lines[i][(call.Index + call.Length)..];
                        if (rest.Trim().Length == 0 && i + 1 < lines.Length) rest = lines[i + 1];
                        var literal = Literal().Match(rest);
                        if (!sites.TryGetValue((file, line), out var messages)) sites[(file, line)] = messages = [];
                        messages.Add(literal.Success ? literal.Groups[1].Value : null);
                    }
                }
                line++;
            }
        }
        return sites;
    }

    [GeneratedRegex(@"^\s*#line (\d+) ""([^""]+)""")]
    private static partial Regex LineDirective();

    [GeneratedRegex(@"\binternal_error\s*\(")]
    private static partial Regex InternalErrorCall();

    [GeneratedRegex(@"^\s*""((?:[^""\\]|\\.)*)""\s*\)")]
    private static partial Regex Literal();

    [GeneratedRegex(@"(?:InternalErrorException\.Raise(?:<[^>()]+>)?|Errors\.InternalError)\(\s*(?<message>""(?:[^""\\]|\\.)*""|\w+),\s*""(?<file>[^""]+)"",\s*(?<line>\d+)\)")]
    private static partial Regex LocatedCall();
}
