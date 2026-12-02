#:property PublishAot=false
// Derive the module dependency graph of one tool from its modular C split.
//
// Usage: dotnet run oracle/modgraph.cs -- <oracle-tool-dir> <tool> [markdown-out]
//
// Every symbol the split defines (functions and globals in the module .c files;
// macros, typedefs, and structs in the header, attributed by the #line path in
// force) is given an owning module. Every identifier in a module's code that
// names a symbol owned by another module is a dependency edge.
//
// Edges are of four kinds:
//
//   hard     an unconditional reference.
//   grammar  a Preform nonterminal (*_NTM) defined by another module's grammar.
//   opaque   `struct T` used as a handle, without T's definition.
//   hook     a reference inside a conditional (#ifdef and friends) on another
//            module's symbol, such as CORE_MODULE or PROBLEM_WORDS_CALLBACK, or
//            to a macro a higher module defines to configure a lower one
//            (*_CALLBACK, *_TYPE, an alias for a function or variable). These
//            are the points where upstream inverts control.
//
// Layers are computed from hard edges only. See docs/architecture/module-graph.md.
// tangled.c (inweb's program-wide generated code) is not attributed to any module.

using System.Text;
using System.Text.RegularExpressions;

if (args.Length is < 2 or > 3)
{
    Console.Error.WriteLine("usage: modgraph.cs <oracle-tool-dir> <tool> [markdown-out]");
    return 2;
}

var dir = args[0];
var tool = args[1];
var outPath = args.Length == 3 ? args[2] : null;

var lineDirective = new Regex(@"^#line \d+ ""([^""]*)""\s*$");
var identifier = new Regex(@"[A-Za-z_][A-Za-z0-9_]*");
var defineRe = new Regex(@"^\s*#\s*define\s+([A-Za-z_]\w*)");
var hookName = new Regex(@"(_CALLBACK|_TYPE)$|^PROGRAM_NAME$");
var localDecl = new Regex(@"(?<![\w>.])([A-Za-z_]\w*)(?:\s*\*)*\s*(?:\s|\*)\s*(?:\*\s*)*([A-Za-z_]\w*)\s*(?=[=;,)\[])");
var moreDeclarators = new Regex(@",\s*(?:\*\s*)*([A-Za-z_]\w*)\s*(?=[=;,\[])");
var notTypes = new HashSet<string>(StringComparer.Ordinal) { "return", "else", "case", "goto", "sizeof", "typedef", "do" };
var generatedCount = new Regex(@"^NO_DEFINED_\w+_VALUES$");
var condRe = new Regex(@"^\s*#\s*(if|ifdef|ifndef|elif|else|endif)\b(.*)$");

string ModuleOfPath(string path)
{
    foreach (var p in path.Split('/'))
        if (p.EndsWith("-module")) return p[..^"-module".Length];
    return "main";
}

// Remove comments, string literals, and character literals from code, keeping
// a state flag for block comments that continue onto later lines.
string StripLine(string line, ref bool inComment)
{
    var sb = new StringBuilder(line.Length);
    var i = 0;
    while (i < line.Length)
    {
        if (inComment)
        {
            var end = line.IndexOf("*/", i, StringComparison.Ordinal);
            if (end < 0) return sb.ToString();
            inComment = false;
            i = end + 2;
            continue;
        }
        var c = line[i];
        if (c == '/' && i + 1 < line.Length && line[i + 1] == '*') { inComment = true; i += 2; continue; }
        if (c == '/' && i + 1 < line.Length && line[i + 1] == '/') break;
        if (c is '"' or '\'')
        {
            // A U, L, u, or u8 prefix is consumed as an identifier before this; harmless.
            var j = i + 1;
            while (j < line.Length && line[j] != c) j += line[j] == '\\' ? 2 : 1;
            sb.Append(' ');
            i = j + 1;
            continue;
        }
        sb.Append(c);
        i++;
    }
    return sb.ToString();
}

var lineFiles = new List<(string Owner, string Path)>();
var headerPath = Path.Combine(dir, tool + ".h");
foreach (var f in Directory.GetFiles(dir, "*.c").OrderBy(f => f, StringComparer.Ordinal))
{
    var name = Path.GetFileNameWithoutExtension(f);
    if (name == "tangled") continue;
    lineFiles.Add((name, f));
}

