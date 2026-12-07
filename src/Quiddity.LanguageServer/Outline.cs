// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.LanguageServer;

/// <summary>A heading of the source text, and the headings beneath it.</summary>
/// <param name="Text">The heading, as written: <c>Chapter 2 - In the Cellar</c>.</param>
/// <param name="Level">1 for a volume, 2 a book, 3 a part, 4 a chapter, 5 a section.</param>
/// <param name="Line">The line it is on, counting from 0.</param>
/// <param name="LastLine">The last line of the material it heads, counting from 0.</param>
/// <param name="Children">The headings within its material.</param>
internal sealed record Heading(string Text, int Level, int Line, int LastLine, IReadOnlyList<Heading> Children);

/// <summary>
/// The outline of a source text: its headings, found as the compiler finds them (upstream's
/// <c>&lt;heading&gt;</c>, in the <c>supervisor</c> module), as a sentence at the start of a
/// paragraph whose first word is <c>volume</c>, <c>book</c>, <c>part</c>, <c>chapter</c> or
/// <c>section</c>, with more after it. A heading takes up its line. Comments and quoted text are
/// skipped, as is an extension's documentation, after its <c>---- Documentation ----</c> line.
/// The source need not compile: the outline is read from the text alone.
/// </summary>
internal static class Outline
{
    private static readonly string[] Words = ["volume", "book", "part", "chapter", "section"];

    /// <summary>The headings of a source text, nested by level.</summary>
    public static IReadOnlyList<Heading> Of(string text)
    {
        var lines = Lines(text);
        var found = new List<(string Text, int Level, int Line)>();
        var commentDepth = 0;
        var quoted = false;
        var paragraphStart = true;
        for (var n = 0; n < lines.Length; n++)
        {
            var line = lines[n];
            if (commentDepth == 0 && !quoted)
            {
                if (IsDocumentationMarker(line)) break;
                if (paragraphStart && LevelOf(line) is { } level) found.Add((line.Trim(), level, n));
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
            paragraphStart = line.Trim().Length == 0;
        }
        var last = lines.Length - 1;
        while (last > 0 && lines[last].Trim().Length == 0) last--;
        return Nest(found, 0, found.Count, last);
    }

    /// <summary>The headings in <c>found[from..to]</c>, nested, the last ending at <paramref name="lastLine"/>.</summary>
    private static List<Heading> Nest(List<(string Text, int Level, int Line)> found, int from, int to, int lastLine)
    {
        var headings = new List<Heading>();
        var i = from;
        while (i < to)
        {
            var (text, level, line) = found[i];
            var end = i + 1;
            while (end < to && found[end].Level > level) end++;
            var last = end < to ? PreviousContentLine(found[end].Line) : lastLine;
            headings.Add(new Heading(text, level, line, Math.Max(line, last), Nest(found, i + 1, end, Math.Max(line, last))));
            i = end;
        }
        return headings;
    }

    private static int PreviousContentLine(int nextHeading) => Math.Max(0, nextHeading - 1);

    /// <summary>The level of the heading a line begins, if it begins one.</summary>
    private static int? LevelOf(string line)
    {
        var trimmed = line.AsSpan().Trim();
        var space = trimmed.IndexOfAny(' ', '\t');
        if (space < 0) return null;
        var first = trimmed[..space];
        for (var i = 0; i < Words.Length; i++)
            if (first.Equals(Words[i], StringComparison.OrdinalIgnoreCase)) return i + 1;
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
