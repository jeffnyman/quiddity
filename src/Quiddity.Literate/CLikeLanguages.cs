// Ported from inweb, literate module: Chapter 3/C-Like Languages.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>
/// Special features for the C family of languages (upstream's <c>CLike::</c>). Several of
/// these depend on code analysis, which the Inform tools never perform; as upstream, they
/// then do nothing (the classdef functions) or fail (those reading line analysis).
/// </summary>
public sealed class CLike(LiterateModule lit)
{
    public const int MaxConditionalCompilationStack = 8;
    public const int MaxArgLines = 32;

    private int ccSp;
    private readonly LsLine?[] ccStack = new LsLine?[MaxConditionalCompilationStack];

    private FoundationModule F => lit.Foundation;

    public void MakeCLike(ProgrammingLanguage pl)
    {
        pl.Methods.Add(LanguageMethods.ParseTypesPar, new ParseTypesMethod(ParseTypes));
        pl.Methods.Add(LanguageMethods.ParseFunctionsPar, new ParseFunctionsMethod(ParseFunctions));
        pl.Methods.Add(LanguageMethods.SubcategoriseLinePar, new SubcategoriseLineMethod(SubcategoriseLine));
        pl.Methods.Add(LanguageMethods.AdditionalEarlyMatterTan, new AdditionalEarlyMatterMethod(AdditionalEarlyMatter));
        pl.Methods.Add(LanguageMethods.AdditionalPredeclarationsTan, new AdditionalPredeclarationsMethod(AdditionalPredeclarations));
    }

    private static readonly string[] StructureModifierPatterns =
        ["(struct )(%C%c*)", "(signed )(%C%c*)", "(unsigned )(%C%c*)", "(short )(%C%c*)", "(long )(%C%c*)", "(static )(%C%c*)"];

    private static readonly string[] FunctionModifierPatterns =
        ["(signed )(%C%c*)", "(unsigned )(%C%c*)", "(short )(%C%c*)", "(long )(%C%c*)", "(static )(%C%c*)"];

    public void ParseTypes(ProgrammingLanguage self, LsWeb w)
    {
        LanguageType? currentStr = null;
        foreach (var (s, par, chunk, lst) in TangleTargets.WithinCode(w, TangleTargets.PrimaryTarget(w)))
        {
            var l = lst.AnalysisRef;
            var line = lst.Text;
            if (Str.Len(chunk.ExtractTo) == 0)
            {
                var mr = new MatchResults();
                if (Regexp.Match(mr, line, "typedef struct (%i+) *"))
                {
                    if (LiterateSource.ParContainsVeryEarlyCode(par) == false)
                        currentStr = lit.Functions.NewStruct(w, mr.Exp[0], s, par, lst);
                    ParagraphTags.Tag(par, Str.Literal("Structures"));
                }
                else if (Regexp.Match(mr, line, "typedef struct (%i+) %c*{%c*"))
                {
                    if (LiterateSource.ParContainsVeryEarlyCode(par) == false)
                        currentStr = lit.Functions.NewStruct(w, mr.Exp[0], s, par, lst);
                    ParagraphTags.Tag(par, Str.Literal("Structures"));
                }
                else if (Regexp.Match(mr, line, "classdef (%i+) *{%c*"))
                {
                    currentStr = lit.Functions.NewStruct(w, mr.Exp[0], s, par, lst);
                    ParagraphTags.Tag(par, Str.Literal("Structures"));
                    currentStr.Classdef = true;
                    DefineClassConstant(currentStr, mr.Exp[0], lst, s);
                }
                else if (Regexp.Match(mr, line, "classdef (%i+) in (%d+)s *{%c*"))
                {
                    currentStr = lit.Functions.NewStruct(w, mr.Exp[0], s, par, lst);
                    ParagraphTags.Tag(par, Str.Literal("Structures"));
                    currentStr.Classdef = true;
                    currentStr.AllocationSize = Str.Atoi(mr.Exp[1], 0);
                    DefineClassConstant(currentStr, mr.Exp[0], lst, s);
                }
                else if ((Str.GetFirstChar(line) == '}') && (currentStr is not null))
                {
                    currentStr.TypedefEnds = lst;
                    currentStr = null;
                }
                else if ((currentStr is not null) && (currentStr.TypedefEnds is null))
                {
                    WorkThroughStructureLine(currentStr, lst, s);
                }
                else if (Regexp.Match(mr, line, "typedef %c+") && (Regexp.Match(mr, line, "%c+##%c+") == false))
                {
                    if (LiterateSource.ParContainsVeryEarlyCode(par) == false)
                        l!.PartOfTypedef = true;
                }
            }
        }

        foreach (var current in CodeAnalysis.LanguageTypesList(w))
        {
            for (var lst = current.StructureHeaderAt; (lst is not null) && (lst != current.TypedefEnds); lst = lst.NextLine)
            {
                var mr = new MatchResults();
                if (Regexp.Match(mr, lst.Text, " struct (%i+) %i%c*"))
                {
                    var usedStructure = mr.Exp[0];
                    foreach (var str in CodeAnalysis.LanguageTypesList(w))
                        if ((str != current) && Str.Eq(usedStructure, str.StructureName))
                            current.Incorporates.Add(str);
                }
            }
        }
    }

