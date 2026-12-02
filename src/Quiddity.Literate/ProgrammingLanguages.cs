// Ported from inweb, literate module: Chapter 3/Programming Languages.w and Chapter 3/Reserved Words.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>
/// A programming language as declared in WCL (upstream's <c>programming_language</c>).
/// Partial so that the ports of code analysis and the tangler can add their workspace.
/// </summary>
public sealed partial class ProgrammingLanguage
{
    public WclDeclaration? Declaration;
    public TextStream? LanguageName;
    public TextStream? LanguageDetails;
    public List<TextStream> RecognisedFilenameExtensions = [];
    public bool SupportsNamespaces;
    public TextStream? LineComment;
    public TextStream? WholeLineComment;
    public TextStream? MultilineCommentOpen;
    public TextStream? MultilineCommentClose;
    public TextStream? StringLiteral;
    public TextStream? StringLiteralEscape;
    public TextStream? CharacterLiteral;
    public TextStream? CharacterLiteralEscape;
    public TextStream? BinaryLiteralPrefix;
    public TextStream? OctalLiteralPrefix;
    public TextStream? HexadecimalLiteralPrefix;
    public TextStream? NegativeLiteralPrefix;
    public TextStream? DecimalPointInfix;
    public TextStream? ExponentInfix;
    public TextStream? Shebang;
    public TextStream? LineMarker;
    public bool IndentHolonExpansion;
    public TextStream? StartDefinition;
    public TextStream? ProlongDefinition;
    public TextStream? EndDefinition;
    public TextStream? StartIfdef;
    public TextStream? EndIfdef;
    public TextStream? StartIfndef;
    public TextStream? EndIfndef;
    public PlRegexpSet TypeNotation = null!;
    public PlRegexpSet FunctionNotation = null!;
    public bool CLike;
    public List<ReservedWord> ReservedWords = [];
    public HashTable BuiltInKeywords = new();
    public ColouringLanguageBlock? Program;
    public List<CustomColour> CustomColours = [];
    public MethodSet Methods = new();
}

/// <summary>A block of a colouring program (upstream's <c>colouring_language_block</c>).</summary>
public sealed class ColouringLanguageBlock
{
    public List<ColouringRule> Rules = [];
    public ColouringLanguageBlock? Parent;
    public int Run;
    public TextStream? RunInstance;
    public TextStream? CharSet;
    public PlRegexpSet MatchRegexpText = null!;
    public MatchResults Mr = new();
}

/// <summary>A rule in a colouring program (upstream's <c>colouring_rule</c>).</summary>
public sealed class ColouringRule
{
    public bool Sense = true;
    public uint MatchColour = Painter.NotAColour;
    public uint MatchKeywordOfColour = Painter.NotAColour;
    public TextStream? MatchText;
    public int MatchPrefix = Languages.NotARulePrefix;
    public PlRegexpSet MatchRegexpText = null!;
    public int Number;
    public int NumberOf;
    public ColouringLanguageBlock? ExecuteBlock;
    public uint SetToColour = Painter.NotAColour;
    public uint SetPrefixToColour = Painter.NotAColour;
    public bool Debug;
    public int FixPosition;
    public MatchResults Mr = new();
}

/// <summary>Upstream's <c>reserved_word</c>.</summary>
public sealed class ReservedWord
{
    public TextStream Word = Str.New();
    public int Colour;
}

/// <summary>A set of alternative regular expressions (upstream's <c>pl_regexp_set</c>).</summary>
public sealed class PlRegexpSet
{
    public uint[] Expression = new uint[Languages.MaxIldfRegexpLength + 1];
    public PlRegexpSet? Alternate;

    /// <summary>The expression as a pattern for <see cref="Regexp"/>.</summary>
    public string Pattern
    {
        get
        {
            var sb = new System.Text.StringBuilder();
            for (var i = 0; (i < Expression.Length) && (Expression[i] != 0); i++)
                sb.Append(char.ConvertFromUtf32((int)Expression[i]));
            return sb.ToString();
        }
    }
}

/// <summary>Upstream's <c>custom_colour</c>.</summary>
public sealed class CustomColour
{
    public TextStream Name = Str.New();
    public uint Value;
    public uint LikeThis;
}

/// <summary>A hash table of identifiers (upstream's <c>hash_table</c>).</summary>
public sealed class HashTable
{
    public List<HashTableEntry>?[] AnalysisHash = new List<HashTableEntry>?[ReservedWords.HashTabSize];
    public int SafetyCode;
}

/// <summary>Upstream's <c>hash_table_entry</c>.</summary>
public sealed class HashTableEntry
{
    public TextStream HashKey = Str.New();
    public int LanguageReservedWord;

    /// <summary>Upstream's <c>usages</c>, filled in by code analysis.</summary>
    public List<HashTableEntryUsage> Usages = [];

    public LsLine? DefinitionLine;

    /// <summary>Upstream's <c>as_function</c>, a <c>language_function</c> made by code analysis.</summary>
    public LanguageFunction? AsFunction;
}

