// Ported from intest: Chapter 2/Actions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Intest;

/// <summary>What intest can be asked to do with its test cases (upstream's <c>*_ACTION</c> values).</summary>
public enum IntestAction
{
    BbDiff = 1,
    Bless,
    Catalogue,
    Census,
    CombineReports,
    Concordance,
    Curse,
    Debugger,
    Diff,
    Source,
    Find,
    Open,
    Rebless,
    Report,
    Script,
    Show,
    Skein,
    Test,
    List,
}

/// <summary>Which case(s) an action applies to: a specific case, or a wildcard (upstream's <c>case_specifier</c>).</summary>
public sealed class CaseSpecifier
{
    public TestCase? SpecificCase { get; init; }

    public int WildCard { get; init; }

    public TextStream? RegexpWildCard { get; init; }
}

/// <summary>An action to perform on some case(s) (upstream's <c>action_item</c>).</summary>
public sealed class ActionItem
{
    public IntestAction ActionType { get; internal set; }

    internal bool Scheduled;

    public IntestAction TestForm { get; internal set; }

    public CaseSpecifier Operand { get; internal set; } = null!;

    public Filename? RedirectionFilename { get; init; }

    public int AssocNumber { get; init; }

    public int AssocNumber2 { get; init; }

    public Filename? AssocFile1 { get; init; }

    public Filename? AssocFile2 { get; init; }

    public TextStream? AssocText { get; init; }
}

/// <summary>Reading and carrying out requests to do something (upstream's <c>Actions::</c>).</summary>
public sealed class Actions(IntestModule m)
{
    public const int CountWildcardBase = 1001; // 1001 is ^1, 1002 is ^2, ...
    public const int ExtensionWildcardBase = 101; // 101 is A, 102 is B, ...
    public const int GroupWildcard = 2;
    public const int RegexpWildcard = 1;
    public const int Tamecard = 0;
    public const int AllWildcard = -1;
    public const int ExamplesWildcard = -2;
    public const int CasesWildcard = -3;
    public const int ProblemsWildcard = -4;
    public const int ExtensionsWildcard = -5;

    private FoundationModule F => m.F;

