using AvaloniaEdit.Document;
using AvaloniaEdit.Indentation;

namespace Quiddity.Cosm;

/// <summary>
/// Indents Inform 7 source as the VS Code extension does (its language configuration's
/// rules): a new line keeps the indentation of the line before it, one more after a line
/// that ends with a colon (the start of a rule or a phrase, "When play begins:"), and one
/// fewer after a line that's only indentation, so pressing Enter twice at the end of a
/// rule's body steps out of it. The line left with only indentation is emptied.
/// </summary>
internal sealed class Inform7Indentation(Func<string> indentation) : IIndentationStrategy
{
    public void IndentLine(TextDocument document, DocumentLine line)
    {
        var previous = line.PreviousLine;
        if (previous is null) return;
        var before = document.GetText(previous);
        var (indent, emptyPrevious) = Choose(before, indentation());
        var replaced = TextUtilities.GetLeadingWhitespace(document, line);
        document.Replace(replaced.Offset, replaced.Length, indent);
        if (emptyPrevious) document.Replace(previous.Offset, previous.Length, "");
    }

    public void IndentLines(TextDocument document, int beginLine, int endLine)
    {
        // Only a new line is indented; existing lines are left as their author wrote them
    }

    /// <summary>
    /// The indentation for a new line following <paramref name="before"/>, and whether
    /// <paramref name="before"/>, being only indentation, should be emptied.
    /// </summary>
    public static (string Indent, bool EmptyPrevious) Choose(string before, string unit)
    {
        var leading = before[..(before.Length - before.TrimStart(' ', '\t').Length)];
        if (leading.Length == before.Length)
            return (leading.Length == 0 ? "" : Outdent(leading, unit), leading.Length > 0);
        if (before.TrimEnd().EndsWith(':')) return (leading + unit, false);
        return (leading, false);
    }

    /// <summary>The indentation one level less: a tab, or a unit's worth of spaces, off the end.</summary>
    private static string Outdent(string leading, string unit)
    {
        if (leading.EndsWith('\t')) return leading[..^1];
        var spaces = leading.Length - leading.TrimEnd(' ').Length;
        return leading[..^Math.Min(spaces, Math.Max(unit.Length, 1))];
    }
}
