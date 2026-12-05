// Ported from inweb, literate module: Chapter 1/Web Control Language.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>A declaration in a WCL file (upstream's <c>wcl_declaration</c>).</summary>
public sealed class WclDeclaration
{
    public int DeclarationType;
    public int Modifier = Wcl.NoModifier;
    public bool Inbuilt;
    public TextStream Name = Str.New();
    public TextFilePosition DeclarationPosition = TextFiles.Nowhere();
    public TextFilePosition BodyPosition = TextFiles.Nowhere();
    public int ClosureColumn;
    public List<TextStream> DeclarationLines = [];
    public List<TextStream> SurplusLines = [];
    public List<WclDeclaration> Declarations = [];
    public List<WclError> Errors = [];
    public WclDeclaration? Scope;
    public Pathname? AssociatedPath;
    public Filename? AssociatedFile;

    /// <summary>The object this declares: a web, a language, a notation, and so on.</summary>
    public object? ObjectDeclared;

    public bool ExternalResourcesLoaded;
}

/// <summary>An error found in a WCL declaration (upstream's <c>wcl_error</c>).</summary>
public sealed class WclError
{
    public TextFilePosition Tfp = TextFiles.Nowhere();
    public TextStream Message = Str.New();
}

/// <summary>Reading Web Control Language files (upstream's <c>WCL::</c>).</summary>
public sealed class Wcl(LiterateModule lit)
{
    public const int MiscellanyType = 0;
    public const int ColonyType = 1;
    public const int WebType = 2;
    public const int LanguageType = 3;
    public const int NotationType = 4;
    public const int NavigationType = 5;
    public const int PatternType = 6;
    public const int ConventionsType = 7;

    public const int NoModifier = 0;
    public const int PageModifier = 1;

    private sealed class Scanner
    {
        public required WclDeclaration D;
        public int Margin;
    }

    private FoundationModule F => lit.Foundation;

    public static void WriteType(FoundationModule f, TextStream? output, int t)
    {
        switch (t)
        {
            case MiscellanyType: f.WriteTo(output, "Miscellany"); break;
            case ColonyType: f.WriteTo(output, "Colony"); break;
            case WebType: f.WriteTo(output, "Web"); break;
            case LanguageType: f.WriteTo(output, "Language"); break;
            case NotationType: f.WriteTo(output, "Notation"); break;
            case NavigationType: f.WriteTo(output, "Navigation"); break;
            case PatternType: f.WriteTo(output, "Pattern"); break;
            case ConventionsType: f.WriteTo(output, "Conventions"); break;
            default: f.WriteTo(output, "<unknown-declaration-type>"); break;
        }
    }

    public static bool CanContain(int outerType, int type)
    {
        switch (outerType)
        {
            case MiscellanyType:
                if (type != MiscellanyType) return true;
                break;
            case ColonyType:
                if ((type != MiscellanyType) && (type != ColonyType)) return true;
                break;
            case WebType:
                if ((type == LanguageType) || (type == NotationType) || (type == ConventionsType)) return true;
                break;
            case LanguageType:
            case NotationType:
                if (type == ConventionsType) return true;
                break;
        }
        return false;
    }

    public static WclDeclaration New(int type) => new() { DeclarationType = type };

    public static void FlagAsInbuilt(WclDeclaration c)
    {
        c.Inbuilt = true;
        foreach (var x in c.Declarations) FlagAsInbuilt(x);
    }

    public static void PlaceWithin(WclDeclaration c, WclDeclaration p)
    {
        p.Declarations.Add(c);
        c.Scope = p;
    }

    public void MergeWithin(WclDeclaration? d, WclDeclaration m)
    {
        if (d is null) return;
        if (d.DeclarationType == MiscellanyType)
        {
            for (var i = 0; i < d.Declarations.Count; i++) MergeWithin(d.Declarations[i], m);
        }
        else
        {
            if (CanContain(m.DeclarationType, d.DeclarationType)) PlaceWithin(d, m);
            else F.WriteTo(F.StdOut, "Nope! %d, %d\n", m.DeclarationType, d.DeclarationType);
        }
    }

