#:property PublishAot=false

// Generates the skeleton of src/Quiddity.Compiler: the compiler group of Inform 7 (the
// core, assertions, values, knowledge, imperative, runtime, if and multimedia modules,
// and inform7's own Chapter 1) as C# classes, fields and stub methods, read from the
// modular C oracle (oracle/inform7). Each stub throws Seam.NotPorted until its section
// is ported. This is one-shot scaffolding: it never overwrites an existing file unless
// given --force.
//
// Usage (from the repository root):
//   dotnet run tools/compiler-skeleton.cs -- generate [--force]
//   dotnet run tools/compiler-skeleton.cs -- status
//
// "generate" writes the section files, the module state classes, the nonterminal
// classes, CompilerModule.cs, src/Quiddity.Compiler/PORTING.md, and
// tools/compiler-skeleton-unmapped.txt (C types it could not map). "status" rewrites
// the Status column of PORTING.md by counting the Seam.NotPorted calls left in each
// section's file.
//
// The rules it follows are described in docs/architecture/porting-conventions.md
// (section "Compiler Skeleton") and at the top of PORTING.md.

using System.Text;
using System.Text.RegularExpressions;

var root = Directory.GetCurrentDirectory();
if (!File.Exists(Path.Combine(root, "Quiddity.slnx")))
{
    Console.Error.WriteLine("run from the repository root");
    return 1;
}
var mode = args.Length > 0 ? args[0] : "generate";
var force = args.Contains("--force");
var gen = new Generator(root, force);
if (mode == "status") return gen.Status();
if (mode == "generate") return gen.Generate();
Console.Error.WriteLine("usage: compiler-skeleton (generate [--force] | status)");
return 1;

sealed record ModuleInfo(string Key, string Dir, string Namespace, string StateClass, string NtClass);

sealed class Section
{
    public required string WFile;          // e.g. inform7/core-module/Chapter 1/Core Module.w
    public required ModuleInfo Module;
    public required string Chapter;        // e.g. "Chapter 1"
    public required string Name;           // e.g. "Core Module"
    public string CsRelPath = "";          // relative to src/Quiddity.Compiler
    public List<CStruct> Structs = [];
    public List<CFunction> Functions = [];
    public List<CGlobal> Globals = [];
    public List<CConstant> Constants = [];
    public List<string> Macros = [];
    public List<NtReg> Nonterminals = [];
    public int Order;
}

sealed class CStruct
{
    public required string Name;
    public required string WFile;
    public required List<string> Body;
    public bool Allocated;
    public string CsName = "";
}

sealed class CFunction
{
    public required string CName;
    public required string ReturnType;
    public required List<string> Params;
    public required string WFile;
    public string ClassName = "";
    public string MethodName = "";
}

sealed class CGlobal
{
    public required string CType;          // base type with stars
    public required string Name;
    public required string ArraySpec;      // "" or e.g. "[MAX_DIRECTIONS]"
    public required string Init;           // "" or the C initializer
    public required string WFile;
    public string CsName = "";
}

sealed class CConstant
{
    public required string Name;
    public required long Value;
    public required string WFile;
    public string CsName = "";
}

sealed class NtReg
{
    public required string Ntm;             // e.g. relation_names_NTM
    public required string Text;            // e.g. <relation-names>
    public required bool Internal;
    public int Min, Max;
    public bool Voracious;
    public required string WFile;
    public string CsName = "";
}

sealed class Generator(string root, bool force)
{
    static readonly ModuleInfo[] Modules =
    [
        new("core", "Core", "Quiddity.Compiler.Core", "CoreModule", "CoreNonterminals"),
        new("assertions", "Assertions", "Quiddity.Compiler.Assertions", "AssertionsModule", "AssertionsNonterminals"),
        new("values", "Values", "Quiddity.Compiler.Values", "ValuesModule", "ValuesNonterminals"),
        new("knowledge", "Knowledge", "Quiddity.Compiler.Knowledge", "KnowledgeModule", "KnowledgeNonterminals"),
        new("imperative", "Imperative", "Quiddity.Compiler.Imperative", "ImperativeModule", "ImperativeNonterminals"),
        new("runtime", "Runtime", "Quiddity.Compiler.Runtime", "RuntimeModule", "RuntimeNonterminals"),
        new("if", "If", "Quiddity.Compiler.If", "IFModule", "IFNonterminals"),
        new("multimedia", "Multimedia", "Quiddity.Compiler.Multimedia", "MultimediaModule", "MultimediaNonterminals"),
        new("main", "Main", "Quiddity.Compiler.Main", "MainModule", "MainNonterminals"),
    ];

    // The lower modules' state objects, as CompilerModule exposes them.
    static readonly (string Prop, string Type)[] LowerModules =
    [
        ("Foundation", "FoundationModule"), ("Literate", "LiterateModule"), ("Words", "WordsModule"),
        ("Syntax", "SyntaxModule"), ("Html", "HtmlModule"), ("Arch", "ArchModule"),
        ("Problems", "ProblemsModule"), ("Inflections", "InflectionsModule"), ("Lexicon", "LexiconModule"),
        ("Linguistics", "LinguisticsModule"), ("Kinds", "KindsModule"), ("Calculus", "CalculusModule"),
        ("Bytecode", "BytecodeModule"), ("Building", "BuildingModule"), ("Supervisor", "SupervisorModule"),
        ("Pipeline", "PipelineModule"), ("Final", "FinalModule"), ("Index", "IndexModule"),
    ];

    const string StateParam = "cm";

    readonly string oracle = Path.Combine(root, "oracle", "inform7");
    readonly string outDir = Path.Combine(root, "src", "Quiddity.Compiler");
    readonly Dictionary<string, Section> sections = [];
    readonly Dictionary<string, string> allDefines = [];          // name -> body (whole program)
    readonly Dictionary<string, string> allStructFiles = [];      // struct name -> .w file
    readonly Dictionary<string, CStruct> compilerStructs = [];
    readonly List<(string Name, string Target, string WFile)> callbacks = [];
    readonly SortedDictionary<string, List<string>> unmapped = new(StringComparer.Ordinal);
    readonly Dictionary<string, HashSet<string>> existingTypes = new(StringComparer.Ordinal);
    readonly HashSet<string> existingValueTypes = new(StringComparer.Ordinal);
    readonly HashSet<string> byValueCompilerStructs = new(StringComparer.Ordinal);
    readonly List<string> renames = [];
    readonly HashSet<string> namespaceNames = new(StringComparer.Ordinal);
    int sectionOrder;

    static readonly Dictionary<string, string> ExternalTypeNames = new(StringComparer.Ordinal)
    {
        ["dictionary"] = "Dict",
        ["ptoken"] = "PToken",
        ["target_vm"] = "TargetVM",
    };

    static readonly HashSet<string> CSharpKeywords =
    [
        "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked", "class",
        "const", "continue", "decimal", "default", "delegate", "do", "double", "else", "enum", "event",
        "explicit", "extern", "false", "finally", "fixed", "float", "for", "foreach", "goto", "if",
        "implicit", "in", "int", "interface", "internal", "is", "lock", "long", "namespace", "new", "null",
        "object", "operator", "out", "override", "params", "private", "protected", "public", "readonly",
        "ref", "return", "sbyte", "sealed", "short", "sizeof", "stackalloc", "static", "string", "struct",
        "switch", "this", "throw", "true", "try", "typeof", "uint", "ulong", "unchecked", "unsafe",
        "ushort", "using", "virtual", "void", "volatile", "while",
    ];

    // Names which the generated code must not give its own types, since they would be
    // ambiguous with types the global usings bring in (System, System.Collections.Generic).
    static readonly HashSet<string> SystemTypeNames = BuildSystemTypeNames();

