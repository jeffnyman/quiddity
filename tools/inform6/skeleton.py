#!/usr/bin/env python3
"""Generates the skeleton of the C# port of Inform 6 (src/Quiddity.Inform6).

Reads the declarations dumped by tools/inform6/ast.sh and writes, for each
upstream file NAME.c, a file Name.cs holding a part of the partial class
Inform6Compiler: the file's globals as fields, and its functions as methods
whose bodies throw until ported. header.h becomes Header.cs (its active
object-like macros, as constants) and Structures.cs (its types, with those
local to one .c file). The mapping of C types and names is described in
docs/architecture/porting-conventions.md, under "Inform 6".

  python3 tools/inform6/skeleton.py <ast-dir> <output-dir>

The output is a starting point, refined by hand as each file is ported; it
is not regenerated afterwards.
"""
import json, glob, os, re, sys

AST, OUT = sys.argv[1], sys.argv[2]
HEADER = "upstream/src/inform6/header.h"

KEYWORDS = set("""abstract as base bool break byte case catch char checked class const continue
decimal default delegate do double else enum event explicit extern false finally fixed float
for foreach goto if implicit in int interface internal is lock long namespace new null object
operator out override params private protected public readonly ref return sbyte sealed short
sizeof stackalloc static string struct switch this throw true try typeof uint ulong unchecked
unsafe ushort using virtual void volatile while""".split())

# Types that become classes rather than structs: those holding fixed-size
# arrays (copied by value in C, so they need an explicit copy here), those
# linked through pointers, and those used through pointers into arrays.
CLASSES = {"prop", "fpropt", "fproptg", "objecttz", "keyword_group", "assembly_instruction",
           "huffentity_t", "huffbitlist_t", "tlb", "dict_tree_node", "debug_locations",
           "df_function_t", "df_reference_t", "LexicalBlock", "debug_backpatch_accumulator"}

def pascal(name):
    if not re.search(r"[a-z]", name):
        return name
    parts = [p for p in name.split("_") if p]
    return "".join(p[0].upper() + p[1:] for p in parts) or name

def ident(name):
    return "@" + name if name in KEYWORDS else name

nodes = {}
for path in sorted(glob.glob(os.path.join(AST, "*.json"))):
    nodes[os.path.basename(path)[:-5]] = json.load(open(path))

# Typedef names, struct tags and enums.
typedefs, tag_to_typedef, records, enums = {}, {}, {}, {}
for unit, ns in nodes.items():
    for n in ns:
        if n["kind"] == "TypedefDecl":
            typedefs.setdefault(n["name"], (n["_file"], n["type"]["qualType"]))
            m = re.match(r"(struct|enum|union) (\w+)$", n["type"]["qualType"])
            if m:
                tag_to_typedef.setdefault(m.group(2), n["name"])
        elif n["kind"] == "RecordDecl" and n.get("completeDefinition") and n.get("name"):
            records.setdefault(n["name"], (n["_file"], n))
        elif n["kind"] == "EnumDecl" and n.get("name"):
            enums.setdefault(n["name"], (n["_file"], n))

def type_name(c):
    """The C# name of a C struct type, given its typedef or tag name."""
    c = tag_to_typedef.get(c, c)
    if c == "memory_list":
        return "MemoryList"
    return pascal(c.removesuffix("_t")) if c.endswith("_t") else pascal(c)

STRUCTS = set(tag_to_typedef.values()) | set(records)
SCALARS = {"int": "int", "int32": "int", "signed int": "int", "unsigned int": "uint",
           "uint32": "uint", "uchar": "byte", "unsigned char": "byte", "char": "sbyte",
           "size_t": "int", "long": "long", "long int": "long", "double": "double",
           "float": "float", "fpos_t": "long", "void": "void", "time_t": "long",
           "TIMEVALUE": "long", "struct timespec": "long"}

def base(c):
    c = c.strip()
    c = re.sub(r"^const ", "", c)
    c = re.sub(r"\bconst\b", "", c).strip()
    if c.startswith("enum ") or c in enums or (c in typedefs and typedefs[c][1].startswith("enum ")):
        return "int"
    c = re.sub(r"^struct ", "", c)
    if c in SCALARS:
        return SCALARS[c]
    if c in STRUCTS or c in tag_to_typedef:
        return type_name(c)
    return None

