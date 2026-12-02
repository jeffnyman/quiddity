// Ported from inweb, foundation module: Chapter 4/Textual Tables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>A plain-text table for printing to the console (upstream's <c>textual_table</c>).</summary>
public sealed class TextualTable
{
    public List<TextualTableRow> Rows { get; } = [];
}

/// <summary>A row of a <see cref="TextualTable"/>.</summary>
public sealed class TextualTableRow
{
    /// <summary>-1 for the header, 0 for most rows, 1 for a footer.</summary>
    public int Positioning;

    /// <summary>Position in the list, counting 0, 1, 2, ... from the top.</summary>
    public int Index;

    /// <summary>Which column we are sorting on.</summary>
    public int SortColumn;

    public List<TextStream> Columns { get; } = [];
}

/// <summary>Simple plain-text tabulations, for reporting to the console.</summary>
public static class TextualTables
{
    public const int MaxTextualTableColWidths = 100;

    /// <summary>A new table, with its compulsory header row begun.</summary>
    public static TextualTable NewTable()
    {
        var t = new TextualTable();
        var r = BeginRow(t);
        r.Positioning = -1;
        return t;
    }

    /// <summary>A new cell at the end of the last row, to write its contents to.</summary>
    public static TextStream NextCell(TextualTable t)
    {
        var r = t.Rows[^1];
        var c = Str.New();
        r.Columns.Add(c);
        return c;
    }

    public static TextualTableRow BeginRow(TextualTable t)
    {
        var r = new TextualTableRow { Positioning = 0, Index = t.Rows.Count };
        t.Rows.Add(r);
        return r;
    }

    public static TextualTableRow BeginFooterRow(TextualTable t)
    {
        var r = BeginRow(t);
        r.Positioning = 1;
        return r;
    }

    /// <summary>Prints the table with its rows in creation order.</summary>
    public static void Tabulate(FoundationModule f, TextStream? output, TextualTable t) => TabulateSorted(f, output, t, -1);

    /// <summary>Prints the table sorted on column <paramref name="on"/> (or unsorted if -1).</summary>
    public static void TabulateSorted(FoundationModule f, TextStream? output, TextualTable t, int on)
    {
        var width = new int[MaxTextualTableColWidths];
        int maxC = 0, n = 0, footer = -1;

        // Compute widths and such.
        foreach (var r in t.Rows)
        {
            var c = 0;
            foreach (var cell in r.Columns)
            {
                if (c < MaxTextualTableColWidths && Str.Len(cell) > width[c])
                    width[c] = Str.Len(cell);
                c++;
                if (c > maxC) maxC = c;
            }
            n++;
            if (r.Positioning == 1) footer = n;
        }

        // Make a sortable array of table rows, and sort it. The comparison is total,
        // since ties are broken by index, so any sorting algorithm gives qsort's order.
        var rows = new TextualTableRow[n];
        var ri = 0;
        foreach (var r in t.Rows)
        {
            rows[ri++] = r;
            r.SortColumn = on;
        }
        if (on >= 0 && on < maxC && n > 1) Array.Sort(rows, CompareRows);

        // Print the now-sorted table.
        for (var r = 0; r < n; r++)
        {
            var row = rows[r];
            var c = 0;
            foreach (var cell in row.Columns)
            {
                f.WriteTo(output, "%S", cell);
                if (c < MaxTextualTableColWidths)
                    for (var j = Str.Len(cell); j < width[c]; j++) f.WriteTo(output, " ");
                c++;
                if (c < maxC) f.WriteTo(output, " | ");
            }
            f.WriteTo(output, "\n");
            if (r == 0 || (footer > 0 && r == n - 2))
            {
                // Print a divider row.
                for (c = 0; c < maxC; c++)
                {
                    if (c < MaxTextualTableColWidths)
                    {
                        for (var j = 0; j < width[c]; j++) f.WriteTo(output, "-");
                    }
                    else
                    {
                        f.WriteTo(output, "-");
                    }
                    if (c < maxC - 1) f.WriteTo(output, " | ");
                }
                f.WriteTo(output, "\n");
            }
        }
    }

    /// <summary>Compares rows by positioning, then the sort column (case-insensitively), then index.</summary>
    public static int CompareRows(TextualTableRow r1, TextualTableRow r2)
    {
        var delta = r1.Positioning - r2.Positioning;
        if (delta != 0) return delta;
        var c1 = r1.SortColumn < r1.Columns.Count && r1.SortColumn >= 0 ? r1.Columns[r1.SortColumn] : null;
        var c2 = r2.SortColumn < r2.Columns.Count && r2.SortColumn >= 0 ? r2.Columns[r2.SortColumn] : null;
        delta = Str.CmpInsensitive(c1, c2);
        if (delta != 0) return delta;
        return r1.Index - r2.Index;
    }
}