    static HashSet<string> BuildSystemTypeNames()
    {
        var set = new HashSet<string>(StringComparer.Ordinal);
        foreach (var asm in new[] { typeof(object).Assembly, typeof(List<>).Assembly, typeof(Uri).Assembly })
            foreach (var t in asm.GetExportedTypes())
                if (t.Namespace is "System" or "System.Collections.Generic" or "System.IO" or "System.Linq")
                    set.Add(t.Name.Split('`')[0]);
        return set;
    }

    // ------------------------------------------------------------------ reading

    void Read()
    {
        foreach (var m in Modules) namespaceNames.Add(m.Dir);
        ScanExistingTypes();
        ReadHeader();
        ReadGlobals();
        ReadNonterminalRegistrations();
    }

    static ModuleInfo? ModuleOf(string wfile)
    {
        var m = Regex.Match(wfile, @"^inform7/([a-z]+)-module/");
        if (m.Success) return Modules.FirstOrDefault(x => x.Key == m.Groups[1].Value);
        if (wfile.StartsWith("inform7/Chapter ", StringComparison.Ordinal)) return Modules.First(x => x.Key == "main");
        return null;
    }

    Section? SectionOf(string? wfile)
    {
        if (wfile is null) return null;
        if (sections.TryGetValue(wfile, out var s)) return s;
        var mod = ModuleOf(wfile);
        if (mod is null) return null;
        var parts = wfile.Split('/');
        var chapter = parts[^2];
        var name = Path.GetFileNameWithoutExtension(parts[^1]);
        s = new Section { WFile = wfile, Module = mod, Chapter = chapter, Name = name, Order = sectionOrder++ };
        s.CsRelPath = $"{mod.Dir}/{chapter.Replace(" ", "")}/{Pascal(name)}.cs";
        sections[wfile] = s;
        return s;
    }

    void ScanExistingTypes()
    {
        var src = Path.Combine(root, "src");
        foreach (var dir in Directory.GetDirectories(src))
        {
            if (Path.GetFileName(dir) == "Quiddity.Compiler") continue;
            foreach (var file in Directory.EnumerateFiles(dir, "*.cs", SearchOption.AllDirectories))
            {
                var rel = file.Replace('\\', '/');
                if (rel.Contains("/bin/") || rel.Contains("/obj/")) continue;
                var text = File.ReadAllText(file);
                var ns = Regex.Match(text, @"^namespace\s+([\w.]+)\s*;", RegexOptions.Multiline);
                if (!ns.Success) continue;
                var nsName = ns.Groups[1].Value;
                foreach (var seg in nsName.Split('.')) namespaceNames.Add(seg);
                foreach (Match m in Regex.Matches(text,
                    @"^(?:public|internal)\s+(?:(?:sealed|static|abstract|partial|readonly|unsafe)\s+)*(record\s+struct|record\s+class|class|struct|record|enum|interface)\s+([A-Z]\w*)",
                    RegexOptions.Multiline))
                {
                    Add(m.Groups[2].Value, nsName);
                    if (m.Groups[1].Value.Contains("struct") || m.Groups[1].Value == "enum")
                        existingValueTypes.Add(m.Groups[2].Value);
                }
                foreach (Match m in Regex.Matches(text, @"^(?:public|internal)\s+delegate\s+[\w<>\[\]?, ]+?\s+([A-Z]\w*)\s*[<(]", RegexOptions.Multiline))
                    Add(m.Groups[1].Value, nsName);
            }
        }

        void Add(string name, string ns)
        {
            if (!existingTypes.TryGetValue(name, out var set)) existingTypes[name] = set = [];
            set.Add(ns);
        }
    }

    void ReadHeader()
    {
        var lines = File.ReadAllLines(Path.Combine(oracle, "inform7.h"));
        string? cur = null;
        for (var i = 0; i < lines.Length; i++)
        {
            var l = lines[i];
            var lm = Regex.Match(l, "^#line \\d+ \"([^\"]+)\"");
            if (lm.Success) { cur = lm.Groups[1].Value; continue; }

            var dm = Regex.Match(l, @"^\s*#define\s+(\w+)(\(?)");
            if (dm.Success)
            {
                var full = new StringBuilder(l);
                while (full.ToString().EndsWith('\\') && i + 1 < lines.Length)
                {
                    full.Length--;
                    full.Append('\n').Append(lines[++i]);
                }
                var name = dm.Groups[1].Value;
                var hasArgs = dm.Groups[2].Value == "(";
                var body = Regex.Replace(full.ToString(), @"^\s*#define\s+\w+(\([^)]*\))?", "").Trim();
                if (!hasArgs) allDefines.TryAdd(name, body);
                var sec = SectionOf(cur);
                if (sec is not null)
                {
                    if (hasArgs) sec.Macros.Add(name);
                    else if (name.EndsWith("_CALLBACK", StringComparison.Ordinal) && Regex.IsMatch(body, @"^\w+$"))
                        callbacks.Add((name, body, cur!));
                    else pendingDefines.Add((name, body, sec));
                }
                continue;
            }

            var sm = Regex.Match(l, @"^typedef struct (\w+) \{");
            if (sm.Success)
            {
                var body = new List<string>();
                var depth = 1;
                while (++i < lines.Length)
                {
                    var t = lines[i];
                    depth += t.Count(c => c == '{') - t.Count(c => c == '}');
                    if (depth == 0) break;
                    body.Add(t);
                }
                var name = sm.Groups[1].Value;
                allStructFiles[name] = cur ?? "";
                var sec = SectionOf(cur);
                if (sec is not null)
                {
                    var st = new CStruct
                    {
                        Name = name,
                        WFile = cur!,
                        Body = body,
                        Allocated = body.Any(b => b.Trim() == "CLASS_DEFINITION"),
                    };
                    sec.Structs.Add(st);
                    compilerStructs[name] = st;
                }
                continue;
            }

            if (cur is not null && !l.StartsWith(' ') && !l.StartsWith('\t') && l.EndsWith(" ;", StringComparison.Ordinal) && l.Contains('('))
            {
                var sec = SectionOf(cur);
                if (sec is null) continue;
                var fm = Regex.Match(l, @"^(.*?)\b(\w+)\((.*)\)\s*;$");
                if (!fm.Success) continue;
                var cname = fm.Groups[2].Value;
                if (cname.EndsWith("_NTMC", StringComparison.Ordinal) || cname.EndsWith("_NTMR", StringComparison.Ordinal)) continue;
                if (!cname.Contains("__") && cname != "main") continue;
                sec.Functions.Add(new CFunction
                {
                    CName = cname,
                    ReturnType = fm.Groups[1].Value.Trim(),
                    Params = SplitParams(fm.Groups[3].Value),
                    WFile = cur,
                });
            }
        }
    }

    readonly List<(string Name, string Body, Section Sec)> pendingDefines = [];

    void ReadGlobals()
    {
        foreach (var mod in Modules)
        {
            var lines = File.ReadAllLines(Path.Combine(oracle, mod.Key + ".c"));
            var depth = 0;
            var buf = new StringBuilder();
            string? cur = null;
            foreach (var l in lines)
            {
                if (depth == 0 && buf.Length == 0)
                {
                    var lm = Regex.Match(l, "^#line \\d+ \"([^\"]+)\"");
                    if (lm.Success) { cur = lm.Groups[1].Value; continue; }
                    if (l.StartsWith('#') || l.Trim().Length == 0 || l.StartsWith("/*", StringComparison.Ordinal)) continue;
                }
                if (depth > 0)
                {
                    depth += Braces(l);
                    continue;
                }
                buf.Append(l).Append('\n');
                var text = buf.ToString();
                var firstLine = text.Split('\n')[0];
                var d = Braces(text);
                var isFunction = Regex.IsMatch(firstLine, @"^[^=]*\w\s*\(") && !Regex.IsMatch(firstLine, @"^[^(]*=");
                if (isFunction)
                {
                    if (text.TrimEnd().EndsWith(';') && d == 0) { buf.Clear(); continue; } // a prototype
                    if (d > 0) { depth = d; buf.Clear(); }
                    continue;
                }
                if (d == 0 && text.TrimEnd().EndsWith(';'))
                {
                    var sec = SectionOf(cur);
                    if (sec is not null) ParseGlobal(text.Trim(), sec, cur!);
                    buf.Clear();
                }
            }
        }
    }

