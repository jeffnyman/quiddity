"""Convert the Unicode tables in inweb's Characters.w into C#.

Takes the bodies of Characters::is_Unicode_punctuation and
Characters::full_Unicode_fold verbatim (their C is valid C# once the
signatures change) and writes CharactersUnicode.cs.
"""
import re
import sys

src = open(sys.argv[1], encoding="utf-8").read().split("\n")
out_path = sys.argv[2]


def body(start_sig):
    i = next(n for n, l in enumerate(src) if l.startswith(start_sig))
    lines = []
    depth = 0
    for l in src[i:]:
        lines.append(l)
        depth += l.count("{") - l.count("}")
        if depth == 0 and len(lines) > 1:
            break
    return lines[1:-1]  # drop signature line and final brace


punct = body("int Characters::is_Unicode_punctuation(inchar32_t c) {")
fold = body("void Characters::full_Unicode_fold(inchar32_t c, inchar32_t *F) {")


def convert(lines):
    res = []
    for l in lines:
        l = l.replace("\t", "    ")
        l = l.replace("return TRUE;", "return true;").replace("return FALSE;", "return false;")
        l = l.replace("Characters::is_ASCII_punctuation", "IsAsciiPunctuation")
        # C comments /* ... */ are fine in C#; // comments too.
        res.append("    " + l)
    return res


header = """// Ported from inweb, foundation module: Chapter 4/Characters.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.
//
// Generated mechanically from the bodies of Characters::is_Unicode_punctuation and
// Characters::full_Unicode_fold, whose C is valid C# as it stands.

namespace Quiddity.Foundation;

public static partial class Characters
{
    /// <summary>
    /// ASCII punctuation, and beyond that all Unicode characters of categories Pc, Pd,
    /// Pe, Pf, Pi, Po and Ps.
    /// </summary>
    public static bool IsUnicodePunctuation(uint c)
    {
"""
middle = """    }

    /// <summary>
    /// Full case folding as defined by Unicode 15.0: <paramref name="c"/> becomes a run of
    /// up to four characters in <paramref name="F"/> (unused entries are 0).
    /// </summary>
    public static void FullUnicodeFold(uint c, uint[] F)
    {
"""
footer = """    }
}
"""
with open(out_path, "w", encoding="utf-8", newline="\n") as f:
    f.write(header)
    f.write("\n".join(convert(punct)) + "\n")
    f.write(middle)
    f.write("\n".join(convert(fold)) + "\n")
    f.write(footer)
print(len(punct), len(fold))
