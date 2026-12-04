// Ported from Inform 7, inblorb: Chapter 3/Placeholders.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.InblorbTool;

/// <summary>
/// Placeholder variables, such as [AUTHOR], expanded in the templates of web pages
/// (upstream's <c>Placeholders::</c>).
/// </summary>
public sealed partial class InblorbTool
{
    private const int SourceRpl = 1;
    private const int SourceNotesRpl = 2;
    private const int SourceLinksRpl = 3;
    private const int CoverRpl = 4;
    private const int DownloadRpl = 5;
    private const int AuxiliaryRpl = 6;
    private const int PageNumberRpl = 7;
    private const int PageExtentRpl = 8;

    private sealed class Placeholder
    {
        public TextStream PlName = null!;
        public TextStream PlContents = null!;
        public int Reservation;
        public bool Locked;
    }

    private readonly List<Placeholder> placeholders = [];
    private int escapeQuotesMode;

    private void PlaceholdersInitialise()
    {
        PlaceholdersSetTo(Str.Literal("SOURCE"), Str.Literal(""), SourceRpl);
        PlaceholdersSetTo(Str.Literal("SOURCENOTES"), Str.Literal(""), SourceNotesRpl);
        PlaceholdersSetTo(Str.Literal("SOURCELINKS"), Str.Literal(""), SourceLinksRpl);
        PlaceholdersSetTo(Str.Literal("COVER"), Str.Literal(""), CoverRpl);
        PlaceholdersSetTo(Str.Literal("DOWNLOAD"), Str.Literal(""), DownloadRpl);
        PlaceholdersSetTo(Str.Literal("AUXILIARY"), Str.Literal(""), AuxiliaryRpl);
        PlaceholdersSetTo(Str.Literal("PAGENUMBER"), Str.Literal(""), PageNumberRpl);
        PlaceholdersSetTo(Str.Literal("PAGEEXTENT"), Str.Literal(""), PageExtentRpl);
        PlaceholdersSetTo(Str.Literal("CBLORBERRORS"), Str.Literal(""), 0);
        PlaceholdersSetTo(Str.Literal("INBROWSERPLAY"), Str.Literal(""), 0);
        PlaceholdersSetTo(Str.Literal("INTERPRETERSCRIPTS"), Str.Literal(""), 0);
        PlaceholdersSetTo(Str.Literal("OTHERCREDITS"), Str.Literal(""), 0);
        PlaceholdersSetTo(Str.Literal("BLURB"), Str.Literal(""), 0);
        PlaceholdersSetTo(Str.Literal("TEMPLATE"), Str.Literal("Standard"), 0);
        var V = Str.New();
        f.WriteTo(V, "inblorb 4.1");
        PlaceholdersSetTo(Str.Literal("GENERATOR"), V, 0);
        PlaceholdersSetTo(Str.Literal("JAVASCRIPTPRELUDE"), Str.NewFromWideString(javascriptPrelude), 0);
        PlaceholdersSetTo(Str.Literal("FONTTAG"), Str.NewFromWideString(fontTag), 0);
        PlaceholdersSetTo(Str.Literal("MATERIALSFOLDERPATHOPEN"), Str.Literal(""), 0);
        PlaceholdersSetTo(Str.Literal("MATERIALSFOLDERPATHFILE"), Str.Literal(""), 0);
        PlaceholdersSetTo(Str.Literal("SUPPORTSRESOURCEMAP"), Str.Literal(""), 0);
        PlaceholdersSetTo(Str.Literal("RESOURCEMAP"), Str.Literal(""), 0);
        PlaceholdersSetTo(Str.Literal("RESOURCEMAP_TOP"), Str.Literal(""), 0);
        PlaceholdersSetTo(Str.Literal("RESOURCEMAP_TAIL"), Str.Literal(""), 0);

        InitialiseTimeVariables();
    }

    private Placeholder? PlaceholdersFind(TextStream? name)
    {
        foreach (var wv in placeholders)
            if (Str.Eq(wv.PlName, name))
                return wv;
        return null;
    }

    private TextStream? PlaceholdersRead(TextStream? name) => PlaceholdersFind(name)?.PlContents;

    private void PlaceholdersSetToNumber(TextStream var, int v)
    {
        var tempDigits = Str.New();
        f.WriteTo(tempDigits, "%d", v);
        PlaceholdersSetTo(var, tempDigits, 0);
    }

    private void PlaceholdersSetTo(TextStream? var, TextStream? text, int reservation) =>
        PlaceholdersSetToInner(var, text, reservation, false);

    private void PlaceholdersAppendTo(TextStream? var, TextStream? text) =>
        PlaceholdersSetToInner(var, text, 0, true);