    static int Braces(string s)
    {
        var n = 0;
        var inStr = false;
        var inChr = false;
        for (var i = 0; i < s.Length; i++)
        {
            var c = s[i];
            if (c == '\\') { i++; continue; }
            if (!inChr && c == '"') inStr = !inStr;
            else if (!inStr && c == '\'') inChr = !inChr;
            else if (!inStr && !inChr && c == '{') n++;
            else if (!inStr && !inChr && c == '}') n--;
        }
        return n;
    }

    void ParseGlobal(string text, Section sec, string wfile)
    {
        text = Regex.Replace(text, @"/\*.*?\*/", "", RegexOptions.Singleline).Trim().TrimEnd(';').Trim();
        text = Regex.Replace(text, @"^static\s+", "");
        // Split off the base type: everything up to the first declarator.
        var m = Regex.Match(text, @"^((?:struct\s+|unsigned\s+|const\s+)*\w+)\s+(.*)$", RegexOptions.Singleline);
        if (!m.Success) { Unmapped("global: " + text, wfile); return; }
        var baseType = m.Groups[1].Value;
        foreach (var decl in SplitTopLevel(m.Groups[2].Value, ','))
        {
            var dm = Regex.Match(decl.Trim(), @"^(\**)\s*(\w+)\s*((?:\[[^\]]*\])*)\s*(?:=\s*(.*))?$", RegexOptions.Singleline);
            if (!dm.Success) { Unmapped("global declarator: " + decl.Trim(), wfile); continue; }
            var g = new CGlobal
            {
                CType = baseType + (dm.Groups[1].Value.Length > 0 ? " " + dm.Groups[1].Value : ""),
                Name = dm.Groups[2].Value,
                ArraySpec = dm.Groups[3].Value,
                Init = dm.Groups[4].Value.Trim(),
                WFile = wfile,
            };
            if (g.Name.EndsWith("_NTM", StringComparison.Ordinal)) continue; // nonterminals, made separately
            sec.Globals.Add(g);
        }
    }

    void ReadNonterminalRegistrations()
    {
        var lines = File.ReadAllLines(Path.Combine(oracle, "tangled.c"));
        var inside = false;
        string? cur = null;
        var byNtm = new Dictionary<string, NtReg>();
        foreach (var l in lines)
        {
            if (l.StartsWith("void Inweb_InC_register_nonterminals", StringComparison.Ordinal)) { inside = true; continue; }
            if (!inside) continue;
            if (l == "}") break;
            var lm = Regex.Match(l, "^#line \\d+ \"([^\"]+)\"");
            if (lm.Success) { cur = lm.Groups[1].Value; continue; }
            var rm = Regex.Match(l, "REGISTER_NONTERMINAL\\(U\"([^\"]+)\", (\\w+)\\);");
            var im = Regex.Match(l, "INTERNAL_NONTERMINAL\\(U\"([^\"]+)\", (\\w+), (-?\\d+), (-?\\d+)\\);");
            var vm = Regex.Match(l, @"(\w+)->voracious = (\d);");
            var sec = SectionOf(cur);
            if (rm.Success && sec is not null)
            {
                var r = new NtReg { Ntm = rm.Groups[2].Value, Text = rm.Groups[1].Value, Internal = false, WFile = cur! };
                sec.Nonterminals.Add(r);
                byNtm[r.Ntm] = r;
            }
            else if (im.Success && sec is not null)
            {
                var r = new NtReg
                {
                    Ntm = im.Groups[2].Value, Text = im.Groups[1].Value, Internal = true, WFile = cur!,
                    Min = int.Parse(im.Groups[3].Value), Max = int.Parse(im.Groups[4].Value),
                };
                sec.Nonterminals.Add(r);
                byNtm[r.Ntm] = r;
            }
            else if (vm.Success && byNtm.TryGetValue(vm.Groups[1].Value, out var v))
                v.Voracious = vm.Groups[2].Value == "1";
        }
    }

    static List<string> SplitParams(string s)
    {
        var parts = SplitTopLevel(s, ',').Select(p => Regex.Replace(p, @"\s+", " ").Trim()).ToList();
        if (parts.Count == 1 && (parts[0] == "void" || parts[0] == "")) return [];
        return parts;
    }

    static List<string> SplitTopLevel(string s, char sep)
    {
        var result = new List<string>();
        var depth = 0;
        var start = 0;
        for (var i = 0; i < s.Length; i++)
        {
            var c = s[i];
            if (c is '(' or '[' or '{') depth++;
            else if (c is ')' or ']' or '}') depth--;
            else if (c == sep && depth == 0)
            {
                result.Add(s[start..i]);
                start = i + 1;
            }
        }
        result.Add(s[start..]);
        return result;
    }

    // ------------------------------------------------------------------ constants

    long? Evaluate(string expr, int depth = 0)
    {
        if (depth > 20) return null;
        var tokens = Regex.Matches(expr, @"0[xX][0-9a-fA-F]+[uUlL]*|\d+[uUlL]*|'(?:\\.|[^'])'|\w+|<<|>>|[-+*/%()|&~^]|\S")
            .Select(m => m.Value).ToList();
        var pos = 0;
        try
        {
            var v = Or();
            return pos == tokens.Count ? v : null;
        }
        catch (FormatException) { return null; }

        long Or()
        {
            var v = Xor();
            while (pos < tokens.Count && tokens[pos] == "|") { pos++; v |= Xor(); }
            return v;
        }
        long Xor()
        {
            var v = And();
            while (pos < tokens.Count && tokens[pos] == "^") { pos++; v ^= And(); }
            return v;
        }
        long And()
        {
            var v = Shift();
            while (pos < tokens.Count && tokens[pos] == "&") { pos++; v &= Shift(); }
            return v;
        }
        long Shift()
        {
            var v = Add();
            while (pos < tokens.Count && tokens[pos] is "<<" or ">>")
            {
                var op = tokens[pos++];
                var r = Add();
                v = op == "<<" ? v << (int)r : v >> (int)r;
            }
            return v;
        }
        long Add()
        {
            var v = Mul();
            while (pos < tokens.Count && tokens[pos] is "+" or "-")
            {
                var op = tokens[pos++];
                var r = Mul();
                v = op == "+" ? v + r : v - r;
            }
            return v;
        }
        long Mul()
        {
            var v = Unary();
            while (pos < tokens.Count && tokens[pos] is "*" or "/" or "%")
            {
                var op = tokens[pos++];
                var r = Unary();
                if (op != "*" && r == 0) throw new FormatException();
                v = op == "*" ? v * r : op == "/" ? v / r : v % r;
            }
            return v;
        }
        long Unary()
        {
            if (pos >= tokens.Count) throw new FormatException();
            var t = tokens[pos++];
            if (t == "-") return -Unary();
            if (t == "+") return Unary();
            if (t == "~") return ~Unary();
            if (t == "(")
            {
                var v = Or();
                if (pos >= tokens.Count || tokens[pos++] != ")") throw new FormatException();
                return v;
            }
            if (Regex.IsMatch(t, @"^0[xX]")) return Convert.ToInt64(t.TrimEnd('u', 'U', 'l', 'L')[2..], 16);
            if (char.IsDigit(t[0])) return long.Parse(t.TrimEnd('u', 'U', 'l', 'L'));
            if (t.StartsWith('\'')) return t.Length == 3 ? t[1] : throw new FormatException();
            if (Regex.IsMatch(t, @"^\w+$") && allDefines.TryGetValue(t, out var body))
                return Evaluate(body, depth + 1) ?? throw new FormatException();
            throw new FormatException();
        }
    }