    public static WclError Error(WclDeclaration d, TextFilePosition tfp, TextStream? msg)
    {
        var e = new WclError { Tfp = tfp.Clone(), Message = Str.Duplicate(msg) };
        d.Errors.Add(e);
        return e;
    }

    public static WclError Error(WclDeclaration d, TextFilePosition tfp, string msg) => Error(d, tfp, Str.Literal(msg));

    public void ReportErrors(WclDeclaration d)
    {
        foreach (var e in d.Errors) F.Errors.InTextFileS(e.Message, e.Tfp);
        foreach (var x in d.Declarations) ReportErrors(x);
    }

    public static int CountErrors(WclDeclaration? d)
    {
        var noErrors = 0;
        if (d is not null)
        {
            noErrors += d.Errors.Count;
            foreach (var x in d.Declarations) noErrors += CountErrors(x);
        }
        return noErrors;
    }

    public static bool IsCorrect(WclDeclaration? d) => CountErrors(d) == 0;

    public static bool IsIncorrect(WclDeclaration? d) => CountErrors(d) > 0;

    public static bool CheckName(WclDeclaration d, TextStream? supposedName)
    {
        if (Str.Len(d.Name) == 0)
        {
            Str.Concatenate(d.Name, supposedName);
            return true;
        }
        return Str.EqInsensitive(d.Name, supposedName);
    }

    public WclDeclaration? ReadForTypeOnly(Filename f, int presumed)
    {
        WclDeclaration? d = ReadForTypeOnlyForgivingly(f, presumed);
        var n = CountErrors(d);
        if (n == 1) F.WriteTo(F.StdErr, "An error was found in the WCL file %f:\n", f);
        if (n > 1) F.WriteTo(F.StdErr, "Errors were found in the WCL file %f:\n", f);
        ReportErrors(d);
        if (n > 0) d = null;
        return d;
    }

    public WclDeclaration ReadForTypeOnlyForgivingly(Filename f, int presumed)
    {
        var d = New(MiscellanyType);
        d.ClosureColumn = -1;
        d.DeclarationPosition = TextFiles.At(f, 1);
        d.BodyPosition = TextFiles.At(f, 1);
        var scanner = new Scanner { D = d, Margin = -1 };
        TextFiles.Read(F, f, false, "can't open web control language file", true, ReadLine, null, scanner);

        // Complain about any declarations left open at the end of the file.
        for (var x = scanner.D; x is not null; x = x.Scope)
            if (x != d)
                Error(x.Scope!, x.DeclarationPosition, "declaration still open at end of file");

        // Presume the type of the whole file, if that is consistent with its contents.
        if (presumed != MiscellanyType)
        {
            var forbidAssumption = false;
            foreach (var x in d.Declarations)
                if (CanContain(presumed, x.DeclarationType) == false)
                    forbidAssumption = true;
            if (forbidAssumption == false)
            {
                d.DeclarationType = presumed;
                if ((presumed == WebType) && (ContentsPageFile(f) == false))
                    d.Modifier = PageModifier;
            }
        }

        // A file holding exactly one declaration is that declaration.
        if ((d.Declarations.Count == 1) && (d.Errors.Count == 0) &&
            (d.DeclarationLines.Count == 0) && (d.SurplusLines.Count == 0))
        {
            d = d.Declarations[0];
            d.Scope = null;
        }

        if (d.DeclarationType == MiscellanyType)
        {
            if ((d.DeclarationLines.Count > 0) || (d.SurplusLines.Count > 0))
            {
                var msg = Str.New();
                F.WriteTo(msg, "file contains %d line(s) outside of braced definitions",
                    d.DeclarationLines.Count + d.SurplusLines.Count);
                Error(d, d.DeclarationPosition, msg);
                d.DeclarationLines = [];
                d.SurplusLines = [];
            }
        }
        d.Scope = null;
        d.AssociatedFile = f;
        return d;
    }