/// <summary>Reserved words in programming languages (upstream's <c>ReservedWords::</c>).</summary>
public static class ReservedWords
{
    public const int HashTabSize = 1000;
    public const int NumberHash = 0;
    public const int HashSafetyCode = 0x31415927;

    public static int HashCodeFromWord(TextStream? text)
    {
        uint hashCode = 0;
        var first = Str.GetFirstChar(text);
        var numericCandidate = first is >= '0' and <= '9' || ((first == '-') && (Str.Len(text) != 1));
        if (numericCandidate)
        {
            var numeric = true;
            for (var i = 1; i < Str.Len(text); i++)
                if (Characters.IsDigit(Str.GetAt(text, i)) == false) numeric = false;
            if (numeric) return NumberHash;
        }
        for (var i = 0; i < Str.Len(text); i++)
            hashCode = unchecked((hashCode * 30011) + Str.GetAt(text, i));
        return (int)(1 + (hashCode % (HashTabSize - 1)));
    }

    public static void InitialiseHashTable(HashTable ht)
    {
        ht.SafetyCode = HashSafetyCode;
        for (var i = 0; i < HashTabSize; i++) ht.AnalysisHash[i] = null;
    }

    public static HashTableEntry? FindHashEntry(HashTable? ht, TextStream? text, bool create)
    {
        var h = HashCodeFromWord(text);
        if (h == NumberHash) return null;
        if (ht is null) return null;
        if ((h < 0) || (h >= HashTabSize)) throw new InternalErrorException("hash code out of range");
        if (ht.SafetyCode != HashSafetyCode) throw new InternalErrorException("uninitialised HT");
        if (ht.AnalysisHash[h] is { } bucket)
            foreach (var hte in bucket)
                if (Str.Eq(hte.HashKey, text))
                    return hte;
        if (create)
        {
            var hte = new HashTableEntry { LanguageReservedWord = 0, HashKey = Str.Duplicate(text) };
            ht.AnalysisHash[h] ??= [];
            ht.AnalysisHash[h]!.Add(hte);
            return hte;
        }
        return null;
    }

    public static HashTableEntry MarkReservedWord(HashTable ht, TextStream? p, int e)
    {
        var hte = FindHashEntry(ht, p, true)!;
        hte.LanguageReservedWord |= 1 << (e % 32);
        hte.DefinitionLine = null;
        hte.AsFunction = null;
        return hte;
    }

    public static bool IsReservedWord(HashTable? ht, TextStream? p, int e)
    {
        var hte = FindHashEntry(ht, p, false);
        return (hte is not null) && ((hte.LanguageReservedWord & (1 << (e % 32))) != 0);
    }
}

/// <summary>
/// The colours of syntax colouring (upstream's <c>Painter::</c>): the colour names and
/// custom colours needed to read language declarations. Partial so that the port of
/// the painter itself can add the painting.
/// </summary>
public static partial class Painter
{
    public const uint DefinitionColour = 'd';
    public const uint FunctionColour = 'f';
    public const uint ReservedColour = 'r';
    public const uint ElementColour = 'e';
    public const uint IdentifierColour = 'i';
    public const uint CharacterColour = 'c';
    public const uint ConstantColour = 'n';
    public const uint StringColour = 's';
    public const uint PlainColour = 'p';
    public const uint ExtractColour = 'x';
    public const uint TypeColour = 't';
    public const uint CommentColour = '!';
    public const uint NewlineColour = '\n';
    public const uint UnquotedColour = '_';
    public const uint NotAColour = ' ';

    public static CustomColour Custom(TextStream? t, uint like, List<CustomColour> l)
    {
        var cc = new CustomColour { Name = Str.Duplicate(t), LikeThis = like, Value = 0 };
        for (var i = 0; i < Str.Len(t); i++)
            if (cc.Value == 0) TryCandidate(cc, Str.GetAt(t, i), l);
        for (uint candidate = '1'; candidate <= '9'; candidate++)
            if (cc.Value == 0) TryCandidate(cc, candidate, l);
        for (uint candidate = 'A'; candidate <= 'Z'; candidate++)
            if (cc.Value == 0) TryCandidate(cc, candidate, l);
        if (cc.Value == 0) cc.Value = NotAColour;
        l.Add(cc);
        return cc;
    }

    private static void TryCandidate(CustomColour cc, uint candidate, List<CustomColour> l)
    {
        var ct = Str.New();
        Streams.PutC(candidate, ct);
        if (Str.Includes(Str.Literal("dfreicnspxh!_ "), ct) == false)
        {
            var found = false;
            foreach (var ecc in l)
                if (candidate == ecc.Value)
                    found = true;
            if (found == false) cc.Value = candidate;
        }
    }

