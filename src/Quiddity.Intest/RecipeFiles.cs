// Ported from intest: Chapter 2/Recipe Files.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Intest;

/// <summary>How test cases are stored at a place on the search path (upstream's <c>*_SPT</c> values).</summary>
public enum CaseType
{
    None = 0,
    Extension,
    Case,
    AnnotatedCase,
    Problem,
    AnnotatedProblem,
    Example,
}

/// <summary>The format of the file a test case lives in (upstream's <c>*_FORMAT</c> values).</summary>
public enum CaseFormat
{
    /// <summary>The file as a whole is one case.</summary>
    Plain = 1,

    /// <summary>An Inform documentation example, discussing code which forms one case.</summary>
    Example,

    /// <summary>An Inform extension file, with examples A, B, C, ... in its documentation.</summary>
    Extension,

    /// <summary>A test case with metadata key-value pairs first.</summary>
    Annotated,

    /// <summary>The same, but for a problem case.</summary>
    AnnotatedProblem,
}

/// <summary>A test case: a file, or part of one (upstream's <c>test_case</c>).</summary>
public sealed class TestCase
{
    public const int MaxMetadataPairs = 10;

    internal TestCase(Filename location, TextStream name, TextStream recipeName)
    {
        TestLocation = location;
        TestCaseName = name;
        TestRecipeName = recipeName;
    }

    public Filename TestLocation { get; }

    public CaseFormat FormatReference { get; internal set; }

    /// <summary>1 for A, 2 for B, ..., or 0 for none.</summary>
    public int LetterReference { get; internal set; }

    public TextStream TestCaseName { get; }

    public TextStream? TestCaseTitle { get; internal set; }

    /// <summary>Such as <c>[Recipe]</c>.</summary>
    public TextStream TestRecipeName { get; }

    public CaseType TestType { get; internal set; }

    /// <summary>The MD5 hash of known-correct code, or null.</summary>
    internal TextStream? KnownHash { get; set; }

    internal List<(TextStream Key, TextStream Value)> Pairs { get; } = [];

    /// <summary>The metadata key-value pairs, such as <c>For: Z-Machine</c>.</summary>
    public IReadOnlyList<(TextStream Key, TextStream Value)> KeyValuePairs => Pairs;

    public Pathname? WorkArea { get; internal set; }

    /// <summary>Where a file of commands to play the case with would be: <c>NAME--S.txt</c>.</summary>
    public Filename CommandsLocation { get; internal set; } = null!;

    internal volatile bool TestMeDetected;
    internal volatile bool CommandLineEchoingDetected;

    internal uint LeftBracket = '{', RightBracket = '}';

    /// <summary>This case's rows of the results page, if one is being written.</summary>
    internal TextStream? HtmlReport { get; set; }
}

/// <summary>
/// A place in the file system where test cases may be found, either a file or a
/// directory, with the type of the cases there (upstream's <c>test_source</c>).
/// </summary>
public sealed class TestSource
{
    public CaseType SearchPathType { get; init; }

    public bool Multiple { get; init; }

    public Filename? ExactlyThis { get; init; }

    public Pathname? WithinThis { get; init; }

    public List<TestCase> Contents { get; init; } = [];
}

/// <summary>
/// Reading recipe files, which mix "use commands", filling the universe of test cases,
/// with recipes for conducting them (upstream's <c>RecipeFiles::</c>). The same use
/// commands can be given at the command line.
/// </summary>
public sealed class RecipeFiles(IntestModule m)
{
    private const int MaxLineTokens = 128;

    private FoundationModule F => m.F;

    /// <summary>Reads a recipe file; if <paramref name="err"/> is given, a file which can't be opened is a fatal error.</summary>
    public void Read(Filename file, IntestInstructions args, string? err)
    {
        if (err is not null) TextFiles.Read(F, file, false, err, true, Scan, null, args);
        else TextFiles.Read(F, file, false, null, false, Scan, null, args);
        FinishInlineRecipe(args, null);
    }

