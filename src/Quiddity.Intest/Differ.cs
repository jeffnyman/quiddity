// Ported from intest: Chapter 3/The Differ.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Intest;

/// <summary>What an <see cref="Edit"/> does to the ideal text.</summary>
public enum EditForm
{
    /// <summary>A piece of the ideal which the actual text does not have.</summary>
    Delete = -1,

    /// <summary>A piece the two texts have in common.</summary>
    Preserve = 0,

    /// <summary>A piece of the actual text which the ideal does not have.</summary>
    Insert = 1,
}

/// <summary>A nonempty piece of text to be deleted, preserved or inserted (upstream's <c>edit</c>).</summary>
public sealed class Edit(TextStream fragment, EditForm form)
{
    public TextStream Fragment { get; } = fragment;

    public EditForm Form { get; } = form;
}

/// <summary>
/// The edits which turn an ideal text into an actual one (upstream's <c>diff_results</c>):
/// none at all if, and only if, the two match.
/// </summary>
public sealed class DiffResults(TextStream? ideal, TextStream? actual, List<Edit> edits)
{
    public TextStream? Ideal { get; } = ideal;

    public TextStream? Actual { get; } = actual;

    public List<Edit> Edits { get; internal set; } = edits;
}

/// <summary>
/// Text matching in the style of the Unix tool diff, with attention to word boundaries
/// so as to produce readable results (upstream's <c>Differ::</c>). Two texts match even
/// if they differ in their Inform banner lines, and, when platform variance is allowed,
/// in their runs of forward and back slashes.
/// </summary>
public sealed class Differ(FoundationModule f)
{
    private const int MinimumSpliceWorthBotheringWith = 5;

    /// <summary>
    /// Whether text results show deletions and insertions in terminal colours (red and
    /// green), rather than as <c>&lt;deleted:...&gt;</c> and <c>&lt;inserted:...&gt;</c>
    /// (upstream's <c>results_colouring</c>).
    /// </summary>
    public bool ColourUsage { get; set; } = true;

    private static Edit NewEdit(StringPosition from, StringPosition to, EditForm form)
    {
        var fragment = Str.New();
        Str.Substr(fragment, from, to);
        return new Edit(fragment, form);
    }

    /// <summary>Prints a list of edits; with none, the original text.</summary>
    public void PrintEditList(TextStream? output, List<Edit>? edits, TextStream? original)
    {
        if (edits is null)
        {
            f.WriteTo(output, "%S", original);
            return;
        }
        foreach (var e in edits)
            switch (e.Form)
            {
                case EditForm.Delete:
                    f.WriteTo(output, ColourUsage ? "\u001b[31m" : "<deleted:");
                    f.WriteTo(output, "%S", e.Fragment);
                    f.WriteTo(output, ColourUsage ? "\u001b[0m" : ">");
                    break;
                case EditForm.Preserve:
                    f.WriteTo(output, "%S", e.Fragment);
                    break;
                case EditForm.Insert:
                    f.WriteTo(output, ColourUsage ? "\u001b[32m" : "<inserted:");
                    f.WriteTo(output, "%S", e.Fragment);
                    f.WriteTo(output, ColourUsage ? "\u001b[0m" : ">");
                    break;
            }
    }

    /// <summary>Prints a list of edits as a page of HTML, with CSS spans for deletions and insertions.</summary>
    public void PrintEditListAsHtml(TextStream? output, List<Edit>? edits, TextStream? original)
    {
        f.WriteTo(output, "<html>\n<body>\n<p class=\"node\">\n");
        if (edits is null) PrintFragmentAsHtml(output, original);
        else
            foreach (var e in edits)
                switch (e.Form)
                {
                    case EditForm.Delete:
                        f.WriteTo(output, "<span class=\"deletion\">");
                        PrintFragmentAsHtml(output, e.Fragment);
                        f.WriteTo(output, "</span>");
                        break;
                    case EditForm.Preserve:
                        PrintFragmentAsHtml(output, e.Fragment);
                        break;
                    case EditForm.Insert:
                        f.WriteTo(output, "<span class=\"insertion\">");
                        PrintFragmentAsHtml(output, e.Fragment);
                        f.WriteTo(output, "</span>");
                        break;
                }
        f.WriteTo(output, "</p>\n</body>\n</html>\n");
    }

