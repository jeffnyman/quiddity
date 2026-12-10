// Ported from intest: Chapter 2/The Extractor.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Intest;

/// <summary>
/// Extracting the text of a test case from its file (upstream's <c>Extractor::</c>):
/// trivial for a plain file, which is the case entire, but not for annotated cases,
/// documentation examples and extensions. With <see cref="IntestAction.Census"/> it only
/// identifies the cases in a file; with <see cref="IntestAction.Source"/> it writes out a
/// case's source text; with <see cref="IntestAction.Script"/>, the commands of its
/// "Test me" sentence; with <see cref="IntestAction.Concordance"/>, how its line numbers
/// correspond to the file's.
/// </summary>
public sealed class Extractor(IntestModule m)
{
    private sealed class State
    {
        public TextStream? Dest;
        public TestCase? Tc;
        public List<TestCase>? CaseList;
        public Filename File = null!;
        public bool DocumentationFound;
        public CaseFormat FileFormat;
        public int SeekRef;
        public int ExamplesFound;
        public bool AboutToExtract;
        public bool NowExtracting;
        public bool ContinueScript;
        public int ExtractionLineCount;
        public IntestAction ExtractorCommand;
        public int ConcordanceOffset;
        public bool SkipNext;
        public int NoKvPairs;
        public readonly TextStream?[] Keys = new TextStream?[TestCase.MaxMetadataPairs];
        public readonly TextStream?[] Values = new TextStream?[TestCase.MaxMetadataPairs];
        public TextStream? ToUseRecipe;
        public TextStream? Stars;
        public TextStream? Title;
        public TextStream? ForceVm;
    }

    public void Run(List<TestCase>? list, TextStream? output, TestCase? tc, Filename file, CaseFormat format,
        int reference, IntestAction cmd, TextStream? recipeName)
    {
        var es = new State
        {
            Tc = tc,
            CaseList = list,
            Dest = output,
            File = file,
            FileFormat = format,
            SeekRef = reference,
            ExtractorCommand = cmd,
            ToUseRecipe = recipeName,
        };
        TextFiles.Read(m.F, file, false, "can't open test case file", true, Fan, null, es);
    }

    private void Fan(TextStream line, TextFilePosition tfp, State es)
    {
        switch (es.FileFormat)
        {
            case CaseFormat.Plain:
                EnterPlain(line, tfp, es);
                break;
            case CaseFormat.Annotated:
                if (EnterAnnotated(line, tfp, es)) return;
                break;
            case CaseFormat.AnnotatedProblem:
                if (EnterAnnotatedProblem(line, tfp, es)) return;
                break;
            case CaseFormat.Example:
                EnterExample(line, es);
                break;
            case CaseFormat.Extension:
                if (EnterExtension(line, tfp, es)) return;
                break;
        }
        if (es.NowExtracting)
        {
            // Extract the line
            if (es.FileFormat is CaseFormat.Plain or CaseFormat.Annotated or CaseFormat.AnnotatedProblem)
            {
                LineOut(line, tfp, es);
            }
            else if (Str.GetFirstChar(line) == '\t')
            {
                var rl = Str.New();
                Str.Copy(rl, line);
                Str.DeleteFirstCharacter(rl);
                LineOut(rl, tfp, es);
            }
            else if (Regexp.StringIsWhiteSpace(line))
            {
                LineOut(null, tfp, es);
            }

            // Consider leaving extraction mode
            if (es.FileFormat is not (CaseFormat.Plain or CaseFormat.Annotated or CaseFormat.AnnotatedProblem) &&
                Str.Len(line) > 0 && !Regexp.WhiteSpace(Str.GetFirstChar(line)))
                es.NowExtracting = false;
        }
    }

    /// <summary>A plain file is extracted entire; an opening line which is a quoted text is its title.</summary>
    private static void EnterPlain(TextStream line, TextFilePosition tfp, State es)
    {
        if (tfp.LineCount != 1) return;
        var mr = new MatchResults();
        if (Regexp.Match(mr, line, "\"(%c*?)\" *") && es.Tc is not null)
            RecipeFiles.NameTestCase(es.Tc, mr.Exp[0]);
        es.NowExtracting = true;
    }

    /// <summary>
    /// An annotated case opens with key-value pairs, and is verbatim after the first line
    /// not matching them. Returns true if the line is to be skipped.
    /// </summary>
    private bool EnterAnnotated(TextStream line, TextFilePosition tfp, State es)
    {
        if (es.NowExtracting) return false;
        if (tfp.LineCount == 1 && es.ExtractorCommand == IntestAction.Census && es.Tc is null)
            es.Tc = Observe(es, CaseType.AnnotatedCase, CaseFormat.Annotated, 0);
        var mr = new MatchResults();
        if (Regexp.Match(mr, line, "(%C+) *: *(%c*) *"))
        {
            TextStream key = mr.Exp[0]!, value = mr.Exp[1]!;
            if (tfp.LineCount == 1)
            {
                if (!Str.EqWideString(key, "Test")) es.NowExtracting = true;
                else RecipeFiles.NameTestCase(es.Tc!, value);
            }
            if (!es.NowExtracting && es.Tc is not null) RecipeFiles.AddKvPair(es.Tc, key, value);
        }
        else if (Str.IsWhitespace(line))
        {
            es.NowExtracting = true;
            return true; // do not include the blank line ending the pairs
        }
        return false;
    }