    public static uint Colour(List<CustomColour> l, TextStream? t)
    {
        if (Str.Eq(t, Str.Literal("!string"))) return StringColour;
        if (Str.Eq(t, Str.Literal("!function"))) return FunctionColour;
        if (Str.Eq(t, Str.Literal("!definition"))) return DefinitionColour;
        if (Str.Eq(t, Str.Literal("!reserved"))) return ReservedColour;
        if (Str.Eq(t, Str.Literal("!element"))) return ElementColour;
        if (Str.Eq(t, Str.Literal("!identifier"))) return IdentifierColour;
        if (Str.Eq(t, Str.Literal("!character"))) return CharacterColour;
        if (Str.Eq(t, Str.Literal("!constant"))) return ConstantColour;
        if (Str.Eq(t, Str.Literal("!plain"))) return PlainColour;
        if (Str.Eq(t, Str.Literal("!extract"))) return ExtractColour;
        if (Str.Eq(t, Str.Literal("!type"))) return TypeColour;
        if (Str.Eq(t, Str.Literal("!comment"))) return CommentColour;
        foreach (var ecc in l)
            if (Str.Eq(t, ecc.Name))
                return ecc.Value;
        return NotAColour;
    }
}

/// <summary>
/// Programming languages declared in WCL (upstream's <c>Languages::</c>). Partial so that
/// the ports of C-like languages, InC and ACME support can supply the language features
/// added when a declaration is parsed; see <see cref="AddLanguageFeatures"/>.
/// </summary>
public sealed partial class Languages(LiterateModule lit)
{
    public const int WholeLineCruleRun = -1;
    public const int CharactersCruleRun = -2;
    public const int CharactersInCruleRun = -3;
    public const int InstancesCruleRun = -4;
    public const int MatchesCruleRun = -5;
    public const int BracketsCruleRun = -6;

    public const int NotARulePrefix = 1;
    public const int UnspacedRulePrefix = 2;
    public const int SpacedRulePrefix = 3;
    public const int OptionallySpacedRulePrefix = 4;
    public const int UnspacedRuleSuffix = 5;
    public const int SpacedRuleSuffix = 6;
    public const int OptionallySpacedRuleSuffix = 7;

    public const int MaxIldfRegexpLength = 64;

    /// <summary>Upstream's <c>language_reader_state</c>.</summary>
    private sealed class ReaderState
    {
        public required ProgrammingLanguage Defining;
        public ColouringLanguageBlock? CurrentBlock;
        public uint KeywordsBlockColour = Painter.NotAColour;
        public bool PropertiesBlock;
    }

    private FoundationModule F => lit.Foundation;

    /// <summary>
    /// Upstream adds C-like features, InC features and ACME fallbacks (as methods) when a
    /// language is declared; the ports of those sections implement this.
    /// </summary>
    partial void AddLanguageFeatures(ProgrammingLanguage pl);

    public static ProgrammingLanguage New()
    {
        var pl = new ProgrammingLanguage
        {
            TypeNotation = NewRegexpSet(),
            FunctionNotation = NewRegexpSet(),
        };
        ReservedWords.InitialiseHashTable(pl.BuiltInKeywords);
        return pl;
    }

    public ProgrammingLanguage? Find(LsWeb? w, TextStream? languageName)
    {
        if (Str.EqInsensitive(languageName, Str.Literal("Inform6"))) languageName = Str.Literal("Inform 6");
        if (Str.EqInsensitive(languageName, Str.Literal("Inform"))) languageName = Str.Literal("Inform 7");
        if (Str.EqInsensitive(languageName, Str.Literal("Inform7"))) languageName = Str.Literal("Inform 7");
        var d = w?.Declaration;
        var x = lit.Wcl.ResolveResource(d, Wcl.LanguageType, languageName);
        return x?.ObjectDeclared as ProgrammingLanguage;
    }

    public ProgrammingLanguage? FindWithoutContext(TextStream? languageName) => Find(null, languageName);

    public ProgrammingLanguage? FindOrFail(LsWeb? w, TextStream? languageName)
    {
        var pl = Find(w, languageName);
        if (pl is null)
        {
            var msg = Str.New();
            F.WriteTo(msg, "web needs a language called '%S', but I can't find any declaration of this", languageName);
            if (w is not null) Wcl.Error(w.Declaration!, w.Declaration!.DeclarationPosition, msg);
            else F.Errors.FatalWithText("%S", msg);
            return null;
        }
        return pl;
    }

    public ProgrammingLanguage? GuessFromFilename(LsWeb? w, Filename f, int n)
    {
        var extension = Str.New();
        if (n == 1) Filenames.WriteExtension(extension, f);
        else Filenames.WritePenultimateExtension(extension, f);
        foreach (var d in lit.Wcl.ListResources(w?.Declaration, Wcl.LanguageType, null))
        {
            var pl = (ProgrammingLanguage)d.ObjectDeclared!;
            foreach (var ext in pl.RecognisedFilenameExtensions)
                if (Str.EqInsensitive(ext, extension))
                    return pl;
        }
        return null;
    }

