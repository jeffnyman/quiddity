// Ported from intest: Chapter 4/The Delia Compiler.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Intest;

/// <summary>The commands of Delia, the language of intest's recipes (upstream's <c>*_RCOM</c> values).</summary>
public enum RecipeCommandCode
{
    Copy = 1,
    Debugger,
    Default,
    Else,
    Endif,
    Exists,
    Extract,
    Fail,
    FailStep,
    Hash,
    If,
    Ifdef,
    Ifndef,
    Iffail,
    Ifpass,
    IfCompatible,
    IfExists,
    IfFormatValid,
    IfShowing,
    MatchBinary,
    MatchFolder,
    MatchGTranscript,
    MatchI6Transcript,
    MatchProblem,
    MatchText,
    MatchPlatformText,
    MatchZTranscript,
    Mkdir,
    Or,
    Pass,
    Remove,
    Set,
    SetQuoted,
    Show,
    Step,
}

/// <summary>A Delia command and its metadata (upstream's <c>recipe_command</c>).</summary>
/// <param name="TokensRequired">The number of tokens it takes, or -1 for any number, including none.</param>
/// <param name="SupportsOr">Whether an <c>or:</c> command can follow it.</param>
public sealed record RecipeCommand(RecipeCommandCode Code, string Keyword, int TokensRequired, bool SupportsOr, int ChangesNesting);

/// <summary>A compiled recipe: a list of lines (upstream's <c>recipe</c>).</summary>
public sealed class Recipe
{
    internal Recipe(TextStream name) => RecipeName = name;

    public Filename? CompiledFrom { get; internal set; }

    public List<RecipeLine> Lines { get; } = [];

    public TextStream RecipeName { get; }

    internal bool CompilationErrors;
    internal int ConditionalNesting;
    internal bool EndFound;
    internal RecipeCommand? LastCommand;
}

/// <summary>A line of a recipe: a command and its tokens (upstream's <c>recipe_line</c>).</summary>
public sealed class RecipeLine(RecipeCommand command, TextStream fromText)
{
    public RecipeCommand CommandUsed { get; } = command;

    public List<RecipeToken> RecipeTokens { get; } = [];

    public TextStream FromText { get; } = fromText;
}

/// <summary>A token of a recipe line (upstream's <c>recipe_token</c>).</summary>
public sealed class RecipeToken
{
    public TextStream TokenText { get; internal set; } = Str.New();

    /// <summary>True if quoted, false if not, null if backticked (to be retokenised at expansion time).</summary>
    public bool? TokenQuoted { get; internal set; } = false;

    /// <summary>Written <c>$[filename$]</c>: expands to the contents of that file.</summary>
    public bool TokenIndirectsToFile { get; internal set; }

    /// <summary>Written <c>${filename$}</c>: expands to the MD5 hash of that file.</summary>
    public bool TokenIndirectsToHash { get; internal set; }
}

/// <summary>The compiler of Delia recipes (upstream's <c>Delia::</c>).</summary>
public sealed class Delia(IntestModule m)
{
    /// <summary>The quotation mark of Delia (upstream's <c>DELIA_QUOTE_CHARACTER</c>).</summary>
    public const uint QuoteCharacter = '\'';

    /// <summary>
    /// The quotation mark of the shell commands intest builds (upstream's
    /// <c>SHELL_QUOTE_CHARACTER</c>). Quiddity: a single quotation mark on every platform,
    /// as on the reference's, since its commands are run by Quiddity itself.
    /// </summary>
    public const uint ShellQuoteCharacter = '\'';

