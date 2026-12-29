// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using AvaloniaEdit.Rendering;

namespace Quiddity.Cosm;

/// <summary>
/// Where the columns of an Inform 7 table fall, for showing them lined up (elastic tabstops):
/// each column as wide as its widest cell, in the editor's own font, so a proportional font
/// lines up as well as a monospaced one. Only the showing changes: the text keeps its tabs.
/// </summary>
/// <remarks>
/// A table is a paragraph whose first line begins with "Table" (<c>Table of Fish</c>,
/// <c>Table 2 - Fish</c>); its rows are the paragraph's other lines. As Inform's lexer does,
/// a run of tabs (with any spaces among them) separates two cells, so a table already lined up
/// by hand, with several tabs between its cells, lines up the same way.
/// </remarks>
internal static partial class TableColumns
{
    [GeneratedRegex(@"^\s*table\s", RegexOptions.IgnoreCase)]
    private static partial Regex TableLine();

    /// <summary>Whether a paragraph's first line begins a table.</summary>
    public static bool BeginsTable(string line) => TableLine().IsMatch(line);

    /// <summary>
    /// The cells of a row: the text before each run of tabs, then the text after the last;
    /// trailing spaces before a tab belong to the cell before it.
    /// </summary>
    public static List<string> Cells(string row)
    {
        var cells = new List<string>();
        var start = 0;
        var i = 0;
        while (i < row.Length)
        {
            if (row[i] != '\t')
            {
                i++;
                continue;
            }
            cells.Add(row[start..i]);
            while (i < row.Length && (row[i] == '\t' || row[i] == ' ')) i++;
            start = i;
        }
        cells.Add(row[start..]);
        return cells;
    }

    /// <summary>
    /// The width each column takes, for rows given as their cells: the widest of its cells that
    /// a tab follows (a row's last cell has nothing after it to line up), measured by
    /// <paramref name="measure"/>.
    /// </summary>
    public static List<double> Widths(IEnumerable<List<string>> rows, Func<string, double> measure)
    {
        var widths = new List<double>();
        foreach (var cells in rows)
        {
            for (var k = 0; k < cells.Count - 1; k++)
            {
                var w = measure(cells[k]);
                if (k == widths.Count) widths.Add(w);
                else if (w > widths[k]) widths[k] = w;
            }
        }
        return widths;
    }

    /// <summary>Lets an editor show its Inform 7 tables' columns lined up, while <see cref="TableColumnsShown.On"/>.</summary>
    public static TableColumnsShown For(TextEditor editor) => new(editor);
}

/// <summary>
/// Shows an editor's Inform 7 tables with their columns lined up, by drawing the first tab of
/// each separator as wide as it takes to reach the next column. The tables are measured as
/// they're drawn; an edit redraws the table it was in.
/// </summary>
internal sealed class TableColumnsShown
{
    private readonly TextEditor editor;
    private readonly Generator generator;
    private TextDocument? document;

    public TableColumnsShown(TextEditor editor)
    {
        this.editor = editor;
        generator = new Generator(editor);
        editor.DocumentChanged += (_, _) => Watch();
        Watch();
    }

    /// <summary>Whether the tables are lined up; otherwise their tabs are shown as any other.</summary>
    public bool On
    {
        get => editor.TextArea.TextView.ElementGenerators.Contains(generator);
        set
        {
            if (value == On) return;
            var generators = editor.TextArea.TextView.ElementGenerators;
            if (value)
            {
                // Before the generator that draws tabs as spaces, so this one is asked first
                var tabs = generators.Select((g, i) => (g, i)).FirstOrDefault(p => p.g.GetType().Name == "TabElementGenerator");
                generators.Insert(tabs.g is null ? generators.Count : tabs.i, generator);
            }
            else
            {
                generators.Remove(generator);
            }
            editor.TextArea.TextView.Redraw();
        }
    }

    private void Watch()
    {
        if (document is not null) document.Changed -= Changed;
        document = editor.Document;
        generator.Forget();
        if (document is not null) document.Changed += Changed;
    }

    /// <summary>
    /// After an edit, the tables (or paragraphs) where it began and ended are drawn again, since
    /// a cell's new width can move a column on every row.
    /// </summary>
    private void Changed(object? sender, DocumentChangeEventArgs e)
    {
        generator.Forget();
        if (!On || document is null) return;
        var first = document.GetLineByOffset(Math.Min(e.Offset, document.TextLength));
        var last = document.GetLineByOffset(Math.Min(e.Offset + e.InsertionLength, document.TextLength));
        var (start, _) = Generator.Paragraph(document, first);
        var (_, end) = Generator.Paragraph(document, last);
        editor.TextArea.TextView.Redraw(start.Offset, end.EndOffset - start.Offset);
    }

    /// <summary>Draws tabs in tables to their columns; tabs anywhere else are left to AvaloniaEdit.</summary>
    private sealed class Generator(TextEditor editor) : VisualLineElementGenerator
    {
        /// <summary>The space left between two columns, in widths of an "x".</summary>
        private const double Gap = 2;

