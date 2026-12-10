// Ported from intest: Chapter 4/The Tester.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Intest;

/// <summary>
/// Running a compiled recipe on a single test case (upstream's <c>Tester::</c>). What the
/// recipe's commands mean depends on the action: <c>-test</c>, <c>-bless</c> and so on.
/// Each test runs in the work area of a thread slot, which <c>$WORK</c> expands to.
/// </summary>
public sealed class Tester(IntestModule m)
{
    private const int MaxIfNesting = 10;

    private readonly IntestModule module = m;

    private FoundationModule F => module.F;

    /// <summary>Whether to describe each step on standard output (<c>-verbose</c>).</summary>
    public bool Verbose { get; set; }

    /// <summary>
    /// Tests a case, writing the outcome to <paramref name="output"/> and (if there is
    /// one) to the case's part of the results page; returns whether it passed.
    /// </summary>
    public bool Test(TextStream output, TestCase tc, int count, int threadCount,
        IntestAction actionType, TextStream? actionDetails, bool hashing)
    {
        var n = threadCount;
        if (n < 0) n = 0; // if we're not multi-tasking, use thread 0's work area
        var threadWorkArea = module.Scheduler.WorkArea(n);
        var exampleMaterials = Pathnames.Down(threadWorkArea, Str.NewFromWideString("Example.materials"));
        Pathnames.CreateInFileSystem(F, exampleMaterials);
        PurgeWorkArea(n);
        return new Run(this, output, tc, count, threadWorkArea, actionType, actionDetails, hashing).Perform();
    }