    private static readonly RecipeCommand[] InstructionSet =
    [
        new(RecipeCommandCode.Copy, "copy", 2, false, 0),
        new(RecipeCommandCode.Debugger, "debugger", -1, true, 0),
        new(RecipeCommandCode.Default, "default", -1, false, 0),
        new(RecipeCommandCode.Else, "else", 0, false, 0),
        new(RecipeCommandCode.Endif, "endif", 0, false, -1),
        new(RecipeCommandCode.Exists, "exists", 1, true, 0),
        new(RecipeCommandCode.Extract, "extract", 2, false, 0),
        new(RecipeCommandCode.Fail, "fail", -1, false, 0),
        new(RecipeCommandCode.FailStep, "fail step", -1, true, 0),
        new(RecipeCommandCode.Hash, "hash", 1, true, 0),
        new(RecipeCommandCode.If, "if", 2, false, 1),
        new(RecipeCommandCode.Ifdef, "ifdef", 1, false, 1),
        new(RecipeCommandCode.Ifndef, "ifndef", 1, false, 1),
        new(RecipeCommandCode.Iffail, "iffail", 0, false, 1),
        new(RecipeCommandCode.Ifpass, "ifpass", 0, false, 1),
        new(RecipeCommandCode.IfCompatible, "if compatible", 2, false, 1),
        new(RecipeCommandCode.IfExists, "if exists", 1, false, 1),
        new(RecipeCommandCode.IfFormatValid, "if format valid", 1, false, 1),
        new(RecipeCommandCode.IfShowing, "if showing", 1, false, 1),
        new(RecipeCommandCode.MatchBinary, "match binary", 2, true, 0),
        new(RecipeCommandCode.MatchFolder, "match folder", 2, true, 0),
        new(RecipeCommandCode.MatchGTranscript, "match glulxe transcript", 2, true, 0),
        new(RecipeCommandCode.MatchI6Transcript, "match i6 transcript", 2, true, 0),
        new(RecipeCommandCode.MatchProblem, "match problem", 2, true, 0),
        new(RecipeCommandCode.MatchText, "match text", 2, true, 0),
        new(RecipeCommandCode.MatchPlatformText, "match platform text", 2, true, 0),
        new(RecipeCommandCode.MatchZTranscript, "match frotz transcript", 2, true, 0),
        new(RecipeCommandCode.Mkdir, "mkdir", 1, false, 0),
        new(RecipeCommandCode.Or, "or", -1, false, 0),
        new(RecipeCommandCode.Pass, "pass", 1, false, 0),
        new(RecipeCommandCode.Remove, "remove", 1, false, 0),
        new(RecipeCommandCode.Set, "set", -1, false, 0),
        new(RecipeCommandCode.SetQuoted, "setquoted", -1, false, 0),
        new(RecipeCommandCode.Show, "show", -1, true, 0),
        new(RecipeCommandCode.Step, "step", -1, true, 0),
    ];

    private readonly List<Recipe> recipes = [];

    private FoundationModule F => m.F;

    /// <summary>The recipe with this name, or null.</summary>
    public Recipe? Find(TextStream? name)
    {
        foreach (var r in recipes)
            if (Str.Eq(name, r.RecipeName))
                return r;
        return null;
    }

    /// <summary>Compiles a recipe file, returning the recipe only if it compiled without errors.</summary>
    public Recipe? Compile(Filename file, TextStream name)
    {
        var r = BeginCompilation(name);
        r.CompiledFrom = file;
        TextFiles.Read(F, file, false, "unable to read recipe file: %f", true, CompileLine, null, r);
        return EndCompilation(r);
    }

    public Recipe BeginCompilation(TextStream name)
    {
        var r = new Recipe(Str.Duplicate(name));
        recipes.Add(r);
        return r;
    }

    public Recipe? EndCompilation(Recipe r)
    {
        if (r.ConditionalNesting > 0)
        {
            F.Errors.InTextFileS(Str.NewFromWideString("'endif' missing at end of recipe"), null);
            r.CompilationErrors = true;
        }
        return r.CompilationErrors ? null : r;
    }

    /// <summary>Compiles a line: skipping blank lines and comments, and dividing the rest at a colon into a command and its tokens.</summary>
    public void CompileLine(TextStream text, TextFilePosition? tfp, Recipe r)
    {
        var mr = new MatchResults();
        if (Regexp.StringIsWhiteSpace(text) || Regexp.Match(mr, text, " *!%c*"))
        {
        }
        else if (Regexp.Match(mr, text, " *-end *"))
        {
            r.EndFound = true;
        }
        else if (Regexp.Match(mr, text, " *(%c*?): *(%c*)"))
        {
            CompileCommand(r, text, mr.Exp[0]!, mr.Exp[1]!, tfp);
        }
        else if (Regexp.Match(mr, text, " *(%c*?)"))
        {
            CompileCommand(r, text, mr.Exp[0]!, Str.New(), tfp);
        }
    }