    /// <summary>Prints text as HTML, escaping <c>&lt;</c>, <c>&gt;</c> and <c>&amp;</c>, with <c>&lt;br&gt;</c> for each newline.</summary>
    public void PrintFragmentAsHtml(TextStream? output, TextStream? original)
    {
        for (var i = 0; i < Str.Len(original); i++)
        {
            var c = Str.GetAt(original, i);
            switch (c)
            {
                case '<': f.WriteTo(output, "&lt;"); break;
                case '>': f.WriteTo(output, "&gt;"); break;
                case '&': f.WriteTo(output, "&amp;"); break;
                case '\n': f.WriteTo(output, "<br>"); break;
                default: Streams.PutC(c, output); break;
            }
        }
    }

    /// <summary>
    /// The edits which turn <paramref name="ideal"/> into <paramref name="actual"/>: none if
    /// they match.
    /// </summary>
    public DiffResults Diff(TextStream? ideal, TextStream? actual, bool allowPlatformVariance)
    {
        var dr = new DiffResults(ideal, actual, DiffOuter(ideal, actual, allowPlatformVariance));
        foreach (var e in dr.Edits)
            if (e.Form != EditForm.Preserve)
                return dr;
        dr.Edits = [];
        return dr;
    }

    private const string BannerTemplate = "(%c*?)(Release %d+ / Serial number %d+ / Inform %c+?\n)%c*";

    private List<Edit> DiffOuter(TextStream? a, TextStream? b, bool allowPlatformVariance)
    {
        var edits = new List<Edit>();
        var aFrom = Str.Start(a);
        var aTo = Str.End(a);
        var bFrom = Str.Start(b);
        var bTo = Str.End(b);

        // Any correctly formed Inform banner matches any other: diff around them
        var mr = new MatchResults();
        if (Regexp.Match(mr, a, BannerTemplate))
        {
            var aVer = Str.Plus(aFrom, Str.Len(mr.Exp[0]));
            var aPost = Str.Plus(aVer, Str.Len(mr.Exp[1]));
            if (Regexp.Match(mr, b, BannerTemplate))
            {
                var bVer = Str.Plus(bFrom, Str.Len(mr.Exp[0]));
                var bPost = Str.Plus(bVer, Str.Len(mr.Exp[1]));
                DiffInner(edits, aFrom, aVer, bFrom, bVer, allowPlatformVariance);
                edits.Add(NewEdit(aVer, aPost, EditForm.Preserve));
                DiffInner(edits, aPost, aTo, bPost, bTo, allowPlatformVariance);
                mr.DisposeOf();
                return edits;
            }
            mr.DisposeOf();
        }

        DiffInner(edits, aFrom, aTo, bFrom, bTo, allowPlatformVariance);
        return edits;
    }

    private static bool IsSlash(uint c) => c == '/' || c == '\\';

    private static bool Mirrored(uint a, uint b) => (a == '/' && b == '\\') || (a == '\\' && b == '/');

