"""Convert CheapGlk's generated Unicode tables (cgunigen.c) into C#.

Usage: python tools/gen-cheapglk-unicode.py upstream/src/cheapglk/cgunigen.c \
           src/Quiddity.Ephemeris/CheapGlk/CgUnigen.cs

cgunigen.c is itself generated (by CheapGlk's casemap.py, from Unicode 4.0.1 data) and is
#included into cgunicod.c. It holds arrays and macros which expand to switch statements.
This script writes the same tables as static readonly arrays, and the macros as static
methods with the same lookup structure:

  GET_CASE_BLOCK(ch, &block)              -> GetCaseBlock(ch): a uint[512], [2*(ch&0xFF)+target]
  GET_CASE_SPECIAL(ch, &special)          -> GetCaseSpecial(ch): a uint[3] (upper, lower, title)
  unigen_special_array                    -> UnigenSpecialArray
  RETURN_COMBINING_CLASS(ch)              -> CombiningClass(ch), the switch kept as is
  RETURN_COMPOSITION(ch1, ch2)            -> CheckComposition(ch1, ch2), the switch kept as is
  unigen_decomp_data                      -> UnigenDecompData
  GET_DECOMP_BLOCK(ch, &block)            -> GetDecompBlock(ch): a uint[512], [2*(ch&0xFF)+0/1]
  GET_DECOMP_SPECIAL(ch, &count, &pos)    -> GetDecompSpecial(ch, out count, out pos)
"""
import re
import sys

src_path, out_path = sys.argv[1], sys.argv[2]
with open(src_path, encoding="latin-1") as f:
    text = f.read().replace("\r\n", "\n")
lines = text.split("\n")

INT = r"(0x[0-9a-fA-F]+|[0-9]+)"


def num(s):
    return int(s, 0)


def array_body(start_index):
    """The lines of an array initializer, from the line after its declaration to '};'."""
    body = []
    for l in lines[start_index + 1:]:
        if l.startswith("};"):
            break
        body.append(l)
    return body


def macro_body(name):
    """The lines of a #define, with the trailing backslashes removed."""
    i = next(n for n, l in enumerate(lines) if l.startswith("#define " + name + "("))
    body = []
    for l in lines[i + 1:]:
        cont = l.rstrip().endswith("\\")
        body.append(l.rstrip()[:-1].rstrip() if cont else l.rstrip())
        if not cont:
            break
    return body


def pairs_block(start_index):
    vals = []
    for l in array_body(start_index):
        m = re.match(r"\s*\{\s*" + INT + r",\s*" + INT + r"\s*\},", l)
        if m:
            vals.append((num(m.group(1)), num(m.group(2))))
    assert len(vals) == 256, (start_index, len(vals))
    return vals


def flat_numbers(start_index, inline_rest=""):
    vals = []
    for l in [inline_rest] + array_body(start_index):
        l = re.sub(r"/\*.*?\*/", "", l)
        for t in re.findall(INT, l):
            vals.append(num(t))
    return vals


case_blocks = {}
decomp_blocks = {}
specials = {}
special_array = None
decomp_data = None

for n, l in enumerate(lines):
    m = re.match(r"static gli_case_block_t (unigen_case_block_0x[0-9a-f]+)\[256\] = \{", l)
    if m:
        case_blocks[m.group(1)] = pairs_block(n)
        continue
    m = re.match(r"static gli_decomp_block_t (unigen_decomp_block_0x[0-9a-f]+)\[256\] = \{", l)
    if m:
        decomp_blocks[m.group(1)] = pairs_block(n)
        continue
    m = re.match(r"static gli_case_special_t (unigen_special_0x[0-9a-f]+) = \{ " + INT + ", " + INT + ", " + INT + r" \};", l)
    if m:
        specials[m.group(1)] = (num(m.group(2)), num(m.group(3)), num(m.group(4)))
        continue
    if l.startswith("static glui32 unigen_special_array[] = {"):
        special_array = flat_numbers(n)
        continue
    m = re.match(r"static glui32 unigen_decomp_data\[(\d+)\] = \{", l)
    if m:
        # The last line of this array ends with "};" on the same line as data.
        vals = []
        for l2 in lines[n + 1:]:
            done = "};" in l2
            l2 = l2.replace("};", "")
            vals += [num(t) for t in re.findall(INT, l2)]
            if done:
                break
        assert len(vals) == int(m.group(1)), (len(vals), m.group(1))
        decomp_data = vals
        continue

assert special_array is not None and decomp_data is not None


def name_switch(macro):
    """A macro which is a switch from case values to array names (or NULL)."""
    body = macro_body(macro)
    res = []
    pending = []
    for l in body:
        m = re.match(r"\s*case " + INT + ":$", l)
        if m:
            pending.append(num(m.group(1)))
            continue
        m = re.match(r"\s*\*\w+ = (\w+);$", l)
        if m:
            for c in pending:
                res.append((c, m.group(1)))
            pending = []
    return res


case_block_switch = name_switch("GET_CASE_BLOCK")
special_switch = name_switch("GET_CASE_SPECIAL")
decomp_block_switch = name_switch("GET_DECOMP_BLOCK")

decomp_special = []
pending = []
for l in macro_body("GET_DECOMP_SPECIAL"):
    m = re.match(r"\s*case " + INT + ":$", l)
    if m:
        pending.append(num(m.group(1)))
        continue
    m = re.match(r"\s*\*countptr = " + INT + r"; \*posptr = " + INT + ";$", l)
    if m:
        for c in pending:
            decomp_special.append((c, num(m.group(1)), num(m.group(2))))
        pending = []