    public ProgrammingLanguage ParseDeclaration(WclDeclaration d)
    {
        var pl = New();
        pl.Declaration = d;
        d.ObjectDeclared = pl;
        var lrs = new ReaderState { Defining = pl };
        var tfp = d.BodyPosition.Clone();
        foreach (var l in d.DeclarationLines)
        {
            var line = Str.New();
            Str.Copy(line, l);
            ReadDefinitionLine(line, tfp, lrs);
            tfp.LineCount++;
        }
        if (lrs.KeywordsBlockColour != Painter.NotAColour)
            Error(lrs, Str.Literal("language definition ended in keywords list: 'end' line forgotten?"), tfp);
        if (lrs.CurrentBlock is not null)
            Error(lrs, Str.Literal("language definition ended in colouring: 'end' line forgotten?"), tfp);
        if (lrs.PropertiesBlock)
            Error(lrs, Str.Literal("language definition ended in properties: 'end' line forgotten?"), tfp);

        if (Str.Len(pl.LanguageName) == 0)
        {
            pl.LanguageName = Str.Duplicate(d.Name);
        }
        else if (Wcl.CheckName(d, pl.LanguageName) == false)
        {
            var msg = Str.New();
            F.WriteTo(msg, "language has two different names, '%S' and '%S'", d.Name, pl.LanguageName);
            Wcl.Error(d, d.DeclarationPosition, msg);
        }
        AddLanguageFeatures(pl);
        return pl;
    }

    private static void Error(ReaderState state, TextStream? msg, TextFilePosition tfp) =>
        Wcl.Error(state.Defining.Declaration!, tfp, msg);

    private static void Error(ReaderState state, string msg, TextFilePosition tfp) =>
        Error(state, Str.Literal(msg), tfp);

    private void ReadDefinitionLine(TextStream line, TextFilePosition tfp, ReaderState state)
    {
        var pl = state.Defining;
        Str.TrimWhiteSpace(line);
        if (Str.Len(line) == 0) return;

        var mr = new MatchResults();
        if (state.PropertiesBlock)
        {
            if (Str.Eq(line, Str.Literal("end")))
            {
                state.PropertiesBlock = false;
            }
            else if (Regexp.Match(mr, line, "(%c+) *: *(%c+?)"))
            {
                var key = mr.Exp[0];
                var value = Str.Duplicate(mr.Exp[1]);
                SetProperty(state, pl, key, value, tfp);
            }
            else
            {
                Error(state, "lines in a properties block should have the form 'property: value'", tfp);
            }
        }
        else if (state.KeywordsBlockColour != Painter.NotAColour)
        {
            if (Str.Eq(line, Str.Literal("end")))
            {
                state.KeywordsBlockColour = Painter.NotAColour;
            }
            else
            {
                var keywords = Str.New();
                Str.Copy(keywords, line);
                while (Regexp.Match(mr, keywords, " *(%C+) *(%c*)"))
                {
                    Str.Clear(keywords);
                    Str.Copy(keywords, mr.Exp[1]);
                    Reserved(state, pl, Text(state, mr.Exp[0], tfp, false), state.KeywordsBlockColour, tfp);
                }
            }
        }
        else if (state.CurrentBlock is not null)
        {
            ReadColouringLine(state, line, tfp, mr);
        }
        else
        {
            if (Str.Eq(line, Str.Literal("colouring")) || Str.Eq(line, Str.Literal("coloring")))
            {
                if (pl.Program is not null) Error(state, "duplicate colouring program", tfp);
                pl.Program = NewBlock(null, WholeLineCruleRun);
                state.CurrentBlock = pl.Program;
            }
            else if (Regexp.Match(mr, line, "recognise (%C+)"))
            {
                var ext = Text(state, mr.Exp[0], tfp, true);
                pl.RecognisedFilenameExtensions.Add(ext);
            }
            else if (Regexp.Match(mr, line, "colour (%C+) like (%C+)"))
            {
                if (Str.GetFirstChar(mr.Exp[0]) != '!')
                {
                    Error(state, "colour names must begin with !", tfp);
                }
                else
                {
                    var nc = Painter.Colour(pl.CustomColours, mr.Exp[0]);
                    if (nc != Painter.NotAColour)
                    {
                        Error(state, "colour already exists", tfp);
                    }
                    else
                    {
                        var oc = Colour(state, mr.Exp[1], tfp);
                        var cc = Painter.Custom(mr.Exp[0], oc, pl.CustomColours);
                        if (cc.Value == Painter.NotAColour) Error(state, "too many colours", tfp);
                    }
                }
            }
            else if (Regexp.Match(mr, line, "keywords"))
            {
                state.KeywordsBlockColour = Painter.ReservedColour;
            }
            else if (Regexp.Match(mr, line, "keywords of (%C+)"))
            {
                state.KeywordsBlockColour = Colour(state, mr.Exp[0], tfp);
            }
            else if (Str.Eq(line, Str.Literal("properties")))
            {
                state.PropertiesBlock = true;
            }
            else if (Regexp.Match(mr, line, "keyword (%C+) of (%c+?)"))
            {
                Reserved(state, pl, Text(state, mr.Exp[0], tfp, false), Colour(state, mr.Exp[1], tfp), tfp);
            }
            else if (Regexp.Match(mr, line, "keyword (%C+)"))
            {
                Reserved(state, pl, Text(state, mr.Exp[0], tfp, false), Painter.ReservedColour, tfp);
            }
            else
            {
                Error(state, "line in language definition illegible", tfp);
            }
        }
    }