    /// <summary>A single run of a recipe on a case: upstream's local variables of <c>Tester::test</c>.</summary>
    private sealed class Run(Tester t, TextStream output, TestCase tc, int count, Pathname threadWorkArea,
        IntestAction actionType, TextStream? actionDetails, bool hashing)
    {
        private readonly IntestModule m = t.module;
        private FoundationModule F => m.F;
        private readonly Dictionary<string, TextStream> d = new(StringComparer.Ordinal);
        private readonly TextStream verdict = Str.NewFromWideString("passed");
        private Filename? damningEvidence, mismatchedFile, matchFail1, matchFail2;
        private uint leftBracket = '[', rightBracket = ']';
        private bool passed = true, stillGoing = true, showMade, hashValueWritten;
        private bool? lastStepPassed;
        private int noMatchCommands, noStepCommands;
        private readonly bool[] executionState = new bool[MaxIfNesting];
        private int executionStateSp;
        private readonly bool compareAsHtml = tc.HtmlReport is not null;
        private List<RecipeLine> lines = [];
        private int lineIndex;

        public bool Perform()
        {
            FollowRecipe();
            F.WriteTo(output, "%c%d%c %S %S\n", (int)leftBracket, count, (int)rightBracket, tc.TestCaseName, verdict);
            if (matchFail1 is not null) IssueDiffCommands();
            if (damningEvidence is not null) m.Extractor.Cat(output, damningEvidence);
            tc.LeftBracket = leftBracket;
            tc.RightBracket = rightBracket;
            if (tc.HtmlReport is not null) WriteHtmlReport();
            return passed;
        }

        private void IssueDiffCommands()
        {
            string? difftool = actionType switch
            {
                IntestAction.Diff => "diff",
                IntestAction.BbDiff => "bbdiff",
                _ => null,
            };
            if (difftool is null) return;
            var command = Str.New();
            F.WriteTo(command, "%s ", difftool);
            Shell.QuoteFile(command, matchFail1, Delia.ShellQuoteCharacter);
            Shell.QuoteFile(command, matchFail2, Delia.ShellQuoteCharacter);
            F.Shell.Run(command);
            damningEvidence = null;
        }

        private void Enter(bool state)
        {
            if (executionStateSp >= MaxIfNesting) F.Errors.InternalError("ifs too deeply nested in recipe");
            else executionState[executionStateSp++] = state;
        }

        private void FollowRecipe()
        {
            if (t.Verbose)
            {
                F.WriteTo(F.StdOut, "Following test recipe %S on %S (aka '%S') (action %d)\n",
                    tc.TestRecipeName, tc.TestCaseName, tc.TestCaseTitle, (int)actionType);
                F.WriteTo(F.StdOut, "Global variables:\n");
                foreach (var name in m.Globals.All)
                    F.WriteTo(F.StdOut, "      $$%S = %S\n", name, m.Globals.Get(name));
                F.WriteTo(F.StdOut, "Local variables at start:\n");
            }

            Enter(true); // the block for the entire recipe

            // The recipe name, such as [Main], and any stipulations, such as WORKSPACE=...
            var recipeName = Str.New();
            var stipulation = Str.New();
            var stipulating = false;
            var full = tc.TestRecipeName;
            for (var i = 0; i < Str.Len(full); i++)
            {
                var c = Str.GetAt(full, i);
                if (c == ':')
                {
                    if (!stipulating)
                    {
                        // upstream overwrites the colon with ']' and ends the text there
                        stipulating = true;
                    }
                    else
                    {
                        AddStipulation(stipulation);
                        Str.Clear(stipulation);
                    }
                }
                else if (c == ']')
                {
                    break;
                }
                else if (stipulating)
                {
                    Streams.PutC(c, stipulation);
                }
                if (!stipulating) Streams.PutC(c, recipeName);
            }
            if (stipulating) Streams.PutC(']', recipeName);
            else Str.Copy(recipeName, full);
            AddStipulation(stipulation);

            // Populate the test dictionary
            t.Populate(d, "CASE", tc.TestCaseName);
            t.Populate(d, "TITLE", tc.TestCaseTitle);
            t.PopulatePath(d, "PATH", tc.WorkArea);
            var p = Filenames.Up(tc.TestLocation);
            while (p is not null && !Str.EqWideString(Pathnames.DirectoryName(p), "Extensions")) p = Pathnames.Up(p);
            if (p is not null) t.PopulatePath(d, "NEST", Pathnames.Up(p));
            t.PopulatePath(d, "WORK", threadWorkArea);
            t.Populate(d, "TYPE", Str.NewFromWideString(RecipeFiles.CaseTypeAsText(tc.TestType)));
            (TextStream Key, TextStream Value)[] pairs;
            lock (tc.Pairs) pairs = [.. tc.Pairs];
            foreach (var (k, v) in pairs)
            {
                var key = Str.New();
                for (var i = 0; i < Str.Len(k); i++) Streams.PutC(Characters.ToUpper(Str.GetAt(k, i)), key);
                t.Populate(d, key.ToString(), v);
            }

            if (t.Verbose) F.WriteTo(F.StdOut, "Recipe execution:\n");

            var r = m.Delia.Find(recipeName);
            if (r is null)
            {
                Str.Clear(verdict);
                F.WriteTo(verdict, "no recipe called '%S' to test this with", recipeName);
                passed = false;
            }
            else
            {
                if (actionType == IntestAction.Show)
                {
                    var allowed = SpotShowTarget(r, actionDetails);
                    if (allowed is not null)
                    {
                        Str.Clear(verdict);
                        F.WriteTo(verdict, "test runs with recipe '%S' which cannot produce the show target '-show-%S'",
                            recipeName, actionDetails);
                        if (allowed.Count == 0)
                        {
                            F.WriteTo(verdict, " (or any other)");
                        }
                        else
                        {
                            F.WriteTo(verdict, ", only ");
                            var c = 0;
                            foreach (var x in allowed)
                            {
                                if (c++ > 0) F.WriteTo(verdict, ", ");
                                if (Str.Len(x) > 0) F.WriteTo(verdict, "-show-%S", x);
                                else F.WriteTo(verdict, "-show");
                            }
                        }
                        passed = false;
                        stillGoing = false;
                    }
                }
                if (stillGoing)
                {
                    lines = r.Lines;
                    var lineCount = 0;
                    for (lineIndex = 0; lineIndex < lines.Count; lineIndex++)
                    {
                        if (!stillGoing) continue;
                        var l = lines[lineIndex];
                        lineCount++;
                        if (t.Verbose && Running())
                        {
                            F.WriteTo(F.StdOut, "%04d: %S\n", lineCount, l.FromText);
                        }
                        Interpret(l);
                    }
                    if (actionType == IntestAction.Show && !showMade)
                    {
                        passed = false;
                        Str.Clear(verdict);
                        F.WriteTo(verdict, "test completed without reaching a '-show-%S' command", actionDetails);
                    }
                }
            }
            if (passed && hashValueWritten) Hasher.AssignToCase(tc, d.GetValueOrDefault("HASHCODE"));
        }

        private void AddStipulation(TextStream stipulation)
        {
            if (Str.Len(stipulation) == 0) return;
            var mr = new MatchResults();
            if (Regexp.Match(mr, stipulation, " *(%C+) *= *(%c*?) *"))
            {
                t.Populate(d, mr.Exp[0]!.ToString(), mr.Exp[1]);
            }
            else
            {
                Str.Clear(verdict);
                F.WriteTo(verdict, "stipulation '%S' made no sense for test '%S'", stipulation, tc.TestRecipeName);
                passed = false;
            }
        }

        private bool Running()
        {
            for (var i = 0; i < executionStateSp; i++)
                if (!executionState[i])
                    return false;
            return true;
        }

        private RecipeToken? Token(RecipeLine l, int n) => n < l.RecipeTokens.Count ? l.RecipeTokens[n] : null;

        private void Interpret(RecipeLine l)
        {
            var running = Running();
            switch (l.CommandUsed.Code)
            {
                case RecipeCommandCode.If:
                    if (!running) Enter(false);
                    else EnterIfMatches(l);
                    break;
                case RecipeCommandCode.Ifdef:
                case RecipeCommandCode.Ifndef:
                    if (!running) Enter(false);
                    else
                    {
                        var key = Token(l, 0)!.TokenText;
                        var exists = m.Globals.Exists(key) || d.ContainsKey(key.ToString());
                        Enter(l.CommandUsed.Code == RecipeCommandCode.Ifdef ? exists : !exists);
                    }
                    break;
                case RecipeCommandCode.Ifpass:
                    if (!running) Enter(false);
                    else Enter(lastStepPassed == true);
                    break;
                case RecipeCommandCode.Iffail:
                    if (!running) Enter(false);
                    else Enter(lastStepPassed == false);
                    break;
                case RecipeCommandCode.IfShowing:
                    if (!running) Enter(false);
                    else
                        Enter(actionType == IntestAction.Show && Str.EqInsensitive(actionDetails, Token(l, 0)!.TokenText));
                    break;
                case RecipeCommandCode.IfCompatible:
                    if (!running) Enter(false);
                    else EnterIfCompatible(l);
                    break;
                case RecipeCommandCode.IfExists:
                    if (!running) Enter(false);
                    else Enter(TextFiles.Exists(F, t.ExtractAsFilename(Token(l, 0)!, d)));
                    break;
                case RecipeCommandCode.IfFormatValid:
                    if (!running) Enter(false);
                    else
                    {
                        var a = Str.New();
                        t.Expand(a, Token(l, 0)!, d);
                        Enter(m.Arch.TargetVMs.Find(a) is not null);
                    }
                    break;
                case RecipeCommandCode.Else:
                    if (executionStateSp <= 1) F.Errors.InternalError("else without if in recipe");
                    executionState[executionStateSp - 1] = !executionState[executionStateSp - 1];
                    break;
                case RecipeCommandCode.Endif:
                    if (executionStateSp <= 1) F.Errors.InternalError("endif without if in recipe");
                    executionStateSp--;
                    break;
                case RecipeCommandCode.Pass:
                    if (running)
                    {
                        stillGoing = false;
                        passed = true;
                        Delia.DequoteFirstToken(verdict, l);
                    }
                    break;
                case RecipeCommandCode.Fail:
                    if (running)
                    {
                        stillGoing = false;
                        passed = false;
                        Str.Clear(verdict);
                        Delia.DequoteFirstToken(verdict, l);
                        if (Token(l, 1) is { } second) damningEvidence = t.ExtractAsFilename(second, d);
                    }
                    break;
                case RecipeCommandCode.Or:
                    break;
                default:
                    if (running) InterpretUnconditional(l);
                    break;
            }
        }

        private void EnterIfMatches(RecipeLine l)
        {
            var a = Str.New();
            var p = Str.New();
            t.Expand(a, Token(l, 0)!, d);
            t.Expand(p, Token(l, 1)!, d);
            var pattern = Str.ToWideString(p);
            if (pattern.Length > 1023) pattern = pattern[..1023];
            var mr = new MatchResults();
            Enter(Regexp.Match(mr, a, pattern));
            for (var i = 0; i < 4 && i < mr.NoMatchedTexts; i++)
                t.Populate(d, "SUBEXPRESSION" + (i + 1), Str.Duplicate(mr.Exp[i]));
        }

        private void EnterIfCompatible(RecipeLine l)
        {
            var a = Str.New();
            var b = Str.New();
            t.Expand(a, Token(l, 0)!, d);
            t.Expand(b, Token(l, 1)!, d);
            var vm = m.Arch.TargetVMs.Find(a);
            if (vm is null) F.Errors.WithText("malformed compilation format: '%S'", a);
            var cs = m.Arch.Compatibility.FromText(b);
            if (cs is null) F.Errors.WithText("malformed compatibility text: '%S'", b);
            Enter(cs is not null && vm is not null && Quiddity.Arch.Compatibility.Test(cs, vm));
        }

        private void InterpretUnconditional(RecipeLine l)
        {
            lastStepPassed = null;
            switch (l.CommandUsed.Code)
            {
                case RecipeCommandCode.Step:
                case RecipeCommandCode.FailStep:
                    Step(l);
                    break;
                case RecipeCommandCode.Debugger:
                    if (actionType == IntestAction.Debugger) Step(l);
                    break;
                case RecipeCommandCode.Set:
                case RecipeCommandCode.Default:
                    SetLocal(l);
                    break;
                case RecipeCommandCode.SetQuoted:
                    SetQuotedLocal(l);
                    break;
                case RecipeCommandCode.MatchText:
                case RecipeCommandCode.MatchPlatformText:
                case RecipeCommandCode.MatchBinary:
                case RecipeCommandCode.MatchFolder:
                case RecipeCommandCode.MatchGTranscript:
                case RecipeCommandCode.MatchI6Transcript:
                case RecipeCommandCode.MatchZTranscript:
                case RecipeCommandCode.MatchProblem:
                    Match(l);
                    break;
                case RecipeCommandCode.Hash:
                    Hash(l);
                    break;
                case RecipeCommandCode.Extract:
                    Extract(l);
                    break;
                case RecipeCommandCode.Exists:
                    if (actionType == IntestAction.Test)
                    {
                        var putative = t.ExtractAsFilename(Token(l, 0)!, d);
                        if (!TextFiles.Exists(F, putative))
                        {
                            Str.Clear(verdict);
                            F.WriteTo(verdict, "file doesn't exist: %f", putative);
                            stillGoing = false;
                            passed = false;
                            Or();
                        }
                    }
                    break;
                case RecipeCommandCode.Copy:
                    BinaryFiles.Copy(F, t.ExtractAsFilename(Token(l, 0)!, d), t.ExtractAsFilename(Token(l, 1)!, d), true);
                    break;
                case RecipeCommandCode.Mkdir:
                    Pathnames.CreateInFileSystem(F, t.ExtractAsPathname(Token(l, 0)!, d));
                    break;
                case RecipeCommandCode.Remove:
                    BinaryFiles.Delete(F, t.ExtractAsFilename(Token(l, 0)!, d));
                    break;
                case RecipeCommandCode.Show:
                    if (actionType == IntestAction.Show) Show(l);
                    break;
                default:
                    F.Errors.InternalError("unknown recipe command");
                    break;
            }
        }

        /// <summary>
        /// <c>step</c> and <c>fail step</c>: expand the tokens into a command, run it, and
        /// require it to succeed (or, for <c>fail step</c>, to fail). Nothing is run on a curse.
        /// </summary>
        private void Step(RecipeLine l)
        {
            if (actionType == IntestAction.Curse) return;
            noStepCommands++;
            var command = Str.New();
            foreach (var token in l.RecipeTokens)
            {
                t.QuoteExpand(command, token, d, false);
                F.WriteTo(command, " ");
            }
            var rv = F.Shell.Run(command);
            if (l.CommandUsed.Code == RecipeCommandCode.FailStep)
            {
                if (rv == 0)
                {
                    Str.Clear(verdict);
                    F.WriteTo(verdict, "step %d should have failed but didn't", noStepCommands);
                    passed = false;
                    stillGoing = false;
                    Or();
                    if (lastStepPassed == false) lastStepPassed = true;
                }
            }
            else if (rv != 0)
            {
                Str.Clear(verdict);
                F.WriteTo(verdict, "step %d failed to run", noStepCommands);
                passed = false;
                stillGoing = false;
                Or();
            }
        }

        /// <summary>
        /// If the next command is an <c>or</c>, its text replaces the bland verdict; if it is
        /// an <c>ifpass</c> or <c>iffail</c>, the recipe goes on.
        /// </summary>
        private void Or()
        {
            var next = lineIndex + 1 < lines.Count ? lines[lineIndex + 1] : null;
            if (next is not null && next.CommandUsed.Code == RecipeCommandCode.Or && next.RecipeTokens.Count > 0)
            {
                Delia.DequoteFirstToken(verdict, next);
                if (Token(next, 1) is { } second) damningEvidence = t.ExtractAsFilename(second, d);
            }
            else if (next is not null && next.CommandUsed.Code is RecipeCommandCode.Ifpass or RecipeCommandCode.Iffail)
            {
                stillGoing = true;
                lastStepPassed = false;
            }
        }

        private void SetLocal(RecipeLine l)
        {
            var first = l.RecipeTokens[0];
            var name = first.TokenText.ToString();
            var v = Str.New();
            foreach (var token in l.RecipeTokens)
                if (token != first)
                {
                    if (l.RecipeTokens.Count > 2) t.QuoteExpand(v, token, d, false);
                    else t.Expand(v, token, d);
                }
            if (l.CommandUsed.Code == RecipeCommandCode.Default) t.PopulateDefault(d, name, v);
            else t.Populate(d, name, v);
        }

        private void SetQuotedLocal(RecipeLine l)
        {
            var name = l.RecipeTokens[0].TokenText.ToString();
            var v = Str.New();
            Streams.PutC(Delia.ShellQuoteCharacter, v);
            var tc = 0;
            foreach (var token in l.RecipeTokens)
            {
                tc++;
                if (tc > 2) Streams.PutC(' ', v);
                if (tc > 1) t.Expand(v, token, d);
            }
            Streams.PutC(Delia.ShellQuoteCharacter, v);
            t.Populate(d, name, v);
        }

        /// <summary>A match compares an "actual" file, made by earlier steps, with an "ideal", the record of what it ought to be.</summary>
        private void Match(RecipeLine l)
        {
            var matchingActual = t.ExtractAsFilename(Token(l, 0)!, d);
            var matchingIdeal = t.ExtractAsFilename(Token(l, 1)!, d);
            var exists = TextFiles.Exists(F, matchingIdeal);
            switch (actionType)
            {
                case IntestAction.Bless:
                    if (exists)
                    {
                        Str.Clear(verdict);
                        F.WriteTo(verdict, "was already blessed: use -rebless to change");
                        passed = false;
                        stillGoing = false;
                    }
                    else
                    {
                        Bless(matchingActual, matchingIdeal);
                    }
                    break;
                case IntestAction.Rebless:
                    Bless(matchingActual, matchingIdeal);
                    break;
                case IntestAction.Curse:
                    BinaryFiles.Delete(F, matchingIdeal);
                    Str.Clear(verdict);
                    F.WriteTo(verdict, "cursed (no test conducted)");
                    break;
                case IntestAction.Show:
                case IntestAction.Test:
                case IntestAction.List:
                case IntestAction.Debugger:
                case IntestAction.Diff:
                case IntestAction.BbDiff:
                    if (!exists)
                    {
                        Str.Clear(verdict);
                        F.WriteTo(verdict, "passed (but no blessed result exists to compare with)");
                        leftBracket = '-';
                        rightBracket = '-';
                    }
                    else
                    {
                        TestMatch(l, matchingActual, matchingIdeal);
                    }
                    break;
            }
            noMatchCommands++;
        }

        /// <summary>To bless is to make the actual output also the ideal.</summary>
        private void Bless(Filename matchingActual, Filename matchingIdeal)
        {
            BinaryFiles.Copy(F, matchingActual, matchingIdeal, true);
            Str.Clear(verdict);
            F.WriteTo(verdict, "passed (blessing this transcript in future)");
        }

        private void TestMatch(RecipeLine l, Filename matchingActual, Filename matchingIdeal)
        {
            var dot = Str.New();
            F.WriteTo(dot, "diff_output_%d.txt", noMatchCommands);
            var diffOutput = Filenames.In(threadWorkArea, dot);
            var rv = 0;
            switch (l.CommandUsed.Code)
            {
                case RecipeCommandCode.MatchText:
                    rv = CompareSkeins(diffOutput, () => m.Skeins.FromPlainText(matchingActual),
                        () => m.Skeins.FromPlainText(matchingIdeal), false, false);
                    break;
                case RecipeCommandCode.MatchPlatformText:
                    rv = CompareSkeins(diffOutput, () => m.Skeins.FromPlainText(matchingActual),
                        () => m.Skeins.FromPlainText(matchingIdeal), false, true);
                    break;
                case RecipeCommandCode.MatchBinary:
                    {
                        var command = Str.New();
                        F.WriteTo(command, "cmp -b ");
                        Shell.QuoteFile(command, matchingActual, Delia.ShellQuoteCharacter);
                        Shell.QuoteFile(command, matchingIdeal, Delia.ShellQuoteCharacter);
                        Shell.Redirect(command, diffOutput, Delia.ShellQuoteCharacter);
                        rv = F.Shell.Run(command);
                        break;
                    }
                case RecipeCommandCode.MatchFolder:
                    {
                        var command = Str.New();
                        F.WriteTo(command, "diff -arq -x '.DS_Store' ");
                        Shell.QuoteFile(command, matchingActual, Delia.ShellQuoteCharacter);
                        Shell.QuoteFile(command, matchingIdeal, Delia.ShellQuoteCharacter);
                        Shell.Redirect(command, diffOutput, Delia.ShellQuoteCharacter);
                        rv = F.Shell.Run(command);
                        break;
                    }
                case RecipeCommandCode.MatchZTranscript:
                    {
                        var cle = tc.CommandLineEchoingDetected;
                        rv = CompareSkeins(diffOutput, () => m.Skeins.FromZTranscript(matchingActual, cle),
                            () => m.Skeins.FromZTranscript(matchingIdeal, cle), false, false);
                        break;
                    }
                case RecipeCommandCode.MatchGTranscript:
                    {
                        var cle = tc.CommandLineEchoingDetected;
                        rv = CompareSkeins(diffOutput, () => m.Skeins.FromGTranscript(matchingActual, cle),
                            () => m.Skeins.FromGTranscript(matchingIdeal, cle), false, false);
                        break;
                    }
                case RecipeCommandCode.MatchI6Transcript:
                    rv = CompareSkeins(diffOutput, () => m.Skeins.FromI6ConsoleOutput(matchingActual),
                        () => m.Skeins.FromI6ConsoleOutput(matchingIdeal), false, true);
                    break;
                case RecipeCommandCode.MatchProblem:
                    {
                        var cle = tc.CommandLineEchoingDetected;
                        rv = CompareSkeins(diffOutput, () => m.Skeins.FromI7Problems(matchingActual, cle),
                            () => m.Skeins.FromI7Problems(matchingIdeal, cle), true, false);
                        break;
                    }
                default:
                    F.Errors.InternalError("unknown recipe command");
                    break;
            }

            if (rv != 0)
            {
                passed = false;
                Str.Clear(verdict);
                F.WriteTo(verdict, "failed to match");
                stillGoing = false;
                matchFail1 = matchingActual;
                matchFail2 = matchingIdeal;
                if (actionType != IntestAction.Show)
                {
                    if (tc.HtmlReport is null) m.Extractor.Cat(output, diffOutput);
                    mismatchedFile = diffOutput;
                }
                Or();
            }
        }

        private int CompareSkeins(Filename diffOutput, Func<SkeinNode?> actual, Func<SkeinNode?> ideal,
            bool problems, bool allowPlatformVariance)
        {
            var to = Streams.OpenToFile(F, diffOutput, TextEncoding.Utf8);
            if (to is null) F.Errors.FatalWithFile("unable to write file", diffOutput);
            try
            {
                var a = actual();
                var i = ideal();
                return m.Skeins.Compare(to, a, i, problems, allowPlatformVariance, compareAsHtml) > 0 ? 1 : 0;
            }
            finally
            {
                Streams.Close(to);
            }
        }

        /// <summary><c>extract</c> writes the case's source text to a file, and chooses the script to play it with.</summary>
        private void Extract(RecipeLine l)
        {
            var i7Here = t.ExtractAsFilename(Token(l, 0)!, d);
            var testMeExists = t.ExtractSourceToFile(i7Here, tc);
            Filename? scriptFile = null;
            var solutionsArea = m.Globals.ToPathname("solutions");
            if (TextFiles.Exists(F, tc.CommandsLocation))
            {
                scriptFile = tc.CommandsLocation;
            }
            else
            {
                var vm = Str.New();
                t.Expand(vm, Token(l, 1)!, d);
                var kind = testMeExists ? "T" : "Q";
                if (Str.EqWideString(vm, "Z")) scriptFile = Filenames.In(solutionsArea, Str.NewFromWideString("Z" + kind + ".sol"));
                else if (Str.EqWideString(vm, "G")) scriptFile = Filenames.In(solutionsArea, Str.NewFromWideString("G" + kind + ".sol"));
                else F.Errors.FatalWithText("extract can only be to Z or G, not %S", vm);
            }
            if (scriptFile is not null) t.PopulateFile(d, "SCRIPT", scriptFile);
        }

        /// <summary><c>show</c> prints a file, if it is what <c>-show-WHAT</c> asks to see.</summary>
        private void Show(RecipeLine l)
        {
            RecipeToken? whatToken = null;
            var fileToken = Token(l, 0)!;
            if (l.RecipeTokens.Count == 2)
            {
                whatToken = fileToken;
                fileToken = Token(l, 1)!;
            }
            var whatToShow = Str.New();
            if (whatToken is not null) t.Expand(whatToShow, whatToken, d);
            var putative = t.ExtractAsFilename(fileToken, d);
            if (Str.EqInsensitive(actionDetails, whatToShow))
            {
                if (TextFiles.Exists(F, putative))
                {
                    m.Extractor.Cat(output, putative);
                    stillGoing = false;
                    passed = true;
                    showMade = true;
                }
                else
                {
                    Str.Clear(verdict);
                    F.WriteTo(verdict, "can't show file, as it doesn't exist: %f", putative);
                    stillGoing = false;
                    Or();
                }
            }
            else if (t.Verbose)
            {
                F.WriteTo(F.StdOut, "      not showing because seeking '%S' not '%S'\n", actionDetails, whatToShow);
            }
        }

        /// <summary><c>hash</c> hashes a file, and may end the test early if the hash is known to be good.</summary>
        private void Hash(RecipeLine l)
        {
            if (actionType != IntestAction.Test) return;
            var toHash = t.ExtractAsFilename(Token(l, 0)!, d);
            var hash = Str.New();
            BinaryFiles.Md5(F, hash, toHash, null);
            t.Populate(d, "HASHCODE", hash);
            hashValueWritten = true;
            if (Hasher.CompareHashes(tc, hash) && hashing)
            {
                stillGoing = false;
                passed = true;
                Str.Clear(verdict);
                F.WriteTo(verdict, "passed (ending test early on hash value grounds)");
                Or();
                leftBracket = '(';
                rightBracket = ')';
            }
        }

        private void WriteHtmlReport()
        {
            var html = F.Html;
            var o = tc.HtmlReport;
            html.Open(o, "tr");
            html.Open(o, "td");
            if (passed) F.WriteTo(o, actionType == IntestAction.Test ? "&#x2705;" : "&#x2692;&#xFE0F;");
            else F.WriteTo(o, "&#x274C;");
            html.Close(o, "td");
            html.Open(o, "td");
            F.WriteTo(o, "%S", tc.TestCaseName);
            if (Str.Len(tc.TestCaseTitle) > 0 && Str.Ne(tc.TestCaseTitle, tc.TestCaseName))
                F.WriteTo(o, " (aka <em>%S</em>)", tc.TestCaseTitle);
            html.Close(o, "td");
            html.Open(o, "td");
            if (passed) F.WriteTo(o, actionType == IntestAction.Test ? "passed" : "done");
            else F.WriteTo(o, "%S", verdict);
            html.Close(o, "td");
            html.Close(o, "tr");
            if (damningEvidence is not null)
            {
                html.Open(o, "tr");
                html.Open(o, "td");
                html.Close(o, "td");
                html.OpenWith(o, "td", "colspan=\"2\"");
                html.Open(o, "pre");
                var indentation = Streams.GetIndentation(o);
                Streams.SetIndentation(o, 0);
                m.Extractor.Cat(o, damningEvidence);
                Streams.SetIndentation(o, indentation);
                html.Close(o, "pre");
                html.Close(o, "td");
                html.Close(o, "tr");
            }
            if (mismatchedFile is not null)
            {
                html.Open(o, "tr");
                html.Open(o, "td");
                html.Close(o, "td");
                html.OpenWith(o, "td", "colspan=\"2\"");
                html.OpenWith(o, "div", "class=\"skeinreport\"");
                var indentation = Streams.GetIndentation(o);
                Streams.SetIndentation(o, 0);
                m.Extractor.Cat(o, mismatchedFile);
                Streams.SetIndentation(o, indentation);
                html.Close(o, "div");
                html.Close(o, "td");
                html.Close(o, "tr");
            }
        }
    }