    private void CompileCommand(Recipe r, TextStream text, TextStream command, TextStream tokens, TextFilePosition? tfp)
    {
        RecipeCommand? rc = null;
        foreach (var candidate in InstructionSet)
            if (Str.EqWideString(command, candidate.Keyword))
                rc = candidate;
        if (rc is null)
        {
            Error(r, tfp, "unknown recipe command '%S'", command);
            return;
        }
        var l = new RecipeLine(rc, Str.Duplicate(text));
        Tokenise(l.RecipeTokens, tokens);

        // Make sure the number of tokens is reasonable
        var n = l.RecipeTokens.Count;
        if (rc.TokensRequired >= 0 && n != rc.TokensRequired)
        {
            var erm = Str.New();
            F.WriteTo(erm, "recipe command '%S' takes %d token(s), but %d found", command, rc.TokensRequired, n);
            F.Errors.InTextFileS(erm, tfp);
            r.CompilationErrors = true;
        }
        if (rc.Code == RecipeCommandCode.Or)
        {
            // Make sure the or is allowed
            if (r.LastCommand is null) Error(r, tfp, "'or' can't be the first command");
            else if (!r.LastCommand.SupportsOr) Error(r, tfp, "'or' can't follow a '%s' command", r.LastCommand.Keyword);
        }
        if (rc.Code is RecipeCommandCode.Set or RecipeCommandCode.SetQuoted or RecipeCommandCode.Default)
        {
            // Make sure the set is well-formatted
            if (n == 0)
            {
                F.Errors.InTextFile("nothing to set", tfp);
                r.CompilationErrors = true;
            }
            else
            {
                var k = l.RecipeTokens[0].TokenText;
                if (Str.GetFirstChar(k) == '$')
                {
                    Str.DeleteFirstCharacter(k);
                    if (n < 2 || !Str.EqWideString(l.RecipeTokens[1].TokenText, "="))
                    {
                        F.Errors.InTextFile("no '=' in set command", tfp);
                        r.CompilationErrors = true;
                    }
                    else
                    {
                        l.RecipeTokens.RemoveAt(1);
                    }
                }
                else
                {
                    Error(r, tfp, "set target '%S' doesn't begin with '$'", k);
                }
            }
        }
        if (rc.Code is RecipeCommandCode.Ifdef or RecipeCommandCode.Ifndef && n > 0)
        {
            // Make sure the ifdef is well-formatted
            var k = l.RecipeTokens[0].TokenText;
            if (Str.GetAt(k, 0) == '$' && Str.GetAt(k, 1) == '$')
            {
                // leave this alone
            }
            else if (Str.GetAt(k, 0) == '$')
            {
                Str.DeleteFirstCharacter(k);
            }
            else
            {
                Error(r, tfp, "ifdef test '%S' doesn't begin with '$'", k);
            }
        }
        if (rc.Code is RecipeCommandCode.Ifpass or RecipeCommandCode.Iffail)
        {
            // Make sure the ifpass is well-formatted
            if (l.RecipeTokens.Count > 0)
            {
                F.Errors.InTextFileS(Str.NewFromWideString("'ifpass' and 'iffail' do not take tokens"), tfp);
                r.CompilationErrors = true;
            }
            else if (r.LastCommand is null)
            {
                Error(r, tfp, "'ifpass' or 'iffail' can't be the first command");
            }
            else if (!r.LastCommand.SupportsOr)
            {
                Error(r, tfp, "'ifpass' or 'iffail' can't follow a '%s' command", r.LastCommand.Keyword);
            }
        }
        if (rc.Code == RecipeCommandCode.If && n > 1)
        {
            // Make sure the if is well-formatted
            var k = l.RecipeTokens[1].TokenText;
            if (Str.GetFirstChar(k) == QuoteCharacter && Str.GetLastChar(k) == QuoteCharacter)
            {
                Str.DeleteFirstCharacter(k);
                Str.DeleteLastCharacter(k);
            }
        }
        if (rc.Code == RecipeCommandCode.Show)
        {
            // Make sure the show is well-formatted
            switch (l.RecipeTokens.Count)
            {
                case 1:
                    break;
                case 2:
                    var k = l.RecipeTokens[0].TokenText;
                    var bad = false;
                    for (var i = 0; i < Str.Len(k); i++)
                    {
                        var c = Str.GetAt(k, i);
                        if ((c < 'a' || c > 'z') && (c < '0' || c > '9') && c != '-') bad = true;
                    }
                    if (bad)
                        Error(r, tfp, "'show' item '%S' should contain only lower-case letters, digits and dashes", k);
                    break;
                default:
                    F.Errors.InTextFileS(Str.NewFromWideString("'show' must take 1 or 2 tokens"), tfp);
                    r.CompilationErrors = true;
                    break;
            }
        }
        if (rc.Code == RecipeCommandCode.Fail)
        {
            // Make sure the fail is well-formatted
            if (l.RecipeTokens.Count == 0 || l.RecipeTokens.Count > 2)
            {
                F.Errors.InTextFileS(Str.NewFromWideString("'fail' takes either 1 or 2 tokens"), tfp);
                r.CompilationErrors = true;
            }
        }
        r.ConditionalNesting += rc.ChangesNesting;

        // Make sure the conditional nesting is allowed
        if (r.ConditionalNesting < 0 || (r.ConditionalNesting == 0 && rc.Code == RecipeCommandCode.Else))
        {
            Error(r, tfp, "'%s' misplaced", rc.Keyword);
            r.ConditionalNesting -= rc.ChangesNesting;
        }

        r.LastCommand = rc;
        r.Lines.Add(l);
    }

