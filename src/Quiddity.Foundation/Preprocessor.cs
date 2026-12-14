// Ported from inweb, foundation module: Chapter 4/Preprocessor.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// The function giving a macro its meaning. <paramref name="parameterValues"/> has
/// one entry per parameter of the macro, null where an optional one was not given;
/// <paramref name="loop"/> is the loop being begun, for a macro which begins one.
/// </summary>
public delegate void PreprocessorExpander(PreprocessorMacro mm, PreprocessorState pps,
    TextStream?[] parameterValues, PreprocessorLoop? loop, TextFilePosition? tfp);

/// <summary>The state of the preprocessor as it works through a prototype, line by line.</summary>
public sealed class PreprocessorState
{
    internal PreprocessorState(FoundationModule f) => F = f;

    internal FoundationModule F { get; }

    /// <summary>Where expanded text is currently going.</summary>
    public TextStream Dest = Str.New();

    /// <summary>A <c>define</c> body being scanned.</summary>
    public PreprocessorMacro? Defining;

    public int RepeatSp;
    public int ShadowSp;
    public PreprocessorLoop[] RepeatData { get; } =
        [.. Enumerable.Range(0, Preprocessor.MaxPreprocessorLoopDepth).Select(_ => new PreprocessorLoop())];

    /// <summary>At the end of this line.</summary>
    public bool SuppressNewline;

    /// <summary>Used to suppress runs of multiple blank lines.</summary>
    public bool LastLineWasBlank = true;

    public PreprocessorVariableSet GlobalVariables = null!;
    public PreprocessorVariableSet StackFrame = null!;
    public List<PreprocessorMacro> KnownMacros = [];
    public object? Specifics;
    public List<PreprocessorError> Errors = [];
    public uint CommentCharacter;
}

/// <summary>A loop running a variable through a series of textual values.</summary>
public sealed class PreprocessorLoop
{
    public TextStream? LoopVarName;
    public List<TextStream> Iterations = [];
    public bool RepeatIsBlock;
    public TextStream? RepeatSavedDest;
}

/// <summary>An error found while preprocessing, with where it was found.</summary>
public sealed class PreprocessorError
{
    public required TextStream Message;
    public TextFilePosition? At;
}

/// <summary>A textual variable.</summary>
public sealed class PreprocessorVariable
{
    public required TextStream Name;
    public TextStream Value = Str.New();
}

/// <summary>A set of variables, inside an outer set.</summary>
public sealed class PreprocessorVariableSet
{
    public List<PreprocessorVariable> Variables { get; } = [];
    public PreprocessorVariableSet? Outer;
}

/// <summary>A macro: its syntax, its meaning, and whether it is part of a loop construct.</summary>
public sealed class PreprocessorMacro
{
    // syntax
    public required TextStream Identifier;
    public PreprocessorMacroParameter[] Parameters { get; } = new PreprocessorMacroParameter[Preprocessor.MaxPpMacroParameters];
    public int NoParameters;

    // meaning
    public TextStream[] Lines { get; } = new TextStream[Preprocessor.MaxPpMacroLines];
    public int NoLines;
    public required PreprocessorExpander Expander;

    // loop construct if any
    /// <summary>True for e.g. <c>repeat-block</c> or <c>repeat-span</c>.</summary>
    public bool BeginsLoop;

    /// <summary>True for e.g. <c>end-repeat-block</c>.</summary>
    public bool EndsLoop;

    /// <summary>For example, <c>repeat</c>.</summary>
    public TextStream? LoopName;

    /// <summary>True for e.g. <c>end-repeat-span</c> or <c>repeat-span</c>.</summary>
    public bool Span;

    // textual behaviour
    public bool SuppressNewlineAfterExpanding = true;
    public bool SuppressWhitespaceWhenExpanding = true;
}

/// <summary>A parameter of a macro, such as <c>in: IN</c> or the optional <c>?towards: WAY</c>.</summary>
public sealed class PreprocessorMacroParameter
{
    public required TextStream Name;
    public required TextStream DefinitionToken;
    public bool Optional;
}

/// <summary>A simple, general-purpose preprocessor for text files, expanding macros and performing repetitions.</summary>
public static class Preprocessor
{
    public const uint ProtectedOpenBracePpchar = 0x25A0;
    public const uint ProtectedCloseBracePpchar = 0x25A1;
    public const uint ProtectedBlankPpchar = 0x25A2;