    /// <summary>Writes a case's source text to a file; returns whether it has a "Test me" sentence.</summary>
    public bool ExtractSourceToFile(Filename file, TestCase? tc)
    {
        if (tc is not null) tc.TestMeDetected = false;
        var to = Streams.OpenToFile(F, file, TextEncoding.Utf8);
        if (to is null) F.Errors.FatalWithFile("unable to write to file", file);
        try
        {
            if (tc is not null)
                module.Extractor.Run(null, to, tc, tc.TestLocation, tc.FormatReference, tc.LetterReference, IntestAction.Source, null);
        }
        finally
        {
            Streams.Close(to);
        }
        return tc?.TestMeDetected ?? false;
    }

    // ------------------------------------------------------------------------
    // Purging

    public void PurgeAllWorkAreas(int n)
    {
        for (var i = 0; i < n; i++) PurgeWorkArea(i);
    }

    /// <summary>Cleans a thread's work area back to factory-fresh contents.</summary>
    public void PurgeWorkArea(int n)
    {
        var threadWorkArea = module.Scheduler.WorkArea(n);
        var exampleMaterials = Pathnames.Down(threadWorkArea, Str.NewFromWideString("Example.materials"));
        var exampleInform = Pathnames.Down(threadWorkArea, Str.NewFromWideString("Example.inform"));
        Directories.DeleteContents(F, threadWorkArea, Str.NewFromWideString(".txt"));
        Directories.DeleteContentsRecursively(F, exampleMaterials, null);
        Directories.DeleteContents(F, Pathnames.Down(exampleInform, Str.NewFromWideString("Build")), null);
        Directories.DeleteContents(F, Pathnames.Down(exampleInform, Str.NewFromWideString("Details")), null);
        Directories.DeleteContents(F, Pathnames.Down(exampleInform, Str.NewFromWideString("Index")), null);
    }