// Symbol table: name -> owning modules, in order of definition.
var owners = new Dictionary<string, List<string>>(StringComparer.Ordinal);
var types = new HashSet<string>(StringComparer.Ordinal);
var orphans = new HashSet<string>(StringComparer.Ordinal);
var aliasMacros = new HashSet<string>(StringComparer.Ordinal);
void DefineType(string name, string module)
{
    types.Add(name);
    Define(name, module);
}
void Define(string name, string module)
{
    if (!owners.TryGetValue(name, out var list)) owners[name] = list = new List<string>();
    if (!list.Contains(module)) list.Add(module);
}

// Pass 1a: header definitions, attributed by #line.
var headerLines = File.ReadAllLines(headerPath);
{
    var module = "main";
    var inComment = false;
    var braceDepth = 0;
    var continued = false;
    var orphan = false;
    foreach (var raw in headerLines)
    {
        var m = lineDirective.Match(raw);
        if (m.Success) { module = ModuleOfPath(m.Groups[1].Value); orphan = false; continue; }
        var wasContinued = continued;
        continued = raw.EndsWith('\\') && (wasContinued || raw.TrimStart().StartsWith('#'));
        if (wasContinued) continue;
        var line = StripLine(raw, ref inComment);
        var d = defineRe.Match(line);
        if (d.Success)
        {
            var name = d.Groups[1].Value;
            // The split's own declaration macros, written at the top of the header.
            // NO_DEFINED_*_VALUES counts are generated program-wide by inweb, after
            // the last module, with no #line of their own.
            if (!name.StartsWith("QUIDDITY_") && !generatedCount.IsMatch(name)) Define(name, module);
            // A macro that only names a function or variable (`#define
            // VALUE_TO_KIND_FUNCTION Specifications__to_kind`) is how a module is
            // configured by the modules that use it.
            if (Regex.IsMatch(line[(d.Index + d.Length)..], @"^\s*&?\s*[A-Za-z_]\w*\s*$")) aliasMacros.Add(name);
            continue;
        }
        if (line.TrimStart().StartsWith('#')) continue;
        var t = line.Trim();
        if (braceDepth == 0)
        {
            var s = Regex.Match(t, @"^(?:typedef\s+)?(?:struct|union|enum)\s+([A-Za-z_]\w*)");
            if (s.Success) DefineType(s.Groups[1].Value, module);
            if (t.StartsWith("typedef") && t.EndsWith(';') && !t.Contains('{'))
            {
                var fp = Regex.Match(t, @"\(\s*\*\s*([A-Za-z_]\w*)\s*\)");
                var last = Regex.Match(t, @"([A-Za-z_]\w*)\s*(\[[^\]]*\])?\s*;$");
                var name = fp.Success ? fp.Groups[1].Value : last.Success ? last.Groups[1].Value : null;
                // inweb gathers simple typedefs from every module into one block
                // after the structures, with no #line: their owner is decided by
                // first use (see Pass 2).
                if (name is not null && orphan) { types.Add(name); orphans.Add(name); }
                else if (name is not null) DefineType(name, module);
            }
        }
        foreach (var ch in t)
        {
            if (ch == '{') braceDepth++;
            else if (ch == '}') braceDepth--;
        }
        if (braceDepth == 0)
        {
            var close = Regex.Match(t, @"^}\s*([A-Za-z_]\w*)\s*;$");
            if (close.Success) { DefineType(close.Groups[1].Value, module); orphan = true; }
        }
    }
}

// Pass 1b: function and global definitions in the module files. Each module file
// belongs to one module; #line directives inside it name only that module's webs
// (main.c holds the tool's own chapters).
string LastIdentifier(string s)
{
    var ms = identifier.Matches(s);
    return ms.Count == 0 ? "" : ms[^1].Value;
}

IEnumerable<string> SplitTopLevel(string s, char sep)
{
    var depth = 0;
    var start = 0;
    for (var i = 0; i < s.Length; i++)
    {
        var c = s[i];
        if (c is '(' or '[' or '{') depth++;
        else if (c is ')' or ']' or '}') depth--;
        else if (c == sep && depth == 0) { yield return s[start..i]; start = i + 1; }
    }
    yield return s[start..];
}