    /// <summary>Reads a block of actions, such as <c>-bless plain twinprimes</c>, adding them to the to-do list.</summary>
    public void ReadDoInstructions(IntestInstructions args, int fromArgN, int toArgN, IReadOnlyList<TextStream> argv)
    {
        for (var index = fromArgN; index < toArgN; index++)
        {
            var opt = argv[index];
            var action = IntestAction.Test;
            var actionDetails = Str.New();
            Filename? redirectOutput = null;

            // Scan the command and advance index to the end of it
            int pos = index + 1, arity = -1;
            var name = opt.ToString();
            switch (name)
            {
                case "-catalogue": action = IntestAction.Catalogue; arity = 0; break;
                case "-find": action = IntestAction.Find; arity = 1; break;
                case "-test-skein": action = IntestAction.Skein; arity = 1; break;
                case "-script": action = IntestAction.Script; break;
                case "-source": action = IntestAction.Source; break;
                case "-concordance": action = IntestAction.Concordance; break;
                case "-report": action = IntestAction.Report; arity = 5; break;
                case "-combine": action = IntestAction.CombineReports; arity = 2; break;
                case "-open": action = IntestAction.Open; break;
                case "-show": action = IntestAction.Show; Str.Clear(actionDetails); break;
                case "-bbdiff": action = IntestAction.BbDiff; break;
                case "-diff": action = IntestAction.Diff; break;
                case "-test": action = IntestAction.Test; break;
                case "-list": action = IntestAction.List; break;
                case "-debug": action = IntestAction.Debugger; break;
                case "-bless": action = IntestAction.Bless; break;
                case "-curse": action = IntestAction.Curse; break;
                case "-rebless": action = IntestAction.Rebless; break;
                default:
                    if (name.StartsWith("-show-", StringComparison.Ordinal))
                    {
                        action = IntestAction.Show;
                        Str.Substr(actionDetails, Str.At(opt, 6), Str.End(opt));
                    }
                    else if (Str.GetAt(opt, 0) == '-')
                    {
                        F.Errors.FatalWithText("no such action as: %S", opt);
                    }
                    else
                    {
                        opt = Str.NewFromWideString("-test");
                        action = IntestAction.Test;
                        pos = index;
                    }
                    break;
            }

            // Scan for the operands
            var opsFrom = pos;
            while (pos < toArgN)
            {
                if (Str.GetAt(argv[pos], 0) == '-' && !Characters.IsDigit(Str.GetAt(argv[pos], 1))) break;
                pos++;
            }
            var opsTo = pos - 1;
            var count = opsTo - opsFrom + 1;
            if (arity >= 0)
            {
                if (count != arity)
                {
                    if (arity == 0) F.Errors.FatalWithText("this action takes no case name(s): %S", opt);
                    else
                    {
                        var message = Str.New();
                        F.WriteTo(message, "the action '%S' takes %d parameters", opt, arity);
                        F.Errors.FatalWithText("%S", message);
                    }
                }
            }
            else if (count == 0)
            {
                F.Errors.FatalWithText("this action must be followed by case name(s): %S", opt);
            }

            // Parse an optional redirection filename
            if (pos + 1 < toArgN && Str.EqWideString(argv[pos], "-to"))
            {
                redirectOutput = Filenames.FromText(argv[pos + 1]);
                pos += 2;
            }
            index = pos - 1;

            // Translate the command into action item structures
            switch (action)
            {
                case IntestAction.Report:
                case IntestAction.CombineReports:
                    F.Errors.FatalWithText("this action is not supported by Quiddity: %S", opt);
                    break;
                case IntestAction.Find:
                    Create(action, redirectOutput, null, args, assocText: argv[opsFrom]);
                    break;
                case IntestAction.Skein:
                    Create(action, redirectOutput, null, args, Filenames.FromText(argv[opsFrom]), argv[opsFrom + 1]);
                    break;
                case IntestAction.Show:
                    for (var j = opsFrom; j <= opsTo; j++)
                        Create(action, redirectOutput, argv[j], args, Filenames.FromText(argv[opsFrom]),
                            Str.Duplicate(actionDetails));
                    break;
                default:
                    if (opsTo >= opsFrom)
                        for (var j = opsFrom; j <= opsTo; j++)
                            Create(action, redirectOutput, argv[j], args);
                    else
                        Create(action, redirectOutput, null, args);
                    break;
            }
        }
    }

    private void Create(IntestAction action, Filename? redirectOutput, TextStream? op, IntestInstructions args,
        Filename? assocFile1 = null, TextStream? assocText = null)
    {
        var ai = new ActionItem
        {
            ActionType = action,
            RedirectionFilename = redirectOutput,
            AssocFile1 = assocFile1,
            AssocText = Str.Duplicate(assocText),
        };
        ai.Operand = ParseSpecifier(op, args);
        args.ToDoList.Add(ai);
    }

    private CaseSpecifier ParseSpecifier(TextStream? token, IntestInstructions args)
    {
        var wildCard = IdentifyWildcard(token);
        TestCase? specific = null;
        if (token is not null && wildCard == Tamecard)
        {
            specific = m.RecipeFiles.FindCase(args, token);
            if (specific is null) F.Errors.FatalWithText("no such test case as %S", token);
        }
        return new CaseSpecifier
        {
            WildCard = wildCard,
            SpecificCase = specific,
            RegexpWildCard = token is not null && wildCard is RegexpWildcard or GroupWildcard ? Str.Duplicate(token) : null,
        };
    }