        /// <summary>The columns of the table each line is in, by line number; null for a line in no table, or a table's first line.</summary>
        private readonly Dictionary<int, List<double>?> columns = [];

        /// <summary>The widths of cells measured so far, in the font they were measured in.</summary>
        private readonly Dictionary<string, double> widths = [];
        private (Typeface, double, double) measuredIn;

        public override bool RunsOnLongLines => true;

        /// <summary>Forgets where the columns are, as after an edit, so they're found again.</summary>
        public void Forget() => columns.Clear();

        public override void StartGeneration(ITextRunConstructionContext context)
        {
            base.StartGeneration(context);
            var font = (new Typeface(editor.FontFamily, editor.FontStyle, editor.FontWeight, editor.FontStretch), editor.FontSize, editor.LetterSpacing);
            if (font != measuredIn)
            {
                measuredIn = font;
                widths.Clear();
                columns.Clear();
            }
        }

        public override int GetFirstInterestedOffset(int startOffset)
        {
            var document = CurrentContext.Document;
            var end = CurrentContext.VisualLine.LastDocumentLine.EndOffset;
            for (var offset = startOffset; offset < end; offset++)
            {
                if (document.GetCharAt(offset) != '\t') continue;
                var line = document.GetLineByOffset(offset);
                if (ColumnsOf(line) is not null) return offset;
                // A line in no table: none of its tabs are this generator's
                offset = line.EndOffset;
            }
            return -1;
        }

        public override VisualLineElement? ConstructElement(int offset)
        {
            var document = CurrentContext.Document;
            var line = document.GetLineByOffset(offset);
            if (ColumnsOf(line) is not { } at) return null;
            var text = document.GetText(line.Offset, offset - line.Offset);
            var cells = TableColumns.Cells(text);
            // A tab after another, in the same run, has nothing left to reach
            var before = cells[^1];
            var follows = offset > line.Offset && (document.GetCharAt(offset - 1) == '\t' ||
                (document.GetCharAt(offset - 1) == ' ' && before.Length == 0 && cells.Count > 1));
            if (follows) return new TabElement(0, CurrentContext.TextView.DefaultBaseline);
            var k = cells.Count - 1;
            var width = k < at.Count ? at[k] - Measure(before) + Gap * CurrentContext.TextView.WideSpaceWidth : Gap * CurrentContext.TextView.WideSpaceWidth;
            return new TabElement(Math.Max(width, CurrentContext.TextView.WideSpaceWidth), CurrentContext.TextView.DefaultBaseline);
        }

        /// <summary>The column widths of the table a line is a row of, or null.</summary>
        private List<double>? ColumnsOf(DocumentLine line)
        {
            if (columns.TryGetValue(line.LineNumber, out var known)) return known;
            var document = CurrentContext.Document;
            var (start, end) = Paragraph(document, line);
            List<double>? found = null;
            if (TableColumns.BeginsTable(document.GetText(start)) && start != end)
            {
                var rows = new List<List<string>>();
                for (var row = start.NextLine; row is not null; row = row.NextLine)
                {
                    rows.Add(TableColumns.Cells(document.GetText(row)));
                    if (row == end) break;
                }
                found = TableColumns.Widths(rows, Measure);
            }
            for (var l = start; l is not null; l = l.NextLine)
            {
                columns[l.LineNumber] = l == start ? null : found;
                if (l == end) break;
            }
            return columns[line.LineNumber];
        }

        private double Measure(string cell)
        {
            if (widths.TryGetValue(cell, out var known)) return known;
            var (typeface, size, spacing) = measuredIn;
            using var layout = new TextLayout(cell, typeface, size, null, letterSpacing: spacing);
            return widths[cell] = layout.WidthIncludingTrailingWhitespace;
        }

        /// <summary>The first and last lines of the paragraph a line is in: the lines around it up to a blank line.</summary>
        public static (DocumentLine Start, DocumentLine End) Paragraph(TextDocument document, DocumentLine line)
        {
            if (Blank(document, line)) return (line, line);
            var start = line;
            while (start.PreviousLine is { } up && !Blank(document, up)) start = up;
            var end = line;
            while (end.NextLine is { } down && !Blank(document, down)) end = down;
            return (start, end);
        }

        private static bool Blank(TextDocument document, DocumentLine line) =>
            string.IsNullOrWhiteSpace(document.GetText(line));
    }

    /// <summary>A tab shown as a gap of a given width.</summary>
    private sealed class TabElement(double width, double baseline) : VisualLineElement(1, 1)
    {
        public override TextRun CreateTextRun(int startVisualColumn, ITextRunConstructionContext context) =>
            new Gap(width, baseline, TextRunProperties);

        public override bool IsWhitespace(int visualColumn) => true;
    }

    private sealed class Gap(double width, double baseline, TextRunProperties properties) : DrawableTextRun
    {
        public override TextRunProperties Properties { get; } = properties;
        public override double Baseline => baseline;
        public override Size Size => new(width, 0);

        public override void Draw(DrawingContext drawingContext, Point origin)
        {
        }
    }
}