    private void SetProperty(ReaderState state, ProgrammingLanguage pl, TextStream? key, TextStream value, TextFilePosition tfp)
    {
        bool Is(string k) => Str.Eq(key, Str.Literal(k));
        if (Is("Name")) pl.LanguageName = TextOq(state, value, tfp);
        else if (Is("Details")) pl.LanguageDetails = TextOq(state, value, tfp);
        else if (Is("Line Comment")) pl.LineComment = TextOq(state, value, tfp);
        else if (Is("Whole Line Comment")) pl.WholeLineComment = TextOq(state, value, tfp);
        else if (Is("Multiline Comment Open")) pl.MultilineCommentOpen = TextOq(state, value, tfp);
        else if (Is("Multiline Comment Close")) pl.MultilineCommentClose = TextOq(state, value, tfp);
        else if (Is("String Literal")) pl.StringLiteral = TextOq(state, value, tfp);
        else if (Is("String Literal Escape")) pl.StringLiteralEscape = TextOq(state, value, tfp);
        else if (Is("Character Literal")) pl.CharacterLiteral = TextOq(state, value, tfp);
        else if (Is("Character Literal Escape")) pl.CharacterLiteralEscape = TextOq(state, value, tfp);
        else if (Is("Binary Literal Prefix")) pl.BinaryLiteralPrefix = TextOq(state, value, tfp);
        else if (Is("Octal Literal Prefix")) pl.OctalLiteralPrefix = TextOq(state, value, tfp);
        else if (Is("Hexadecimal Literal Prefix")) pl.HexadecimalLiteralPrefix = TextOq(state, value, tfp);
        else if (Is("Negative Literal Prefix")) pl.NegativeLiteralPrefix = TextOq(state, value, tfp);
        else if (Is("Decimal Point Infix")) pl.DecimalPointInfix = TextOq(state, value, tfp);
        else if (Is("Exponent Infix")) pl.ExponentInfix = TextOq(state, value, tfp);
        else if (Is("Shebang")) pl.Shebang = TextOq(state, value, tfp);
        else if (Is("Line Marker")) pl.LineMarker = TextOq(state, value, tfp);
        else if (Is("Indent Named Holon Expansion")) pl.IndentHolonExpansion = Boolean(state, value, tfp);
        else if (Is("Start Definition")) pl.StartDefinition = TextOq(state, value, tfp);
        else if (Is("Prolong Definition")) pl.ProlongDefinition = TextOq(state, value, tfp);
        else if (Is("End Definition")) pl.EndDefinition = TextOq(state, value, tfp);
        else if (Is("Start Ifdef")) pl.StartIfdef = TextOq(state, value, tfp);
        else if (Is("Start Ifndef")) pl.StartIfndef = TextOq(state, value, tfp);
        else if (Is("End Ifdef")) pl.EndIfdef = TextOq(state, value, tfp);
        else if (Is("End Ifndef")) pl.EndIfndef = TextOq(state, value, tfp);
        else if (Is("C-Like")) pl.CLike = Boolean(state, value, tfp);
        else if (Is("Supports Namespaces")) pl.SupportsNamespaces = Boolean(state, value, tfp);
        else if (Is("Function Declaration")) RegexpTo(state, pl.FunctionNotation, value, tfp);
        else if (Is("Type Declaration")) RegexpTo(state, pl.TypeNotation, value, tfp);
        else Error(state, "unknown property name before ':'", tfp);
    }