    public static int IdentifyWildcard(TextStream? token)
    {
        if (token is null) return Tamecard;
        for (var i = 0; i < Str.Len(token); i++)
            if (Str.GetAt(token, i) == '%')
                return RegexpWildcard;
        var c = Str.GetFirstChar(token);
        if (c == ':') return GroupWildcard;
        if (Str.Len(token) == 1)
        {
            if (c is >= 'A' and <= 'Z') return (int)(c - 'A') + ExtensionWildcardBase;
            if (c is >= 'a' and <= 'z') return (int)(c - 'a') + ExtensionWildcardBase;
        }
        switch (token.ToString())
        {
            case "all": return AllWildcard;
            case "examples": return ExamplesWildcard;
            case "cases": return CasesWildcard;
            case "problems": return ProblemsWildcard;
            case "extensions": return ExtensionsWildcard;
        }
        if (Str.GetFirstChar(token) == '^')
        {
            var n = Str.Atoi(token, 1);
            if (n > 0) return n - 1 + CountWildcardBase;
        }
        return Tamecard;
    }

    public static bool MatchesWildcard(TestCase tc, int w, HashSet<string> exemptions)
    {
        if (exemptions.Contains(tc.TestCaseName.ToString())) return false;
        if (w == AllWildcard) return true;
        return w == WhichWildcard(tc);
    }

    public static int WhichWildcard(TestCase tc)
    {
        if (tc.FormatReference == CaseFormat.Example) return ExamplesWildcard;
        if (tc.TestType == CaseType.Problem) return ProblemsWildcard;
        if (tc.FormatReference == CaseFormat.Extension) return ExtensionsWildcard;
        return CasesWildcard;
    }

    public static string NameOfWildcard(int w) => w switch
    {
        ExamplesWildcard => "examples",
        ExtensionsWildcard => "extensions",
        ProblemsWildcard => "problems",
        CasesWildcard => "cases",
        _ => "?",
    };

    // ------------------------------------------------------------------------
    // Performance

    /// <summary>Performs the actions of the to-do list, then reports on them to the results page, if there is one.</summary>
    public void Perform(TextStream output, IntestInstructions args)
    {
        Hasher.ReadHashes(m, args);
        m.Scheduler.Start(args.ThreadsAvailable);

        var count = 1;
        var reportOn = new List<TestCase>();
        foreach (var ai in args.ToDoList) PerformItem(output, args, ai, reportOn, ref count);

        m.Scheduler.Test(output);
        Hasher.WriteHashes(m, args);

        if (args.ResultsStream is { } results)
            foreach (var ai in args.ToDoList)
            {
                // Report back on this action item
                var html = F.Html;
                html.OpenWith(results, "div", "class=\"markdowncontent\"");
                html.Open(results, "p");
                switch (ai.ActionType)
                {
                    case IntestAction.Bless:
                        F.WriteTo(results, "Blessing the current output as correct for the following:");
                        break;
                    case IntestAction.Rebless:
                        F.WriteTo(results, "Replacing the previously blessed output with the current behaviour of:");
                        break;
                    case IntestAction.Curse:
                        F.WriteTo(results, "Throwing away the previously blessed output from:");
                        break;
                    case IntestAction.Test:
                        F.WriteTo(results,
                            "Testing to see if the following compile and produce the correct, or 'blessed', output:");
                        break;
                }
                html.Close(results, "p");
                html.Open(results, "table");
                foreach (var tc in reportOn)
                {
                    var indentation = Streams.GetIndentation(results);
                    Streams.SetIndentation(results, 0);
                    F.WriteTo(results, "%S", tc.HtmlReport);
                    Streams.SetIndentation(results, indentation);
                }
                html.Close(results, "table");
                html.Close(results, "div");
            }
    }

    private void CloseFriends(IntestInstructions args, TestCase tc, List<TestCase> reportOn)
    {
        if (args.ResultsStream is null) return;
        reportOn.Add(tc);
        tc.HtmlReport = Str.New();
    }