    public const int MaxPreprocessorLoopDepth = 8;
    public const int MaxPpMacroParameters = 8;
    public const int MaxPpMacroLines = 128;

    /// <summary>
    /// Preprocesses <paramref name="prototype"/> into file <paramref name="file"/>
    /// (or standard output if it is null), returning the errors found.
    /// </summary>
    public static List<PreprocessorError> Preprocess(FoundationModule f, Filename prototype, Filename? file,
        TextStream? header, List<PreprocessorMacro>? specialMacros, object? specifics, uint commentChar,
        TextEncoding encoding)
    {
        TextStream? output;
        if (file is null) output = f.StdOut;
        else
        {
            output = Streams.OpenToFile(f, file, encoding);
            if (output is null) f.Errors.FatalWithFile("unable to write tangled file", file);
        }
        f.WriteTo(output, "%S", header);

        var pps = new PreprocessorState(f);
        pps.GlobalVariables = NewVariableSet(null);
        pps.StackFrame = pps.GlobalVariables;
        pps.KnownMacros = ListOfReservedMacros(f, specialMacros);
        pps.Specifics = specifics;
        pps.CommentCharacter = commentChar;
        TextFiles.Read(f, prototype, false, "can't open prototype file", true, ScanLine, null, pps);
        for (var i = 0; i < Str.Len(pps.Dest); i++)
        {
            var c = Str.GetAt(pps.Dest, i);
            if (c == ProtectedOpenBracePpchar) Streams.PutC('{', output);
            else if (c == ProtectedCloseBracePpchar) Streams.PutC('}', output);
            else if (c != ProtectedBlankPpchar) Streams.PutC(c, output);
        }
        if (file is not null) Streams.Close(output);
        return pps.Errors;
    }

    public static void SetLoopVarName(PreprocessorLoop loop, TextStream? name) =>
        loop.LoopVarName = Str.Duplicate(name);

    public static void AddLoopIteration(PreprocessorLoop loop, TextStream? value) =>
        loop.Iterations.Add(Str.Duplicate(value));

    /// <summary>Handles one line of the prototype, or of a file or macro body spliced into it.</summary>
    public static void ScanLine(TextStream line, TextFilePosition? tfp, PreprocessorState pps)
    {
        // Skip comments.
        for (var p = 0; p < Str.Len(line); p++)
        {
            var c = Str.GetAt(line, p);
            if (c == pps.CommentCharacter) return;
            if (!Characters.IsWhitespace(c)) break;
        }

        // Make backslash literals safe.
        for (var i = 0; i < Str.Len(line); i++)
        {
            var c = Str.GetAt(line, i);
            if (c == '\\')
            {
                var d = Str.GetAt(line, i + 1);
                switch (d)
                {
                    case '{':
                        Str.PutAt(line, i, ProtectedOpenBracePpchar);
                        Str.PutAt(line, i + 1, ProtectedBlankPpchar);
                        break;
                    case '}':
                        Str.PutAt(line, i, ProtectedCloseBracePpchar);
                        Str.PutAt(line, i + 1, ProtectedBlankPpchar);
                        break;
                    case '\\':
                        Str.PutAt(line, i + 1, ProtectedBlankPpchar);
                        break;
                    case 'n':
                        Str.PutAt(line, i, '\n');
                        Str.PutAt(line, i + 1, ProtectedBlankPpchar);
                        break;
                    case 't':
                        Str.PutAt(line, i, '\t');
                        Str.PutAt(line, i + 1, ProtectedBlankPpchar);
                        break;
                    case ' ': case '\t': case '\n': case '\r': case 0: break;
                    default:
                        Error(pps, tfp, Str.Literal("backslash '\\' must be followed by 'n', 't', '{', '}' or '\\'"));
                        break;
                }
            }
        }

        // Deal with textual definitions of new macros.
        var mr = new MatchResults();
        if (Regexp.Match(mr, line, " *{define: *(%C+) *} *"))
        {
            // Begin a bare definition.
            if (pps.Defining is not null)
                Error(pps, tfp, Str.Literal("nested definitions are not allowed"));
            pps.Defining = NewInternalMacro(pps.F, pps, pps.KnownMacros, mr.Exp[0], Str.New(), DefaultExpander, tfp);
            return;
        }
        if (Regexp.Match(mr, line, " *{define: *(%C+) (%c*)} *"))
        {
            // Begin a definition.
            if (pps.Defining is not null)
                Error(pps, tfp, Str.Literal("nested definitions are not allowed"));
            pps.Defining = NewInternalMacro(pps.F, pps, pps.KnownMacros, mr.Exp[0], mr.Exp[1], DefaultExpander, tfp);
            return;
        }
        if (Regexp.Match(mr, line, " *{end-define} *"))
        {
            // End a definition.
            if (pps.Defining is null)
                Error(pps, tfp, Str.Literal("{end-define} without {define: ...}"));
            pps.Defining = null;
            return;
        }
        if (pps.Defining is not null)
        {
            // Continue a definition.
            AddLineToMacro(pps, pps.Defining, line, tfp);
            return;
        }

        Expand(line, tfp, pps);

        // Sometimes, but only sometimes, output a newline.
        if (!pps.SuppressNewline)
        {
            if (Str.Len(line) == 0)
            {
                if (!pps.LastLineWasBlank) Streams.PutC('\n', pps.Dest);
                pps.LastLineWasBlank = true;
            }
            else
            {
                pps.LastLineWasBlank = false;
                Streams.PutC('\n', pps.Dest);
            }
        }
        pps.SuppressNewline = false;
    }