    private bool EnterAnnotatedProblem(TextStream line, TextFilePosition tfp, State es)
    {
        if (es.NowExtracting) return false;
        if (tfp.LineCount == 1 && es.ExtractorCommand == IntestAction.Census && es.Tc is null)
            es.Tc = Observe(es, CaseType.Problem, CaseFormat.AnnotatedProblem, 0);
        var mr = new MatchResults();
        if (Regexp.Match(mr, line, "(%C+) *: *(%c*) *"))
        {
            TextStream key = mr.Exp[0]!, value = mr.Exp[1]!;
            if (tfp.LineCount == 1)
            {
                if (Str.EqWideString(key, "Problem"))
                {
                    RecipeFiles.NameTestCase(es.Tc!, value);
                    RecipeFiles.AddKvPair(es.Tc, Str.NewFromWideString("Warning"), Str.NewFromWideString("No"));
                }
                else if (Str.EqWideString(key, "Warning"))
                {
                    RecipeFiles.NameTestCase(es.Tc!, value);
                    RecipeFiles.AddKvPair(es.Tc, Str.NewFromWideString("Warning"), Str.NewFromWideString("Yes"));
                }
                else
                {
                    es.NowExtracting = true;
                }
            }
            if (!es.NowExtracting && es.Tc is not null && !Str.EqWideString(key, "Warning"))
                RecipeFiles.AddKvPair(es.Tc, key, value);
        }
        else if (Str.IsWhitespace(line))
        {
            es.NowExtracting = true;
            return true;
        }
        return false;
    }

    /// <summary>
    /// A documentation example: metadata, then discussion, with the case's source text
    /// pasted in from lines marked <c>{*}</c> (the first) and <c>{**}</c> (continuations).
    /// </summary>
    private void EnterExample(TextStream line, State es)
    {
        var mr = new MatchResults();
        if (Regexp.Match(mr, line, "(%C+) *: *(%c*) *"))
        {
            TextStream key = mr.Exp[0]!, value = mr.Exp[1]!;
            if (Str.EqWideString(key, "Example"))
            {
                es.NoKvPairs = 0;
                es.SkipNext = false;
                var mr2 = new MatchResults();
                if (Regexp.Match(mr2, line, "(%C+) *: *(%*+) *(%c*) *"))
                {
                    es.Stars = Str.Duplicate(mr2.Exp[1]);
                    es.Title = Str.Duplicate(mr2.Exp[2]);
                }
            }
            else if (Str.EqWideString(key, "For") && Str.EqWideString(value, "Untestable"))
            {
                es.SkipNext = true;
            }
            else if (es.NoKvPairs < TestCase.MaxMetadataPairs - 1)
            {
                es.Keys[es.NoKvPairs] = Str.Duplicate(key);
                es.Values[es.NoKvPairs] = Str.Duplicate(value);
                es.NoKvPairs++;
            }
        }
        var lineContent = Str.New();
        if (Str.BeginsWithWideString(line, "\t{*}") && !es.SkipNext)
        {
            Str.CopyTail(lineContent, line, 4);
            if (es.ExamplesFound++ == 0)
            {
                Str.Clear(line);
                m.F.WriteTo(line, "\t%S", lineContent);
                var mr3 = new MatchResults();
                if (Regexp.Match(mr3, line, "%t\"(%c*?)\" *") || Regexp.Match(mr3, line, "%t\"(%c*?)\" *by *%c*"))
                {
                    if (es.ExtractorCommand == IntestAction.Census)
                        es.Tc = Observe(es, CaseType.Example, CaseFormat.Example, 0);
                    if (es.Tc is not null)
                    {
                        if (Str.Len(es.Title) > 0) RecipeFiles.NameTestCase(es.Tc, es.Title);
                        else RecipeFiles.NameTestCase(es.Tc, mr3.Exp[0]);
                        if (Str.Len(es.Stars) > 0) RecipeFiles.AddKvPair(es.Tc, Str.NewFromWideString("Stars"), es.Stars);
                        for (var i = 0; i < es.NoKvPairs; i++) RecipeFiles.AddKvPair(es.Tc, es.Keys[i], es.Values[i]);
                    }
                }
                es.NowExtracting = true;
            }
            else
            {
                es.NowExtracting = false;
            }
        }
        if (es.ExtractionLineCount > 0 && Str.BeginsWithWideString(line, "\t{**}"))
        {
            Str.CopyTail(lineContent, line, 5);
            if (es.ExamplesFound == 1)
            {
                Str.Clear(line);
                m.F.WriteTo(line, "\t%S", lineContent);
                es.NowExtracting = true;
            }
        }
    }