    private void PerformItem(TextStream output, IntestInstructions args, ActionItem ai, List<TestCase> reportOn, ref int count)
    {
        var w = ai.Operand.WildCard;
        if (w >= CountWildcardBase)
        {
            // Perform this counted case
            var findCount = 0;
            foreach (var spi in args.SearchPath)
                foreach (var tc in spi.Contents)
                    if (findCount++ == w - CountWildcardBase)
                    {
                        CloseFriends(args, tc, reportOn);
                        PerformInner(output, args, ai, tc, count++);
                        return;
                    }
            var message = Str.New();
            if (findCount == 0) F.WriteTo(message, "there were no cases here at all");
            else F.WriteTo(message, "cases only run from ^1 to ^%d", findCount);
            F.Errors.FatalWithText("%S", message);
        }
        else if (w >= ExtensionWildcardBase)
        {
            // Perform this lettered case
            foreach (var spi in args.SearchPath)
                foreach (var tc in spi.Contents)
                    if (tc.FormatReference == CaseFormat.Extension && tc.LetterReference == w - ExtensionWildcardBase + 1)
                    {
                        CloseFriends(args, tc, reportOn);
                        PerformInner(output, args, ai, tc, count++);
                        return;
                    }
            F.Errors.Fatal("unable to find any such extension example");
        }
        else if (w == Tamecard)
        {
            var tc = ai.Operand.SpecificCase;
            if (tc is not null) CloseFriends(args, tc, reportOn);
            PerformInner(output, args, ai, tc, count++);
        }
        else if (w == RegexpWildcard)
        {
            var matches = new List<TestCase>();
            m.RecipeFiles.FindCasesMatching(matches, args.SearchPath, null, ai.Operand.RegexpWildCard, false);
            foreach (var tc in matches)
            {
                CloseFriends(args, tc, reportOn);
                PerformInner(output, args, ai, tc, count++);
            }
        }
        else if (w == GroupWildcard)
        {
            var scheduled = true;
            var leafname = Str.New();
            F.WriteTo(leafname, "%S.testgroup", ai.Operand.RegexpWildCard);
            Str.DeleteFirstCharacter(leafname);
            if (Str.GetFirstChar(leafname) == ':')
            {
                Str.DeleteFirstCharacter(leafname);
                scheduled = false;
            }
            var file = Filenames.In(args.GroupsFolder, leafname);
            var namesInGroup = new List<TextStream>();
            TextFiles.Read(F, file, false, "can't open test group file", true, (text, tfp, names) =>
            {
                Str.TrimWhiteSpace(text);
                var c = Str.GetFirstChar(text);
                if (c == 0 || c == '#' || c == '!') return;
                names.Add(Str.Duplicate(text));
            }, null, namesInGroup);
            var matches = new List<TestCase>();
            foreach (var name in namesInGroup)
            {
                var mr = new MatchResults();
                TextStream? key = null, match = name;
                var exactly = true;
                if (Regexp.Match(mr, name, "$*(%C+) is (%c*)"))
                {
                    key = mr.Exp[0];
                    match = mr.Exp[1];
                }
                else if (Regexp.Match(mr, name, "$*(%C+) includes (%c*)"))
                {
                    key = mr.Exp[0];
                    match = mr.Exp[1];
                    exactly = false;
                }
                m.RecipeFiles.FindCasesMatching(matches, args.SearchPath, key, match, exactly);
            }
            foreach (var tc in matches)
            {
                ai.TestForm = ai.ActionType;
                ai.Scheduled = ai.ActionType != IntestAction.List && scheduled;
                CloseFriends(args, tc, reportOn);
                PerformInner(output, args, ai, tc, count++);
                ai.Scheduled = false;
            }
        }
        else
        {
            // Perform this matched case
            foreach (var spi in args.SearchPath)
                foreach (var tc in spi.Contents)
                    if (MatchesWildcard(tc, w, args.SingularCaseNames))
                    {
                        ai.TestForm = ai.ActionType;
                        ai.Scheduled = true;
                        CloseFriends(args, tc, reportOn);
                        PerformInner(output, args, ai, tc, count++);
                        ai.Scheduled = false;
                    }
        }
    }

