// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text.RegularExpressions;

namespace Quiddity.LanguageServer;

/// <summary>What an <see cref="OutlineItem"/> is.</summary>
internal enum OutlineKind
{
    /// <summary>A heading: a volume, book, part, chapter or section.</summary>
    Heading,

    /// <summary>A table.</summary>
    Table,

    /// <summary>A phrase: <c>To ...:</c>.</summary>
    Phrase,

    /// <summary>A rule, or a definition: <c>Instead of taking the lamp:</c>.</summary>
    Rule,
}

/// <summary>An item of a source text's outline, and the items within it.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Text">How it is written: <c>Chapter 2 - In the Cellar</c>, or a rule's preamble without its colon.</param>
/// <param name="Level">For a heading, 1 for a volume, 2 a book, 3 a part, 4 a chapter, 5 a section; otherwise 0.</param>
/// <param name="Line">The line it begins on, counting from 0.</param>
/// <param name="LastLine">The last line of its material, counting from 0, not counting blank lines at the end.</param>
/// <param name="Children">The items within it: for a heading, the headings, tables, phrases and rules under it.</param>
internal sealed record OutlineItem(OutlineKind Kind, string Text, int Level, int Line, int LastLine, IReadOnlyList<OutlineItem> Children);

/// <summary>
/// The outline of a source text, read from the text alone, so that source which does not
/// yet compile has one.
/// <list type="bullet">
/// <item>Headings are found as the compiler finds them (upstream's <c>&lt;heading&gt;</c>,
/// in the <c>supervisor</c> module): a paragraph whose first word is <c>volume</c>,
/// <c>book</c>, <c>part</c>, <c>chapter</c> or <c>section</c>, with more after it. A heading
/// takes up its line, and holds everything up to the next heading of its level or
/// higher.</item>
/// <item>Tables (<c>Table of ...</c>, <c>Table 2 - ...</c>) run to the next blank line.</item>
/// <item>Phrases (<c>To ...:</c>) and rules (a preamble such as <c>Instead of ...:</c> or
/// <c>Every turn when ...:</c>) begin at the left margin and end with a colon; their bodies
/// are the indented lines after them.</item>
/// </list>
/// Comments and quoted text are skipped, as is an extension's documentation, after its
/// <c>---- Documentation ----</c> line.
/// </summary>
internal static partial class Outline
{
    private static readonly string[] HeadingWords = ["volume", "book", "part", "chapter", "section"];