    /// <summary>
    /// An extension's examples, found after its documentation divider; there can be more
    /// than one. Returns true if the line has been dealt with.
    /// </summary>
    private bool EnterExtension(TextStream line, TextFilePosition tfp, State es)
    {
        var mr = new MatchResults();
        if (tfp.LineCount == 1 && Regexp.Match(mr, line, "%c*for Glulx only%c*"))
            es.ForceVm = Str.NewFromWideString("G");
        if (Regexp.Match(mr, line, " *---- +DOCUMENTATION +---- *")) es.DocumentationFound = true;
        else if (Regexp.Match(mr, line, " *---- +Documentation +---- *")) es.DocumentationFound = true;
        else if (Regexp.Match(mr, line, " *---- +documentation +---- *")) es.DocumentationFound = true;
        if (!es.DocumentationFound) return false;
        if (Regexp.Match(mr, line, " *Example: *%c*"))
        {
            es.NowExtracting = false;
            es.ExamplesFound++;
            es.AboutToExtract = true;
            if (es.ExtractorCommand == IntestAction.Census)
                es.Tc = Observe(es, CaseType.Extension, CaseFormat.Extension, es.ExamplesFound);
        }
        if (es.AboutToExtract && Str.BeginsWithWideString(line, "\t*:"))
        {
            es.AboutToExtract = false;
            var i = 3;
            while (Regexp.WhiteSpace(Str.GetAt(line, i))) i++;
            var extEg = Str.New();
            Str.CopyTail(extEg, line, i);
            if (es.ExtractorCommand == IntestAction.Census || es.ExamplesFound == es.SeekRef)
            {
                if (Regexp.Match(mr, extEg, "\"(%c*?)\" *") || Regexp.Match(mr, extEg, "\"(%c*?)\" *by *%c*"))
                    if (es.Tc is not null) RecipeFiles.NameTestCase(es.Tc, mr.Exp[0]);
                es.NowExtracting = true;
                LineOut(extEg, tfp, es);
                return true;
            }
        }
        return false;
    }

    /// <summary>A case found by a census (upstream's <c>RecipeFiles::observe_in_*</c> functions).</summary>
    private TestCase Observe(State es, CaseType t, CaseFormat format, int count)
    {
        var tc = m.RecipeFiles.NewCase(t, es.File, format, count, es.ForceVm, es.ToUseRecipe);
        es.CaseList?.Add(tc);
        return tc;
    }

    /// <summary>Sends a line of the case (null for a blank one) to whatever is being done with it.</summary>
    private void LineOut(TextStream? text, TextFilePosition tfp, State es)
    {
        es.ExtractionLineCount++;
        var mr = new MatchResults();
        switch (es.ExtractorCommand)
        {
            case IntestAction.Source:
                if (text is not null && es.Tc is not null)
                {
                    if (Regexp.Match(mr, text, "%c*Test me with \"%c*")) es.Tc.TestMeDetected = true;
                    if (Regexp.Match(mr, text, "%c*Use command line echoing%c*")) es.Tc.CommandLineEchoingDetected = true;
                    m.F.WriteTo(es.Dest, "%S\n", text);
                }
                else if (text is not null)
                {
                    m.F.WriteTo(es.Dest, "%S\n", text);
                }
                else
                {
                    m.F.WriteTo(es.Dest, "\n");
                }
                break;
            case IntestAction.Script:
                if (text is null) break;
                if (Regexp.Match(mr, text, "Test me with \"(%c*?)\"%c*"))
                {
                    ScriptOut(es.Dest, mr.Exp[0]);
                }
                else if (Regexp.Match(mr, text, "Test me with \"(%c*?)"))
                {
                    ScriptOut(es.Dest, mr.Exp[0]);
                    es.ContinueScript = true;
                }
                else if (es.ContinueScript)
                {
                    if (Regexp.Match(mr, text, "(%c*?)\"%c*?"))
                    {
                        ScriptOut(es.Dest, mr.Exp[0]);
                        es.ContinueScript = false;
                    }
                    else
                    {
                        ScriptOut(es.Dest, text);
                    }
                }
                break;
            case IntestAction.Concordance:
                var offset = tfp.LineCount - es.ExtractionLineCount;
                if (es.ConcordanceOffset != offset)
                {
                    es.ConcordanceOffset = offset;
                    m.F.WriteTo(es.Dest, "%d +%d\n", es.ExtractionLineCount, offset);
                }
                break;
        }
    }

    /// <summary>Unpacks a script like <c>yes / no / maybe</c> into a column, one command to a line.</summary>
    public void ScriptOut(TextStream? output, TextStream? from)
    {
        var script = Str.New();
        Str.Copy(script, from);
        var mr = new MatchResults();
        while (Regexp.Match(mr, script, "(%c+?) */ *(%c*)"))
        {
            if (Str.Len(mr.Exp[0]) > 0) m.F.WriteTo(output, "%S\n", mr.Exp[0]);
            Str.Copy(script, mr.Exp[1]);
        }
        if (Str.Len(script) > 0) m.F.WriteTo(output, "%S\n", script);
    }

    /// <summary>Copies a file into a stream verbatim, as the Unix <c>cat</c> does.</summary>
    public void Cat(TextStream? output, Filename file) =>
        Run(null, output, null, file, CaseFormat.Plain, 0, IntestAction.Source, null);
}