    /// <summary>
    /// Expands material containing no newlines: everything passes straight through
    /// except braced matter, which is a variable or a macro.
    /// </summary>
    public static void Expand(TextStream? text, TextFilePosition? tfp, PreprocessorState pps)
    {
        var beforeMatter = Str.New();
        var bracedMatter = Str.New();
        var afterMatter = Str.New();
        var bl = 0;
        var afterTimes = false;
        for (var i = 0; i < Str.Len(text); i++)
        {
            var c = Str.GetAt(text, i);
            if (afterTimes) Streams.PutC(c, afterMatter);
            else if (c == '{')
            {
                bl++;
                if (bl > 1) Streams.PutC(c, bracedMatter);
            }
            else if (c == '}')
            {
                bl--;
                if (bl == 0) afterTimes = true;
                else Streams.PutC(c, bracedMatter);
            }
            else
            {
                if (bl < 0) Error(pps, tfp, Str.Literal("too many '}'s"));
                if (bl == 0) Streams.PutC(c, beforeMatter);
                else Streams.PutC(c, bracedMatter);
            }
        }
        if (bl > 0) Error(pps, tfp, Str.Literal("too many '{'s"));
        if (afterTimes)
        {
            ExpandBracedMatter(pps, tfp, beforeMatter, bracedMatter, afterMatter);
        }
        else
        {
            pps.F.WriteTo(pps.Dest, "%S", text);
        }
    }

