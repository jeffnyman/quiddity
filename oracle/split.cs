#:property PublishAot=false
// Split one tangled C file into a shared header plus one .c file per module.
//
// Usage: dotnet run oracle/split.cs -- <tangled.c> <tool> <output-dir>
//
// The header keeps everything that is not a definition, in its original order:
// includes, macros, types, prototypes, and conditional blocks. Each top-level
// function definition and global variable definition moves to the .c file of
// the module its source came from (decided by the #line path in force), and
// each moved global leaves an extern declaration behind in the header.
//
// Every moved block is preceded by a #line directive giving the position it had
// in the tangled file, and the header resumes with one after each removal, so
// __FILE__ and __LINE__ keep exactly their original values. Upstream writes
// __FILE__ into generated code, so this matters for output parity.

using System.Text;
using System.Text.RegularExpressions;

if (args.Length != 3)
{
    Console.Error.WriteLine("usage: split.cs <tangled.c> <tool> <output-dir>");
    return 2;
}

var sourcePath = args[0];
var tool = args[1];
var outDir = args[2];

var utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
var text = File.ReadAllText(sourcePath, utf8);
if (text.Contains('\r')) throw new InvalidDataException("tangled C is expected to use LF line endings");
var lines = text.EndsWith('\n') ? text[..^1].Split('\n') : text.Split('\n');
var n = lines.Length;

var lineDirective = new Regex(@"^#line (\d+) ""([^""]*)""\s*$");

// Presumed position (as set by #line) of every physical line.
var presumedFile = new string?[n];
var presumedLine = new int[n];
{
    string? file = null;
    var next = 0;
    for (var i = 0; i < n; i++)
    {
        var m = lineDirective.Match(lines[i]);
        if (m.Success)
        {
            file = m.Groups[2].Value;
            next = int.Parse(m.Groups[1].Value);
            continue;
        }
        presumedFile[i] = file;
        presumedLine[i] = next;
        next++;
    }
}

string ModuleOf(string? path)
{
    if (path is null) return "main";
    var parts = path.Split('/');
    foreach (var p in parts)
        if (p.EndsWith("-module")) return p[..^"-module".Length];
    return "main";
}

bool IsPreprocessor(string line) => line.TrimStart().StartsWith('#');

// Index of the last line of a preprocessor directive starting at i (follows backslash continuations).
int DirectiveEnd(int i)
{
    while (i < n - 1 && lines[i].EndsWith('\\')) i++;
    return i;
}

// ---------------------------------------------------------------------------
// A small C lexer: tracks comments, strings, and character literals so that
// braces, parentheses, '=' and ';' are only counted in code.

var units = new List<Unit>();
var removed = new bool[n];          // line belongs to a moved unit (or its own #line prefix)
var condStack = new List<string>(); // conditions currently in force, as #if expressions
var inBlockComment = false;
var depth = 0;                      // brace depth at top level of the file
var prototyped = new HashSet<string>();
var functionNames = new List<(int unit, string name)>();

var ifdef = new Regex(@"^\s*#\s*ifdef\s+(\w+)");
var ifndef = new Regex(@"^\s*#\s*ifndef\s+(\w+)");
var ifexpr = new Regex(@"^\s*#\s*if\s+(.*)$");
var elseDir = new Regex(@"^\s*#\s*else\b");
var endifDir = new Regex(@"^\s*#\s*endif\b");
var elifDir = new Regex(@"^\s*#\s*elif\b");

void ApplyConditional(string line, List<string> stack)
{
    Match m;
    if ((m = ifdef.Match(line)).Success) stack.Add($"defined({m.Groups[1].Value})");
    else if ((m = ifndef.Match(line)).Success) stack.Add($"!defined({m.Groups[1].Value})");
    else if ((m = ifexpr.Match(line)).Success) stack.Add($"({StripComment(m.Groups[1].Value).Trim()})");
    else if (elseDir.IsMatch(line)) stack[^1] = $"!({stack[^1]})";
    else if (endifDir.IsMatch(line)) stack.RemoveAt(stack.Count - 1);
    else if (elifDir.IsMatch(line)) throw new NotSupportedException("#elif is not handled");
}