    void ResolveConstants()
    {
        foreach (var (name, body, sec) in pendingDefines)
        {
            if (name.EndsWith("_MODULE", StringComparison.Ordinal)) continue;
            var v = Evaluate(body);
            if (v is null) { sec.Macros.Add(name); continue; }
            sec.Constants.Add(new CConstant { Name = name, Value = v.Value, WFile = sec.WFile });
        }
    }

    // ------------------------------------------------------------------ naming

    static string Pascal(string s)
    {
        var sb = new StringBuilder();
        foreach (var w in Regex.Split(s, @"[^A-Za-z0-9]+"))
        {
            if (w.Length == 0) continue;
            sb.Append(char.ToUpperInvariant(w[0])).Append(w[1..]);
        }
        var r = sb.ToString();
        if (r.Length > 0 && char.IsDigit(r[0])) r = "N" + r;
        return r;
    }

    // ASSERTIONS_PASS_1_CSEQ -> AssertionsPass1Cseq; K_backdrop -> KBackdrop.
    static string PascalConst(string s)
    {
        var sb = new StringBuilder();
        foreach (var w in s.Split('_'))
        {
            if (w.Length == 0) continue;
            var lower = w.All(c => !char.IsLetter(c) || char.IsUpper(c)) ? w.ToLowerInvariant() : w;
            sb.Append(char.ToUpperInvariant(lower[0])).Append(lower[1..]);
        }
        var r = sb.ToString();
        if (r.Length == 0) r = "Underscore";
        if (char.IsDigit(r[0])) r = "N" + r;
        return r;
    }

    static string Camel(string s)
    {
        if (s == "OUT") return "OUT";
        if (s.Length <= 2 && s.All(c => char.IsUpper(c) || char.IsDigit(c))) return Escape(s);
        if (!s.Contains('_')) return Escape(s);
        var p = PascalConst(s);
        if (s.StartsWith('_')) p = "_" + p;
        return Escape(char.ToLowerInvariant(p[0]) + p[1..]);
    }

    static string Escape(string s) => CSharpKeywords.Contains(s) ? "@" + s : s;

    // ------------------------------------------------------------------ types

    // Maps a C type (with any stars) to a C# type. Context: "field", "param", "return", "global".
    string MapType(string ctype, string context, string where, string? comment = null)
    {
        var t = Regex.Replace(ctype, @"\b(struct|const|static|extern|volatile)\b", " ");
        t = Regex.Replace(t, @"\s+", " ").Trim();
        var stars = t.Count(c => c == '*');
        var b = t.Replace("*", "").Trim();
        if (b == "OUTPUT_STREAM") { b = "text_stream"; stars = 1; }
        if (Regex.IsMatch(b, @"^[A-Z_]+$") && allDefines.TryGetValue(b, out var alias) && Regex.IsMatch(alias, @"^(struct\s+)?\w+$"))
            b = Regex.Replace(alias, @"^struct\s+", "");

        switch (b)
        {
            case "void" when stars == 0: return "void";
            case "void" when stars == 1: return "object?";
            case "void" when stars == 2: return context == "param" ? "ref object?" : "object?[]?";
            case "int" or "signed int" or "bool" or "short" or "signed":
                return Prim("int");
            case "unsigned int" or "unsigned" or "inter_ti" or "node_type_t" or "uint32_t" or "unsigned short":
                return Prim("uint");
            case "long" or "long int" or "long long" or "int64_t":
                return Prim("long");
            case "unsigned long" or "uint64_t" or "size_t":
                return Prim("ulong");
            case "double" or "float":
                return Prim("double");
            case "zbyte" or "unsigned char" or "uint8_t":
                return Prim("byte");
            case "char":
                if (stars == 1) return "string?";
                if (stars == 2) return "string[]?";
                return Prim("int");
            case "inchar32_t":
                if (stars == 0) return "uint";
                if (stars == 1) return "WideText";
                return Prim("uint");
            case "wording":
                return stars == 0 ? "Wording" : context == "param" && stars == 1 ? "ref Wording" : stars == 1 ? "Wording[]?" : "object?";
            case "general_pointer":
                return stars == 0 ? "object?" : context == "param" ? "ref object?" : "object?";
            case "lifo_stack" when stars == 1:
                return "Stack<object>?";
            case "linked_list":
                if (stars == 1)
                {
                    var elem = "object";
                    if (comment is not null)
                    {
                        var cm = Regex.Match(comment, @"\bof\s+`?(?:struct\s+)?(\w+)`?");
                        if (cm.Success)
                        {
                            var mapped = StructName(cm.Groups[1].Value, quiet: true);
                            if (mapped is not null) elem = mapped;
                        }
                    }
                    return $"List<{elem}>?";
                }
                break;
        }

        var name = StructName(b, quiet: true);
        if (name is not null)
        {
            var isValue = existingValueTypes.Contains(name) && !compilerStructs.ContainsKey(b);
            if (stars == 0)
            {
                if (compilerStructs.ContainsKey(b)) byValueCompilerStructs.Add(b);
                if (isValue) return name;
                return compilerStructs.ContainsKey(b) && context is "field" or "global" ? name : name + "?";
            }
            if (stars == 1)
            {
                if (isValue) return context == "param" ? "ref " + name : name + "?";
                return name + "?";
            }
            if (stars == 2) return context == "param" ? $"ref {name}?" : $"{name}?[]?";
        }
        Unmapped(ctype, where);
        return "object?";

        string Prim(string p)
        {
            if (stars == 0) return p;
            if (stars == 1) return context == "param" ? "ref " + p : p + "[]?";
            Unmapped(ctype, where);
            return "object?";
        }
    }

    readonly Dictionary<string, string?> structNameCache = [];

    // The C# name of a C structure, if it is known.
    string? StructName(string c, bool quiet)
    {
        if (structNameCache.TryGetValue(c, out var cached)) return cached;
        string? r = null;
        if (compilerStructs.TryGetValue(c, out var cs)) r = cs.CsName;
        else if (ExternalTypeNames.TryGetValue(c, out var ext)) r = Qualify(ext);
        else if (allStructFiles.ContainsKey(c))
        {
            var p = Pascal(c);
            if (existingTypes.ContainsKey(p)) r = Qualify(p);
        }
        structNameCache[c] = r;
        return r;
    }

    // An existing type's name as the generated code must write it.
    string Qualify(string name)
    {
        if (!existingTypes.TryGetValue(name, out var nss)) return name;
        if (nss.Count == 1 && !namespaceNames.Contains(name) && !SystemTypeNames.Contains(name) && !generatedTypeNames.Contains(name))
            return name;
        return "global::" + nss.Order(StringComparer.Ordinal).First() + "." + name;
    }

    readonly HashSet<string> generatedTypeNames = new(StringComparer.Ordinal);

    void Unmapped(string what, string where)
    {
        if (!unmapped.TryGetValue(what, out var list)) unmapped[what] = list = [];
        if (list.Count < 5) list.Add(where);
    }

    // ------------------------------------------------------------------ naming of types and members

    bool Clashes(string name) =>
        existingTypes.ContainsKey(name) || namespaceNames.Contains(name) || SystemTypeNames.Contains(name);