    private static void ExpandBracedMatter(PreprocessorState pps, TextFilePosition? tfp,
        TextStream beforeMatter, TextStream bracedMatter, TextStream afterMatter)
    {
        var f = pps.F;
        if (AcceptableVariableName(bracedMatter))
        {
            // Expand a variable name. Inside a loop, it passes through unexpanded, to be
            // expanded when the loop body is.
            Expand(beforeMatter, tfp, pps);
            if (pps.RepeatSp > 0)
            {
                f.WriteTo(pps.Dest, "{%S}", bracedMatter);
            }
            else
            {
                var var = FindVariable(bracedMatter, pps.StackFrame);
                if (var is not null)
                {
                    f.WriteTo(pps.Dest, "%S", ReadVariable(var));
                }
                else
                {
                    var erm = Str.New();
                    f.WriteTo(erm, "unknown variable '%S'", bracedMatter);
                    Error(pps, tfp, erm);
                }
            }
            Expand(afterMatter, tfp, pps);
            return;
        }

        var identifier = bracedMatter;
        TextStream? parameterSettings = null;
        var mr = new MatchResults();
        if (Regexp.Match(mr, identifier, "(%C+)(: %c*)"))
        {
            identifier = mr.Exp[0]!;
            parameterSettings = mr.Exp[1];
        }
        else if (Regexp.Match(mr, identifier, "(%C+) (%c*)"))
        {
            identifier = mr.Exp[0]!;
            parameterSettings = mr.Exp[1];
        }

        // Work out which macro identifier is meant by a loop name: for example,
        // "repeat" means "repeat-block" or "repeat-span".
        foreach (var loopMm in pps.KnownMacros)
            if (Str.Len(loopMm.LoopName) > 0)
            {
                if (Str.Eq(identifier, loopMm.LoopName))
                {
                    if (Str.IsWhitespace(afterMatter))
                    {
                        if (!loopMm.Span && loopMm.BeginsLoop)
                            identifier = loopMm.Identifier;
                    }
                    else
                    {
                        if (loopMm.Span && loopMm.BeginsLoop)
                            identifier = loopMm.Identifier;
                    }
                }
                var endName = Str.New();
                f.WriteTo(endName, "end-%S", loopMm.LoopName);
                if (Str.Eq(identifier, endName))
                {
                    if (pps.RepeatSp > 0 && pps.RepeatData[pps.RepeatSp - 1].RepeatIsBlock)
                    {
                        if (!loopMm.Span && loopMm.EndsLoop)
                            identifier = loopMm.Identifier;
                    }
                    else
                    {
                        if (loopMm.Span && loopMm.EndsLoop)
                            identifier = loopMm.Identifier;
                    }
                }
            }

        var mm = FindMacro(pps.KnownMacros, identifier);
        if (mm is null)
        {
            var erm = Str.New();
            f.WriteTo(erm, "unknown macro '%S'", identifier);
            Error(pps, tfp, erm);
            return;
        }

        // Expand a macro. Inside the body of a loop, macros pass through unexpanded,
        // except for the end of the loop itself; loop openings are counted, though.
        if (mm.SuppressWhitespaceWhenExpanding)
        {
            while (Characters.IsWhitespace(Str.GetLastChar(beforeMatter)))
                Str.DeleteLastCharacter(beforeMatter);
            while (Characters.IsWhitespace(Str.GetFirstChar(afterMatter)))
                Str.DeleteFirstCharacter(afterMatter);
        }
        Expand(beforeMatter, tfp, pps);
        var divertIfRepeating = true;
        if (mm.BeginsLoop)
        {
            pps.ShadowSp++;
        }
        if (mm.EndsLoop)
        {
            pps.ShadowSp--;
            if (pps.ShadowSp == 0) divertIfRepeating = false;
        }

        if (divertIfRepeating && pps.RepeatSp > 0)
        {
            f.WriteTo(pps.Dest, "{%S}", bracedMatter);
        }
        else
        {
            DefinitelyExpandMacro(pps, tfp, mm, parameterSettings);
            if (mm.SuppressNewlineAfterExpanding) pps.SuppressNewline = true;
        }
        Expand(afterMatter, tfp, pps);
    }

    private static void DefinitelyExpandMacro(PreprocessorState pps, TextFilePosition? tfp,
        PreprocessorMacro mm, TextStream? parameterSettings)
    {
        var f = pps.F;
        var parameterValues = new TextStream?[MaxPpMacroParameters];

        // Parse the parameters supplied. Their values are themselves expanded first.
        var mr = new MatchResults();
        while (Regexp.Match(mr, parameterSettings, " *(%C*): *(%c*)"))
        {
            var setting = mr.Exp[0];
            var value = mr.Exp[1];
            TextStream? remainder = null;
            var mr3 = new MatchResults();
            if (Regexp.Match(mr3, value, "(%c+?) *(%C+:[^/]%c*)"))
            {
                value = mr3.Exp[0];
                remainder = mr3.Exp[1];
            }
            var found = false;
            for (var i = 0; i < mm.NoParameters; i++)
                if (Str.Eq(setting, mm.Parameters[i].Name))
                {
                    found = true;
                    parameterValues[i] = Str.New();
                    var saved = pps.Dest;
                    pps.Dest = parameterValues[i]!;
                    Expand(value, tfp, pps);
                    pps.Dest = saved;
                }
            if (!found)
            {
                var erm = Str.New();
                f.WriteTo(erm, "unknown parameter '%S:' of '%S'", setting, mm.Identifier);
                Error(pps, tfp, erm);
            }
            Str.Clear(parameterSettings);
            Str.Copy(parameterSettings, remainder);
        }
        if (!Str.IsWhitespace(parameterSettings))
            Error(pps, tfp, Str.Literal("parameter list is malformed"));

        // Check that all compulsory parameters have been supplied.
        for (var i = 0; i < mm.NoParameters; i++)
            if (parameterValues[i] is null)
                if (!mm.Parameters[i].Optional)
                {
                    var erm = Str.New();
                    f.WriteTo(erm, "compulsory parameter '%S:' of '%S' not given",
                        mm.Parameters[i].Name, mm.Identifier);
                    Error(pps, tfp, erm);
                }

        PreprocessorLoop? loop = null;
        if (mm.BeginsLoop)
        {
            // Initialise repetition data for the loop.
            if (pps.RepeatSp >= MaxPreprocessorLoopDepth)
            {
                Error(pps, tfp, Str.Literal("repetition too deep"));
            }
            else
            {
                loop = pps.RepeatData[pps.RepeatSp++];
                pps.ShadowSp = 1;
                SetLoopVarName(loop, Str.Literal("NAME"));
                loop.Iterations = [];
                loop.RepeatIsBlock = !mm.Span;
                loop.RepeatSavedDest = pps.Dest;
                pps.Dest = Str.New();
            }
        }

        mm.Expander(mm, pps, parameterValues, loop, tfp);
    }