foreach (var (owner, path) in lineFiles)
{
    var inComment = false;
    var depth = 0;
    var pending = new StringBuilder();
    var continued = false;
    foreach (var raw in File.ReadLines(path))
    {
        if (lineDirective.IsMatch(raw)) continue;
        var wasContinued = continued;
        continued = raw.EndsWith('\\') && (wasContinued || raw.TrimStart().StartsWith('#'));
        if (wasContinued) continue;
        var line = StripLine(raw, ref inComment);
        var d = defineRe.Match(line);
        if (d.Success) { Define(d.Groups[1].Value, owner); continue; }
        if (line.TrimStart().StartsWith('#')) continue;
        if (depth == 0)
        {
            pending.Append(line).Append(' ');
            var text = pending.ToString();
            var brace = text.IndexOf('{');
            var semi = text.IndexOf(';');
            if (brace >= 0 && (semi < 0 || brace < semi))
            {
                var head = text[..brace];
                var paren = head.IndexOf('(');
                if (paren >= 0 && !head.Contains('='))
                {
                    var name = LastIdentifier(head[..paren]);
                    if (name.Length > 0) Define(name, owner);
                }
                else if (head.Contains('='))
                {
                    var decl = head[..head.IndexOf('=')];
                    var name = LastIdentifier(decl);
                    if (name.Length > 0) Define(name, owner);
                }
                pending.Clear();
            }
            else if (semi >= 0)
            {
                var stmt = text[..semi];
                var macroCall = Regex.Match(stmt.Trim(), @"^([A-Z_][A-Z0-9_]*)\s*\((.*)\)$");
                if (macroCall.Success)
                {
                    // DECLARE_CLASS(T) and friends: nothing new to name beyond the
                    // generated allocator functions, which code reaches through macros.
                }
                else
                {
                    foreach (var part in SplitTopLevel(stmt, ','))
                    {
                        var p = part;
                        var eq = p.IndexOf('=');
                        if (eq >= 0) p = p[..eq];
                        p = Regex.Replace(p, @"\[[^\]]*\]", "");
                        var fp = Regex.Match(p, @"\(\s*\*\s*([A-Za-z_]\w*)\s*\)");
                        var name = fp.Success ? fp.Groups[1].Value : LastIdentifier(p);
                        if (name.Length > 0) Define(name, owner);
                    }
                }
                pending.Clear();
            }
        }
        foreach (var ch in line)
        {
            if (ch == '{') depth++;
            else if (ch == '}') depth--;
        }
        if (depth < 0) throw new InvalidDataException($"unbalanced braces in {path}");
    }
}

// inweb numbers every class program-wide (`#define T_CLASS n`, emitted after the
// last module without a #line of its own) and emits every DECLARE_CLASS(T) under
// foundation's memory manager. Both belong to the module that defines struct T.
foreach (var name in owners.Keys.ToList())
{
    if (!name.EndsWith("_CLASS")) continue;
    var type = name[..^"_CLASS".Length];
    if (owners.TryGetValue(type, out var typeOwners)) owners[name] = new List<string>(typeOwners);
}

var modules = lineFiles.Select(f => f.Owner).ToList();
foreach (var list in owners.Values)
    foreach (var mod in list)
        if (!modules.Contains(mod)) modules.Add(mod);

// Pass 2: references.
// edges[from][to] = (hard symbols, hook symbols)
var hard = new Dictionary<(string, string), SortedSet<string>>();
var hook = new Dictionary<(string, string), SortedSet<string>>();
var opaque = new Dictionary<(string, string), SortedSet<string>>();
var grammar = new Dictionary<(string, string), SortedSet<string>>();
var ambiguous = new SortedSet<string>(StringComparer.Ordinal);