    /// <summary>Performs an action on a case known for definite (or on none, for actions such as <c>-catalogue</c>).</summary>
    private void PerformInner(TextStream output, IntestInstructions args, ActionItem ai, TestCase? itc, int count)
    {
        var to = output;
        var fileOpened = false;
        if (!ai.Scheduled && ai.RedirectionFilename is { } file)
        {
            if (itc is not null)
            {
                // Expand NAME and NUMBER in the redirection filename
                var leaf = Str.Duplicate(Filenames.GetLeafname(file));
                var mr = new MatchResults();
                while (Regexp.Match(mr, leaf, "(%c*?)%[NAME%](%c*)"))
                {
                    var (a, b) = (Str.Duplicate(mr.Exp[0]), Str.Duplicate(mr.Exp[1]));
                    Str.Clear(leaf);
                    F.WriteTo(leaf, "%S%S%S", a, itc.TestCaseName, b);
                }
                while (Regexp.Match(mr, leaf, "(%c*?)%[NUMBER%](%c*)"))
                {
                    var (a, b) = (Str.Duplicate(mr.Exp[0]), Str.Duplicate(mr.Exp[1]));
                    Str.Clear(leaf);
                    F.WriteTo(leaf, "%S%d%S", a, count, b);
                }
                file = Filenames.In(Filenames.Up(file), leaf);
            }
            var opened = Streams.OpenToFile(F, file, TextEncoding.Utf8);
            if (opened is null) F.Errors.FatalWithFile("unable to write file", file);
            to = opened!;
            fileOpened = true;
        }
        try
        {
            if (ai.Scheduled)
            {
                if (itc is not null) m.Scheduler.Schedule(itc, ai.TestForm, args.HashingSwitch);
                return;
            }
            switch (ai.ActionType)
            {
                case IntestAction.Catalogue:
                    m.RecipeFiles.PerformCatalogue(to, args.SearchPath, null);
                    break;
                case IntestAction.Find:
                    m.RecipeFiles.PerformCatalogue(to, args.SearchPath, ai.AssocText);
                    break;
                case IntestAction.List:
                    if (itc is not null)
                    {
                        if (Str.Eq(itc.TestCaseName, itc.TestCaseTitle)) F.WriteTo(to, "%S\n", itc.TestCaseName);
                        else F.WriteTo(to, "%S = '%S'\n", itc.TestCaseName, itc.TestCaseTitle);
                    }
                    break;
                case IntestAction.Source:
                case IntestAction.Concordance:
                    if (itc is not null)
                        m.Extractor.Run(null, to, itc, itc.TestLocation, itc.FormatReference, itc.LetterReference,
                            ai.ActionType, null);
                    break;
                case IntestAction.Script:
                    if (itc is not null)
                    {
                        if (TextFiles.Exists(F, itc.CommandsLocation))
                            m.Extractor.Run(null, to, itc, itc.CommandsLocation, CaseFormat.Plain, 0, IntestAction.Source, null);
                        else
                            m.Extractor.Run(null, to, itc, itc.TestLocation, itc.FormatReference, itc.LetterReference,
                                ai.ActionType, null);
                    }
                    break;
                case IntestAction.Open:
                    if (itc is not null) F.Shell.Apply("open", itc.TestLocation);
                    break;
                case IntestAction.BbDiff:
                case IntestAction.Diff:
                case IntestAction.Debugger:
                case IntestAction.Bless:
                case IntestAction.Curse:
                case IntestAction.Show:
                case IntestAction.Rebless:
                case IntestAction.Test:
                    if (itc is not null)
                        m.Tester.Test(to, itc, count, -1, ai.ActionType, ai.AssocText, args.HashingSwitch);
                    break;
                case IntestAction.Skein:
                    m.Skeins.TestI7Skein(to, ai.AssocFile1!, ai.AssocText);
                    break;
                default:
                    F.WriteTo(F.StdErr, "Action is %d\n", (int)ai.ActionType);
                    F.Errors.InternalError("unimplemented action");
                    break;
            }
        }
        finally
        {
            if (fileOpened) Streams.Close(to);
        }
    }
}