    private void DefineClassConstant(LanguageType currentStr, TextStream? name, LsLine lst, LsSection s)
    {
        if (lit.Enumerations.Find(Str.Literal("CLASS")) is not null)
        {
            var symbol = Str.New();
            currentStr.IdVal = Str.New();
            F.WriteTo(symbol, "%S_CLASS", name);
            lit.Enumerations.Define(currentStr.IdVal, symbol, null, lst, s);
        }
    }

    private void WorkThroughStructureLine(LanguageType currentStr, LsLine lst, LsSection s)
    {
        var p = Str.New();
        Str.Copy(p, lst.Text);
        Str.TrimWhiteSpace(p);
        var mr = new MatchResults();
        var seekModifiers = true;
        while (seekModifiers)
        {
            seekModifiers = false;
            foreach (var pattern in StructureModifierPatterns)
                if (Regexp.Match(mr, p, pattern))
                {
                    Str.Copy(p, mr.Exp[1]);
                    seekModifiers = true;
                    break;
                }
        }
        var pos = Str.Start(p);
        if ((Str.Get(pos) != '{') && (Str.Get(pos) != '/'))
        {
            while ((Str.Get(pos) != 0) && (Characters.IsSpaceOrTab(Str.Get(pos)) == false))
                pos = Str.Forward(pos);
            while (Characters.IsSpaceOrTab(Str.Get(pos)) || (Str.Get(pos) == '*') ||
                (Str.Get(pos) == '(') || (Str.Get(pos) == ')'))
                pos = Str.Forward(pos);
            if (Str.InRange(pos))
            {
                var mr2 = new MatchResults();
                var elname = Str.New();
                Str.Substr(elname, pos, Str.End(p));
                if (Regexp.Match(mr2, elname, "(%i+)%c*")) Str.Copy(elname, mr2.Exp[0]);
                Functions.NewElement(currentStr, elname, lst, s);
            }
        }
    }

    public void DefineClassdefConstants(TextStream? output, TangleTarget target, ProgrammingLanguage lang, TangleDocket docket, LsWeb w)
    {
        if (w.AnalysisRef is not null)
            foreach (var currentStr in CodeAnalysis.LanguageTypesList(w))
                if (currentStr.Classdef)
                    F.WriteTo(output, "#define %S_CLASS %S\n", currentStr.StructureName, currentStr.IdVal);
    }

    public void DefineClassdefMacros(TextStream? output, TangleDocket docket, LsWeb w)
    {
        if (w.AnalysisRef is not null)
            foreach (var currentStr in CodeAnalysis.LanguageTypesList(w))
                if (currentStr.Classdef)
                {
                    if (currentStr.AllocationSize > 1)
                        F.WriteTo(output, "DECLARE_CLASS_ALLOCATED_IN_ARRAYS(%S, %d)\n",
                            currentStr.StructureName, currentStr.AllocationSize);
                    else
                        F.WriteTo(output, "DECLARE_CLASS(%S)\n", currentStr.StructureName);
                }
    }

    public void ParseFunctions(ProgrammingLanguage self, LsWeb w)
    {
        ccSp = 0;
        foreach (var (s, _, _, lst) in TangleTargets.WithinCode(w, TangleTargets.PrimaryTarget(w)))
        {
            var line = lst.Text;
            LookForConditionalCompilation(line, lst);
            LookForFunctionDefinition(line, lst, s);
        }
        if (ccSp > 0)
            lit.WebErrors.IssueAt(Str.Literal("program ended with conditional compilation open"), null);
    }