    private void Error(Recipe r, TextFilePosition? tfp, string format, params ReadOnlySpan<object?> args)
    {
        var erm = Str.New();
        F.WriteTo(erm, format, args);
        F.Errors.InTextFileS(erm, tfp);
        r.CompilationErrors = true;
    }

    /// <summary>
    /// Breaks a text into tokens at white space, except within quotation marks: a token
    /// can also be backticked, for retokenising at expansion time, or written
    /// <c>$[filename$]</c> or <c>${filename$}</c>.
    /// </summary>
    public void Tokenise(List<RecipeToken> list, TextStream? txt)
    {
        var text = Str.Duplicate(txt);
        while (true)
        {
            var p = 0;
            while (Characters.IsSpaceOrTab(Str.GetAt(text, p))) p++;
            var first = Str.GetAt(text, p);
            if (first == 0) return;

            var t = new RecipeToken();
            var len = Str.Len(text);
            var q = p; // the new token begins at position p, and ends just before q
            if (first == '$' && Str.GetAt(text, p + 1) == '[')
            {
                p += 2;
                q = p;
                while (q < len && !(Str.GetAt(text, q) == '$' && Str.GetAt(text, q + 1) == ']')) q++;
                t.TokenIndirectsToFile = true;
            }
            else if (first == '$' && Str.GetAt(text, p + 1) == '{')
            {
                p += 2;
                q = p;
                while (q < len && !(Str.GetAt(text, q) == '$' && Str.GetAt(text, q + 1) == '}')) q++;
                t.TokenIndirectsToHash = true;
            }
            else if (first == '`')
            {
                t.TokenQuoted = null;
                p++;
                q = p;
                while (q < len && !Characters.IsSpaceOrTab(Str.GetAt(text, q))) q++;
            }
            else if (first == QuoteCharacter || first == ShellQuoteCharacter)
            {
                t.TokenQuoted = true;
                var esc = false;
                q++;
                while (q < len && (esc || Str.GetAt(text, q) != first))
                {
                    esc = Str.GetAt(text, q) == '\\';
                    q++;
                }
                if (Str.GetAt(text, q) == first) q++;
            }
            else
            {
                while (q < len && !Characters.IsSpaceOrTab(Str.GetAt(text, q))) q++;
            }

            t.TokenText = Str.New();
            Str.Substr(t.TokenText, Str.At(text, p), Str.At(text, q));
            if (t.TokenIndirectsToFile || t.TokenIndirectsToHash) q += 2;
            list.Add(t);
            var tail = Str.New();
            Str.CopyTail(tail, text, Math.Min(q, len));
            text = tail;
        }
    }

    /// <summary>The first token of a line, without its quotation marks if it has them.</summary>
    public static void DequoteFirstToken(TextStream output, RecipeLine rl)
    {
        Str.Clear(output);
        if (rl.RecipeTokens.Count == 0) return;
        var first = rl.RecipeTokens[0];
        var t = first.TokenText;
        var l = Str.Len(t);
        if (first.TokenQuoted == true)
            for (var i = 1; i < l - 1; i++) Streams.PutC(Str.GetAt(t, i), output);
        else
            for (var i = 0; i < l; i++) Streams.PutC(Str.GetAt(t, i), output);
    }
}