void Record(string from, string sym, bool conditional, bool structTag = false)
{
    if (orphans.Remove(sym)) Define(sym, from);
    if (!owners.TryGetValue(sym, out var list)) return;
    // Macros that a tool or a higher module defines for a lower one to consume:
    // callbacks, type parameters (NATURAL_LANGUAGE_WORDS_TYPE), and the tool name.
    if (hookName.IsMatch(sym) || aliasMacros.Contains(sym)) conditional = true;
    if (list.Contains(from)) return;
    if (list.Count > 1) ambiguous.Add(sym);
    var to = list[0];
    // A Preform nonterminal (`<structural-sentence>` is structural_sentence_NTM)
    // is defined by the grammar of one module and may be parsed against by
    // another; such a reference can be resolved by name at run time.
    var map = conditional ? hook : structTag ? opaque : sym.EndsWith("_NTM") ? grammar : hard;
    if (!map.TryGetValue((from, to), out var set)) map[(from, to)] = set = new SortedSet<string>(StringComparer.Ordinal);
    set.Add(sym);
}

// A conditional is foreign to a module if it tests a symbol of another module,
// or a module flag this tool does not define at all (CORE_MODULE in inbuild):
// code under it is either a hook or, in this tool, not compiled.
bool Foreign(string id, string module) =>
    owners.TryGetValue(id, out var o) ? !o.Contains(module) : id.EndsWith("_MODULE");

void Scan(IEnumerable<string> lines, Func<string, string?> moduleFromLine, string initial, bool isCode)
{
    var module = initial;
    var inComment = false;
    // Each entry: does this conditional name another module's symbol?
    var conds = new Stack<bool>();
    var foreignCount = 0;
    var depth = 0;
    var locals = new HashSet<string>(StringComparer.Ordinal);
    foreach (var raw in lines)
    {
        var m = lineDirective.Match(raw);
        if (m.Success)
        {
            var next = moduleFromLine(m.Groups[1].Value);
            if (next is not null) module = next;
            continue;
        }
        var line = StripLine(raw, ref inComment);
        var c = condRe.Match(line);
        if (c.Success)
        {
            switch (c.Groups[1].Value)
            {
                case "if": case "ifdef": case "ifndef":
                {
                    var foreign = identifier.Matches(c.Groups[2].Value)
                        .Any(id => Foreign(id.Value, module));
                    conds.Push(foreign);
                    if (foreign) foreignCount++;
                    break;
                }
                case "elif":
                {
                    var was = conds.Pop();
                    if (was) foreignCount--;
                    var foreign = was || identifier.Matches(c.Groups[2].Value)
                        .Any(id => Foreign(id.Value, module));
                    conds.Push(foreign);
                    if (foreign) foreignCount++;
                    break;
                }
                case "else":
                    break;
                case "endif":
                    if (conds.Pop()) foreignCount--;
                    break;
            }
            continue;
        }
        // DECLARE_CLASS(T) and friends: inweb emits all of them under foundation's
        // memory manager, but each belongs with struct T, so it is no edge.
        if (line.StartsWith("DECLARE_CLASS")) continue;
        // Declarations the split itself wrote into the header (extern lines and
        // QUIDDITY_DECLARE_* calls) carry no #line of their own, so they would be
        // charged to whatever module precedes them. They add no dependency.
        if (line.StartsWith("extern ") || line.StartsWith("QUIDDITY_DECLARE")) continue;
        var d = defineRe.Match(line);
        var body = d.Success ? line[(d.Index + d.Length)..] : line;
        if (!d.Success && line.TrimStart().StartsWith('#')) continue;
        // Names declared on this line (locals, parameters, struct members) shadow
        // any global of the same name; inside a function body they stay shadowed
        // until the function ends.
        var declaredHere = new HashSet<int>();
        if (!d.Success)
        {
            var declaredNames = new List<Group>();
            foreach (Match decl in localDecl.Matches(body))
            {
                if (notTypes.Contains(decl.Groups[1].Value)) continue;
                declaredNames.Add(decl.Groups[2]);
                // Further declarators in the same statement: `int a = 0, b = 1;`.
                if (decl.Index == body.Length - body.TrimStart().Length)
                    foreach (Match more in moreDeclarators.Matches(body, decl.Index + decl.Length))
                        declaredNames.Add(more.Groups[1]);
            }
            foreach (var g in declaredNames)
            {
                declaredHere.Add(g.Index);
                if (isCode && (depth > 0 || body.Contains('('))) locals.Add(g.Value);
            }
        }
        foreach (Match id in identifier.Matches(body))
        {
            if (declaredHere.Contains(id.Index) || locals.Contains(id.Value)) continue;
            // A struct member (x->name, x.name) is not a reference to a global.
            var before = body[..id.Index].TrimEnd();
            if (before.EndsWith("->") || (before.EndsWith('.') && !before.EndsWith("..."))) continue;
            // Type names double as ordinary identifiers (a local variable called
            // `heading` or `table`). Count a type only where it is used as one:
            // followed by `*` or by a declared name, or as a macro argument such as
            // CREATE(T) or LOOP_OVER(x, T).
            if (types.Contains(id.Value))
            {
                var after = body[(id.Index + id.Length)..].TrimStart();
                var asType = after.StartsWith('*') || (after.Length > 0 && (char.IsLetter(after[0]) || after[0] == '_'))
                    || Regex.IsMatch(before, @"\b(CREATE|CREATE_BEFORE|LOOP_OVER|LOOP_BACKWARDS_OVER|FIRST_OBJECT|LAST_OBJECT|NEXT_OBJECT|PREV_OBJECT|NUMBER_CREATED|RETRIEVE_POINTER_\w+|STORE_POINTER_\w+|LOOP_OVER_LINKED_LIST|LOOP_OVER_STACK|LOOP_OVER_PARSE_TREE|sizeof)\s*\((\s*\w+\s*,)*\s*$");
                if (!asType) continue;
            }
            // `struct T` names a structure without needing its definition: C allows a
            // pointer to a structure it knows nothing about. Such references only
            // carry a handle through a module, so they are kept apart.
            Record(module, id.Value, foreignCount > 0, Regex.IsMatch(before, @"\bstruct$"));
        }
        if (isCode && !d.Success)
        {
            foreach (var ch in body)
            {
                if (ch == '{') depth++;
                else if (ch == '}') depth--;
            }
            if (depth == 0) locals.Clear();
        }
    }
}