assert not pending


def switch_code(macro, args):
    """A RETURN_ macro's body, which is valid C# once the casts are removed."""
    out = []
    for l in macro_body(macro):
        for a in args:
            l = l.replace("(glui32)(" + a + ")", "(" + a + ")")
        out.append("        " + l)
    return out


combining = switch_code("RETURN_COMBINING_CLASS", ["ch"])
composition = switch_code("RETURN_COMPOSITION", ["ch1", "ch2"])


def hexs(v):
    return "0x%x" % v


def emit_array(out, name, vals, per_line=8):
    out.append("    private static readonly uint[] %s =" % name)
    out.append("    [")
    for i in range(0, len(vals), per_line):
        out.append("        " + ", ".join(hexs(v) for v in vals[i:i + per_line]) + ",")
    out.append("    ];")
    out.append("")


out = []
out.append("// Ported from CheapGlk 1.0.6: cgunigen.c (generated by tools/gen-cheapglk-unicode.py; do not edit).")
out.append("// Copyright (c) 1998-2016 Andrew Plotkin. Licensed under the MIT License (see NOTICE).")
out.append("// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.")
out.append("")
out.append("namespace Quiddity.Ephemeris.CheapGlk;")
out.append("")
out.append("// Derived from Unicode data files, Unicode version 4.0.1, as cgunigen.c is. The tables")
out.append("// are immutable, so they are static. A gli_case_block_t[256] is flattened to a uint[512]")
out.append("// indexed [2 * (ch & 0xFF) + n], as is a gli_decomp_block_t[256].")
out.append("#pragma warning disable CA1707 // C names, kept for traceability")
out.append("public sealed partial class CheapGlk")
out.append("{")

for name in sorted(case_blocks, key=lambda s: int(s.split("0x")[1], 16)):
    emit_array(out, name, [v for p in case_blocks[name] for v in p], 8)

out.append("    /// <summary><c>GET_CASE_BLOCK</c>: the case block for <paramref name=\"ch\"/>, or null.</summary>")
out.append("    private static uint[]? GetCaseBlock(uint ch)")
out.append("    {")
out.append("        switch (ch >> 8)")
out.append("        {")
for c, name in case_block_switch:
    out.append("            case %s: return %s;" % (hexs(c), name))
out.append("            default: return null;")
out.append("        }")
out.append("    }")
out.append("")

emit_array(out, "unigen_special_array", special_array, 8)

for name in sorted(specials, key=lambda s: int(s.split("0x")[1], 16)):
    a, b, c = specials[name]
    out.append("    private static readonly uint[] %s = [%d, %d, %d];" % (name, a, b, c))
out.append("")

out.append("    /// <summary><c>GET_CASE_SPECIAL</c>: the special-case entry for <paramref name=\"ch\"/>, or null.</summary>")
out.append("    private static uint[]? GetCaseSpecial(uint ch)")
out.append("    {")
out.append("        switch (ch)")
out.append("        {")
for c, name in special_switch:
    out.append("            case %s: return %s;" % (hexs(c), name))
out.append("            default: return null;")
out.append("        }")
out.append("    }")
out.append("")

out.append("    /// <summary><c>RETURN_COMBINING_CLASS</c>, as cgunicod.c's <c>combining_class</c>.</summary>")
out.append("    private static uint CombiningClass(uint ch)")
out.append("    {")
out += combining
out.append("    }")
out.append("")

out.append("    /// <summary><c>RETURN_COMPOSITION</c>, as cgunicod.c's <c>check_composition</c>.</summary>")
out.append("    private static uint CheckComposition(uint ch1, uint ch2)")
out.append("    {")
out += composition
out.append("    }")
out.append("")

emit_array(out, "unigen_decomp_data", decomp_data, 8)

for name in sorted(decomp_blocks, key=lambda s: int(s.split("0x")[1], 16)):
    emit_array(out, name, [v for p in decomp_blocks[name] for v in p], 8)

out.append("    /// <summary><c>GET_DECOMP_BLOCK</c>: the decomposition block for <paramref name=\"ch\"/>, or null.</summary>")
out.append("    private static uint[]? GetDecompBlock(uint ch)")
out.append("    {")
out.append("        switch (ch >> 8)")
out.append("        {")
for c, name in decomp_block_switch:
    out.append("            case %s: return %s;" % (hexs(c), name))
out.append("            default: return null;")
out.append("        }")
out.append("    }")
out.append("")

out.append("    /// <summary><c>GET_DECOMP_SPECIAL</c>: the decomposition of a character outside the blocks.</summary>")
out.append("    private static void GetDecompSpecial(uint ch, out uint count, out uint pos)")
out.append("    {")
out.append("        // In the C, *posptr is left unset when the count is zero; it is never read then.")
out.append("        pos = 0;")
out.append("        switch (ch)")
out.append("        {")
for c, cnt, p in decomp_special:
    out.append("            case %s: count = %d; pos = %d; break;" % (hexs(c), cnt, p))
out.append("            default: count = 0; break;")
out.append("        }")
out.append("    }")
out.append("}")
out.append("#pragma warning restore CA1707")
out.append("")

with open(out_path, "w", encoding="utf-8", newline="") as f:
    f.write("\n".join(out))

print("case blocks %d, specials %d, decomp blocks %d, decomp specials %d, decomp data %d, special array %d"
      % (len(case_blocks), len(specials), len(decomp_blocks), len(decomp_special), len(decomp_data), len(special_array)))