static string StripComment(string s)
{
    var k = s.IndexOf("/*", StringComparison.Ordinal);
    if (k >= 0) s = s[..k];
    k = s.IndexOf("//", StringComparison.Ordinal);
    if (k >= 0) s = s[..k];
    return s;
}

// Scan code characters of a line, calling visit(position, char) for each character
// that is real code (not in a comment, string, or character literal).
void ScanCode(string line, ref bool blockComment, Action<int, char>? visit)
{
    var i = 0;
    while (i < line.Length)
    {
        if (blockComment)
        {
            var end = line.IndexOf("*/", i, StringComparison.Ordinal);
            if (end < 0) return;
            blockComment = false;
            i = end + 2;
            continue;
        }
        var c = line[i];
        if (c == '/' && i + 1 < line.Length && line[i + 1] == '*') { blockComment = true; i += 2; continue; }
        if (c == '/' && i + 1 < line.Length && line[i + 1] == '/') return;
        if (c == '"' || c == '\'')
        {
            var q = c;
            i++;
            while (i < line.Length && line[i] != q)
            {
                if (line[i] == '\\') i++;
                i++;
            }
            i++;
            continue;
        }
        visit?.Invoke(i, c);
        i++;
    }
}

// Top-level invocations of upstream macros that expand to definitions. Each moves
// to its module like any other definition, and the header gets declarations for
// what it defines, via the QUIDDITY_DECLARE_* macros emitted at the top of the
// header (which mirror the signatures in upstream's macro definitions).
// CREATE_MUTEX defines a static variable, so nothing is declared for it; every
// use must be in the module that creates it.
var macroStart = new Regex(@"^[A-Z_][A-Z0-9_]*\(");
var macroCall = new Regex(@"^([A-Z_][A-Z0-9_]*)\((.*)\)\s*;?\s*$", RegexOptions.Singleline);
var definingMacros = new Dictionary<string, Func<string[], string?>>
{
    ["DECLARE_CLASS"] = a => $"QUIDDITY_DECLARE_CLASS({a[0]})",
    ["DECLARE_CLASS_ALLOCATED_IN_ARRAYS"] = a => $"QUIDDITY_DECLARE_CLASS_ALLOCATED_IN_ARRAYS({a[0]})",
    ["MAKE_REFERENCE_ROUTINES"] = a => $"QUIDDITY_DECLARE_REFERENCE_ROUTINES({a[0]})",
    ["MAKE_ANNOTATION_FUNCTIONS"] = a => $"DECLARE_ANNOTATION_FUNCTIONS({a[0]}, {a[1]})",
    ["COMPILE_WRITER"] = a => $"QUIDDITY_DECLARE_WRITER({a[0]}, {a[1]})",
    ["COMPILE_WRITER_I"] = a => $"QUIDDITY_DECLARE_WRITER_I({a[0]}, {a[1]})",
    ["CREATE_MUTEX"] = _ => null,
};
const string declarationMacros = """
    #define QUIDDITY_DECLARE_REFERENCE_ROUTINES(T) \
        general_pointer STORE_POINTER_##T(T *data); \
        T *RETRIEVE_POINTER_##T(general_pointer gp); \
        general_pointer PASS_POINTER_##T(general_pointer gp); \
        int VALID_POINTER_##T(general_pointer gp);
    #define QUIDDITY_DECLARE_CLASS(T) \
        QUIDDITY_DECLARE_REFERENCE_ROUTINES(T) \
        T *allocate_##T(void); \
        void deallocate_##T(T *kill_me); \
        T *allocate_##T##_before(T *existing); \
        void copy_##T(T *to, T *from);
    #define QUIDDITY_DECLARE_CLASS_ALLOCATED_IN_ARRAYS(T) \
        QUIDDITY_DECLARE_REFERENCE_ROUTINES(T) \
        struct T *allocate_##T(void);
    #define QUIDDITY_DECLARE_WRITER(t, f) void f##_writer(text_stream *format, void *obj);
    #define QUIDDITY_DECLARE_WRITER_I(t, f) void f##_writer(text_stream *format, int I);

    """;