    // ------------------------------------------------------------------------
    // Token expansion

    /// <summary>A token as a filename, without the quotation marks it may have.</summary>
    public Filename ExtractAsFilename(RecipeToken t, Dictionary<string, TextStream> d) =>
        Filenames.FromText(Unquoted(t, d));

    public Pathname? ExtractAsPathname(RecipeToken t, Dictionary<string, TextStream> d) =>
        Pathnames.FromText(Unquoted(t, d));

    private TextStream Unquoted(RecipeToken t, Dictionary<string, TextStream> d)
    {
        var a = Str.New();
        Expand(a, t, d);
        if (Str.GetFirstChar(a) == Delia.QuoteCharacter && Str.GetLastChar(a) == Delia.QuoteCharacter)
        {
            var b = Str.New();
            for (var i = 1; i < Str.Len(a) - 1; i++) Streams.PutC(Str.GetAt(a, i), b);
            return b;
        }
        return a;
    }

    /// <summary>
    /// Simple expansion: each <c>$$name</c> becomes the global variable as a filename, and
    /// each <c>$NAME</c> the local variable.
    /// </summary>
    public void Expand(TextStream output, RecipeToken t, Dictionary<string, TextStream> d)
    {
        var unsubstituted = Str.New();
        Str.Copy(unsubstituted, t.TokenText);
        var mr = new MatchResults();
        while (Regexp.Match(mr, unsubstituted, "(%c*)$$(%i+)(%c*)"))
        {
            var tail = Str.Duplicate(mr.Exp[2]);
            var name = Str.Duplicate(mr.Exp[1]);
            Str.Copy(unsubstituted, mr.Exp[0]);
            if (module.Globals.ToFilename(name) is { } file) F.WriteTo(unsubstituted, "%f", file);
            F.WriteTo(unsubstituted, "%S", tail);
        }
        while (Regexp.Match(mr, unsubstituted, "(%c*)$(%i+)(%c*)"))
        {
            var tail = Str.Duplicate(mr.Exp[2]);
            var name = Str.Duplicate(mr.Exp[1]);
            Str.Copy(unsubstituted, mr.Exp[0]);
            if (d.TryGetValue(name.ToString(), out var dv))
            {
                F.WriteTo(unsubstituted, "%S", dv);
            }
            else
            {
                F.Errors.WithText("no such variable as %S", name);
                F.WriteTo(unsubstituted, "(novalue)");
            }
            F.WriteTo(unsubstituted, "%S", tail);
        }
        F.WriteTo(output, "%S", unsubstituted);
    }