    private void Scan(TextStream lineText, TextFilePosition tfp, IntestInstructions args)
    {
        // Continue compiling any inline recipe
        if (args.CompilingRecipe is not null)
        {
            m.Delia.CompileLine(lineText, tfp, args.CompilingRecipe);
            FinishInlineRecipe(args, tfp);
            return;
        }

        // Tokenise this line
        var lineTokens = new List<TextStream>();
        var pos = 0;
        while (true)
        {
            while (Regexp.WhiteSpace(Str.GetAt(lineText, pos))) pos++;
            var c = Str.GetAt(lineText, pos);
            if (c == 0 || c == '!') break;
            if (lineTokens.Count == MaxLineTokens)
            {
                F.Errors.InTextFile("line has too many tokens", tfp);
                return;
            }
            var tok = Str.New();
            if (Str.GetAt(lineText, pos) == '\'')
            {
                pos++;
                var escaped = false;
                while (Str.GetAt(lineText, pos) != 0 && !escaped && Str.GetAt(lineText, pos) != '\'')
                {
                    escaped = false;
                    if (Str.GetAt(lineText, pos) == '\\') escaped = true;
                    Streams.PutC(Str.GetAt(lineText, pos), tok);
                    pos++;
                }
                if (Str.GetAt(lineText, pos) == '\'') pos++;
            }
            else
            {
                while (Str.GetAt(lineText, pos) != 0 && !Regexp.WhiteSpace(Str.GetAt(lineText, pos)))
                {
                    Streams.PutC(Str.GetAt(lineText, pos), tok);
                    pos++;
                }
            }
            lineTokens.Add(tok);
        }

        // If the line defines a new recipe, inline or external, compile that
        if (lineTokens.Count > 0 && Str.EqWideString(lineTokens[0], "-recipe"))
        {
            var name = Str.NewFromWideString("[Recipe]");
            int p = 1;
            var ext = false;
            if (lineTokens.Count > p && Str.GetFirstChar(lineTokens[p]) == '[' && Str.GetLastChar(lineTokens[p]) == ']')
                name = lineTokens[p++];
            if (lineTokens.Count > p)
            {
                var delia = Str.New();
                Expand(delia, lineTokens[p++]);
                var r = m.Delia.Compile(Filenames.FromText(delia), name);
                ext = true;
                if (r is null)
                {
                    F.Errors.InTextFile("recipe failed to compile", tfp);
                    return;
                }
            }
            if (lineTokens.Count != p)
            {
                F.Errors.InTextFile("malformed -recipe", tfp);
                return;
            }
            if (!ext) args.CompilingRecipe = m.Delia.BeginCompilation(name);
            return;
        }

        // Otherwise execute the line as a sequence of use commands
        ReadUsingInstructions(args, 0, lineTokens.Count, lineTokens, args.Home);
    }

    private void FinishInlineRecipe(IntestInstructions args, TextFilePosition? tfp)
    {
        if (args.CompilingRecipe is { EndFound: true })
        {
            var r = m.Delia.EndCompilation(args.CompilingRecipe);
            args.CompilingRecipe = null;
            if (r is null) F.Errors.InTextFile("recipe failed to compile", tfp);
        }
    }