// Split macro arguments at top-level commas.
static string[] MacroArguments(string s)
{
    var result = new List<string>();
    var level = 0;
    var current = new StringBuilder();
    foreach (var c in s)
    {
        if (c == '(') level++;
        if (c == ')') level--;
        if (c == ',' && level == 0) { result.Add(current.ToString().Trim()); current.Clear(); continue; }
        current.Append(c);
    }
    result.Add(current.ToString().Trim());
    return [.. result];
}

// Read top-level declarations starting at line `start`, as code text without
// comments, one entry per statement. Stops at the first ';' that ends a line.
List<string> ReadStatements(int start, out int lastLine)
{
    var result = new List<string>();
    var cur = new StringBuilder();
    var level = 0;
    var blockC = false;
    for (var j = start; j < n; j++)
    {
        var line = lines[j];
        if (!blockC && IsPreprocessor(line))
            throw new InvalidDataException($"line {j + 1}: preprocessor directive inside a declaration");
        var i = 0;
        while (i < line.Length)
        {
            if (blockC)
            {
                var e = line.IndexOf("*/", i, StringComparison.Ordinal);
                if (e < 0) { i = line.Length; break; }
                blockC = false; i = e + 2; cur.Append(' ');
                continue;
            }
            var c = line[i];
            var next = i + 1 < line.Length ? line[i + 1] : '\0';
            if (c == '/' && next == '*') { blockC = true; i += 2; continue; }
            if (c == '/' && next == '/') break;
            if (c == '"' || c == '\'')
            {
                var q = c;
                cur.Append(c); i++;
                while (i < line.Length && line[i] != q)
                {
                    if (line[i] == '\\' && i + 1 < line.Length) { cur.Append(line[i]); i++; }
                    cur.Append(line[i]); i++;
                }
                if (i < line.Length) { cur.Append(line[i]); i++; }
                continue;
            }
            if (c is '(' or '[' or '{') level++;
            else if (c is ')' or ']' or '}') level--;
            if (c == ';' && level == 0)
            {
                result.Add(cur.ToString().Trim());
                cur.Clear();
                i++;
                var rest = StripComment(line[i..]);
                if (rest.Trim().Length == 0) { lastLine = j; return result; }
                continue;
            }
            cur.Append(c);
            i++;
        }
        cur.Append(' ');
    }
    throw new InvalidDataException($"line {start + 1}: unterminated declaration");
}

// A function prototype, as opposed to a variable (including a function pointer).
static bool IsPrototype(string s)
{
    if (TopLevelIndexOf(s, '=') >= 0) return false;
    var t = s.TrimEnd();
    if (!t.EndsWith(')')) return false;
    return !Regex.IsMatch(t, @"^[^(]*\(\s*\*");
}

static int TopLevelIndexOf(string s, char target)
{
    var level = 0;
    for (var i = 0; i < s.Length; i++)
    {
        var c = s[i];
        if (c == '"' || c == '\'')
        {
            var q = c;
            i++;
            while (i < s.Length && s[i] != q) { if (s[i] == '\\') i++; i++; }
            continue;
        }
        if (c is '(' or '[' or '{') level++;
        else if (c is ')' or ']' or '}') level--;
        else if (c == target && level == 0) return i;
    }
    return -1;
}