    /// <summary>Records an error; with no preprocessor state, issues it at once.</summary>
    public static void Error(PreprocessorState? pps, TextFilePosition? tfp, TextStream text) =>
        Error(pps?.F, pps, tfp, text);

    private static void Error(FoundationModule? f, PreprocessorState? pps, TextFilePosition? tfp, TextStream text)
    {
        if (pps is not null)
        {
            pps.Errors.Add(new PreprocessorError { Message = Str.Duplicate(text), At = tfp?.Clone() });
        }
        else
        {
            f!.Errors.InTextFileS(text, tfp);
        }
    }

    /// <summary>Variable names consist of digits, capital letters and underscores.</summary>
    public static bool AcceptableVariableName(TextStream? name)
    {
        for (var i = 0; i < Str.Len(name); i++)
        {
            var c = Str.GetAt(name, i);
            if (c >= '0' && c <= '9') continue;
            if (c >= 'A' && c <= 'Z') continue;
            if (c == '_') continue;
            return false;
        }
        return true;
    }

    public static TextStream ReadVariable(PreprocessorVariable? var)
    {
        if (var is null) InternalErrorException.Raise("no such pp variable", "inweb/foundation-module/Chapter 4/Preprocessor.w", 514);
        return var!.Value;
    }

    public static void WriteVariable(PreprocessorVariable? var, TextStream? val)
    {
        if (var is null) InternalErrorException.Raise("no such pp variable", "inweb/foundation-module/Chapter 4/Preprocessor.w", 518);
        var!.Value = Str.Duplicate(val);
    }

    public static PreprocessorVariableSet NewVariableSet(PreprocessorVariableSet? outer) => new() { Outer = outer };

    public static PreprocessorVariable? FindVariableInOne(TextStream? name, PreprocessorVariableSet? set)
    {
        if (set is null) return null;
        foreach (var var in set.Variables)
            if (Str.Eq(name, var.Name))
                return var;
        return null;
    }

    public static PreprocessorVariable? FindVariable(TextStream? name, PreprocessorVariableSet? set)
    {
        while (set is not null)
        {
            var var = FindVariableInOne(name, set);
            if (var is not null) return var;
            set = set.Outer;
        }
        return null;
    }

    /// <summary>Creates a variable in the given set unless it already exists there (an outer set does not count).</summary>
    public static PreprocessorVariable EnsureVariable(TextStream? name, PreprocessorVariableSet? inSet)
    {
        if (inSet is null) InternalErrorException.Raise("variable without set", "inweb/foundation-module/Chapter 4/Preprocessor.w", 565);
        var var = FindVariableInOne(name, inSet);
        if (var is null)
        {
            var = new PreprocessorVariable { Name = Str.Duplicate(name) };
            WriteVariable(var, Str.Literal(""));
            inSet!.Variables.Add(var);
        }
        return var;
    }

    /// <summary>
    /// Creates a macro and adds it to <paramref name="l"/>. The parameter specification
    /// is as in a textual declaration, such as <c>in: IN ?towards: WAY</c>.
    /// </summary>
    public static PreprocessorMacro NewMacro(FoundationModule f, List<PreprocessorMacro> l, TextStream? name,
        TextStream? parameterSpecification, PreprocessorExpander expander, TextFilePosition? tfp) =>
        NewInternalMacro(f, null, l, name, parameterSpecification, expander, tfp);