    private void ReadLine(TextStream line, TextFilePosition tfp, Scanner scanner)
    {
        var skipLine = false;

        var tail = Str.New();
        var spaces = 0;
        var pastHead = false;
        for (var i = 0; i < Str.Len(line); i++)
        {
            var c = Str.GetAt(line, i);
            if (pastHead == false)
            {
                if (c == ' ') { spaces++; continue; }
                if (c == '\t') { spaces = 4 * (spaces / 4) + 4; continue; }
            }
            pastHead = true;
            Streams.PutC(c, tail);
        }

        var trimmed = Str.New();
        if (Str.BeginsWith(line, Str.Literal("//"))) skipLine = true;
        else if (Str.Len(tail) > 0)
        {
            var requiredMargin = scanner.D.ClosureColumn;
            if (scanner.Margin >= 0) requiredMargin = scanner.Margin;
            if (scanner.Margin == -1) scanner.Margin = spaces;
            if (spaces == scanner.D.ClosureColumn)
            {
                var mr0 = new MatchResults();
                if (Regexp.Match(mr0, tail, "} *"))
                {
                    scanner.D = scanner.D.Scope!;
                    skipLine = true;
                    scanner.Margin = spaces;
                    requiredMargin = spaces;
                }
            }
            if (spaces < requiredMargin)
            {
                var msg = Str.New();
                F.WriteTo(msg, "line is indented %d char(s), but should be at least %d ", spaces, requiredMargin);
                F.WriteTo(msg, "to remain inside declaration which began at line %d and is still open",
                    scanner.D.DeclarationPosition.LineCount);
                Error(scanner.D, tfp, msg);
            }
            while (spaces > scanner.Margin)
            {
                spaces--;
                Streams.PutC(' ', trimmed);
            }
            F.WriteTo(trimmed, "%S", tail);
        }

        if (spaces == scanner.Margin)
        {
            int newDeclarationType = -1, newDeclarationModifier = NoModifier;
            var name = Str.New();
            var mr = new MatchResults();
            if (Regexp.Match(mr, trimmed, "Colony { *")) newDeclarationType = ColonyType;
            if (Regexp.Match(mr, trimmed, "Colony \"(%c+)\" { *")) { newDeclarationType = ColonyType; Str.Copy(name, mr.Exp[0]); }
            if (Regexp.Match(mr, trimmed, "Web { *")) newDeclarationType = WebType;
            if (Regexp.Match(mr, trimmed, "Web \"(%c+)\" { *")) { newDeclarationType = WebType; Str.Copy(name, mr.Exp[0]); }
            if (Regexp.Match(mr, trimmed, "Language { *")) newDeclarationType = LanguageType;
            if (Regexp.Match(mr, trimmed, "Language \"(%c+)\" { *")) { newDeclarationType = LanguageType; Str.Copy(name, mr.Exp[0]); }
            if (Regexp.Match(mr, trimmed, "Notation { *")) newDeclarationType = NotationType;
            if (Regexp.Match(mr, trimmed, "Notation \"(%c+)\" { *")) { newDeclarationType = NotationType; Str.Copy(name, mr.Exp[0]); }
            if (Regexp.Match(mr, trimmed, "Navigation { *")) newDeclarationType = NavigationType;
            if (Regexp.Match(mr, trimmed, "Navigation \"(%c+)\" { *")) { newDeclarationType = NavigationType; Str.Copy(name, mr.Exp[0]); }
            if (Regexp.Match(mr, trimmed, "Pattern { *")) newDeclarationType = PatternType;
            if (Regexp.Match(mr, trimmed, "Pattern \"(%c+)\" { *")) { newDeclarationType = PatternType; Str.Copy(name, mr.Exp[0]); }
            if (Regexp.Match(mr, trimmed, "Conventions { *")) newDeclarationType = ConventionsType;
            if (Regexp.Match(mr, trimmed, "Conventions \"(%c+)\" { *")) { newDeclarationType = ConventionsType; Str.Copy(name, mr.Exp[0]); }
            if (Regexp.Match(mr, trimmed, "Page { *"))
            {
                newDeclarationType = WebType;
                newDeclarationModifier = PageModifier;
            }
            if (Regexp.Match(mr, trimmed, "Page \"(%c+)\" { *"))
            {
                newDeclarationType = WebType;
                Str.Copy(name, mr.Exp[0]);
                newDeclarationModifier = PageModifier;
            }
            if (newDeclarationType != -1)
            {
                var outerType = scanner.D.DeclarationType;
                if (CanContain(outerType, newDeclarationType) == false)
                {
                    var message = Str.New();
                    F.WriteTo(message, "a ");
                    WriteType(F, message, newDeclarationType);
                    F.WriteTo(message, " cannot be put inside a ");
                    WriteType(F, message, outerType);
                    Error(scanner.D, tfp, message);
                }
                var nd = New(newDeclarationType);
                nd.Modifier = newDeclarationModifier;
                if (Str.Len(name) > 0) nd.Name = Str.Duplicate(name);
                nd.ClosureColumn = scanner.Margin;
                nd.DeclarationPosition = tfp.Clone();
                nd.BodyPosition = tfp.Clone();
                nd.BodyPosition.LineCount++;
                if (nd.BodyPosition.LineCount < 1) nd.BodyPosition.LineCount = 1;
                PlaceWithin(nd, scanner.D);
                scanner.D = nd;
                scanner.Margin = -1;
                skipLine = true;
            }
        }

        if (skipLine == false)
        {
            var list = scanner.D.DeclarationLines;
            if (scanner.D.Declarations.Count > 0) list = scanner.D.SurplusLines;
            if ((Str.IsWhitespace(trimmed) == false) || (list.Count > 0))
                list.Add(Str.Duplicate(trimmed));
        }
    }