    private void ReadColouringLine(ReaderState state, TextStream line, TextFilePosition tfp, MatchResults mr)
    {
        if (Str.Eq(line, Str.Literal("end")))
        {
            state.CurrentBlock = state.CurrentBlock!.Parent;
        }
        else if (Str.Eq(line, Str.Literal("}")))
        {
            state.CurrentBlock = state.CurrentBlock!.Parent;
        }
        else if (Regexp.Match(mr, line, "characters {"))
        {
            var rule = NewRule(state.CurrentBlock);
            rule.ExecuteBlock = NewBlock(state.CurrentBlock, CharactersCruleRun);
            state.CurrentBlock = rule.ExecuteBlock;
        }
        else if (Regexp.Match(mr, line, "characters in (%c+) {"))
        {
            var rule = NewRule(state.CurrentBlock);
            rule.ExecuteBlock = NewBlock(state.CurrentBlock, CharactersInCruleRun);
            rule.ExecuteBlock.CharSet = Text(state, mr.Exp[0], tfp, false);
            state.CurrentBlock = rule.ExecuteBlock;
        }
        else if (Regexp.Match(mr, line, "runs of (%c+) {"))
        {
            var rule = NewRule(state.CurrentBlock);
            var r = Painter.UnquotedColour;
            if (Str.Ne(mr.Exp[0], Str.Literal("unquoted"))) r = Colour(state, mr.Exp[0], tfp);
            rule.ExecuteBlock = NewBlock(state.CurrentBlock, (int)r);
            state.CurrentBlock = rule.ExecuteBlock;
        }
        else if (Regexp.Match(mr, line, "instances of (%c+) {"))
        {
            var rule = NewRule(state.CurrentBlock);
            rule.ExecuteBlock = NewBlock(state.CurrentBlock, InstancesCruleRun);
            rule.ExecuteBlock.RunInstance = Text(state, mr.Exp[0], tfp, false);
            state.CurrentBlock = rule.ExecuteBlock;
        }
        else if (Regexp.Match(mr, line, "matches of (%c+) {"))
        {
            var rule = NewRule(state.CurrentBlock);
            rule.ExecuteBlock = NewBlock(state.CurrentBlock, MatchesCruleRun);
            RegexpTo(state, rule.ExecuteBlock.MatchRegexpText, mr.Exp[0], tfp);
            state.CurrentBlock = rule.ExecuteBlock;
        }
        else if (Regexp.Match(mr, line, "brackets in (%c+) {"))
        {
            var rule = NewRule(state.CurrentBlock);
            rule.ExecuteBlock = NewBlock(state.CurrentBlock, BracketsCruleRun);
            RegexpTo(state, rule.ExecuteBlock.MatchRegexpText, mr.Exp[0], tfp);
            state.CurrentBlock = rule.ExecuteBlock;
        }
        else
        {
            int at = -1;
            var quoted = false;
            for (var i = 0; i < Str.Len(line) - 1; i++)
            {
                if (Str.GetAt(line, i) == '"') quoted = !quoted;
                if (quoted && (Str.GetAt(line, i) == '\\')) i++;
                if ((quoted == false) && (Str.GetAt(line, i) == '=') && (Str.GetAt(line, i + 1) == '>')) at = i;
            }
            if (at >= 0)
            {
                var premiss = Str.New();
                var conclusion = Str.New();
                Str.Substr(premiss, Str.Start(line), Str.At(line, at));
                Str.Substr(conclusion, Str.At(line, at + 2), Str.End(line));
                ParseRule(state, premiss, conclusion, tfp);
            }
            else
            {
                Error(state, "line in colouring block illegible", tfp);
            }
        }
    }

    public void ResolveDeclaration(WclDeclaration d) => lit.Conventions.SetLevel(d, Conventions.LanguageLevel);

    public static ColouringLanguageBlock NewBlock(ColouringLanguageBlock? within, int r) => new()
    {
        Parent = within,
        Run = r,
        RunInstance = null,
        CharSet = null,
        MatchRegexpText = NewRegexpSet(),
    };

    public static ColouringRule NewRule(ColouringLanguageBlock? within)
    {
        if (within is null) throw new InternalErrorException("rule outside block");
        var rule = new ColouringRule { MatchRegexpText = NewRegexpSet() };
        within.Rules.Add(rule);
        return rule;
    }

    private void ParseRule(ReaderState state, TextStream premiss, TextStream action, TextFilePosition tfp)
    {
        var mr = new MatchResults();
        var rule = NewRule(state.CurrentBlock);
        Str.TrimWhiteSpace(premiss);
        Str.TrimWhiteSpace(action);

        while (Regexp.Match(mr, premiss, "not (%c+)"))
        {
            rule.Sense = !rule.Sense;
            Str.Clear(premiss);
            Str.Copy(premiss, mr.Exp[0]);
        }
        if (Regexp.Match(mr, premiss, "number (%d+)"))
        {
            rule.Number = Str.Atoi(mr.Exp[0], 0);
        }
        else if (Regexp.Match(mr, premiss, "number (%d+) of (%d+)"))
        {
            rule.Number = Str.Atoi(mr.Exp[0], 0);
            rule.NumberOf = Str.Atoi(mr.Exp[1], 0);
        }
        else if (Regexp.Match(mr, premiss, "keyword of (%c+)"))
        {
            rule.MatchKeywordOfColour = Colour(state, mr.Exp[0], tfp);
        }
        else if (Regexp.Match(mr, premiss, "keyword"))
        {
            Error(state, "ambiguous: make it keyword of !reserved or quote keyword", tfp);
        }
        else if (Regexp.Match(mr, premiss, "prefix (%c+)"))
        {
            rule.MatchPrefix = UnspacedRulePrefix;
            rule.MatchText = Text(state, mr.Exp[0], tfp, false);
        }
        else if (Regexp.Match(mr, premiss, "matching (%c+)"))
        {
            RegexpTo(state, rule.MatchRegexpText, mr.Exp[0], tfp);
        }
        else if (Regexp.Match(mr, premiss, "spaced prefix (%c+)"))
        {
            rule.MatchPrefix = SpacedRulePrefix;
            rule.MatchText = Text(state, mr.Exp[0], tfp, false);
        }
        else if (Regexp.Match(mr, premiss, "optionally spaced prefix (%c+)"))
        {
            rule.MatchPrefix = OptionallySpacedRulePrefix;
            rule.MatchText = Text(state, mr.Exp[0], tfp, false);
        }
        else if (Regexp.Match(mr, premiss, "suffix (%c+)"))
        {
            rule.MatchPrefix = UnspacedRuleSuffix;
            rule.MatchText = Text(state, mr.Exp[0], tfp, false);
        }
        else if (Regexp.Match(mr, premiss, "spaced suffix (%c+)"))
        {
            rule.MatchPrefix = SpacedRuleSuffix;
            rule.MatchText = Text(state, mr.Exp[0], tfp, false);
        }
        else if (Regexp.Match(mr, premiss, "optionally spaced suffix (%c+)"))
        {
            rule.MatchPrefix = OptionallySpacedRuleSuffix;
            rule.MatchText = Text(state, mr.Exp[0], tfp, false);
        }
        else if (Regexp.Match(mr, premiss, "coloured (%c+)"))
        {
            rule.MatchColour = Colour(state, mr.Exp[0], tfp);
        }
        else if (Regexp.Match(mr, premiss, "colored (%c+)"))
        {
            rule.MatchColour = Colour(state, mr.Exp[0], tfp);
        }
        else if (Str.Len(premiss) > 0)
        {
            rule.MatchText = Text(state, premiss, tfp, false);
        }

        if (Str.Eq(action, Str.Literal("{")))
        {
            rule.ExecuteBlock = NewBlock(state.CurrentBlock, WholeLineCruleRun);
            state.CurrentBlock = rule.ExecuteBlock;
        }
        else if (Regexp.Match(mr, action, "(!%c+) on prefix"))
        {
            rule.SetPrefixToColour = Colour(state, mr.Exp[0], tfp);
        }
        else if (Regexp.Match(mr, action, "(!%c+) on suffix"))
        {
            rule.SetPrefixToColour = Colour(state, mr.Exp[0], tfp);
        }
        else if (Regexp.Match(mr, action, "(!%c+) on both"))
        {
            rule.SetToColour = Colour(state, mr.Exp[0], tfp);
            rule.SetPrefixToColour = rule.SetToColour;
        }
        else if (Str.GetFirstChar(action) == '!')
        {
            rule.SetToColour = Colour(state, action, tfp);
        }
        else if (Str.Eq(action, Str.Literal("debug")))
        {
            rule.Debug = true;
        }
        else
        {
            Error(state, "action after '=>' illegible", tfp);
        }
    }