    /// <summary>
    /// Parses and acts on a series of use-command tokens, from <paramref name="argv"/>
    /// indexes <paramref name="fromArgN"/> up to but not including <paramref name="toArgN"/>:
    /// a line of a recipe file, or a block of the command line.
    /// </summary>
    public void ReadUsingInstructions(IntestInstructions args, int fromArgN, int toArgN,
        IReadOnlyList<TextStream> argv, Pathname? project)
    {
        var t = CaseType.None;
        bool multiple = false, allowedToExecute = true, allowedNotToExist = false;
        var recipeName = Str.NewFromWideString("[Recipe]");
        for (var i = fromArgN; i < toArgN; i++)
        {
            var opt = argv[i];

            // Act on if or endif
            if (Str.EqWideString(opt, "-if") && i + 1 < toArgN)
            {
                allowedToExecute = Str.EqInsensitive(argv[i + 1], m.Globals.GetPlatform());
                i++;
                continue;
            }
            if (Str.EqWideString(opt, "-endif"))
            {
                allowedToExecute = true;
                continue;
            }
            if (!allowedToExecute) continue;

            // Act on set
            if (Str.EqWideString(opt, "-set") && i + 2 < toArgN)
            {
                m.Globals.Create(argv[i + 1]);
                m.Globals.Set(argv[i + 1], argv[i + 2]);
                i += 2;
                continue;
            }

            // Act on groups
            if (Str.EqWideString(opt, "-groups") && i + 1 < toArgN)
            {
                args.GroupsFolder = Pathnames.FromText(argv[i + 1]);
                i++;
                continue;
            }

            // Act on singular
            if (Str.EqWideString(opt, "-singular") && i + 1 < toArgN)
            {
                args.SingularCaseNames.Add(argv[i + 1].ToString());
                i++;
                continue;
            }

            // Act on a case type choice
            if (CaseTypeChoice(opt) is { } choice)
            {
                t = choice.Type;
                if (choice.Multiple) multiple = true;
                if (choice.Possible) allowedNotToExist = true;
                continue;
            }
            if (Str.GetFirstChar(opt) == '-') F.Errors.FatalWithText("unrecognised -using case type: '%S'", opt);

            // Act on a recipe choice
            if (Str.GetFirstChar(opt) == '[' && Str.GetLastChar(opt) == ']')
            {
                Str.Copy(recipeName, opt);
                continue;
            }

            Filename? file = null;
            Pathname? path = null;
            var expanded = Str.New();
            Expand(expanded, opt);
            if (multiple) path = Pathnames.FromText(expanded);
            else file = Filenames.FromText(expanded);
            if (allowedNotToExist)
            {
                if (path is not null && !Directories.Exists(F, path)) continue;
                if (file is not null && !TextFiles.Exists(F, file)) continue;
            }
            if (t == CaseType.None)
            {
                // Load in a file of further using instructions
                Read(file!, args, "can't open using instructions file");
            }
            else
            {
                // Execute this as a using instruction
                var casesWithin = new List<TestCase>();
                if (multiple) ScanDirectoryForCases(casesWithin, t, path!, project, recipeName);
                else ScanFileForCases(casesWithin, t, file!, recipeName);
                if (casesWithin.Count > 0)
                    args.SearchPath.Add(new TestSource
                    {
                        SearchPathType = t,
                        Multiple = multiple,
                        WithinThis = path,
                        ExactlyThis = file,
                        Contents = casesWithin,
                    });
            }
        }
    }

    private static (CaseType Type, bool Multiple, bool Possible)? CaseTypeChoice(TextStream opt)
    {
        var text = opt.ToString();
        var possible = text.StartsWith("-possible-", StringComparison.Ordinal);
        var rest = possible ? text["-possible-".Length..] : text.StartsWith('-') ? text[1..] : null;
        if (rest is null) return null;
        (CaseType, bool)? choice = rest switch
        {
            "extension" or "annotated-extension" => (CaseType.Extension, false),
            "case" => (CaseType.Case, false),
            "annotated-case" => (CaseType.AnnotatedCase, false),
            "problem" => (CaseType.Problem, false),
            "annotated-problem" => (CaseType.AnnotatedProblem, false),
            "example" or "annotated-example" => (CaseType.Example, false),
            "extensions" or "annotated-extensions" => (CaseType.Extension, true),
            "cases" => (CaseType.Case, true),
            "annotated-cases" => (CaseType.AnnotatedCase, true),
            "problems" => (CaseType.Problem, true),
            "annotated-problems" => (CaseType.AnnotatedProblem, true),
            "examples" or "annotated-examples" => (CaseType.Example, true),
            _ => null,
        };
        if (choice is not { } c) return null;
        return (c.Item1, c.Item2, possible);
    }

    // ------------------------------------------------------------------------
    // Search path items

    /// <summary>The first case of the search path with this name, or null.</summary>
    public TestCase? FindCase(IntestInstructions args, TextStream? name)
    {
        foreach (var spi in args.SearchPath)
            foreach (var tc in spi.Contents)
                if (Str.Eq(tc.TestCaseName, name))
                    return tc;
        return null;
    }