// Remove "= initializer" from each declarator of a declaration.
static string StripInitializers(string s)
{
    var sb = new StringBuilder();
    var level = 0;
    var skipping = false;
    for (var i = 0; i < s.Length; i++)
    {
        var c = s[i];
        if (c == '"' || c == '\'')
        {
            var q = c;
            var begin = i;
            i++;
            while (i < s.Length && s[i] != q) { if (s[i] == '\\') i++; i++; }
            if (!skipping) sb.Append(s, begin, Math.Min(i + 1, s.Length) - begin);
            continue;
        }
        if (c is '(' or '[' or '{') level++;
        else if (c is ')' or ']' or '}') level--;
        if (level == 0 && c == '=' && !skipping) { skipping = true; continue; }
        if (level == 0 && c == ',' && skipping) skipping = false;
        if (!skipping) sb.Append(c);
    }
    return sb.ToString();
}

var generatedName = new Regex(@"^(TL_IS_\d+|\w+_NTMV|Inweb_InC_register_\w+)$");
var topKeywordHeader = new Regex(@"^(typedef|extern)\b");
var aggregateDefinition = new Regex(@"^(struct|union|enum)(\s+\w+)?\s*(\{|;)");
var functionName = new Regex(@"(\w+)\s*\($");

var i0 = 0;
while (i0 < n)
{
    var line = lines[i0];

    if (!inBlockComment && IsPreprocessor(line))
    {
        var end = DirectiveEnd(i0);
        ApplyConditional(line, condStack);
        i0 = end + 1;
        continue;
    }

    var candidate = !inBlockComment && depth == 0 && line.Length > 0 && (char.IsLetter(line[0]) || line[0] == '_')
                    && !topKeywordHeader.IsMatch(line) && !aggregateDefinition.IsMatch(line);
    if (!candidate)
    {
        ScanCode(line, ref inBlockComment, (_, c) =>
        {
            if (c == '{') depth++;
            else if (c == '}') depth--;
        });
        i0++;
        continue;
    }

    if (macroStart.IsMatch(line))
    {
        // An upstream macro invoked at top level, possibly spread over several lines.
        var mend = i0;
        var level = 0;
        var mbc = false;
        while (true)
        {
            ScanCode(lines[mend], ref mbc, (_, c) => { if (c == '(') level++; else if (c == ')') level--; });
            if (level == 0) break;
            if (++mend >= n) throw new InvalidDataException($"line {i0 + 1}: unterminated macro call");
        }
        var joined = string.Join(" ", lines[i0..(mend + 1)]);
        var call = macroCall.Match(joined);
        if (!call.Success) throw new InvalidDataException($"line {i0 + 1}: unexpected text after a top-level macro call");
        if (definingMacros.TryGetValue(call.Groups[1].Value, out var declare))
        {
            var mstart = i0 > 0 && lineDirective.IsMatch(lines[i0 - 1]) ? i0 - 1 : i0;
            units.Add(new Unit
            {
                Kind = UnitKind.Macro,
                Start = mstart,
                First = i0,
                Last = mend,
                Conditions = [.. condStack],
                Module = ModuleOf(presumedFile[i0]),
                HeaderText = declare(MacroArguments(call.Groups[2].Value)),
            });
            for (var k = mstart; k <= mend; k++) removed[k] = true;
        }
        i0 = mend + 1;
        continue;
    }

    // Read the statement starting here: up to '{' (function body), or ';' at depth 0.
    var kind = UnitKind.None;
    var sawEquals = false;
    var signature = new StringBuilder();
    var stmtDepth = 0;   // braces inside this statement
    var paren = 0;
    var bc = false;
    var j = i0;
    var done = false;
    var equalsLine = -1;
    var equalsCol = -1;
    while (!done && j < n)
    {
        if (IsPreprocessor(lines[j]) && !bc)
        {
            if (kind == UnitKind.None && j > i0)
                throw new InvalidDataException($"line {j + 1}: preprocessor directive inside a declaration header");
            j = DirectiveEnd(j) + 1;
            continue;
        }
        var lj = lines[j];
        var lineIndex = j;
        ScanCode(lj, ref bc, (pos, c) =>
        {
            if (done) return;
            if (kind == UnitKind.Function)
            {
                if (c == '{') stmtDepth++;
                else if (c == '}') { stmtDepth--; if (stmtDepth == 0) done = true; }
                return;
            }
            if (c == '(') paren++;
            else if (c == ')') paren--;
            else if (c == '=' && paren == 0 && stmtDepth == 0 && !sawEquals)
            {
                sawEquals = true; equalsLine = lineIndex; equalsCol = pos;
            }
            else if (c == '{')
            {
                if (!sawEquals && paren == 0 && stmtDepth == 0) { kind = UnitKind.Function; stmtDepth = 1; return; }
                stmtDepth++;
            }
            else if (c == '}') stmtDepth--;
            else if (c == ';' && paren == 0 && stmtDepth == 0) { kind = UnitKind.Declaration; done = true; }
        });
        if (!done) j++;
    }
    if (!done) throw new InvalidDataException($"line {i0 + 1}: unterminated top-level construct");
    var last = j; // line containing the terminating '}' or ';'

    List<string> statements = [];
    if (kind == UnitKind.Declaration)
    {
        // Re-read as a run of declarations: a line may hold several.
        statements = ReadStatements(i0, out last);
        var allPrototypes = true;
        foreach (var s in statements)
        {
            if (IsPrototype(s))
            {
                var m = Regex.Match(s, @"(\w+)\s*\(");
                if (m.Success) prototyped.Add(m.Groups[1].Value);
            }
            else allPrototypes = false;
        }
        if (allPrototypes)
        {
            i0 = last + 1;
            continue;
        }
    }

    if (kind == UnitKind.Function && !StripComment(lines[last]).TrimEnd().EndsWith('}'))
        throw new InvalidDataException($"line {last + 1}: code follows the closing brace of a function");

    // Include a directly preceding #line directive in the unit.
    var start = i0;
    if (start > 0 && lineDirective.IsMatch(lines[start - 1])) start--;

    var unit = new Unit
    {
        Kind = kind == UnitKind.Function ? UnitKind.Function : UnitKind.Variable,
        Start = start,
        First = i0,
        Last = last,
        Conditions = [.. condStack],
        Module = ModuleOf(presumedFile[i0]),
    };
    if (unit.Kind == UnitKind.Variable)
    {
        var decls = new List<string>();
        foreach (var s in statements)
        {
            if (IsPrototype(s)) { decls.Add(s + ";"); continue; }
            var d = "extern " + Regex.Replace(StripInitializers(s).Trim(), @"\s+", " ") + ";";
            decls.Add(d);
            var vn = Regex.Match(d, @"(\w+)\s*(\[[^\]]*\])*\s*;$");
            if (vn.Success) unit.Name = vn.Groups[1].Value;
        }
        unit.HeaderText = string.Join("\n", decls);
    }
    else
    {
        var sig = new StringBuilder();
        for (var k = i0; k <= last; k++)
        {
            var brace = lines[k].IndexOf('{');
            if (brace >= 0) { sig.Append(lines[k][..brace]); break; }
            sig.Append(lines[k]).Append(' ');
        }
        unit.Signature = Regex.Replace(sig.ToString().Trim(), @"\s+", " ");
        var nm = functionName.Match(unit.Signature[..(unit.Signature.IndexOf('(') + 1)]);
        if (!nm.Success) throw new InvalidDataException($"line {i0 + 1}: cannot find function name");
        unit.Name = nm.Groups[1].Value;
    }

    // Material inweb generates for the whole program (text literals, Preform
    // variables, and their registration functions) has no #line of its own and
    // would otherwise inherit whichever module came last; it gets its own file.
    if (unit.Name is not null && (generatedName.IsMatch(unit.Name)))
    {
        unit.Module = "tangled";
    }

    // Conditionals inside a unit must balance.
    var inner = new List<string>(condStack);
    for (var k = i0; k <= last; k++)
        if (IsPreprocessor(lines[k])) ApplyConditional(lines[k], inner);
    if (inner.Count != condStack.Count)
        throw new InvalidDataException($"line {i0 + 1}: conditional directives do not balance inside a definition");

    for (var k = start; k <= last; k++) removed[k] = true;
    units.Add(unit);
    i0 = last + 1;
}