    [GeneratedRegex(@"^\s*(table\s+(?:of\s+.+?|\d+\s*-\s*.+?|\d+))\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex TableLine();

    // A phrase defined in Inform 6 keeps its body on the same line: "To flash: (- Flash(); -)."
    [GeneratedRegex(@"^(to\b.+?)\s*:\s*(?:\(-.*-\)\.?\s*)?$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex PhraseLine();

    [GeneratedRegex(@"^((?:before|instead of|after|check|carry out|report|every turn|when|at the time when|at \d+:\d+|" +
        @"definition|rule for|this is the|first|last|setting action variables|does the player mean|persuasion rule|" +
        @"unsuccessful attempt by|to decide)\b.+?)\s*:\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex RuleLine();

    /// <summary>The outline of a source text: its top-level items, with the rest nested within them.</summary>
    public static IReadOnlyList<OutlineItem> Of(string text)
    {
        var lines = Lines(text);
        var roots = new List<OutlineItem>();
        var open = new List<(int Level, string Text, int Line, List<OutlineItem> Children)>();
        List<OutlineItem> Container() => open.Count > 0 ? open[^1].Children : roots;

        void CloseHeadings(int level, int lastLine)
        {
            while (open.Count > 0 && open[^1].Level >= level)
            {
                var h = open[^1];
                open.RemoveAt(open.Count - 1);
                Container().Add(new OutlineItem(OutlineKind.Heading, h.Text, h.Level, h.Line, Trimmed(lines, h.Line, lastLine), h.Children));
            }
        }

        var commentDepth = 0;
        var quoted = false;
        var paragraphStart = true;
        for (var n = 0; n < lines.Length; n++)
        {
            var line = lines[n];
            var blank = line.Trim().Length == 0;
            if (commentDepth == 0 && !quoted && !blank)
            {
                if (IsDocumentationMarker(line))
                {
                    CloseHeadings(1, n - 1);
                    return roots;
                }
                if (paragraphStart && HeadingLevel(line) is { } level)
                {
                    CloseHeadings(level, n - 1);
                    open.Add((level, line.Trim(), n, []));
                }
                else if (TableLine().Match(line) is { Success: true } table)
                {
                    var last = n;
                    while (last + 1 < lines.Length && lines[last + 1].Trim().Length > 0) last++;
                    Container().Add(new OutlineItem(OutlineKind.Table, table.Groups[1].Value.Trim(), 0, n, last, []));
                }
                else if (!char.IsWhiteSpace(line[0]) && Preamble(line) is { } preamble)
                    Container().Add(new OutlineItem(preamble.Kind, preamble.Text, 0, n, BodyEnd(lines, n), []));
            }
            foreach (var c in line)
            {
                if (quoted)
                {
                    if (c == '"') quoted = false;
                }
                else if (c == '[') commentDepth++;
                else if (c == ']') commentDepth = Math.Max(0, commentDepth - 1);
                else if (c == '"' && commentDepth == 0) quoted = true;
            }
            paragraphStart = blank;
        }
        CloseHeadings(1, lines.Length - 1);
        return roots;
    }

    /// <summary>The phrase or rule a line begins, if it begins one.</summary>
    private static (OutlineKind Kind, string Text)? Preamble(string line)
    {
        if (PhraseLine().Match(line) is { Success: true } phrase) return (OutlineKind.Phrase, phrase.Groups[1].Value.Trim());
        if (RuleLine().Match(line) is { Success: true } rule) return (OutlineKind.Rule, rule.Groups[1].Value.Trim());
        return null;
    }

    /// <summary>The last line of the body of a phrase or rule beginning at <paramref name="line"/>: the indented lines after it, which may be broken by blank lines.</summary>
    private static int BodyEnd(string[] lines, int line)
    {
        var last = line;
        while (last + 1 < lines.Length)
        {
            var next = lines[last + 1];
            if (next.Trim().Length == 0)
            {
                if (last + 2 < lines.Length && lines[last + 2].Length > 0 && char.IsWhiteSpace(lines[last + 2][0]))
                {
                    last++;
                    continue;
                }
                break;
            }
            if (!char.IsWhiteSpace(next[0])) break;
            last++;
        }
        return last;
    }

    /// <summary><paramref name="lastLine"/>, or the line before it with blank lines at the end left out, but not before <paramref name="first"/>.</summary>
    private static int Trimmed(string[] lines, int first, int lastLine)
    {
        var last = Math.Max(first, Math.Min(lastLine, lines.Length - 1));
        while (last > first && lines[last].Trim().Length == 0) last--;
        return last;
    }

    /// <summary>The level of the heading a line begins, if it begins one.</summary>
    private static int? HeadingLevel(string line)
    {
        var trimmed = line.AsSpan().Trim();
        var space = trimmed.IndexOfAny(' ', '\t');
        if (space < 0) return null;
        var first = trimmed[..space];
        for (var i = 0; i < HeadingWords.Length; i++)
            if (first.Equals(HeadingWords[i], StringComparison.OrdinalIgnoreCase)) return i + 1;
        return null;
    }

    private static bool IsDocumentationMarker(string line)
    {
        var trimmed = line.Trim();
        if (!trimmed.StartsWith("----", StringComparison.Ordinal) || !trimmed.EndsWith("----", StringComparison.Ordinal)) return false;
        return trimmed.Trim('-').Trim().Equals("documentation", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>The lines of a text, which may end with any of the usual line breaks.</summary>
    public static string[] Lines(string text) => text.ReplaceLineEndings("\n").Split('\n');
}