    /// <summary>
    /// Quote expansion: as simple expansion, but ending in quotation marks so that the
    /// shell will treat the text as a single word.
    /// </summary>
    public void QuoteExpand(TextStream output, RecipeToken? t, Dictionary<string, TextStream> d, bool raw)
    {
        if (t is null) return;
        if (Str.EqWideString(t.TokenText, ";"))
        {
            F.WriteTo(output, ";");
            return;
        }
        var unquoted = Str.New();
        if (raw) F.WriteTo(unquoted, "%S", t.TokenText);
        else Expand(unquoted, t, d);

        if (t.TokenIndirectsToFile)
        {
            // Expand token from file
            var rawFlag = false;
            Filename file;
            if (Str.GetFirstChar(unquoted) == '`')
            {
                var unticked = Str.Duplicate(unquoted);
                Str.DeleteFirstCharacter(unticked);
                file = Filenames.FromText(unticked);
                rawFlag = true;
            }
            else
            {
                file = Filenames.FromText(unquoted);
            }
            TextFiles.Read(F, file, false, "can't open file of recipe line arguments", true,
                (lineText, tfp, state) =>
                {
                    var list = new List<RecipeToken>();
                    module.Delia.Tokenise(list, lineText);
                    var n = 0;
                    foreach (var rt in list)
                    {
                        if (n++ > 0) F.WriteTo(output, " ");
                        QuoteExpand(output, rt, d, rawFlag);
                    }
                }, null, 0);
        }
        else if (t.TokenIndirectsToHash)
        {
            // Expand token from hash
            bool? z = null;
            var name = Str.New();
            if (Str.BeginsWithWideString(unquoted, "zmachine:"))
            {
                Str.Substr(name, Str.At(unquoted, 9), Str.End(unquoted));
                z = true;
            }
            else if (Str.BeginsWithWideString(unquoted, "glulx:"))
            {
                Str.Substr(name, Str.At(unquoted, 6), Str.End(unquoted));
                z = false;
            }
            else
            {
                F.WriteTo(name, "%S", unquoted);
            }
            var file = Filenames.FromText(name);
            BinaryFiles.Md5(F, output, file, z switch
            {
                true => MaskZ,
                false => MaskG,
                null => null,
            });
        }
        else if (t.TokenQuoted is null)
        {
            // Expand token from text: retokenise, and quote-expand each token
            var list = new List<RecipeToken>();
            module.Delia.Tokenise(list, unquoted);
            var n = 0;
            foreach (var et in list)
            {
                if (n++ > 0) F.WriteTo(output, " ");
                QuoteExpand(output, et, d, false);
            }
        }
        else
        {
            // Apply quotation marks as needed: >'Fred' is a legal redirection, but '>Fred'
            // is not; and 2>&1 joins standard errors to output, but 2>'&1' does not
            var c = Str.GetFirstChar(unquoted);
            var quoted = t.TokenQuoted.Value;
            if (c is '>' or '<')
            {
                Streams.PutC(c, output);
                Str.DeleteFirstCharacter(unquoted);
            }
            else if (Characters.IsDigit(c) && Str.GetAt(unquoted, 1) == '>')
            {
                Streams.PutC(c, output);
                Streams.PutC('>', output);
                Str.DeleteFirstCharacter(unquoted);
                Str.DeleteFirstCharacter(unquoted);
                if (Str.GetAt(unquoted, 0) == '&') quoted = true;
            }
            if (quoted) Shell.PlainText(output, unquoted);
            else Shell.QuoteText(output, unquoted, Delia.ShellQuoteCharacter);
        }
    }