    void NameEverything()
    {
        // Module state and nonterminal classes come first.
        foreach (var m in Modules) { generatedTypeNames.Add(m.StateClass); generatedTypeNames.Add(m.NtClass); }
        generatedTypeNames.Add("CompilerModule");
        generatedTypeNames.Add("Seam");
        generatedTypeNames.Add("CArrays");

        // Structures.
        foreach (var s in sections.Values.OrderBy(s => s.Order))
            foreach (var st in s.Structs)
            {
                var n = Pascal(st.Name);
                if (Clashes(n) || generatedTypeNames.Contains(n))
                {
                    var alt = s.Module.Dir + n;
                    renames.Add($"structure {st.Name}: {n} -> {alt}");
                    n = alt;
                }
                st.CsName = n;
                generatedTypeNames.Add(n);
            }

        // Function classes, by InC prefix.
        var prefixClass = new Dictionary<(string Module, string Prefix), string>();
        var methodNames = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        foreach (var s in sections.Values.OrderBy(s => s.Order))
            foreach (var f in s.Functions)
            {
                string prefix, last;
                if (f.CName == "main") { prefix = "Main"; last = "entry"; }
                else
                {
                    var segs = f.CName.Split("__");
                    prefix = string.Concat(segs[..^1].Select(x => char.ToUpperInvariant(x[0]) + x[1..]));
                    last = segs[^1];
                }
                if (!prefixClass.TryGetValue((s.Module.Key, prefix), out var cls))
                {
                    cls = prefix;
                    var isState = Modules.Any(m => m.StateClass == cls && m.Key == s.Module.Key);
                    if (!isState && (Clashes(cls) || IsStructName(cls) || Modules.Any(m => m.StateClass == cls || m.NtClass == cls)
                        || prefixClass.Any(kv => kv.Value == cls && kv.Key.Module != s.Module.Key)))
                    {
                        var alt = s.Module.Dir + prefix;
                        renames.Add($"class {prefix} ({s.Module.Key}): -> {alt}");
                        cls = alt;
                    }
                    prefixClass[(s.Module.Key, prefix)] = cls;
                    generatedTypeNames.Add(cls);
                }
                f.ClassName = cls;
                var mname = Pascal(last.TrimStart('_'));
                if (mname.Length == 0) mname = "Fn";
                if (!methodNames.TryGetValue(cls, out var used)) methodNames[cls] = used = ["ToString", "GetHashCode", "Equals", "GetType"];
                if (mname == cls || used.Contains(mname))
                {
                    var alt = mname == cls ? mname + "Fn" : mname;
                    var k = 2;
                    while (used.Contains(alt) || alt == cls) alt = mname + k++;
                    renames.Add($"method {f.CName}: {mname} -> {alt}");
                    mname = alt;
                }
                used.Add(mname);
                f.MethodName = mname;
            }

        // State members: constants and globals go to the module's state class.
        foreach (var m in Modules)
        {
            if (!methodNames.TryGetValue(m.StateClass, out var used)) methodNames[m.StateClass] = used = ["ToString", "GetHashCode", "Equals", "GetType"];
            used.Add("Nonterminals");
            foreach (var s in sections.Values.Where(s => s.Module == m).OrderBy(s => s.Order))
            {
                foreach (var c in s.Constants)
                {
                    c.CsName = Unique(PascalConst(c.Name), used, m.StateClass, "constant " + c.Name);
                }
                foreach (var g in s.Globals)
                {
                    g.CsName = Unique(PascalConst(g.Name), used, m.StateClass, "global " + g.Name);
                }
            }
        }

        // Nonterminals: property names, with compositors XC and internal definitions XR.
        foreach (var m in Modules)
        {
            var used = new HashSet<string>(StringComparer.Ordinal) { "Module", "Register", "ToString", "GetHashCode", "Equals", "GetType" };
            foreach (var s in sections.Values.Where(s => s.Module == m).OrderBy(s => s.Order))
                foreach (var nt in s.Nonterminals)
                {
                    var n = PascalConst(nt.Ntm[..^"_NTM".Length]);
                    nt.CsName = Unique(n, used, m.NtClass, "nonterminal " + nt.Text);
                    used.Add(nt.CsName + (nt.Internal ? "R" : "C"));
                }
        }
    }

    bool IsStructName(string n) => compilerStructs.Values.Any(s => s.CsName == n);

    string Unique(string n, HashSet<string> used, string cls, string what)
    {
        var r = n;
        if (r == cls) r += "Value";
        var k = 2;
        while (used.Contains(r)) r = n + k++;
        if (r != n) renames.Add($"{what} in {cls}: {n} -> {r}");
        used.Add(r);
        return r;
    }

    // ------------------------------------------------------------------ writing

    public int Generate()
    {
        Read();
        ResolveConstants();
        NameEverything();
        Directory.CreateDirectory(outDir);

        var written = 0;
        var skipped = 0;
        void Write(string rel, string content)
        {
            var path = Path.Combine(outDir, rel);
            if (File.Exists(path) && !force) { skipped++; return; }
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, content.Replace("\r\n", "\n"), new UTF8Encoding(false));
            written++;
        }

        Write("Quiddity.Compiler.csproj", Csproj());
        Write("GlobalUsings.cs", GlobalUsings());
        Write("Seam.cs", SeamFile());
        Write("CompilerModule.cs", CompilerModuleFile());
        foreach (var m in Modules)
        {
            Write($"{m.Dir}/{m.StateClass}.cs", StateFile(m));
            Write($"{m.Dir}/{m.NtClass}.cs", NonterminalsFile(m));
        }
        foreach (var s in sections.Values.OrderBy(s => s.Order))
        {
            if (s.Structs.Count + s.Functions.Count + s.Globals.Count + s.Constants.Count + s.Nonterminals.Count == 0) continue;
            Write(s.CsRelPath, SectionFile(s));
        }
        Write("PORTING.md", PortingIndex());
        File.WriteAllText(Path.Combine(root, "tools", "compiler-skeleton-unmapped.txt"), UnmappedReport(), new UTF8Encoding(false));