    public void ParseDeclarationsThrowingErrors(WclDeclaration d)
    {
        ParseDeclarations(d);
        if (IsIncorrect(d)) ReportErrors(d);
    }

    public void ParseDeclarations(WclDeclaration d)
    {
        ParseDeclarationsR(d, 1);
        ParseDeclarationsR(d, 2);
        ResolveR(d);
    }

    private void ParseDeclarationsR(WclDeclaration? d, int pass)
    {
        if ((d is not null) && IsCorrect(d))
        {
            for (var i = 0; i < d.Declarations.Count; i++) ParseDeclarationsR(d.Declarations[i], pass);
            switch (d.DeclarationType)
            {
                case ColonyType: if (pass == 1) lit.Colonies.ParseDeclaration(d); break;
                case LanguageType: if (pass == 1) lit.Languages.ParseDeclaration(d); break;
                case NavigationType: if (pass == 1) Colonies.ParseNavDeclaration(d); break;
                case NotationType: if (pass == 1) lit.WebNotation.ParseDeclaration(d); break;
                case PatternType: if (pass == 1) lit.Patterns.ParseDeclaration(d); break;
                case WebType: if (pass == 2) lit.WebStructure.ParseDeclaration(d); break;
                case ConventionsType: if (pass == 2) lit.Conventions.ParseDeclaration(d); break;
            }
        }
    }

    private void ResolveR(WclDeclaration? d)
    {
        if ((d is not null) && IsCorrect(d))
        {
            for (var i = 0; i < d.Declarations.Count; i++) ResolveR(d.Declarations[i]);
            switch (d.DeclarationType)
            {
                case ColonyType: lit.Colonies.ResolveDeclaration(d); break;
                case LanguageType: lit.Languages.ResolveDeclaration(d); break;
                case NavigationType: Colonies.ResolveNavDeclaration(d); break;
                case NotationType: lit.WebNotation.ResolveDeclaration(d); break;
                case PatternType: lit.Patterns.ResolveDeclaration(d); break;
                case WebType: lit.WebStructure.ResolveDeclaration(d); break;
                case ConventionsType: lit.Conventions.ResolveDeclaration(d); break;
            }
        }
    }

    private WclDeclaration? globalWclResources;
    private Pathname? lastKnownResources;

    public WclDeclaration GlobalResourcesDeclaration() => globalWclResources ??= New(MiscellanyType);