def cs_type(c, role):
    """role: 'field', 'param' or 'return'."""
    c = c.strip()
    fp = re.match(r"(.+?)\s*\(\*\)\((.*)\)$", c)
    if fp:
        ret = cs_type(fp.group(1), "return")
        args = [a for a in fp.group(2).split(",") if a.strip() not in ("", "void")]
        targs = [cs_type(a, "param") for a in args]
        if ret == "void":
            return "Action" + ("<" + ", ".join(targs) + ">" if targs else "")
        return "Func<" + ", ".join(targs + [ret]) + ">"
    arr = re.match(r"(.+?)\s*((\[\d+\])+)$", c)
    if arr:
        inner = cs_type(arr.group(1), "field")
        if inner.endswith("[]") and inner[:-2] in class_names:
            inner = inner[:-2]  # an array of pointers to objects
        dims = len(re.findall(r"\[", arr.group(2)))
        return inner + "[]" * dims
    is_const = c.startswith("const ")
    stars = len(c) - len(c.rstrip("* "))
    stars = c.count("*")
    bare = c.replace("*", "").strip()
    b = base(bare)
    if bare.replace("const", "").strip() in ("char", "uchar", "unsigned char"):
        if stars == 0:
            return b
        stars -= 1
        b = "CStr"
    elif bare.replace("const", "").strip() == "FILE":
        stars -= 1
        b = "CFile"
    elif bare.replace("const", "").strip() == "void" and stars:
        stars -= 1
        b = "object"
    if b is None:
        b = "object /* " + c + " */"
    if stars == 0:
        return b
    if role == "param":
        if stars == 1:
            return ("in " if is_const and b not in ("int", "uint", "byte") else "ref ") + b
        return "ref " + b + "[]" * (stars - 1)
    return b + "[]" * stars

def default_for(t, ctype):
    arr = re.findall(r"\[(\d+)\]", ctype)
    if arr and "(*)" not in ctype:
        elem = t.split("[")[0]
        if len(arr) == 1:
            if elem in class_names:
                return f" = Inform6Compiler.NewArray<{elem}>({arr[0]})"
            return f" = new {elem}[{arr[0]}]"
        return f" = Inform6Compiler.NewArray2<{elem}>({arr[0]}, {arr[1]})"
    if t in class_names and "*" not in ctype:
        return " = new()"
    if t.endswith("[]") or t in class_names or t in ("CFile", "object") or t.startswith(("Func<", "Action")):
        return " = null!"
    return ""

class_names = {type_name(c) for c in CLASSES} | {"MemoryList"}

def doc_comment(text):
    return "    /// <summary>C: <c>" + text.replace("&", "&amp;").replace("<", "&lt;").replace(">", "&gt;") + "</c></summary>\n"

HEADER_COMMENT = """// Ported from Inform 6.45: {src}
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

"""

# Names used, to report collisions.
used = {}
def claim(name, what):
    used.setdefault(name, []).append(what)

os.makedirs(OUT, exist_ok=True)

# ---- Structures.cs
lines = [HEADER_COMMENT.format(src="header.h and file-local types"), "namespace Quiddity.Inform6;\n"]
done = set()
for tag, (f, rec) in records.items():
    name = type_name(tag)
    if name in done or name == "MemoryList":
        continue
    done.add(name)
    kind = "class" if name in class_names else "struct"
    lines.append(f"\n/// <summary>C: <c>{tag_to_typedef.get(tag, tag)}</c> ({f}).</summary>")
    lines.append(f"public sealed {kind} {name}" if kind == "class" else f"public struct {name}")
    lines.append("{")
    for fd in rec.get("inner", []):
        if fd["kind"] != "FieldDecl":
            continue
        ft = fd["type"]["qualType"]
        if ft.startswith("union"):
            lines.append(f"    // C union field {fd.get('name', '')}: ported by hand.")
            continue
        t = cs_type(ft, "field")
        init = default_for(t, ft) if kind == "class" else ""
        if kind == "struct" and init.startswith(" = new"):
            init = ""
        lines.append(f"    public {t} {pascal(fd['name'])}{init}; // {ft}")
    lines.append("}")
open(os.path.join(OUT, "Structures.cs"), "w", newline="\n").write("\n".join(lines) + "\n")

# ---- Header.cs: active object-like macros of header.h
hnames = set()
for line in open(HEADER, encoding="latin-1"):
    m = re.match(r"\s*#\s*define\s+([A-Za-z_][A-Za-z_0-9]*)", line)
    if m:
        hnames.add(m.group(1))