    public static string CaseTypeAsText(CaseType spt) => spt switch
    {
        CaseType.Extension => "extension",
        CaseType.Case => "case",
        CaseType.AnnotatedCase => "case",
        CaseType.AnnotatedProblem => "problem",
        CaseType.Problem => "problem",
        CaseType.Example => "example",
        _ => "unknown",
    };

    // ------------------------------------------------------------------------
    // Expanding filenames and pathnames

    /// <summary>Expands a leading <c>$$name</c> into the value of that global variable.</summary>
    public void Expand(TextStream output, TextStream from)
    {
        var mr = new MatchResults();
        if (Regexp.Match(mr, from, "%$%$([A-Za-z]+)(%c*)"))
            F.WriteTo(output, "%S%S", m.Globals.Get(mr.Exp[0]), mr.Exp[1]);
        else
            F.WriteTo(output, "%S", from);
    }

    // ------------------------------------------------------------------------
    // Scanning and extracting

    /// <summary>
    /// Finds the test cases in the files of directory <paramref name="p"/>. Quiddity: the
    /// files are taken in alphabetical order (as <see cref="Directories.Listing"/> sorts
    /// them), not in the order the host's file system happens to list them.
    /// </summary>
    public void ScanDirectoryForCases(List<TestCase> list, CaseType t, Pathname p, Pathname? project, TextStream rn)
    {
        if (!Directories.Exists(F, p)) F.Errors.FatalWithPath("unable to open test cases folder", p);
        foreach (var leafname in Directories.Listing(F, p))
        {
            uint first = Str.GetFirstChar(leafname), last = Str.GetLastChar(leafname);
            if (Platform.IsFolderSeparator(last)) continue;
            if (first == '.') continue;
            if (first == '(') continue;
            if (first == '-' || first == '[' || Actions.IdentifyWildcard(leafname) != Actions.Tamecard)
                F.Errors.FatalWithText("no test can legally be called '%S'", leafname);
            if (Str.Includes(leafname, Str.NewFromWideString("--"))) continue;
            ScanFileForCases(list, t, Filenames.In(p, leafname), rn);
        }
    }

    /// <summary>Finds the test case, or cases, in a single file.</summary>
    public void ScanFileForCases(List<TestCase> list, CaseType t, Filename file, TextStream rn)
    {
        switch (t)
        {
            case CaseType.Extension:
                m.Extractor.Run(list, null, null, file, CaseFormat.Extension, 0, IntestAction.Census, rn);
                break;
            case CaseType.AnnotatedCase:
                m.Extractor.Run(list, null, null, file, CaseFormat.Annotated, 0, IntestAction.Census, rn);
                break;
            case CaseType.AnnotatedProblem:
                m.Extractor.Run(list, null, null, file, CaseFormat.AnnotatedProblem, 0, IntestAction.Census, rn);
                break;
            case CaseType.Case:
            case CaseType.Problem:
                list.Add(NewCase(t, file, CaseFormat.Plain, 0, null, rn));
                break;
            case CaseType.Example:
                m.Extractor.Run(list, null, null, file, CaseFormat.Example, 0, IntestAction.Census, rn);
                break;
            default:
                F.Errors.InternalError("bad search path type");
                break;
        }
    }

    // ------------------------------------------------------------------------
    // Test cases