    private static PreprocessorMacro NewInternalMacro(FoundationModule f, PreprocessorState? pps,
        List<PreprocessorMacro> l, TextStream? name, TextStream? parameterSpecification,
        PreprocessorExpander expander, TextFilePosition? tfp)
    {
        if (FindMacro(l, name) is not null)
            Error(f, pps, tfp, Str.Literal("a macro with this name already exists"));
        var newMacro = new PreprocessorMacro { Identifier = Str.Duplicate(name), Expander = expander };

        // Parse the parameter list.
        var spec = Str.Duplicate(parameterSpecification);
        var mr = new MatchResults();
        while (Regexp.Match(mr, spec, " *(%C*): *(%C+) *(%c*)"))
        {
            var parName = mr.Exp[0];
            var tokenName = mr.Exp[1];
            Str.Clear(spec);
            Str.Copy(spec, mr.Exp[2]);
            if (newMacro.NoParameters >= MaxPpMacroParameters)
            {
                Error(f, pps, tfp, Str.Literal("too many parameters in this definition"));
            }
            else
            {
                var newParameter = new PreprocessorMacroParameter
                {
                    Name = Str.Duplicate(parName),
                    DefinitionToken = Str.Duplicate(tokenName),
                };
                if (Str.GetFirstChar(newParameter.Name) == '?')
                {
                    newParameter.Optional = true;
                    Str.DeleteFirstCharacter(newParameter.Name);
                }
                newMacro.Parameters[newMacro.NoParameters++] = newParameter;
            }
        }
        if (!Str.IsWhitespace(spec))
            Error(f, pps, tfp, Str.Literal("parameter list for this definition is malformed"));
        l.Add(newMacro);
        return newMacro;
    }

    /// <summary>Adds a line to a macro's definition (which matters only if it uses <see cref="DefaultExpander"/>).</summary>
    public static void AddLineToMacro(PreprocessorState pps, PreprocessorMacro mm, TextStream? line, TextFilePosition? tfp)
    {
        if (mm.NoLines >= MaxPpMacroLines)
            Error(pps, tfp, Str.Literal("too many lines in this definition"));
        else
            mm.Lines[mm.NoLines++] = Str.Duplicate(line);
    }

    /// <summary>The built-in macros, <c>repeat</c> and <c>set</c>, followed by the special macros given.</summary>
    public static List<PreprocessorMacro> ListOfReservedMacros(FoundationModule f, List<PreprocessorMacro>? specialMacros)
    {
        var l = new List<PreprocessorMacro>();
        NewLoopMacro(f, l, Str.Literal("repeat"), Str.Literal("with: WITH in: IN"), RepeatExpander, null);
        NewMacro(f, l, Str.Literal("set"), Str.Literal("name: NAME value: VALUE"), SetExpander, null);
        if (specialMacros is not null) l.AddRange(specialMacros);
        return l;
    }

    public static void DoNotSuppressWhitespace(PreprocessorMacro mm)
    {
        mm.SuppressNewlineAfterExpanding = false;
        mm.SuppressWhitespaceWhenExpanding = false;
    }

    /// <summary>Creates the four macros of a loop construct: <c>NAME-block</c>, <c>end-NAME-block</c>, <c>NAME-span</c> and <c>end-NAME-span</c>.</summary>
    public static void NewLoopMacro(FoundationModule f, List<PreprocessorMacro> l, TextStream name,
        TextStream? parameterSpecification, PreprocessorExpander expander, TextFilePosition? tfp)
    {
        var subname = Str.New();

        f.WriteTo(subname, "%S-block", name);
        var mm = NewMacro(f, l, subname, parameterSpecification, expander, tfp);
        mm.BeginsLoop = true;
        mm.LoopName = Str.Duplicate(name);

        Str.Clear(subname);
        f.WriteTo(subname, "end-%S-block", name);
        mm = NewMacro(f, l, subname, null, EndLoopExpander, tfp);
        mm.EndsLoop = true;
        mm.LoopName = Str.Duplicate(name);

        Str.Clear(subname);
        f.WriteTo(subname, "%S-span", name);
        mm = NewMacro(f, l, subname, parameterSpecification, expander, tfp);
        mm.BeginsLoop = true;
        mm.LoopName = Str.Duplicate(name);
        mm.Span = true;
        DoNotSuppressWhitespace(mm);

        Str.Clear(subname);
        f.WriteTo(subname, "end-%S-span", name);
        mm = NewMacro(f, l, subname, null, EndLoopExpander, tfp);
        mm.EndsLoop = true;
        mm.LoopName = Str.Duplicate(name);
        mm.Span = true;
        DoNotSuppressWhitespace(mm);
    }

