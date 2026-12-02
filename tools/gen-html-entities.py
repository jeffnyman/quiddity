"""Convert the entity table in inweb's HTML Entities.w into C#."""
import re
import sys

src = open(sys.argv[1], encoding="utf-8").read()
pat = re.compile(r'if \(Str::eq\(entity, I"([^"]*)"\)\) \{ if \(A\) \*A = (\d+);(?: if \(B\) \*B = (\d+);)? return TRUE; \}')
entries = []
seen = set()
for m in pat.finditer(src):
    name, a, b = m.group(1), m.group(2), m.group(3)
    if name in seen:
        continue
    seen.add(name)
    entries.append((name, a, b))
count = len(re.findall(r'if \(Str::eq\(entity, I"', src))
assert count == len(pat.findall(src)), (count, len(pat.findall(src)))

lines = []
for name, a, b in entries:
    if b is None:
        lines.append(f'        ["{name}"] = ({a}u, null),')
    else:
        lines.append(f'        ["{name}"] = ({a}u, {b}u),')

out = """// Ported from inweb, foundation module: Chapter 5/HTML Entities.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.
//
// The table of named entities is generated mechanically from upstream's
// sequence of comparisons, one entry per comparison.

using System.Collections.Frozen;

namespace Quiddity.Foundation;

/// <summary>HTML5 character entities (upstream's <c>HTMLEntities::</c>).</summary>
public static class HtmlEntities
{
    /// <summary>
    /// Whether <paramref name="entity"/> is a valid HTML5 entity (some need no trailing
    /// semicolon). If so, <paramref name="a"/> and <paramref name="b"/> are set to the
    /// code points it stands for, <paramref name="b"/> being 0 unless it is a digraph;
    /// if not, neither is changed. As upstream, a single-character named entity leaves
    /// <paramref name="b"/> unchanged.
    /// </summary>
    public static bool Parse(TextStream? entity, ref uint a, ref uint b)
    {
        if (Str.GetAt(entity, 0) != '&') return false;
        if (Str.GetAt(entity, 1) == '#')
        {
            int numberBase = 10, from = 2;
            if (Str.GetAt(entity, 2) is 'x' or 'X')
            {
                numberBase = 16;
                from = 3;
            }
            int total = 0, dc = 0;
            while (Str.GetAt(entity, from) != 0)
            {
                int dval;
                var digit = Str.GetAt(entity, from);
                if (digit is >= '0' and <= '9') dval = (int)digit - '0';
                else if (numberBase == 16 && digit is >= 'a' and <= 'f') dval = 10 + (int)digit - 'a';
                else if (numberBase == 16 && digit is >= 'A' and <= 'F') dval = 10 + (int)digit - 'A';
                else if (digit == ';') break;
                else return false;
                total = unchecked(numberBase * total + dval);
                dc++;
                from++;
                if (dc > 7) return false;
            }
            if (dc == 0) return false;
            a = unchecked((uint)total);
            b = 0;
            return true;
        }
        if (Named.TryGetValue(entity!.ToString(), out var value))
        {
            a = value.A;
            if (value.B is { } second) b = second;
            return true;
        }
        return false;
    }

    private static readonly FrozenDictionary<string, (uint A, uint? B)> Named = new Dictionary<string, (uint A, uint? B)>(StringComparer.Ordinal)
    {
""" + "\n".join(lines) + """
    }.ToFrozenDictionary(StringComparer.Ordinal);
}
"""
with open(sys.argv[2], "w", encoding="utf-8", newline="\n") as f:
    f.write(out)
print(len(entries), count)