        Console.WriteLine($"sections {sections.Count}, structures {compilerStructs.Count}, functions {sections.Values.Sum(s => s.Functions.Count)}, " +
            $"globals {sections.Values.Sum(s => s.Globals.Count)}, constants {sections.Values.Sum(s => s.Constants.Count)}, " +
            $"nonterminals {sections.Values.Sum(s => s.Nonterminals.Count)}, unmapped types {unmapped.Count}, renames {renames.Count}");
        Console.WriteLine($"files written {written}, existing files kept {skipped}");
        return 0;
    }

    static string Header(string what) =>
        $"// Ported from Inform 7, {what}\n" +
        "// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.\n" +
        "// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.\n";

    static string Csproj() => """
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <RootNamespace>Quiddity.Compiler</RootNamespace>
            <Description>Port of the compiler group of Inform 7: the core, assertions, values, knowledge, imperative, runtime, if and multimedia modules, and the compiler's own control.</Description>
            <!-- The global usings are explicit (GlobalUsings.cs): the implicit ones would make
                 names such as Task ambiguous with the compiler's own classes. -->
            <ImplicitUsings>disable</ImplicitUsings>
          </PropertyGroup>

          <ItemGroup>
            <InternalsVisibleTo Include="Quiddity.Compiler.Tests" />
          </ItemGroup>

          <ItemGroup>
            <ProjectReference Include="..\Quiddity.Foundation\Quiddity.Foundation.csproj" />
            <ProjectReference Include="..\Quiddity.Literate\Quiddity.Literate.csproj" />
            <ProjectReference Include="..\Quiddity.Words\Quiddity.Words.csproj" />
            <ProjectReference Include="..\Quiddity.Syntax\Quiddity.Syntax.csproj" />
            <ProjectReference Include="..\Quiddity.Html\Quiddity.Html.csproj" />
            <ProjectReference Include="..\Quiddity.Arch\Quiddity.Arch.csproj" />
            <ProjectReference Include="..\Quiddity.Problems\Quiddity.Problems.csproj" />
            <ProjectReference Include="..\Quiddity.Inflections\Quiddity.Inflections.csproj" />
            <ProjectReference Include="..\Quiddity.Linguistics\Quiddity.Linguistics.csproj" />
            <ProjectReference Include="..\Quiddity.Kinds\Quiddity.Kinds.csproj" />
            <ProjectReference Include="..\Quiddity.Calculus\Quiddity.Calculus.csproj" />
            <ProjectReference Include="..\Quiddity.Bytecode\Quiddity.Bytecode.csproj" />
            <ProjectReference Include="..\Quiddity.Supervisor\Quiddity.Supervisor.csproj" />
            <ProjectReference Include="..\Quiddity.Pipeline\Quiddity.Pipeline.csproj" />
          </ItemGroup>

        </Project>

        """;

    string GlobalUsings()
    {
        var sb = new StringBuilder();
        sb.Append("// The namespaces every file of the compiler group uses.\n\n");
        var nss = new SortedSet<string>(StringComparer.Ordinal) { "System", "System.Collections.Generic", "System.IO", "System.Linq" };
        foreach (var set in existingTypes.Values) foreach (var n in set) nss.Add(n);
        foreach (var m in Modules) nss.Add(m.Namespace);
        nss.Add("Quiddity.Compiler");
        foreach (var n in nss.Where(n => !n.Contains("Tool"))) sb.Append($"global using {n};\n");
        return sb.ToString();
    }

    static string SeamFile() => Header("the compiler group: the stubs of its skeleton.") + """

        namespace Quiddity.Compiler;

        /// <summary>
        /// The stubs of the compiler group's skeleton (generated by <c>tools/compiler-skeleton.cs</c>):
        /// each function not yet ported throws, naming the upstream function it stands for.
        /// </summary>
        public static class Seam
        {
            public static NotImplementedException NotPorted(string upstreamFunction) =>
                new($"not yet ported: {upstreamFunction}");
        }

        /// <summary>Arrays of upstream structures held by value, each element made in advance.</summary>
        public static class CArrays
        {
            public static T[] New<T>(int n) where T : new()
            {
                var a = new T[n];
                for (var i = 0; i < n; i++) a[i] = new T();
                return a;
            }
        }

        """;

    string CompilerModuleFile()
    {
        var sb = new StringBuilder();
        sb.Append(Header("the compiler group: the state of a compilation."));
        sb.Append("\nnamespace Quiddity.Compiler;\n\n");
        sb.Append("/// <summary>\n");
        sb.Append("/// The state of the compiler group for one run: the module objects of the lower\n");
        sb.Append("/// modules it uses, and one state object for each of its own modules, holding\n");
        sb.Append("/// upstream's globals for that module. Every function of the group takes it first.\n");
        sb.Append("/// </summary>\n");
        sb.Append("public sealed partial class CompilerModule\n{\n");
        foreach (var (prop, type) in LowerModules)
            sb.Append($"    public {Qualify(type)} {prop} {{ get; set; }} = null!;\n");
        sb.Append('\n');
        foreach (var m in Modules)
            sb.Append($"    public {m.StateClass} {m.Dir} {{ get; }} = new();\n");
        sb.Append("}\n");
        return sb.ToString();
    }

    string StateFile(ModuleInfo m)
    {
        var sb = new StringBuilder();
        sb.Append(Header($"{m.Key} module: its state."));
        sb.Append($"\nnamespace {m.Namespace};\n\n");
        sb.Append("/// <summary>\n");
        sb.Append($"/// The state of the {m.Key} module for one run: upstream's globals and constants for\n");
        sb.Append($"/// the module, declared in the files of its sections, which add to this class.\n");
        sb.Append("/// </summary>\n");
        sb.Append($"public sealed partial class {m.StateClass}\n{{\n");
        sb.Append($"    public {m.NtClass} Nonterminals {{ get; }} = new();\n");
        sb.Append("}\n");
        return sb.ToString();
    }

    string NonterminalsFile(ModuleInfo m)
    {
        var regs = sections.Values.Where(s => s.Module == m).OrderBy(s => s.Order).SelectMany(s => s.Nonterminals).ToList();
        var sb = new StringBuilder();
        sb.Append(Header($"{m.Key} module: the registration of its nonterminals."));
        sb.Append($"\nnamespace {m.Namespace};\n\n");
        sb.Append("/// <summary>\n");
        sb.Append($"/// The nonterminals the {m.Key} module defines, registered with the words module as\n");
        sb.Append("/// upstream registers them (in the order of <c>Inweb_InC_register_nonterminals</c>).\n");
        sb.Append("/// The compositors (<c>XC</c>) and internal definitions (<c>XR</c>) are in the files of\n");
        sb.Append("/// the sections defining them.\n");
        sb.Append("/// </summary>\n");
        sb.Append($"public sealed partial class {m.NtClass}\n{{\n");
        sb.Append("    /// <summary>The compilation the nonterminals belong to, once it exists.</summary>\n");
        sb.Append("    public CompilerModule? Module { get; set; }\n");
        foreach (var r in regs)
            sb.Append($"\n    /// <summary><c>{Xml(r.Text)}</c></summary>\n    public Nonterminal {r.CsName} {{ get; private set; }} = null!;\n");
        sb.Append("\n    /// <summary>Registers the nonterminals, in upstream's order.</summary>\n");
        sb.Append("    public void Register(Nonterminals nts)\n    {\n");
        if (regs.Any(r => r.Internal && r.Max >= 1000000000))
            sb.Append("        const int Inf = LengthExtremes.InfiniteWordCount;\n");
        foreach (var r in regs)
        {
            if (r.Internal)
            {
                var max = r.Max >= 1000000000 ? "Inf" : r.Max.ToString();
                var vor = r.Voracious ? ", voracious: true" : "";
                sb.Append($"        {r.CsName} = nts.InternalNonterminal(\"{r.Text}\", {r.CsName}R, {r.Min}, {max}{vor});\n");
            }
            else
            {
                sb.Append($"        {r.CsName} = nts.RegisterNonterminal(\"{r.Text}\", {r.CsName}C);\n");
                if (r.Voracious) sb.Append($"        {r.CsName}.Voracious = true;\n");
            }
        }
        sb.Append("    }\n}\n");
        return sb.ToString();
    }

    static string Xml(string s) => s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");

    string SectionFile(Section s)
    {
        var sb = new StringBuilder();
        sb.Append(Header($"{s.Module.Key} module: {s.Chapter}/{s.Name}.w"));
        sb.Append($"\nnamespace {s.Module.Namespace};\n");

        // Structures.
        foreach (var st in s.Structs) WriteStruct(sb, st);

        // Constants and globals.
        if (s.Constants.Count + s.Globals.Count > 0)
        {
            sb.Append($"\npublic sealed partial class {s.Module.StateClass}\n{{\n");
            foreach (var c in s.Constants)
            {
                var type = c.Value is >= int.MinValue and <= int.MaxValue ? "int" : "long";
                sb.Append($"    public const {type} {c.CsName} = {c.Value}; // {c.Name}\n");
            }
            if (s.Constants.Count > 0 && s.Globals.Count > 0) sb.Append('\n');
            foreach (var g in s.Globals) WriteGlobal(sb, g, s);
            sb.Append("}\n");
        }

        // Nonterminals.
        if (s.Nonterminals.Count > 0)
        {
            sb.Append($"\npublic sealed partial class {s.Module.NtClass}\n{{\n");
            var first = true;
            foreach (var r in s.Nonterminals)
            {
                if (!first) sb.Append('\n');
                first = false;
                var cname = r.Ntm + (r.Internal ? "R" : "C");
                if (r.Internal)
                    sb.Append($"    private int {r.CsName}R(Wording w, ref int x, ref object? xp) =>\n        throw Seam.NotPorted(\"{cname}\");\n");
                else
                    sb.Append($"    private int {r.CsName}C(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>\n        throw Seam.NotPorted(\"{cname}\");\n");
            }
            sb.Append("}\n");
        }

        // Functions, grouped by class in order of first appearance.
        foreach (var group in s.Functions.GroupBy(f => f.ClassName))
        {
            var isState = Modules.Any(m => m.StateClass == group.Key);
            sb.Append(isState ? $"\npublic sealed partial class {group.Key}\n{{\n" : $"\npublic static partial class {group.Key}\n{{\n");
            var first = true;
            foreach (var f in group)
            {
                if (!first) sb.Append('\n');
                first = false;
                WriteFunction(sb, f);
            }
            sb.Append("}\n");
        }
        return sb.ToString();
    }

    void WriteStruct(StringBuilder sb, CStruct st)
    {
        sb.Append($"\n/// <summary>Upstream's <c>{st.Name}</c>.</summary>\n");
        sb.Append(st.Allocated ? $"public sealed class {st.CsName} : Allocated\n{{\n" : $"public sealed class {st.CsName}\n{{\n");
        var used = new HashSet<string>(StringComparer.Ordinal) { st.CsName, "AllocationId", "ToString", "GetHashCode", "Equals", "GetType" };
        var where = $"{st.WFile} ({st.Name})";
        var conditional = false;
        foreach (var raw in st.Body)
        {
            var comment = Regex.Match(raw, @"/\*(.*?)\*/").Groups[1].Value.Trim();
            var t = Regex.Replace(raw, @"/\*.*?\*/", "").Trim();
            if (t.Length == 0 || t == "CLASS_DEFINITION") continue;
            if (t.StartsWith('#'))
            {
                if (t.StartsWith("#if", StringComparison.Ordinal)) conditional = true;
                if (t.StartsWith("#endif", StringComparison.Ordinal)) conditional = false;
                continue;
            }
            var note = conditional ? " // conditional upstream" : "";
            var fp = Regex.Match(t, @"^(.*?)\(\s*\*\s*(\w+)\s*\)\s*\((.*)\)\s*;$");
            if (fp.Success)
            {
                var dt = DelegateType(fp.Groups[1].Value.Trim(), fp.Groups[3].Value, where);
                var fname = UniqueField(Pascal(fp.Groups[2].Value), used, st.Name);
                sb.Append($"    public {dt} {fname};{note}\n");
                continue;
            }
            var m = Regex.Match(t, @"^((?:struct\s+|unsigned\s+|const\s+)*\w+)\s+(.*);$");
            if (!m.Success) { Unmapped("field: " + t, where); continue; }
            foreach (var decl in SplitTopLevel(m.Groups[2].Value, ','))
            {
                var dm = Regex.Match(decl.Trim(), @"^(\**)\s*(\w+)\s*((?:\[[^\]]*\])*)$");
                if (!dm.Success) { Unmapped("field: " + t, where); continue; }
                var ctype = m.Groups[1].Value + (dm.Groups[1].Value.Length > 0 ? " " + dm.Groups[1].Value : "");
                var fname = UniqueField(Pascal(dm.Groups[2].Value), used, st.Name);
                var (type, init) = FieldTypeAndInit(ctype, dm.Groups[3].Value, where, comment, "field");
                sb.Append($"    public {type} {fname}{init};{note}\n");
            }
        }
        sb.Append("}\n");
    }

    string UniqueField(string n, HashSet<string> used, string structName)
    {
        var r = n;
        if (used.Contains(r))
        {
            var k = 2;
            r = n + "Value";
            while (used.Contains(r)) r = n + k++;
            renames.Add($"field of {structName}: {n} -> {r}");
        }
        used.Add(r);
        return r;
    }

    // The C# type of a field or global, and its initializer (" = ..." or "").
    (string Type, string Init) FieldTypeAndInit(string ctype, string arraySpec, string where, string? comment, string context)
    {
        var dims = Regex.Matches(arraySpec, @"\[([^\]]*)\]").Select(x => x.Groups[1].Value).ToList();
        var elem = MapType(ctype, context, where, comment);
        var bare = Regex.Replace(ctype, @"\b(struct|const)\b", "").Replace("*", "").Trim();
        var isCompilerByValue = compilerStructs.ContainsKey(bare) && !ctype.Contains('*');
        if (dims.Count == 0)
        {
            if (isCompilerByValue) return (elem, " = new()");
            return (elem, "");
        }
        var sizes = new List<string>();
        foreach (var d in dims)
        {
            var v = d.Length == 0 ? null : Evaluate(d);
            if (v is null) { Unmapped($"array size [{d}]", where); sizes.Add("0"); }
            else sizes.Add(v.Value.ToString());
        }
        var elemType = elem.TrimEnd('?');
        if (elem.EndsWith('?') && !existingValueTypes.Contains(elemType) && elemType is not ("int" or "uint" or "long" or "double" or "byte"))
            elemType = elem; // nullable references as elements
        if (dims.Count == 1)
        {
            if (isCompilerByValue) return ($"{elem}[]", $" = CArrays.New<{elem}>({sizes[0]})");
            return ($"{elemType}[]", $" = new {Brackets(elemType, sizes[0])}");
        }
        if (dims.Count == 2)
            return ($"{elemType}[,]", $" = new {Brackets2(elemType, sizes[0], sizes[1])}");
        Unmapped($"array of {dims.Count} dimensions", where);
        return ("object?", "");

        static string Brackets(string t, string n)
        {
            // new T?[n] for nullable references; new T[n] otherwise. Arrays of arrays are not used.
            return $"{t}[{n}]";
        }
        static string Brackets2(string t, string a, string b) => $"{t}[{a}, {b}]";
    }

    string DelegateType(string ret, string paramList, string where)
    {
        var ps = SplitParams(paramList);
        if (ps.Count == 0 && paramList.Trim() == "" ) return "Delegate?"; // int (*f)(): unspecified
        var types = new List<string> { "CompilerModule" };
        foreach (var p in ps)
        {
            var pm = Regex.Match(p, @"^(.*?[\s\*])(\w+)$");
            var ct = pm.Success && !Regex.IsMatch(p, @"^(struct\s+)?\w+\s*\**$") ? pm.Groups[1].Value : p;
            var mt = MapType(ct, "param", where);
            if (mt.StartsWith("ref ", StringComparison.Ordinal)) return "Delegate?";
            types.Add(mt);
        }
        var r = MapType(ret, "return", where);
        if (types.Count > 16) return "Delegate?";
        return r == "void" ? $"Action<{string.Join(", ", types)}>?" : $"Func<{string.Join(", ", types)}, {r}>?";
    }

    void WriteGlobal(StringBuilder sb, CGlobal g, Section s)
    {
        var where = $"{g.WFile} ({g.Name})";
        var spec = g.ArraySpec;
        string? listInit = null;
        if (spec == "[]" && g.Init.StartsWith('{'))
        {
            var items = SplitTopLevel(g.Init.Trim().TrimStart('{').TrimEnd('}'), ',').Select(x => x.Trim()).Where(x => x.Length > 0).ToList();
            if (items.All(x => Regex.IsMatch(x, @"^(-?\d+|""(?:\\.|[^""])*"")$")))
            {
                listInit = " = [" + string.Join(", ", items) + "]";
                spec = $"[{items.Count}]";
            }
        }
        var (type, init) = FieldTypeAndInit(g.CType, spec, where, null, "global");
        if (listInit is not null) init = listInit;
        else if (init.Length == 0 && g.Init.Length > 0) init = GlobalInit(g, type, where);
        sb.Append($"    public {type} {g.CsName}{init}; // {g.Name}\n");
    }

    string GlobalInit(CGlobal g, string type, string where)
    {
        var v = g.Init;
        if (v == "NULL" || (v == "0" && type.EndsWith('?'))) return "";
        if (type is "int" or "uint" or "long" or "double" or "byte")
        {
            if (v == "FALSE") return type == "int" ? "" : " = 0";
            if (v == "TRUE") return " = 1";
            if (Regex.IsMatch(v, @"^-?\d+(\.\d+)?$")) return v is "0" or "0.0" ? "" : $" = {v}";
            var e = Evaluate(v);
            if (e is not null) return $" = {e.Value} /* {v} */";
        }
        if (type == "Wording" && v == "EMPTY_WORDING_INIT") return " = Wordings.EmptyWording";
        return $" /* upstream initializer: {v.Replace("*/", "* /").Replace("\n", " ")} */";
    }

    void WriteFunction(StringBuilder sb, CFunction f)
    {
        var where = $"{f.WFile} ({f.CName})";
        var ret = MapType(f.ReturnType, "return", where);
        var ps = new List<string> { $"CompilerModule {StateParam}" };
        var usedNames = new HashSet<string>(StringComparer.Ordinal) { StateParam };
        var k = 0;
        foreach (var p in f.Params)
        {
            k++;
            if (p == "...") { ps.Add("params object?[] args"); continue; }
            if (p == "OUTPUT_STREAM") { ps.Add("TextStream? OUT"); usedNames.Add("OUT"); continue; }
            if (p == "SIGIL_ARGUMENTS") { ps.Add($"{Qualify("Sigil")} sigil"); usedNames.Add("sigil"); continue; }
            var fp = Regex.Match(p, @"^(.*?)\(\s*\*\s*(\w+)\s*\)\s*\((.*)\)$");
            string type, name;
            if (fp.Success)
            {
                type = DelegateType(fp.Groups[1].Value.Trim(), fp.Groups[3].Value, where);
                name = Camel(fp.Groups[2].Value);
            }
            else
            {
                var pm = Regex.Match(p, @"^(.*?)(\w+)\s*(\[[^\]]*\])?$");
                var ctype = pm.Groups[1].Value.Trim();
                if (ctype.Length == 0 || Regex.IsMatch(ctype, @"^(struct|const|unsigned)$"))
                {
                    ctype = p;
                    name = "arg" + k;
                }
                else name = Camel(pm.Groups[2].Value);
                if (pm.Groups[3].Success) ctype += " *";
                type = MapType(ctype, "param", where);
            }
            var bare = name.TrimStart('@');
            while (usedNames.Contains(bare)) bare += "_";
            usedNames.Add(bare);
            name = Escape(bare);
            ps.Add($"{type} {name}");
        }
        var signature = $"    public static {ret} {f.MethodName}({string.Join(", ", ps)}) =>";
        sb.Append(signature).Append('\n');
        sb.Append($"        throw Seam.NotPorted(\"{f.CName}\");\n");
    }

    // ------------------------------------------------------------------ reports

    string PortingIndex()
    {
        var sb = new StringBuilder();
        sb.Append("# Porting the Compiler Group\n\n");
        sb.Append("`src/Quiddity.Compiler` was first generated as a skeleton by `tools/compiler-skeleton.cs` from the modular C oracle (`oracle/inform7`): every upstream structure is a class, every global a field of its module's state class, every constant a `const` there, and every function a static method whose body throws `Seam.NotPorted`. Sections are ported by replacing those bodies; the signatures stay as generated, so that other sections can rely on them.\n\n");
        sb.Append("The Status column counts the stubs left in each file. Recompute it with `dotnet run tools/compiler-skeleton.cs -- status`.\n\n");
        sb.Append("## Sections\n\n");
        sb.Append("| Module | Section | C# file | Functions | Nonterminals | Status |\n");
        sb.Append("|---|---|---|---|---|---|\n");
        foreach (var s in sections.Values.OrderBy(s => s.Order))
        {
            if (s.Structs.Count + s.Functions.Count + s.Globals.Count + s.Constants.Count + s.Nonterminals.Count == 0) continue;
            var n = s.Functions.Count + s.Nonterminals.Count;
            var status = n == 0 ? "ported" : $"stub ({n} left)";
            sb.Append($"| {s.Module.Key} | `{s.WFile}` | `{s.CsRelPath}` | {s.Functions.Count} | {s.Nonterminals.Count} | {status} |\n");
        }
        sb.Append("\n## Callbacks\n\n");
        sb.Append("Upstream's `*_CALLBACK` definitions in the compiler group: each names the compiler function which a lower module calls. In Quiddity each is a hook on the lower module, which the compiler installs.\n\n");
        sb.Append("| Callback | Upstream function | C# method |\n|---|---|---|\n");
        var fnMap = sections.Values.SelectMany(s => s.Functions).GroupBy(f => f.CName).ToDictionary(g => g.Key, g => g.First());
        foreach (var (name, target, _) in callbacks.OrderBy(c => c.Name, StringComparer.Ordinal))
        {
            var cs = fnMap.TryGetValue(target, out var f) ? $"`{f.ClassName}.{f.MethodName}`" : "(not a compiler function)";
            sb.Append($"| `{name}` | `{target}` | {cs} |\n");
        }
        sb.Append("\n## Macros\n\n");
        sb.Append("Upstream's macros which take arguments, or whose value is not a number, are not generated; they are ported by hand where they are used.\n\n");
        foreach (var s in sections.Values.OrderBy(s => s.Order))
            if (s.Macros.Count > 0)
                sb.Append($"- `{s.WFile}`: {string.Join(", ", s.Macros.Select(m => $"`{m}`"))}\n");
        sb.Append("\n## Renamed\n\n");
        sb.Append("Names which the generator changed to avoid clashes with existing types, namespaces or members.\n\n");
        foreach (var r in renames) sb.Append($"- {r}\n");
        sb.Append("\n## Structures Used by Value\n\n");
        sb.Append("These compiler structures are held by value somewhere upstream (as a field, global or parameter). In C# they are classes, so a copy must be made explicitly wherever upstream copies one.\n\n");
        foreach (var n in byValueCompilerStructs.Order(StringComparer.Ordinal))
            sb.Append($"- `{n}` (`{compilerStructs[n].CsName}`)\n");
        return sb.ToString();
    }

    string UnmappedReport()
    {
        var sb = new StringBuilder();
        sb.Append("C types which tools/compiler-skeleton.cs could not map (generated as object?), with up to five places each.\n\n");
        foreach (var (k, v) in unmapped)
        {
            sb.Append(k).Append('\n');
            foreach (var w in v) sb.Append("    ").Append(w).Append('\n');
        }
        return sb.ToString();
    }

    public int Status()
    {
        var path = Path.Combine(outDir, "PORTING.md");
        var lines = File.ReadAllLines(path).ToList();
        for (var i = 0; i < lines.Count; i++)
        {
            var m = Regex.Match(lines[i], @"^\| (\w+) \| `([^`]+)` \| `([^`]+)` \| (\d+) \| (\d+) \| [^|]* \|$");
            if (!m.Success) continue;
            var file = Path.Combine(outDir, m.Groups[3].Value);
            var left = File.Exists(file) ? Regex.Matches(File.ReadAllText(file), @"Seam\.NotPorted\(").Count : 0;
            var status = left == 0 ? "ported" : $"stub ({left} left)";
            lines[i] = $"| {m.Groups[1].Value} | `{m.Groups[2].Value}` | `{m.Groups[3].Value}` | {m.Groups[4].Value} | {m.Groups[5].Value} | {status} |";
        }
        File.WriteAllText(path, string.Join("\n", lines) + "\n", new UTF8Encoding(false));
        return 0;
    }
}