Scan(headerLines, ModuleOfPath, "main", isCode: false);
foreach (var (owner, path) in lineFiles)
    Scan(File.ReadLines(path), _ => null, owner, isCode: true);

// Strongly connected components over hard edges (Tarjan), then a layered order.
var adj = modules.ToDictionary(m => m, m => hard.Keys.Where(k => k.Item1 == m).Select(k => k.Item2).Distinct().ToList());
var index = new Dictionary<string, int>();
var low = new Dictionary<string, int>();
var onStack = new HashSet<string>();
var stack = new Stack<string>();
var sccs = new List<List<string>>();
var counter = 0;
void Strong(string v)
{
    index[v] = low[v] = counter++;
    stack.Push(v);
    onStack.Add(v);
    foreach (var w in adj[v])
    {
        if (!index.ContainsKey(w)) { Strong(w); low[v] = Math.Min(low[v], low[w]); }
        else if (onStack.Contains(w)) low[v] = Math.Min(low[v], index[w]);
    }
    if (low[v] == index[v])
    {
        var comp = new List<string>();
        string w;
        do { w = stack.Pop(); onStack.Remove(w); comp.Add(w); } while (w != v);
        sccs.Add(comp);
    }
}
foreach (var m in modules) if (!index.ContainsKey(m)) Strong(m);
var compOf = new Dictionary<string, int>();
for (var i = 0; i < sccs.Count; i++) foreach (var m in sccs[i]) compOf[m] = i;

// Layer = longest path to a sink over the condensation (Tarjan emits sinks first).
var layer = new int[sccs.Count];
for (var i = 0; i < sccs.Count; i++)
    foreach (var m in sccs[i])
        foreach (var w in adj[m])
            if (compOf[w] != i) layer[i] = Math.Max(layer[i], layer[compOf[w]] + 1);

string Name(int comp) => string.Join(" + ", sccs[comp].OrderBy(x => x, StringComparer.Ordinal));
int LayerOf(string m) => layer[compOf[m]];
string Syms(SortedSet<string> syms, int max) =>
    string.Join(", ", syms.Take(max).Select(s => $"`{s}`")) + (syms.Count > max ? $", and {syms.Count - max} more" : "");

