// Ported from inweb, literate module: Chapter 5/TeX Utilities.w (the parts the Inform tools can reach)
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>
/// Rendering TeX mathematics as plain text, for formats without a mathematics plugin
/// (upstream's <c>TeXUtilities::</c>).
/// </summary>
public sealed class TeXUtilities(LiterateModule lit)
{
    private FoundationModule F => lit.Foundation;

    /// <summary>Macros rendered as fixed text.</summary>
    private static readonly (string Macro, string Text)[] TextMacros =
    [
        ("leq", "<="), ("geq", ">="), ("sim", "~"), ("hbox", ""), ("left", ""), ("right", ""),
        ("Rightarrow", "=>"), ("Leftrightarrow", "<=>"), ("to", "-->"), ("rightarrow", "-->"),
        ("longrightarrow", "-->"), ("leftarrow", "<--"), ("longleftarrow", "<--"),
        ("lbrace", "{"), ("mid", "|"), ("rbrace", "}"), ("cdot", "."), ("cdots", "..."),
        ("dots", "..."), ("times", "*"), ("quad", "  "), ("qquad", "    "), ("TeX", "TeX"),
        ("neq", "!="), ("noteq", "!="), ("ell", "l"), ("log", "log"), ("exp", "exp"),
        ("sin", "sin"), ("cos", "cos"), ("tan", "tan"), ("top", "T"),
    ];

    /// <summary>Macros rendered as a single character.</summary>
    private static readonly (string Macro, uint Character)[] CharacterMacros =
    [
        ("Alpha", 0x0391), ("Beta", 0x0392), ("Gamma", 0x0393), ("Delta", 0x0394),
        ("Epsilon", 0x0395), ("Zeta", 0x0396), ("Eta", 0x0397), ("Theta", 0x0398),
        ("Iota", 0x0399), ("Kappa", 0x039A), ("Lambda", 0x039B), ("Mu", 0x039C),
        ("Nu", 0x039D), ("Xi", 0x039E), ("Omicron", 0x039F), ("Pi", 0x03A0),
        ("Rho", 0x03A1), ("Varsigma", 0x03A2), ("Sigma", 0x03A3), ("Tau", 0x03A4),
        ("Upsilon", 0x03A5), ("Phi", 0x03A6), ("Chi", 0x03A7), ("Psi", 0x03A8),
        ("Omega", 0x03A9), ("alpha", 0x03B1), ("beta", 0x03B2), ("gamma", 0x03B3),
        ("delta", 0x03B4), ("epsilon", 0x03B5), ("zeta", 0x03B6), ("eta", 0x03B7),
        ("theta", 0x03B8), ("iota", 0x03B9), ("kappa", 0x03BA), ("lambda", 0x03BB),
        ("mu", 0x03BC), ("nu", 0x03BD), ("xi", 0x03BE), ("omicron", 0x03BF),
        ("pi", 0x03C0), ("rho", 0x03C1), ("varsigma", 0x03C2), ("sigma", 0x03C3),
        ("tau", 0x03C4), ("upsilon", 0x03C5), ("phi", 0x03C6), ("chi", 0x03C7),
        ("psi", 0x03C8), ("omega", 0x03C9), ("exists", 0x2203), ("in", 0x2208),
        ("forall", 0x2200), ("cap", 0x2229), ("emptyset", 0x2205), ("subseteq", 0x2286),
        ("land", 0x2227), ("lor", 0x2228), ("lnot", 0x00AC), ("sum", 0x03A3),
        ("prod", 0x03A0),
    ];

    public void RemoveMathMode(TextStream? output, TextStream? text)
    {
        var mathMatter = Str.New();
        RemoveMathModeRange(mathMatter, text, 0, Str.Len(text) - 1);
        F.WriteTo(output, "%S", mathMatter);
    }