if (condStack.Count != 0) throw new InvalidDataException("unbalanced conditionals at end of file");

// ---------------------------------------------------------------------------
// Emit.

Directory.CreateDirectory(outDir);
var header = new StringBuilder();
var guard = $"QUIDDITY_ORACLE_{Regex.Replace(tool.ToUpperInvariant(), @"\W", "_")}_H";
var banner = $"/* Split from upstream/src/{tool}/{tool}.c by oracle/split.cs. */\n";
header.Append(banner).Append($"#ifndef {guard}\n#define {guard}\n").Append(declarationMacros);

var unitAt = units.ToDictionary(u => u.First);
var resume = false;
for (var i = 0; i < n; i++)
{
    if (removed[i])
    {
        if (unitAt.TryGetValue(i, out var u))
        {
            if (u.Kind == UnitKind.Function)
            {
                if (!prototyped.Contains(u.Name!) && u.Name != "main") header.Append(u.Signature).Append(";\n");
            }
            else if (u.HeaderText is not null) header.Append(u.HeaderText).Append('\n');
        }
        resume = true;
        continue;
    }
    if (resume && presumedFile[i] is not null && !lineDirective.IsMatch(lines[i]))
        header.Append($"#line {presumedLine[i]} \"{presumedFile[i]}\"\n");
    resume = false;
    header.Append(lines[i]).Append('\n');
}
header.Append($"#endif /* {guard} */\n");
File.WriteAllText(Path.Combine(outDir, $"{tool}.h"), header.ToString(), utf8);