    public WclDeclaration GlobalResources()
    {
        var resources = F.PathToLPResources();
        if ((resources is not null) && (resources != lastKnownResources))
        {
            lastKnownResources = resources;
            MergeResourcesFromPath(resources, GlobalResourcesDeclaration(), true);
        }
        return GlobalResourcesDeclaration();
    }

    public WclDeclaration? SearchScope(WclDeclaration d)
    {
        if ((d.Scope is null) && (d.DeclarationType == WebType))
        {
            var cm = lit.Colonies.FindLsColonyMember(d.ObjectDeclared as LsWeb);
            if (cm is not null) d.Scope = cm.Owner.Declaration;
        }
        return d.Scope;
    }

    public WclDeclaration? ResolveResource(WclDeclaration? d, int type, TextStream? name)
    {
        WclDeclaration? result = null;
        ResolveResourceInner(d, type, name, ref result, null);
        return result;
    }

    public List<WclDeclaration> ListResources(WclDeclaration? d, int type, TextStream? name)
    {
        var results = new List<WclDeclaration>();
        WclDeclaration? unused = null;
        ResolveResourceInner(d, type, name, ref unused, results);
        return results;
    }

    private void ResolveResourceInner(WclDeclaration? d, int type, TextStream? name,
        ref WclDeclaration? result, List<WclDeclaration>? results)
    {
        var wantResult = results is null;
        for (var s = d; s is not null; s = SearchScope(s))
        {
            if (SearchIn(s, type, name, wantResult, ref result, results)) return;
            if ((s.DeclarationType == WebType) && (s.AssociatedPath is not null) &&
                (s.ExternalResourcesLoaded == false))
            {
                MergeResourcesFromPath(s.AssociatedPath, s, false);
                s.ExternalResourcesLoaded = true;
                if (SearchIn(s, type, name, wantResult, ref result, results)) return;
            }
        }
        SearchIn(GlobalResources(), type, name, wantResult, ref result, results);
    }

    private static bool SearchIn(WclDeclaration s, int type, TextStream? name, bool wantResult,
        ref WclDeclaration? result, List<WclDeclaration>? results)
    {
        foreach (var x in s.Declarations)
        {
            if ((Str.Len(name) == 0) || Str.EqInsensitive(name, x.Name))
                if ((type == -1) || (x.DeclarationType == type))
                {
                    if (wantResult) { result = x; return true; }
                    results?.Add(x);
                }
        }
        return false;
    }

    public void MergeResourcesFromPath(Pathname rp, WclDeclaration m, bool flag)
    {
        var presumption = MiscellanyType;
        var f = Filenames.In(rp, Str.Literal("resources.inweb"));
        if (TextFiles.Exists(F, f)) MergeFile(f, presumption, m, flag);
        var p = Pathnames.Down(rp, Str.Literal("Inweb"));
        MergeDirectory(p, presumption, m, flag);
        presumption = LanguageType;
        p = Pathnames.Down(rp, Str.Literal("Dialects"));
        MergeDirectory(p, presumption, m, flag);
        p = Pathnames.Down(rp, Str.Literal("Languages"));
        MergeDirectory(p, presumption, m, flag);
        presumption = NotationType;
        p = Pathnames.Down(rp, Str.Literal("Syntaxes"));
        MergeDirectory(p, presumption, m, flag);
        p = Pathnames.Down(rp, Str.Literal("Patterns"));
        var pm = lit.Patterns.ParseDirectory(p);
        if (pm is not null)
        {
            if (flag) FlagAsInbuilt(pm);
            MergeWithin(pm, m);
        }
    }

    private void MergeDirectory(Pathname p, int presumption, WclDeclaration m, bool flag)
    {
        foreach (var leafname in Directories.Listing(F, p))
            if (Platform.IsFolderSeparator(Str.GetLastChar(leafname)) == false)
                MergeFile(Filenames.In(p, leafname), presumption, m, flag);
    }

    private void MergeFile(Filename f, int presumption, WclDeclaration m, bool flag)
    {
        var d = ReadPresumption(f, presumption);
        if (d is not null)
        {
            if (flag) FlagAsInbuilt(d);
            MergeWithin(d, m);
        }
    }