    public void RemoveMathModeRange(TextStream? output, TextStream? text, int from, int to)
    {
        for (var i = from; i <= to; i++)
        {
            // Fractions: {a \over b}
            if (Str.GetAt(text, i) == '\\' && Str.GetAt(text, i + 1) == 'o' && Str.GetAt(text, i + 2) == 'v' &&
                Str.GetAt(text, i + 3) == 'e' && Str.GetAt(text, i + 4) == 'r' && Str.GetAt(text, i + 5) == '{')
            {
                var bl = 1;
                var j = i - 1;
                for (; j >= from; j--)
                {
                    var c = Str.GetAt(text, j);
                    if (c == '{')
                    {
                        bl--;
                        if (bl == 0) break;
                    }
                    if (c == '}') bl++;
                }
                RemoveMathModeRange(output, text, from, j - 1);
                F.WriteTo(output, "((");
                RemoveMathModeRange(output, text, j + 2, i - 2);
                F.WriteTo(output, ") / (");
                j = i + 6;
                bl = 1;
                for (; j <= to; j++)
                {
                    var c = Str.GetAt(text, j);
                    if (c == '}')
                    {
                        bl--;
                        if (bl == 0) break;
                    }
                    if (c == '{') bl++;
                }
                RemoveMathModeRange(output, text, i + 6, j - 1);
                F.WriteTo(output, "))");
                RemoveMathModeRange(output, text, j + 2, to);
                return;
            }
        }
        for (var i = from; i <= to; i++)
        {
            // Font changes: {\rm ...} and {\it ...}
            if (Str.GetAt(text, i) == '{' && Str.GetAt(text, i + 1) == '\\' &&
                ((Str.GetAt(text, i + 2) == 'r' && Str.GetAt(text, i + 3) == 'm') ||
                 (Str.GetAt(text, i + 2) == 'i' && Str.GetAt(text, i + 3) == 't')) &&
                Str.GetAt(text, i + 4) == ' ')
            {
                RemoveMathModeRange(output, text, from, i - 1);
                var j = i + 5;
                for (; j <= to; j++)
                    if (Str.GetAt(text, j) == '}')
                        break;
                RemoveMathModeRange(output, text, i + 5, j - 1);
                RemoveMathModeRange(output, text, j + 1, to);
                return;
            }
            // Roots: \sqrt{...}, and cube roots {}^3\sqrt{...}
            if (Str.GetAt(text, i) == '\\' && Str.GetAt(text, i + 1) == 's' && Str.GetAt(text, i + 2) == 'q' &&
                Str.GetAt(text, i + 3) == 'r' && Str.GetAt(text, i + 4) == 't' && Str.GetAt(text, i + 5) == '{')
            {
                if (Str.GetAt(text, i - 4) == '{' && Str.GetAt(text, i - 3) == '}' &&
                    Str.GetAt(text, i - 2) == '^' && Str.GetAt(text, i - 1) == '3')
                {
                    RemoveMathModeRange(output, text, from, i - 5);
                    F.WriteTo(output, " curt(");
                }
                else
                {
                    RemoveMathModeRange(output, text, from, i - 1);
                    F.WriteTo(output, " sqrt(");
                }
                int j = i + 6, bl = 1;
                for (; j <= to; j++)
                {
                    var c = Str.GetAt(text, j);
                    if (c == '}')
                    {
                        bl--;
                        if (bl == 0) break;
                    }
                    if (c == '{') bl++;
                }
                RemoveMathModeRange(output, text, i + 6, j - 1);
                F.WriteTo(output, ")");
                RemoveMathModeRange(output, text, j + 1, to);
                return;
            }
        }
        var mathMode = false;
        for (var i = from; i <= to; i++)
        {
            switch (Str.GetAt(text, i))
            {
                case '$':
                    if (Str.GetAt(text, i + 1) == '$') i++;
                    mathMode = !mathMode;
                    break;
                case '~':
                    F.WriteTo(output, mathMode ? " " : "~");
                    break;
                case '\\':
                    i = Macro(output, text, i);
                    break;
                default:
                    Streams.PutC(Str.GetAt(text, i), output);
                    break;
            }
        }
    }

    /// <summary>Renders the macro whose backslash is at <paramref name="i"/>, returning the position of its last character.</summary>
    private int Macro(TextStream? output, TextStream? text, int i)
    {
        var macro = Str.New();
        i++;
        while (i < Str.Len(text) && Characters.IsAlpha(Str.GetAt(text, i)))
            Streams.PutC(Str.GetAt(text, i++), macro);
        if (Str.Eq(macro, Str.Literal("not")))
        {
            if (Str.GetAt(text, i) == '\\')
            {
                Str.Clear(macro);
                i++;
                while (i < Str.Len(text) && Characters.IsAlpha(Str.GetAt(text, i)))
                    Streams.PutC(Str.GetAt(text, i++), macro);
                if (Str.Eq(macro, Str.Literal("exists")))
                {
                    Streams.PutC(0x2204, output);
                }
                else if (Str.Eq(macro, Str.Literal("forall")))
                {
                    Streams.PutC(0x00AC, output);
                    Streams.PutC(0x2200, output);
                }
                else
                {
                    F.Print("Don't know how to apply '\\not' to '\\%S'\n", macro);
                }
            }
            else
            {
                F.Print("Don't know how to apply '\\not' here\n");
            }
        }
        else if (!RenderKnownMacro(output, macro))
        {
            if (Str.Len(macro) > 0)
            {
                var suspect = true;
                for (var k = 0; k < Str.Len(macro); k++)
                {
                    var c = Str.GetAt(macro, k);
                    if (c is >= 'A' and <= 'Z') continue;
                    if (c is >= 'a' and <= 'z') continue;
                    suspect = false;
                }
                if (Str.Eq(macro, Str.Literal("n"))) suspect = false;
                if (Str.Eq(macro, Str.Literal("t"))) suspect = false;
                if (suspect)
                    F.Print("[Passing through unknown TeX macro \\%S:\n  %S\n", macro, text);
            }
            F.WriteTo(output, "\\%S", macro);
        }
        return i - 1;
    }

    private bool RenderKnownMacro(TextStream? output, TextStream macro)
    {
        foreach (var (name, text) in TextMacros)
            if (Str.Eq(macro, Str.Literal(name)))
            {
                F.WriteTo(output, text);
                return true;
            }
        foreach (var (name, c) in CharacterMacros)
            if (Str.Eq(macro, Str.Literal(name)))
            {
                Streams.PutC(c, output);
                return true;
            }
        return false;
    }
}
