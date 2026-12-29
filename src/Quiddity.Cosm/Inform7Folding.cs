// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text.RegularExpressions;
using Avalonia.Threading;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using AvaloniaEdit.Folding;

namespace Quiddity.Cosm;

/// <summary>A range of lines that folds, from <see cref="Start"/> (which stays shown) to <see cref="End"/>, both counted from 0.</summary>
internal readonly record struct FoldRange(int Start, int End, bool Heading);

/// <summary>
/// Lets an editor fold an Inform 7 text while <see cref="On"/>, keeping its folds up to date
/// as it's edited (worked out again once typing pauses).
/// </summary>
internal sealed class Inform7Folds
{
    private readonly TextEditor editor;
    private readonly DispatcherTimer later = new() { Interval = TimeSpan.FromMilliseconds(500) };
    private FoldingManager? manager;

    public Inform7Folds(TextEditor editor)
    {
        this.editor = editor;
        later.Tick += (_, _) => Update();
        editor.TextChanged += (_, _) =>
        {
            later.Stop();
            if (manager is not null) later.Start();
        };
        editor.DetachedFromVisualTree += (_, _) => later.Stop();
    }

    /// <summary>Whether the editor folds; turned off, everything folded is shown again and the markers go.</summary>
    public bool On
    {
        get => manager is not null;
        set
        {
            if (value == On) return;
            if (value)
            {
                manager = FoldingManager.Install(editor.TextArea);
                Update();
            }
            else
            {
                later.Stop();
                FoldingManager.Uninstall(manager!);
                manager = null;
            }
        }
    }

    private void Update()
    {
        later.Stop();
        if (manager is not null && editor.Document is { } document)
            manager.UpdateFoldings(Inform7Folding.Foldings(document, editor.Options.IndentationSize), -1);
    }
}

/// <summary>
/// Folding for Inform 7 source and extensions, as the VS Code extension gives it
/// (<c>editors/vscode/src/inform7/folding.ts</c>). Two things fold: headings (Volume, Book,
/// Part, Chapter, Section, each enclosing everything up to the next heading of the same or a
/// higher level) and indented blocks, which is how Inform 7 writes rule and phrase bodies,
/// folded under the line that opens them. A heading stands alone, with a blank line (or the
/// start or end of the text) before and after it, as Inform requires.
/// </summary>
internal static partial class Inform7Folding
{
    private static readonly string[] Headings = ["volume", "book", "part", "chapter", "section"];

    [GeneratedRegex(@"^\s*(volume|book|part|chapter|section)\b:?\s+.*$", RegexOptions.IgnoreCase)]
    private static partial Regex HeadingLine();

    /// <summary>A heading's level (0 for Volume to 4 for Section), or else an indentation depth plus <see cref="IndentBase"/>; <see cref="Blank"/> for a blank line.</summary>
    private const int IndentBase = 100;
    private const int Blank = -1;

    /// <summary>The folds of a document, in the order AvaloniaEdit wants them: by where they start.</summary>
    public static IEnumerable<NewFolding> Foldings(TextDocument document, int tabSize)
    {
        var lines = document.Lines.Select(document.GetText).ToList();
        return Ranges(lines, tabSize)
            .OrderBy(r => r.Start)
            .Select(r => new NewFolding(document.Lines[r.Start].EndOffset, document.Lines[r.End].EndOffset));
    }

    /// <summary>The ranges that fold in a text given as its lines, in the order they close.</summary>
    public static List<FoldRange> Ranges(IReadOnlyList<string> lines, int tabSize)
    {
        var ranges = new List<FoldRange>();
        var open = new List<(int Kind, int Start)>();
        int? previousKind = null;
        for (var n = 0; n < lines.Count; n++)
        {
            // A range doesn't swallow the blank line before the thing that ends it
            var previousBlank = n > 0 && IsBlank(lines[n - 1]);
            var end = previousBlank ? n - 2 : n - 1;
            var kind = KindOf(lines, n, tabSize);
            if (kind is >= 0 and < IndentBase)
            {
                // A heading closes every range open at its level or deeper, then opens its own
                Close(kind, end, open, ranges);
                open.Add((kind, n));
            }
            else if (kind >= IndentBase && previousKind != kind)
            {
                // Indentation changed: close the ranges deeper than this; going deeper, the line
                // that leads in (the one ending with a colon) starts a range
                Close(kind + 1, end, open, ranges);
                if (previousKind >= IndentBase && kind > previousKind && !IsBlank(lines[n - 1]))
                    open.Add((kind, n - 1));
            }
            if (kind != Blank) previousKind = kind;
        }
        // At the end, everything closes
        Close(0, lines.Count - 1, open, ranges);
        return ranges;
    }

    private static int KindOf(IReadOnlyList<string> lines, int n, int tabSize)
    {
        var indent = Indentation(lines[n], tabSize);
        if (indent == Blank) return Blank;
        var depth = IndentBase + indent;
        if (n > 0 && !IsBlank(lines[n - 1])) return depth;
        if (n + 1 < lines.Count && !IsBlank(lines[n + 1])) return depth;
        var match = HeadingLine().Match(lines[n]);
        return match.Success ? Array.IndexOf(Headings, match.Groups[1].Value.ToLowerInvariant()) : depth;
    }

    /// <summary>Closes every open range whose kind is <paramref name="level"/> or deeper.</summary>
    private static void Close(int level, int end, List<(int Kind, int Start)> open, List<FoldRange> ranges)
    {
        while (open.Count > 0)
        {
            var (kind, start) = open[^1];
            if (level > kind) break;
            if (start < end) ranges.Add(new FoldRange(start, end, kind < IndentBase));
            open.RemoveAt(open.Count - 1);
        }
    }

    /// <summary>A line's indentation in columns, tabs reaching the next tab stop; <see cref="Blank"/> for a blank line.</summary>
    private static int Indentation(string line, int tabSize)
    {
        var indent = 0;
        foreach (var c in line)
        {
            if (c == ' ') indent++;
            else if (c == '\t') indent = indent - indent % tabSize + tabSize;
            else return indent;
        }
        return Blank;
    }

    private static bool IsBlank(string line) => string.IsNullOrWhiteSpace(line);
}