    /// <summary>Bytes of a Z-machine story file which differ between compilations of the same source.</summary>
    public static bool MaskZ(ulong pos) =>
        pos is >= 18 and < 24 // Serial number
        or >= 28 and < 30 // Checksum
        or >= 60 and < 64; // Inform 6 version

    /// <summary>Bytes of a Glulx story file which differ between compilations of the same source.</summary>
    public static bool MaskG(ulong pos) =>
        pos is >= 32 and < 36 // Checksum
        or >= 44 and < 48 // Inform 6 version
        or >= 54 and < 60; // Serial number

    // ------------------------------------------------------------------------
    // Show targets

    /// <summary>Null if some <c>show</c> command of the recipe shows <paramref name="target"/>; otherwise the targets which can be shown.</summary>
    public static List<TextStream>? SpotShowTarget(Recipe r, TextStream? target)
    {
        var allowed = new List<TextStream>();
        foreach (var l in r.Lines)
            if (l.CommandUsed.Code == RecipeCommandCode.Show)
            {
                var offered = Str.New();
                if (l.RecipeTokens.Count == 2) offered = l.RecipeTokens[0].TokenText;
                if (Str.EqInsensitive(offered, target)) return null;
                var known = false;
                foreach (var x in allowed)
                    if (Str.EqInsensitive(x, offered))
                        known = true;
                if (!known) allowed.Add(offered);
            }
        return allowed;
    }

    // ------------------------------------------------------------------------
    // Local variables

    public void Populate(Dictionary<string, TextStream> d, string key, TextStream? value)
    {
        if (Verbose) F.WriteTo(F.StdOut, "      $%s <--- %S\n", key, value);
        if (!d.TryGetValue(key, out var t))
        {
            t = Str.New();
            d[key] = t;
        }
        Str.Clear(t);
        F.WriteTo(t, "%S", value);
    }

    public void PopulatePath(Dictionary<string, TextStream> d, string key, Pathname? p)
    {
        var value = Str.New();
        F.WriteTo(value, "%p", p);
        Populate(d, key, value);
    }

    public void PopulateFile(Dictionary<string, TextStream> d, string key, Filename file)
    {
        var value = Str.New();
        F.WriteTo(value, "%f", file);
        Populate(d, key, value);
    }

    public void PopulateDefault(Dictionary<string, TextStream> d, string key, TextStream value)
    {
        if (!d.ContainsKey(key)) Populate(d, key, value);
    }
}