    private static ReservedWord Reserved(ReaderState state, ProgrammingLanguage pl, TextStream w, uint c, TextFilePosition tfp)
    {
        foreach (var existing in pl.ReservedWords)
            if (Str.Eq(existing.Word, w))
                Error(state, "duplicate reserved word", tfp);
        var rw = new ReservedWord { Word = Str.Duplicate(w), Colour = (int)c };
        pl.ReservedWords.Add(rw);
        ReservedWords.MarkReservedWord(pl.BuiltInKeywords, rw.Word, (int)c);
        return rw;
    }

    private static uint Colour(ReaderState state, TextStream? t, TextFilePosition tfp)
    {
        var c = Painter.Colour(state.Defining.CustomColours, t);
        if (c == Painter.NotAColour)
        {
            if (Str.GetFirstChar(t) != '!') Error(state, "colour names must begin with !", tfp);
            else Error(state, "no such !colour", tfp);
            c = Painter.PlainColour;
        }
        return c;
    }

    private static bool Boolean(ReaderState state, TextStream? t, TextFilePosition tfp)
    {
        if (Str.Eq(t, Str.Literal("true"))) return true;
        if (Str.Eq(t, Str.Literal("false"))) return false;
        Error(state, "must be true or false", tfp);
        return false;
    }

    private TextStream TextOq(ReaderState state, TextStream? t, TextFilePosition tfp)
    {
        if ((Str.Len(t) > 1) && (Str.GetFirstChar(t) == '"') && (Str.GetLastChar(t) == '"'))
            return Text(state, t, tfp, true);
        return Str.Duplicate(t);
    }

    private TextStream Text(ReaderState state, TextStream? t, TextFilePosition tfp, bool allow)
    {
        var v = Str.New();
        if (Str.Len(t) > 0)
        {
            bool bareword = true, spaced = false;
            int from = 0, to = Str.Len(t) - 1;
            if ((to > from) && (Str.GetAt(t, from) == '"') && (Str.GetAt(t, to) == '"'))
            {
                bareword = false;
                from++;
                to--;
            }
            for (var i = from; i <= to; i++)
            {
                var c = Str.GetAt(t, i);
                if (c == ' ') spaced = true;
                if ((c == '\\') && (Str.GetAt(t, i + 1) == 'n')) { Streams.PutC('\n', v); i++; }
                else if ((c == '\\') && (Str.GetAt(t, i + 1) == 's')) { Streams.PutC(' ', v); i++; }
                else if ((c == '\\') && (Str.GetAt(t, i + 1) == 't')) { Streams.PutC('\t', v); i++; }
                else if ((c == '\\') && (Str.GetAt(t, i + 1) == '\\')) { Streams.PutC('\\', v); i++; }
                else if ((bareword == false) && (c == '\\') && (Str.GetAt(t, i + 1) == '"')) { Streams.PutC('"', v); i++; }
                else if ((bareword == false) && (c == '"'))
                    Error(state, "backslash needed before internal double-quotation mark", tfp);
                else if (bareword && (c == '!') && (i == from))
                    Error(state, "a literal starting with ! must be in double-quotation marks", tfp);
                else if (bareword && (c == '/'))
                    Error(state, "forward slashes can only be used in quoted strings", tfp);
                else if (bareword && (c == '"'))
                    Error(state, "double-quotation marks can only be used in quoted strings", tfp);
                else Streams.PutC(c, v);
            }
            if (bareword && spaced && (allow == false))
            {
                var err = Str.New();
                F.WriteTo(err, "'%S' seems to be literal text, but if so it needs double-quotation marks", t);
                F.Errors.InTextFileS(err, tfp);
            }
        }
        return v;
    }