    private void DiffInner(List<Edit> edits, StringPosition aFrom, StringPosition aTo,
        StringPosition bFrom, StringPosition bTo, bool allowPlatformVariance)
    {
        var aLen = Str.WidthBetween(aFrom, aTo);
        var bLen = Str.WidthBetween(bFrom, bTo);
        if (aLen == 0 && bLen == 0) return;
        if (aLen < 0) InternalErrorException.Raise("A text negative");
        if (bLen < 0) InternalErrorException.Raise("B text negative");

        // If A is empty B must be inserted, if B is empty A must be deleted
        if (aLen == 0)
        {
            edits.Add(NewEdit(bFrom, bTo, EditForm.Insert));
            return;
        }
        if (bLen == 0)
        {
            edits.Add(NewEdit(aFrom, aTo, EditForm.Delete));
            return;
        }

        // Any common prefix, ending at a word boundary, can be preserved
        var aAfterPrefix = aFrom;
        var bAfterPrefix = bFrom;
        for (; Str.Index(aAfterPrefix) < Str.Index(aTo) && Str.Index(bAfterPrefix) < Str.Index(bTo);
             aAfterPrefix = Str.Forward(aAfterPrefix), bAfterPrefix = Str.Forward(bAfterPrefix))
        {
            uint a = Str.Get(aAfterPrefix), b = Str.Get(bAfterPrefix);
            if (a == b) continue;
            if (allowPlatformVariance && Mirrored(a, b))
            {
                while (IsSlash(Str.Get(aAfterPrefix))) aAfterPrefix = Str.Forward(aAfterPrefix);
                while (IsSlash(Str.Get(bAfterPrefix))) bAfterPrefix = Str.Forward(bAfterPrefix);
            }
            else break;
        }
        while (Str.WidthBetween(aFrom, aAfterPrefix) > 0 &&
               !Boundary(Str.Get(Str.Back(aAfterPrefix)), Str.Get(aAfterPrefix)))
        {
            aAfterPrefix = Str.Back(aAfterPrefix);
            bAfterPrefix = Str.Back(bAfterPrefix);
        }
        if (Str.WidthBetween(aFrom, aAfterPrefix) > 0)
        {
            edits.Add(NewEdit(aFrom, aAfterPrefix, EditForm.Preserve));
            DiffInner(edits, aAfterPrefix, aTo, bAfterPrefix, bTo, allowPlatformVariance);
            return;
        }

        // Similarly, any common suffix going back to the start of a whole word
        var aSuffix = aTo;
        var bSuffix = bTo;
        for (; Str.Index(aSuffix) > Str.Index(aFrom) && Str.Index(bSuffix) > Str.Index(bFrom);
             aSuffix = Str.Back(aSuffix), bSuffix = Str.Back(bSuffix))
        {
            uint a = Str.Get(Str.Back(aSuffix)), b = Str.Get(Str.Back(bSuffix));
            if (a == b) continue;
            if (allowPlatformVariance && Mirrored(a, b))
            {
                while (IsSlash(Str.Get(Str.Back(aSuffix)))) aSuffix = Str.Back(aSuffix);
                while (IsSlash(Str.Get(Str.Back(bSuffix)))) bSuffix = Str.Back(bSuffix);
            }
            else break;
        }
        while (Str.WidthBetween(aSuffix, aTo) > 0 &&
               !Boundary(Str.Get(Str.Back(aSuffix)), Str.Get(aSuffix)))
        {
            aSuffix = Str.Forward(aSuffix);
            bSuffix = Str.Forward(bSuffix);
        }
        if (Str.WidthBetween(aSuffix, aTo) > 0)
        {
            DiffInner(edits, aFrom, aSuffix, bFrom, bSuffix, allowPlatformVariance);
            edits.Add(NewEdit(aSuffix, aTo, EditForm.Preserve));
            return;
        }

        // Splice around the longest common substring at word boundaries, if not trivially short
        uint A(int n) => Str.Get(Str.Plus(aFrom, n));
        uint B(int n) => Str.Get(Str.Plus(bFrom, n));
        int maxI = -1, maxJ = -1, maxLen = 0;
        for (var i = 0; i < aLen; i++)
            if (i == 0 || Boundary(A(i - 1), A(i)))
                for (var j = 0; j < bLen; j++)
                    if (j == 0 || Boundary(B(j - 1), B(j)))
                    {
                        var k = 0;
                        while (i + k < aLen && j + k < bLen && A(i + k) == B(j + k)) k++;
                        while (k > MinimumSpliceWorthBotheringWith && !Boundary(A(i + k - 1), A(i + k))) k--;
                        if (k > maxLen)
                        {
                            maxLen = k;
                            maxI = i;
                            maxJ = j;
                        }
                    }
        if (maxLen >= MinimumSpliceWorthBotheringWith)
        {
            var aSplice = Str.Plus(aFrom, maxI);
            var bSplice = Str.Plus(bFrom, maxJ);
            var aPost = Str.Plus(aSplice, maxLen);
            var bPost = Str.Plus(bSplice, maxLen);
            DiffInner(edits, aFrom, aSplice, bFrom, bSplice, allowPlatformVariance);
            edits.Add(NewEdit(aSplice, aPost, EditForm.Preserve));
            DiffInner(edits, aPost, aTo, bPost, bTo, allowPlatformVariance);
            return;
        }

        // If all else fails we can always just delete A and insert B
        edits.Add(NewEdit(aFrom, aTo, EditForm.Delete));
        edits.Add(NewEdit(bFrom, bTo, EditForm.Insert));
    }

    /// <summary>Whether there is a word boundary between two adjacent characters.</summary>
    public static bool Boundary(uint c, uint d) => !(Characters.IsAlpha(c) && Characters.IsAlpha(d));

    public void PrintResults(TextStream? output, DiffResults dr, TextStream? original) =>
        PrintEditList(output, dr.Edits, original);

    public void PrintResultsAsHtml(TextStream? output, DiffResults dr, TextStream? original) =>
        PrintEditListAsHtml(output, dr.Edits, original);
}