    private void LookForConditionalCompilation(TextStream line, LsLine lst)
    {
        var mr = new MatchResults();
        if (Regexp.Match(mr, line, " *#ifn*def %c+") || Regexp.Match(mr, line, " *#IFN*DEF %c+"))
        {
            if (ccSp >= MaxConditionalCompilationStack)
                lit.WebErrors.IssueAt(Str.Literal("conditional compilation too deeply nested"), lst);
            else
                ccStack[ccSp++] = lst;
        }
        if (Regexp.Match(mr, line, " *#endif *") || Regexp.Match(mr, line, " *#ENDIF *"))
        {
            if (ccSp <= 0)
                lit.WebErrors.IssueAt(Str.Literal("found #endif without #ifdef or #ifndef"), lst);
            else
                ccSp--;
        }
    }

    private void LookForFunctionDefinition(TextStream line, LsLine lst, LsSection s)
    {
        if (!Characters.IsSpaceOrTab(Str.GetFirstChar(line)))
        {
            var qualifiers = Str.New();
            var modified = Str.New();
            Str.Copy(modified, line);
            var seekModifiers = true;
            while (seekModifiers)
            {
                seekModifiers = false;
                var mrm = new MatchResults();
                foreach (var pattern in FunctionModifierPatterns)
                    if (Regexp.Match(mrm, modified, pattern))
                    {
                        Str.Concatenate(qualifiers, mrm.Exp[0]);
                        Str.Copy(modified, mrm.Exp[1]);
                        seekModifiers = true;
                        break;
                    }
            }
            var mr = new MatchResults();
            if (Regexp.Match(mr, modified, "(%i+) (%**)(%i+)%((%c*)"))
            {
                var ftype = Str.Duplicate(mr.Exp[0]);
                var asts = Str.Duplicate(mr.Exp[1]);
                var fname = Str.Duplicate(mr.Exp[2]);
                var arguments = Str.Duplicate(mr.Exp[3]);

                var aLst = lst;
                var argLc = 1;
                while ((aLst is not null) && (argLc <= MaxArgLines) && (Regexp.FindOpenBrace(arguments) == -1))
                {
                    if (aLst.NextLine is null)
                    {
                        var errMess = Str.New();
                        F.WriteTo(errMess, "Function '%S' has a malformed declaration", fname);
                        lit.WebErrors.IssueAt(errMess, lst);
                        break;
                    }
                    aLst = aLst.NextLine;
                    F.WriteTo(arguments, " %S", aLst.Text);
                    argLc++;
                }
                var n = Regexp.FindOpenBrace(arguments);
                if (n >= 0) Str.Truncate(arguments, n);

                var fn = lit.Functions.NewFunction(fname, lst, s);
                fn.FunctionArguments = Str.Duplicate(arguments);
                F.WriteTo(fn.FunctionType, "%S%S %S", qualifiers, ftype, asts);
                if (Str.EqWideString(fn.FunctionName, "isdigit")) fn.CallFreely = true;
                fn.NoConditionals = ccSp;
                for (var i = 0; i < ccSp; i++) fn.WithinConditionals[i] = ccStack[i];
            }
        }
    }

    private static readonly string[] AnsiLibs =
    [
        "assert.h", "ctype.h", "errno.h", "float.h", "limits.h", "locale.h", "math.h", "setjmp.h", "signal.h",
        "stdarg.h", "stddef.h", "stdio.h", "stdlib.h", "string.h", "time.h",
    ];

    public void SubcategoriseLine(ProgrammingLanguage self, LsLine lst)
    {
        var l = lst.AnalysisRef;
        var mr = new MatchResults();
        if (Regexp.Match(mr, lst.Text, "#include <(%C+)>%c*"))
        {
            var libraryFile = mr.Exp[0];
            foreach (var lib in AnsiLibs)
                if (Str.EqWideString(libraryFile, lib))
                    l!.CInclusion = true;
        }
    }

    public void AdditionalEarlyMatter(ProgrammingLanguage self, TextStream? output, LsWeb w, TangleTarget target, TangleDocket docket)
    {
        if (Conventions.GetIntFrom(docket.Conventions, Conventions.LibraryIncludesEarly) != 0)
        {
            foreach (var (_, _, _, lst) in TangleTargets.WithinCode(w, target))
            {
                var l = lst.AnalysisRef!;
                if (l.CInclusion)
                {
                    IfdefTags.OpenIfdefs(output, LiterateSource.ParOfLine(lst));
                    lit.Tangler.TangleLine(output, lst, docket);
                    lst.SuppressTangling = true;
                    F.WriteTo(output, "\n");
                    IfdefTags.CloseIfdefs(output, LiterateSource.ParOfLine(lst));
                }
            }
        }
    }