    public WclDeclaration? ReadInner(Pathname? p, Filename f, int presumed, bool checking)
    {
        var d = ReadForTypeOnly(f, presumed);
        if (d is null) return null;
        d.AssociatedPath = p;
        if (IsIncorrect(d)) return null;
        if (checking && (d.DeclarationType != presumed))
        {
            var tfp = TextFiles.At(f, 1);
            var message = Str.New();
            F.WriteTo(message, "file does not consist of a single ");
            WriteType(F, message, presumed);
            F.WriteTo(message, " declaration");
            Error(d, tfp, message);
        }
        ParseDeclarationsThrowingErrors(d);
        if (IsIncorrect(d)) return null;
        return d;
    }

    public WclDeclaration? ReadJustOne(Filename f, int presumed) => ReadInner(null, f, presumed, true);

    public WclDeclaration? ReadAnything(Filename f) => ReadPresumption(f, MiscellanyType);

    public WclDeclaration? ReadPresumption(Filename f, int presumed) => ReadInner(null, f, presumed, false);

    public WclDeclaration ReadWebOrHalt(Pathname? p, Filename? f, WclDeclaration? d)
    {
        if (d is not null)
        {
            ParseDeclarationsThrowingErrors(d);
            if (IsIncorrect(d)) d = null;
        }
        else
        {
            d = ReadWeb(p, f);
        }
        if (d is null)
        {
            if (p is not null) F.Errors.FatalWithPath("unable to read this web", p);
            else if (f is not null) F.Errors.FatalWithFile("unable to read this web", f);
            else F.Errors.Fatal("unable to read web");
        }
        return d!;
    }

    public bool ContentsPageFile(Filename f)
    {
        var conts = false;
        var extension = Str.New();
        Filenames.WriteExtension(extension, f);
        if (Str.EqInsensitive(extension, Str.Literal(".inwebc")) ||
            Str.EqInsensitive(Filenames.GetLeafname(f), Str.Literal("Contents.inweb")) ||
            Str.EqInsensitive(Filenames.GetLeafname(f), Str.Literal("Contents.w")))
            conts = true;
        return conts;
    }

    public WclDeclaration? ReadWeb(Pathname? p, Filename? f)
    {
        Filename? wclFile = null;
        Pathname? webDirectory = null;
        if ((f is not null) && TextFiles.Exists(F, f))
        {
            if (ContentsPageFile(f))
            {
                webDirectory = Filenames.Up(f);
                wclFile = f;
            }
        }
        else if (p is not null)
        {
            webDirectory = p;
            wclFile = Filenames.In(p, Str.Literal("Contents.w"));
            if (TextFiles.Exists(F, wclFile) == false)
                wclFile = Filenames.In(p, Str.Literal("Contents.inweb"));
            if (TextFiles.Exists(F, wclFile) == false)
                wclFile = Filenames.In(p, Str.Literal("Contents.inwebc"));
        }
        else
        {
            throw new InternalErrorException("no location for web");
        }

        WclDeclaration? d;
        if (webDirectory is not null)
        {
            d = ReadInner(webDirectory, wclFile!, WebType, true);
            if (d is not null) d.BodyPosition = TextFiles.At(wclFile, 1);
        }
        else
        {
            d = New(WebType);
            d.Modifier = PageModifier;
            d.AssociatedFile = f;
            d.BodyPosition = TextFiles.At(wclFile, 1);
            var scanner = new Scanner { D = d, Margin = -1 };
            TextFiles.Read(F, f!, false, "can't open web file", true, SimpleReadLine, null, scanner);
            ParseDeclarationsThrowingErrors(d);
            if (IsIncorrect(d)) d = null;
        }
        return d;
    }

    private static void SimpleReadLine(TextStream line, TextFilePosition tfp, Scanner scanner)
    {
        var list = scanner.D.DeclarationLines;
        if ((Str.IsWhitespace(line) == false) || (list.Count > 0))
            list.Add(Str.Duplicate(line));
    }
}