    public static PlRegexpSet NewRegexpSet() => new();

    public static bool MatchRegexpSet(MatchResults? mr, TextStream? text, PlRegexpSet? rs)
    {
        while (rs is not null)
        {
            if ((rs.Expression[0] != 0) && Regexp.Match(mr, text, rs.Pattern)) return true;
            rs = rs.Alternate;
        }
        return false;
    }

    public static int MatchRegexpSetFrom(MatchResults? mr, TextStream? text, PlRegexpSet? rs, int i)
    {
        while (rs is not null)
        {
            if (rs.Expression[0] != 0)
            {
                var rv = Regexp.MatchFrom(mr, text, rs.Pattern, i, true);
                if (rv > 0) return rv;
            }
            rs = rs.Alternate;
        }
        return 0;
    }

    public static bool NonemptyRegexpSet(PlRegexpSet? rs) => (rs is not null) && (rs.Expression[0] != 0);

    public static void AddToRegexpSet(PlRegexpSet rs, uint[] expression)
    {
        while ((rs.Expression[0] != 0) && (rs.Alternate is not null)) rs = rs.Alternate;
        if (rs.Expression[0] != 0)
        {
            rs.Alternate = NewRegexpSet();
            rs = rs.Alternate;
        }
        for (var i = 0; (expression[i] != 0) && (i < MaxIldfRegexpLength); i++)
        {
            rs.Expression[i] = expression[i];
            rs.Expression[i + 1] = 0;
        }
    }

    private static void RegexpTo(ReaderState state, PlRegexpSet rs, TextStream? t, TextFilePosition tfp)
    {
        var writeTo = new uint[MaxIldfRegexpLength + 1];
        BuildRegexp(state, writeTo, t, tfp);
        AddToRegexpSet(rs, writeTo);
    }

    private static void BuildRegexp(ReaderState state, uint[] writeTo, TextStream? t, TextFilePosition tfp)
    {
        writeTo[0] = 0;
        if (Str.Len(t) == 0) return;
        int from = 0, to = Str.Len(t) - 1, x = 0;
        if ((to > from) && (Str.GetAt(t, from) == '/') && (Str.GetAt(t, to) == '/'))
        {
            from++;
            to--;
            for (var i = from; i <= to; i++)
            {
                var c = Str.GetAt(t, i);
                if (c == '\\')
                {
                    var w = Str.GetAt(t, i + 1);
                    x = w switch
                    {
                        '\\' => AddToRegexp(writeTo, x, w),
                        'a' => AddEscapeToRegexp(writeTo, x, 'a'),
                        'z' => AddEscapeToRegexp(writeTo, x, 'z'),
                        'd' => AddEscapeToRegexp(writeTo, x, 'd'),
                        't' => AddEscapeToRegexp(writeTo, x, 't'),
                        'r' => AddEscapeToRegexp(writeTo, x, 'r'),
                        's' => AddToRegexp(writeTo, x, ' '),
                        'S' => AddEscapeToRegexp(writeTo, x, 'C'),
                        '"' => AddEscapeToRegexp(writeTo, x, 'q'),
                        _ => AddEscapeToRegexp(writeTo, x, w),
                    };
                    i++;
                    continue;
                }
                if (c == '.')
                {
                    x = AddEscapeToRegexp(writeTo, x, 'c');
                    continue;
                }
                if (c == '%')
                {
                    x = AddEscapeToRegexp(writeTo, x, '%');
                    continue;
                }
                x = AddToRegexp(writeTo, x, c);
            }
        }
        else
        {
            Error(state, "the expression to match must be in slashes '/'", tfp);
        }
        if (x >= MaxIldfRegexpLength)
        {
            Error(state, "the expression to match is too long", tfp);
            x = MaxIldfRegexpLength - 1;
        }
        writeTo[x] = 0;
    }

    private static int AddToRegexp(uint[] writeTo, int i, uint c)
    {
        if (i < MaxIldfRegexpLength) writeTo[i++] = c;
        return i;
    }

    private static int AddEscapeToRegexp(uint[] writeTo, int i, uint c)
    {
        i = AddToRegexp(writeTo, i, '%');
        i = AddToRegexp(writeTo, i, c);
        return i;
    }
}