    public void AdditionalPredeclarations(ProgrammingLanguage self, TextStream? output, TangleDocket docket, LsWeb w)
    {
        if (Conventions.GetIntFrom(docket.Conventions, Conventions.TypedefStructsEarly) != 0)
        {
            foreach (var str in CodeAnalysis.LanguageTypesList(w)) str.Tangled = 0;
            foreach (var str in CodeAnalysis.LanguageTypesList(w)) TangleStructure(output, self, str);
        }
        if (Conventions.GetIntFrom(docket.Conventions, Conventions.TypedefsEarly) != 0)
        {
            foreach (var (_, _, _, lst) in TangleTargets.WithinCode(w, TangleTargets.PrimaryTarget(w)))
            {
                var l = lst.AnalysisRef!;
                var line = lst.Text;
                if (l.PartOfTypedef && (lst.SuppressTangling == false))
                {
                    IfdefTags.OpenIfdefs(output, LiterateSource.ParOfLine(lst));
                    lit.LanguageMethods.TangleLine(output, WebStructure.WebLanguage(w)!, line);
                    F.WriteTo(output, "\n");
                    IfdefTags.CloseIfdefs(output, LiterateSource.ParOfLine(lst));
                    lst.SuppressTangling = true;
                }
            }
        }
        if (Conventions.GetIntFrom(docket.Conventions, Conventions.FunctionPredeclarations) != 0)
            PredeclareFunctions(output, w);
    }

    private void PredeclareFunctions(TextStream? output, LsWeb w)
    {
        foreach (var (_, par, _, lst) in TangleTargets.WithinCode(w, TangleTargets.PrimaryTarget(w)))
        {
            var l = lst.AnalysisRef!;
            if (l.FunctionDefined is null) continue;
            if (LiterateSource.ParOfLine(lst) is null)
            {
                var errMess = Str.New();
                F.WriteTo(errMess, "Function '%S' seems outside of any paragraph", l.FunctionDefined.FunctionName);
                lit.WebErrors.IssueAt(errMess, lst);
                continue;
            }
            if (LiterateSource.ParContainsVeryEarlyCode(par) == false)
            {
                var fn = l.FunctionDefined;
                var toClose = 0;
                for (var i = 0; i < fn.NoConditionals; i++)
                {
                    var mr = new MatchResults();
                    if (!Regexp.Match(mr, fn.WithinConditionals[i]!.Text, "%c*inweb: always predeclare%c*"))
                    {
                        F.WriteTo(output, "%S\n", fn.WithinConditionals[i]!.Text);
                        toClose++;
                    }
                }
                IfdefTags.OpenIfdefs(output, LiterateSource.ParOfLine(lst));
                LanguageMethods.InsertLineMarker(output, WebStructure.WebLanguage(w)!, lst);
                F.WriteTo(output, "%S ", fn.FunctionType);
                lit.LanguageMethods.TangleLine(output, WebStructure.WebLanguage(w)!, fn.FunctionName);
                F.WriteTo(output, "(%S;\n", fn.FunctionArguments);
                IfdefTags.CloseIfdefs(output, LiterateSource.ParOfLine(lst));
                for (var i = 0; i < toClose; i++) F.WriteTo(output, "#endif\n");
            }
        }
    }

    /// <summary>Tangles a structure after any it incorporates; <c>Tangled</c> of -1 marks one in progress.</summary>
    public void TangleStructure(TextStream? output, ProgrammingLanguage self, LanguageType str)
    {
        if (str.Tangled != 0) return;
        str.Tangled = -1;
        foreach (var embodied in str.Incorporates) TangleStructure(output, self, embodied);
        str.Tangled = 1;
        IfdefTags.OpenIfdefs(output, LiterateSource.ParOfLine(str.StructureHeaderAt));
        LanguageMethods.InsertLineMarker(output, self, str.StructureHeaderAt!);
        for (var lst = str.StructureHeaderAt; lst is not null; lst = lst.NextLine)
        {
            lst.SuppressTangling = true;
            if (lst == str.StructureHeaderAt)
            {
                if (str.Classdef) F.WriteTo(output, "typedef struct %S {\n", str.StructureName);
                else F.WriteTo(output, "%S\n", lst.Text);
            }
            else if (lst == str.TypedefEnds)
            {
                if (str.Classdef)
                {
                    if (str.AllocationSize == 1) F.WriteTo(output, "\tCLASS_DEFINITION\n} %S;\n", str.StructureName);
                    else F.WriteTo(output, "} %S;\n", str.StructureName);
                }
                else F.WriteTo(output, "%S\n", lst.Text);
                break;
            }
            else
            {
                F.WriteTo(output, "%S\n", lst.Text);
            }
        }
        IfdefTags.CloseIfdefs(output, LiterateSource.ParOfLine(str.StructureHeaderAt));
    }
}