    /// <summary>A new test case, named after the leafname of its file (and its letter, if it is an extension's example).</summary>
    public TestCase NewCase(CaseType t, Filename file, CaseFormat fref, int reference,
        TextStream? forceVm, TextStream? recipeName)
    {
        var name = Str.New();
        Filenames.WriteUnextendedLeafname(name, file);
        if (reference > 0) F.WriteTo(name, " Example %c", (int)('A' + reference - 1));
        var tc = new TestCase(file, name, Str.Duplicate(recipeName))
        {
            TestType = t,
            WorkArea = Filenames.Up(file),
            FormatReference = fref,
            LetterReference = reference,
        };
        var g = file;
        if (t == CaseType.Extension && m.Globals.ToPathname("extensions_testing_area") is { } p)
        {
            var leaf = Str.New();
            F.WriteTo(leaf, "%S.txt", tc.TestCaseName);
            g = Filenames.In(p, leaf);
            tc.WorkArea = p;
        }
        var dg = Filenames.SetExtension(g, Str.NewFromWideString("txt"));
        var cs = Str.New();
        Filenames.WriteUnextendedLeafname(cs, dg);
        F.WriteTo(cs, "--S.txt");
        tc.CommandsLocation = Filenames.In(Filenames.Up(dg), cs);
        return tc;
    }

    public static void NameTestCase(TestCase tc, TextStream? title) => tc.TestCaseTitle = Str.Duplicate(title);

    /// <summary>Adds a metadata pair, keeping at most nine; quotation marks in the value become the shell's.</summary>
    public static void AddKvPair(TestCase? tc, TextStream? key, TextStream? value)
    {
        if (tc is null || tc.Pairs.Count >= TestCase.MaxMetadataPairs - 1) return;
        var addValue = Str.Duplicate(value);
        for (var i = 0; i < Str.Len(addValue); i++)
            if (Str.GetAt(addValue, i) == Delia.QuoteCharacter)
                Str.PutAt(addValue, i, Delia.ShellQuoteCharacter);
        lock (tc.Pairs) tc.Pairs.Add((Str.Duplicate(key), addValue));
    }

    /// <summary>The back end of <c>-catalogue</c> and <c>-find</c>: lists the cases whose names or titles match.</summary>
    public void PerformCatalogue(TextStream? output, List<TestSource> sources, TextStream? match)
    {
        if (Str.Len(match) > 0) F.WriteTo(output, "Test cases matching '%S':\n", match);
        var matches = new List<TestCase>();
        FindCasesMatching(matches, sources, null, match, false);
        var n = 0;
        foreach (var tc in matches)
        {
            F.WriteTo(output, "%S%s", tc.TestCaseName, tc.TestType == CaseType.Problem ? " (problem)" : "");
            if (Str.Len(tc.TestCaseTitle) > 0) F.WriteTo(output, " = %S", tc.TestCaseTitle);
            F.WriteTo(output, "\n");
            n++;
        }
        if (n == 0) F.WriteTo(output, "(none)\n");
    }

    public void FindCasesMatching(List<TestCase> matches, List<TestSource> sources,
        TextStream? key, TextStream? match, bool exactly)
    {
        var re = Str.New();
        if (exactly) F.WriteTo(re, "%S", match);
        else F.WriteTo(re, "%%c*%S%%c*", match);
        var wregexp = Str.ToWideString(re);
        var mr2 = new MatchResults();
        foreach (var spi in sources)
            foreach (var tc in spi.Contents)
            {
                if (tc.FormatReference != CaseFormat.Annotated && tc.FormatReference != CaseFormat.Example &&
                    tc.FormatReference != CaseFormat.Extension)
                    m.Extractor.Run(null, null, tc, tc.TestLocation, tc.FormatReference, 0, IntestAction.Census, null);
                var pass = match is null;
                if (key is null)
                {
                    if (Regexp.Match(mr2, tc.TestCaseName, wregexp) || Regexp.Match(mr2, tc.TestCaseTitle, wregexp))
                        pass = true;
                }
                else if (Str.EqInsensitive(key, Str.NewFromWideString("NAME")))
                {
                    if (Regexp.Match(mr2, tc.TestCaseName, wregexp)) pass = true;
                }
                else if (Str.EqInsensitive(key, Str.NewFromWideString("TITLE")))
                {
                    if (Regexp.Match(mr2, tc.TestCaseTitle, wregexp)) pass = true;
                }
                else
                {
                    foreach (var (k, v) in tc.Pairs)
                        if (Str.EqInsensitive(key, k) && Regexp.Match(mr2, v, wregexp))
                            pass = true;
                }
                if (pass) matches.Add(tc);
            }
    }
}