    public static PreprocessorMacro? FindMacro(List<PreprocessorMacro> l, TextStream? name)
    {
        foreach (var mm in l)
            if (Str.Eq(mm.Identifier, name))
                return mm;
        return null;
    }

    /// <summary>
    /// The expander for macros created by <c>{define: ...}</c>: runs the definition's
    /// lines through the scanner in a stack frame holding the parameters as variables.
    /// </summary>
    public static void DefaultExpander(PreprocessorMacro mm, PreprocessorState pps,
        TextStream?[] parameterValues, PreprocessorLoop? loop, TextFilePosition? tfp)
    {
        pps.StackFrame = NewVariableSet(pps.StackFrame);
        for (var i = 0; i < mm.NoParameters; i++)
        {
            var var = EnsureVariable(mm.Parameters[i].DefinitionToken, pps.StackFrame);
            WriteVariable(var, parameterValues[i]);
        }
        for (var i = 0; i < mm.NoLines; i++)
            ScanLine(mm.Lines[i], tfp, pps);
        pps.StackFrame = pps.StackFrame.Outer!;
    }

    public static void SetExpander(PreprocessorMacro mm, PreprocessorState pps,
        TextStream?[] parameterValues, PreprocessorLoop? loop, TextFilePosition? tfp)
    {
        var name = parameterValues[0];
        var value = parameterValues[1];

        if (!AcceptableVariableName(name))
            Error(pps, tfp, Str.Literal("improper variable name"));

        var var = EnsureVariable(name, pps.StackFrame);
        WriteVariable(var, value);
    }

    public static void RepeatExpander(PreprocessorMacro mm, PreprocessorState pps,
        TextStream?[] parameterValues, PreprocessorLoop? loop, TextFilePosition? tfp)
    {
        var with = parameterValues[0];
        var @in = parameterValues[1];
        SetLoopVarName(loop!, with);
        var mr = new MatchResults();
        while (Regexp.Match(mr, @in, "(%c*?),(%c*)"))
        {
            var v = mr.Exp[0];
            Str.TrimWhiteSpace(v);
            AddLoopIteration(loop!, v);
            Str.Clear(@in);
            Str.Copy(@in, mr.Exp[1]);
        }
        var value = @in;
        Str.TrimWhiteSpace(value);
        AddLoopIteration(loop!, value);
    }

    /// <summary>
    /// The expander for all loop ends: only here is the body of the loop expanded,
    /// once for each value of the loop variable.
    /// </summary>
    public static void EndLoopExpander(PreprocessorMacro mm, PreprocessorState pps,
        TextStream?[] parameterValues, PreprocessorLoop? unused, TextFilePosition? tfp)
    {
        pps.ShadowSp = 0;
        if (pps.RepeatSp == 0)
        {
            Error(pps, tfp, Str.Literal("{end-repeat} without {repeat}"));
            return;
        }
        var loop = pps.RepeatData[--pps.RepeatSp];
        var matter = pps.Dest;
        pps.Dest = loop.RepeatSavedDest!;
        pps.StackFrame = NewVariableSet(pps.StackFrame);
        var loopVar = EnsureVariable(loop.LoopVarName, pps.StackFrame);
        // A loop in the body reuses this slot, replacing its list of iterations but
        // leaving this one, which is still being iterated, unchanged.
        foreach (var value in loop.Iterations)
        {
            WriteVariable(loopVar, value);
            if (mm.Span)
            {
                Expand(matter, tfp, pps);
            }
            else
            {
                var line = Str.New();
                for (var i = 0; i < Str.Len(matter); i++)
                {
                    if (Str.GetAt(matter, i) == '\n')
                    {
                        ScanLine(line, tfp, pps);
                        Str.Clear(line);
                    }
                    else
                    {
                        Streams.PutC(Str.GetAt(matter, i), line);
                    }
                }
            }
        }
        pps.StackFrame = pps.StackFrame.Outer!;
    }
}