// A soft edge (grammar, opaque, hook) matters only where it points to the same
// or a higher layer: those are the places where a port must break a dependency
// that upstream's single compilation unit tolerates.
bool Upward((string From, string To) e) => compOf[e.To] == compOf[e.From] || LayerOf(e.To) > LayerOf(e.From);

var ordered = modules.OrderBy(LayerOf).ThenBy(m => m, StringComparer.Ordinal).ToList();
var sb = new StringBuilder();
sb.Append($"# Module Graph: {tool}\n\n");
sb.Append($"Generated by `oracle/modgraph.cs` from `oracle/{tool}/`. Do not edit by hand.\n\n");

sb.Append("## Layers\n\n");
sb.Append("Each module's hard dependencies lie in lower layers or, for modules joined by `+`, inside its own group.\n\n");
sb.Append("| Layer | Modules |\n|---|---|\n");
foreach (var g in Enumerable.Range(0, sccs.Count).GroupBy(i => layer[i]).OrderBy(g => g.Key))
    sb.Append($"| {g.Key} | {string.Join(", ", g.Select(Name).OrderBy(x => x, StringComparer.Ordinal))} |\n");
sb.Append('\n');

sb.Append("## Dependencies\n\n");
sb.Append("Counts are distinct symbols referenced. The soft columns list only edges that point to the same or a higher layer.\n\n");
sb.Append("| Module | Layer | Hard | Grammar (upward) | Opaque (upward) | Hook (upward) |\n|---|---|---|---|---|---|\n");
foreach (var m in ordered)
{
    string Fmt(Dictionary<(string, string), SortedSet<string>> map, bool upwardOnly)
    {
        var s = string.Join(", ", map.Where(kv => kv.Key.Item1 == m && (!upwardOnly || Upward(kv.Key)))
            .OrderBy(kv => LayerOf(kv.Key.Item2)).ThenBy(kv => kv.Key.Item2, StringComparer.Ordinal)
            .Select(kv => $"{kv.Key.Item2} ({kv.Value.Count})"));
        return s.Length > 0 ? s : "";
    }
    sb.Append($"| {m} | {LayerOf(m)} | {Fmt(hard, false)} | {Fmt(grammar, true)} | {Fmt(opaque, true)} | {Fmt(hook, true)} |\n");
}
sb.Append('\n');

var cyclic = sccs.Where(s => s.Count > 1).OrderBy(s => layer[compOf[s[0]]]).ToList();
if (cyclic.Count > 0)
{
    sb.Append("## Cycles\n\n");
    sb.Append("Hard edges inside each group of mutually dependent modules.\n\n");
    foreach (var comp in cyclic)
    {
        var members = comp.OrderBy(x => x, StringComparer.Ordinal).ToList();
        sb.Append($"### {string.Join(" + ", members)}\n\n");
        foreach (var a in members)
            foreach (var b in members)
                if (hard.TryGetValue((a, b), out var syms))
                    sb.Append($"- {a} → {b} ({syms.Count}): {Syms(syms, 6)}\n");
        sb.Append('\n');
    }
}

sb.Append("## Upward Soft Edges\n\n");
foreach (var (title, map) in new[] { ("Grammar", grammar), ("Opaque", opaque), ("Hook", hook) })
{
    var edges = map.Where(kv => Upward(kv.Key))
        .OrderBy(kv => LayerOf(kv.Key.Item1)).ThenBy(kv => kv.Key.Item1, StringComparer.Ordinal)
        .ThenBy(kv => kv.Key.Item2, StringComparer.Ordinal).ToList();
    sb.Append($"### {title}\n\n");
    if (edges.Count == 0) sb.Append("None.\n");
    foreach (var kv in edges)
        sb.Append($"- {kv.Key.Item1} → {kv.Key.Item2}: {Syms(kv.Value, 8)}\n");
    sb.Append('\n');
}

if (ambiguous.Count > 0)
    sb.Append($"{ambiguous.Count} referenced symbols are defined in more than one module; each is attributed to its first definition.\n");

var output = sb.ToString();
if (outPath is null) Console.Write(output);
else File.WriteAllText(outPath, output, new UTF8Encoding(false));
return 0;