consts, skipped = [], []
for line in open(os.path.join(AST, "macros.txt"), encoding="latin-1"):
    m = re.match(r"#define ([A-Za-z_][A-Za-z_0-9]*)(\(.*?\))? ?(.*)$", line.rstrip("\n"))
    if not m or m.group(1) not in hnames:
        continue
    name, val = m.group(1), m.group(3).strip()
    if m.group(2):
        skipped.append(f"    // #define {name}{m.group(2)} {val} (see Inform6Compiler.cs)")
        continue
    if val.startswith('"'):
        consts.append(f"    public const string {name} = {val};")
    elif re.fullmatch(r"'(\\.|.)'", val):
        consts.append(f"    public const int {name} = {val};")
    elif val and re.fullmatch(r"[\sA-Za-z_0-9()+\-*/<>|&~^?:]+", val) and not re.search(r"\b(glulx_mode|time_t|__attribute__)\b", val) and not re.fullmatch(r"[A-Z_]+_API|NORETURN\w*", name):
        v = re.sub(r"\b(0x[0-9A-Fa-f]+|\d+)[LlUu]+\b", r"\1", val)
        v = re.sub(r"\((int32|uint32|int|long)\)", "", v)
        consts.append(f"    public const int {name} = {v};")
    else:
        skipped.append(f"    // #define {name} {val}")
lines = [HEADER_COMMENT.format(src="header.h"), "namespace Quiddity.Inform6;\n",
         "public sealed partial class Inform6Compiler", "{"]
lines += consts
lines += ["", "    // Macros not ported as constants:"] + skipped + ["}"]
open(os.path.join(OUT, "Header.cs"), "w", newline="\n").write("\n".join(lines) + "\n")
for c in consts:
    claim(re.search(r"(?:int|string) (\w+) =", c).group(1), "header.h const")

# ---- One file per .c unit
report = []
for unit, ns in nodes.items():
    out = [HEADER_COMMENT.format(src=unit + ".c"), "namespace Quiddity.Inform6;\n",
           "public sealed partial class Inform6Compiler", "{"]
    fields, funcs = [], []
    seen = set()
    for n in ns:
        if n["_file"] != unit + ".c":
            continue
        if n["kind"] == "VarDecl" and n.get("storageClass") != "extern":
            if n["name"] in seen:
                continue
            seen.add(n["name"])
            ct = n["type"]["qualType"]
            t = cs_type(ct, "field")
            nm = pascal(n["name"])
            claim(nm, unit + ".c var " + n["name"])
            static = "static " if n.get("storageClass") == "static" else ""
            init = " (initialized)" if n.get("init") else ""
            fields.append(f"    /// <summary>C: <c>{static}{ct.replace('<', '&lt;').replace('>', '&gt;')} {n['name']}</c>{init}</summary>")
            fields.append(f"    internal {t} {nm}{default_for(t, ct)};\n")
        elif n["kind"] == "FunctionDecl" and any(c["kind"] == "CompoundStmt" for c in n.get("inner", [])):
            if n["name"] in seen:
                continue
            seen.add(n["name"])
            ret = re.sub(r"\s*\(.*$", "", n["type"]["qualType"])
            rt = cs_type(ret, "return")
            params = []
            for c in n.get("inner", []):
                if c["kind"] == "ParmVarDecl":
                    params.append(cs_type(c["type"]["qualType"], "param") + " " + ident(c.get("name", "arg")))
            if n.get("variadic"):
                params.append("params object[] args")
            nm = pascal(n["name"])
            claim(nm, unit + ".c func " + n["name"])
            sig = n["type"]["qualType"]
            static = "static " if n.get("storageClass") == "static" else ""
            funcs.append(f"    /// <summary>C: <c>{static}{n['name']}</c>: <c>{sig.replace('<', '&lt;').replace('>', '&gt;')}</c></summary>")
            funcs.append(f"    internal {rt} {nm}({', '.join(params)}) => throw Seam.NotPorted(\"{unit}.c\", \"{n['name']}\");\n")
    out += fields + funcs
    out.append("}")
    fname = pascal(unit)
    fname = fname[0].upper() + fname[1:]
    open(os.path.join(OUT, fname + ".cs"), "w", newline="\n").write("\n".join(out) + "\n")

for name, whats in sorted(used.items()):
    if len(whats) > 1:
        print("collision:", name, "<-", "; ".join(whats))