var modules = units.Select(u => u.Module).Distinct().ToList();
foreach (var module in modules)
{
    var sb = new StringBuilder();
    sb.Append(banner).Append($"#include \"{tool}.h\"\n");
    Unit? previous = null;
    foreach (var u in units.Where(u => u.Module == module))
    {
        // A unit that directly followed the previous one in the tangled file, with
        // no conditionals involved, continues it without a fresh #line.
        var continues = previous is not null && previous.Last + 1 == u.First
                        && previous.Conditions.Count == 0 && u.Conditions.Count == 0;
        if (!continues)
        {
            sb.Append('\n');
            foreach (var c in u.Conditions) sb.Append($"#if {c}\n");
            if (presumedFile[u.First] is not null)
                sb.Append($"#line {presumedLine[u.First]} \"{presumedFile[u.First]}\"\n");
        }
        for (var k = u.First; k <= u.Last; k++) sb.Append(lines[k]).Append('\n');
        foreach (var _ in u.Conditions) sb.Append("#endif\n");
        previous = u;
    }
    File.WriteAllText(Path.Combine(outDir, $"{module}.c"), sb.ToString(), utf8);
}

// Accounting: every line is either kept in the header or moved exactly once
// (apart from #line directives that headed a moved unit, which are regenerated).
var moved = new int[n];
foreach (var u in units) for (var k = u.First; k <= u.Last; k++) moved[k]++;
for (var i = 0; i < n; i++)
{
    if (moved[i] > 1) throw new InvalidOperationException($"line {i + 1} moved twice");
    if (removed[i] && moved[i] == 0 && !lineDirective.IsMatch(lines[i]))
        throw new InvalidOperationException($"line {i + 1} lost");
}

var fnCount = units.Count(u => u.Kind == UnitKind.Function);
var varCount = units.Count(u => u.Kind == UnitKind.Variable);
Console.WriteLine($"{tool}: {n} lines -> {tool}.h + {modules.Count} modules ({fnCount} functions, {varCount} variables)");
return 0;

enum UnitKind { None, Function, Declaration, Variable, Macro }

class Unit
{
    public UnitKind Kind;
    public int Start, First, Last;
    public List<string> Conditions = [];
    public string Module = "";
    public string? HeaderText;
    public string? Signature;
    public string? Name;
}