    /// <summary>
    /// Sets a placeholder, creating it if need be. A reserved placeholder, set when it is
    /// created, can never be set again.
    /// </summary>
    private void PlaceholdersSetToInner(TextStream? var, TextStream? text, int reservation, bool extend)
    {
        if (verboseMode) f.Print("! [%S] <-- \"%S\"\n", var, text);

        var wv = PlaceholdersFind(var);
        if (wv is not null && reservation > 0)
        {
            BlorbError1S("tried to set reserved variable %S", var);
            return;
        }
        if (wv is null)
        {
            wv = new Placeholder();
            placeholders.Add(wv);
            if (verboseMode) f.Print("! Creating [%S]\n", var);
            wv.PlName = Str.Duplicate(var);
            wv.PlContents = Str.New();
            wv.Reservation = reservation;
        }

        if (extend) Str.Concatenate(wv.PlContents, text);
        else Str.Copy(wv.PlContents, text);
    }

    /// <summary>
    /// Writes the value of a placeholder, as a template is copied to make a web page;
    /// reserved placeholders become special gadgets, and an unknown name is written back
    /// as it was, in square brackets.
    /// </summary>
    private void PlaceholdersWrite(TextStream? OUT, TextStream var)
    {
        bool multiparagraphMode = false;
        var eqm = escapeQuotesMode;
        if (Str.GetFirstChar(var) == '*') { Str.DeleteFirstCharacter(var); escapeQuotesMode = 1; }
        if (Str.GetFirstChar(var) == '*') { Str.DeleteFirstCharacter(var); escapeQuotesMode = 2; }
        if (Str.Eq(var, Str.Literal("BLURB"))) multiparagraphMode = true;
        var wv = PlaceholdersFind(var);
        if (wv is null || wv.Locked)
        {
            f.WriteTo(OUT, "[%S]", var);
        }
        else
        {
            wv.Locked = true;
            if (multiparagraphMode) f.WriteTo(OUT, "<p>");
            switch (wv.Reservation)
            {
                case 0: CopyAnOrdinaryUnreservedPlaceholder(OUT, wv, multiparagraphMode); break;
                case SourceRpl: ExpandSourceOrSourceNotesVariable(OUT, false); break;
                case SourceNotesRpl: ExpandSourceOrSourceNotesVariable(OUT, true); break;
                case SourceLinksRpl: ExpandSourceLinksVariable(); break;
                case CoverRpl: ExpandCoverVariable(OUT); break;
                case DownloadRpl: ExpandDownloadVariable(OUT); break;
                case AuxiliaryRpl: ExpandAuxiliaryVariable(OUT); break;
                case PageNumberRpl: ExpandPageNumberVariable(); break;
                case PageExtentRpl: ExpandPageExtentVariable(); break;
            }
            if (multiparagraphMode) f.WriteTo(OUT, "</p>");
            wv.Locked = false;
            escapeQuotesMode = eqm;
        }
    }

    /// <summary>
    /// Copies an ordinary placeholder, expanding placeholders inside it; in [BLURB],
    /// <c>&lt;br/&gt;</c> and line breaks begin new paragraphs.
    /// </summary>
    private void CopyAnOrdinaryUnreservedPlaceholder(TextStream? OUT, Placeholder wv, bool multiparagraphMode)
    {
        var L = Str.Len(wv.PlContents);
        for (var i = 0; i < L; i++)
        {
            var c = Str.GetAt(wv.PlContents, i);
            if (c == '<'
                && Str.GetAt(wv.PlContents, i + 1) == 'b'
                && Str.GetAt(wv.PlContents, i + 2) == 'r'
                && Str.GetAt(wv.PlContents, i + 3) == '/'
                && Str.GetAt(wv.PlContents, i + 4) == '>' && multiparagraphMode)
            {
                f.WriteTo(OUT, "</p><p>");
                i += 4;
                continue;
            }
            if (c == '[')
            {
                var innerName = Str.New();
                var expanded = false;
                for (var j = i + 1; j < L; j++)
                {
                    var c2 = Str.GetAt(wv.PlContents, j);
                    if (c2 == '[' || c2 == ' ') break;
                    if (c2 == ']')
                    {
                        i = j;
                        PlaceholdersWrite(OUT, innerName);
                        expanded = true;
                        break;
                    }
                    Streams.PutC(c2, innerName);
                }
                if (expanded) continue;
            }
            if ((c == 0x0a || c == 0x0d || c == 0x7f) && multiparagraphMode)
            {
                f.WriteTo(OUT, "<p>");
                continue;
            }
            if (escapeQuotesMode == 1 && c == '\'') f.WriteTo(OUT, "&#39;");
            else if (escapeQuotesMode == 2 && c == '\'') f.WriteTo(OUT, "%%2527");
            else f.WriteTo(OUT, "%c", c);
        }
    }
}
