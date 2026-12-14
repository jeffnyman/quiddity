// Ported from inweb, foundation module: Chapter 4/Tab Stops.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// A cursor over a line of text in which tabs stand for runs of spaces up to the
/// next tab stop (upstream's <c>tabbed_string_iterator</c>). The sequence A, space,
/// B, tab, C, D has 6 code points but is 10 characters wide: D is at index 5 and
/// position 9. A value type, copied as upstream copies the structure.
/// </summary>
public struct TabbedStringIterator(TextStream? line, int tabSpacing)
{
    public TextStream? Line = line;
    public int ReadIndex;
    public int LinePosition;
    public int TabSpacing = tabSpacing;
}

/// <summary>Operations on <see cref="TabbedStringIterator"/>s.</summary>
public static class TabbedStr
{
    public static TabbedStringIterator New(TextStream? line, int tabSpacing) => new(line, tabSpacing);

    public static int GetIndex(ref TabbedStringIterator mdw) => mdw.ReadIndex;

    public static int GetPosition(ref TabbedStringIterator mdw) => mdw.LinePosition;

    /// <summary>The character at the index, with a tab read as a space.</summary>
    public static uint GetCharacter(ref TabbedStringIterator mdw)
    {
        var c = Str.GetAt(mdw.Line, mdw.ReadIndex);
        return c == '\t' ? ' ' : c;
    }

    /// <summary>False if the index is at a tab which is only partly expanded into spaces.</summary>
    public static bool AtWholeCharacter(ref TabbedStringIterator mdw)
    {
        var c = Str.GetAt(mdw.Line, mdw.ReadIndex);
        if (c != '\t') return true;
        return mdw.LinePosition % mdw.TabSpacing == 0;
    }

    public static void Advance(ref TabbedStringIterator mdw)
    {
        mdw.LinePosition++;
        if (AtWholeCharacter(ref mdw)) mdw.ReadIndex++;
    }

    public static void AdvanceBy(ref TabbedStringIterator mdw, int n)
    {
        if (n < 0) InternalErrorException.Raise("There's no going back", "inweb/foundation-module/Chapter 4/Tab Stops.w", 76);
        for (var i = 0; i < n; i++) Advance(ref mdw);
    }

    /// <summary>Moves to a given position, counting from the start; false if the line is too short.</summary>
    public static bool Seek(ref TabbedStringIterator mdw, int pos)
    {
        mdw.ReadIndex = 0;
        mdw.LinePosition = 0;
        while (mdw.ReadIndex < Str.Len(mdw.Line))
        {
            if (mdw.LinePosition == pos) return true;
            Advance(ref mdw);
        }
        return false;
    }

    /// <summary>Advances past one (conceptual) space, if there is one.</summary>
    public static bool EatSpace(ref TabbedStringIterator mdw)
    {
        if (GetCharacter(ref mdw) != ' ') return false;
        Advance(ref mdw);
        return true;
    }

    /// <summary>Advances past exactly <paramref name="n"/> spaces, or does not move at all.</summary>
    public static bool EatSpaces(int n, ref TabbedStringIterator mdw)
    {
        var copy = mdw;
        for (var i = 1; i <= n; i++)
            if (!EatSpace(ref mdw))
            {
                mdw = copy;
                return false;
            }
        return true;
    }

    /// <summary>How many spaces could be eaten from here, without moving.</summary>
    public static int SpacesAvailable(ref TabbedStringIterator mdw)
    {
        var copy = mdw;
        var total = 0;
        while (EatSpace(ref copy)) total++;
        return total;
    }

    /// <summary>Whether only spaces and tabs remain from the index.</summary>
    public static bool BlankFromHere(ref TabbedStringIterator mdw)
    {
        for (var i = mdw.ReadIndex; i < Str.Len(mdw.Line); i++)
            if (Str.GetAt(mdw.Line, i) is not (' ' or '\t')) return false;
        return true;
    }
}
