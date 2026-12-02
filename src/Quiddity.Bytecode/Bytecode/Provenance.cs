// Ported from Inform 7, inter/bytecode-module: Chapter 3/Text Provenance.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>A position in a source file which some Inter came from (upstream's <c>text_provenance</c>, held by value).</summary>
public struct TextProvenance
{
    public TextStream? TextualFilename;
    public int LineNumber;
}

/// <summary>Upstream's <c>Provenance::</c> functions.</summary>
public static class Provenance
{
    public static TextProvenance Nowhere() => new() { TextualFilename = null, LineNumber = 0 };

    public static bool IsSomewhere(TextProvenance where) => Str.Len(where.TextualFilename) > 0;

    public static TextProvenance AtFileAndLine(TextStream? file, int line) =>
        new() { TextualFilename = Str.Duplicate(file), LineNumber = line };

    public static int GetLine(TextProvenance where) => IsSomewhere(where) ? where.LineNumber : 0;

    public static Filename? GetFilename(TextProvenance where) =>
        IsSomewhere(where) ? Filenames.FromText(where.TextualFilename) : null;

    public static void SetLine(ref TextProvenance where, int lc)
    {
        if (IsSomewhere(where)) where.LineNumber = lc;
    }

    public static void AdvanceLine(ref TextProvenance where, int by)
    {
        if (IsSomewhere(where)) where.LineNumber += by;
    }

    public static void Write(FoundationModule f, TextStream? OUT, TextProvenance at)
    {
        if (IsSomewhere(at))
        {
            TextualInter.WriteText(OUT, at.TextualFilename);
            f.WriteTo(OUT, " %d", at.LineNumber);
        }
        else Writers.WriteLiteral(OUT, "<nowhere>");
    }
}
