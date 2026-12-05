// Ported from inweb, literate module: Chapter 3/InC Support.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>A Preform nonterminal defined in an InC web (upstream's <c>preform_nonterminal</c>).</summary>
public sealed class PreformNonterminal
{
    public TextStream NtName = Str.New();
    public TextStream UnangledName = Str.New();
    public TextStream AsCIdentifier = Str.New();
    public bool AsFunction;
    public bool Voracious;
    public int MinWordCount;
    public int MaxWordCount;
    public bool TakesPointerResult;
    public LsSection? WhereDefined;
    public PreformNonterminal? NextPntAlphabetically;
}

/// <summary>Upstream's <c>nonterminal_variable</c>.</summary>
public sealed class NonterminalVariable
{
    public TextStream NtvName = Str.New();
    public TextStream NtvType = Str.New();
    public TextStream NtvIdentifier = Str.New();
}

/// <summary>An I-literal such as <c>I"quartz"</c> (upstream's <c>text_literal</c>).</summary>
public sealed class TextLiteral
{
    public int AllocationId;
    public TextStream TlIdentifier = Str.New();
    public TextStream TlContent = Str.New();
}

/// <summary>
/// InC, the extension of C used by Inform's own source (upstream's <c>InCSupport::</c>).
/// The Inform tools never tangle InC, and the parsing method that would prepare for it
/// needs code analysis, which they never perform; this is ported for completeness of the
/// methods attached to the InC language. The two weaving methods are not ported.
/// </summary>
public sealed class InCSupport(LiterateModule lit)
{
    public const int NotANonterminal = -4;
    public const int AFlexibleNonterminal = -3;
    public const int AVoraciousNonterminal = -2;
    public const int AGrammarNonterminal = -1;
    public const int InfiniteWordCount = 1000000000;
    public const int MaxPreformResultClauses = 10;

    /// <summary>Upstream's <c>alphabetical_list_of_nonterminals</c>.</summary>
    public PreformNonterminal? AlphabeticalListOfNonterminals { get; private set; }

    public List<PreformNonterminal> Nonterminals { get; } = [];

    public List<NonterminalVariable> NonterminalVariables { get; } = [];

    public List<TextLiteral> TextLiterals { get; } = [];

    private FoundationModule F => lit.Foundation;

    public void AddFeatures(ProgrammingLanguage pl)
    {
        pl.Methods.Add(LanguageMethods.FurtherParsingPar, new FurtherParsingMethod(FurtherParsing));
        pl.Methods.Add(LanguageMethods.AdditionalPredeclarationsTan, new AdditionalPredeclarationsMethod(AdditionalPredeclarations));
        pl.Methods.Add(LanguageMethods.TangleExtraLineTan, new TangleExtraLineMethod(InsertInTangle));
        pl.Methods.Add(LanguageMethods.TangleLineUnusuallyTan, new TangleLineUnusuallyMethod(TangleLine));
        pl.Methods.Add(LanguageMethods.GnabehsTan, new GnabehsMethod(Gnabehs));
        pl.Methods.Add(LanguageMethods.AdditionalTanglingTan, new AdditionalTanglingMethod(AdditionalTangling));
        pl.Methods.Add(LanguageMethods.AnalysisAna, new AnalysisMethod(AnalyseCode));
        pl.Methods.Add(LanguageMethods.ShareElementAna, new ShareElementMethod(ShareElement));
    }

    public void FurtherParsing(ProgrammingLanguage self, LsWeb w, bool weaving)
    {
        LsChunk? chunk = null;
        foreach (var (s, par, _, lst) in TangleTargets.WithinCodeAndDefinitions(w, TangleTargets.PrimaryTarget(w)))
        {
            var l = lst.AnalysisRef;
            var line = CodeExcerpts.LineCode(lst);
            DetectPreformGrammar(l, line, lst, s, par);
            if (weaving == false)
            {
                if ((chunk is null) || (chunk != lst.OwningChunk))
                {
                    chunk = lst.OwningChunk!;
                    if (chunk.Holon is not null)
                        foreach (var hs in chunk.Holon.CorrespondingChunk.CodeExcerpt!.SpliceList)
                            if (hs.Type == CodeExcerpts.CodeSplice)
                                DetectILiterals(hs.Texts[0]);
                }
                if (chunk.Holon is null) DetectILiterals(line);
            }
        }
    }

    private void DetectPreformGrammar(LsLineAnalysis? l, TextStream? line, LsLine lst, LsSection s, LsParagraph par)
    {
        var form = NotANonterminal;
        var pntname = Str.New();
        var header = Str.New();
        var mr = new MatchResults();
        if (Regexp.Match(mr, line, "(<%p+>) ::=%c*"))
        {
            form = AGrammarNonterminal;
            Str.Copy(pntname, mr.Exp[0]);
            Str.Copy(header, mr.Exp[0]);
            ParseGrammarLines(lst, par);
        }
        else if (Regexp.Match(mr, line, "((<%p+>) internal %?) {%c*"))
        {
            form = AVoraciousNonterminal;
            Str.Copy(pntname, mr.Exp[1]);
            Str.Copy(header, mr.Exp[0]);
            lst.SuppressTangling = true;
        }
        else if (Regexp.Match(mr, line, "((<%p+>) internal) {%c*"))
        {
            form = AFlexibleNonterminal;
            Str.Copy(pntname, mr.Exp[1]);
            Str.Copy(header, mr.Exp[0]);
            lst.SuppressTangling = true;
        }
        else if (Regexp.Match(mr, line, "((<%p+>) internal (%d+)) {%c*"))
        {
            form = Str.Atoi(mr.Exp[2], 0);
            Str.Copy(pntname, mr.Exp[1]);
            Str.Copy(header, mr.Exp[0]);
            lst.SuppressTangling = true;
        }
        if (form != NotANonterminal) RecordNonterminal(l, lst, s, par, form, pntname, header);
    }

    private void RecordNonterminal(LsLineAnalysis? l, LsLine lst, LsSection s, LsParagraph par, int form,
        TextStream pntname, TextStream header)
    {
        var pnt = new PreformNonterminal
        {
            WhereDefined = s,
            NtName = Str.Duplicate(pntname),
            UnangledName = Str.Duplicate(pntname),
            AsCIdentifier = Str.Duplicate(pntname),
            NextPntAlphabetically = null,
        };
        Nonterminals.Add(pnt);

        var mr = new MatchResults();
        if (Regexp.Match(mr, pntname, "%<(%c*)%>")) pnt.UnangledName = Str.Duplicate(mr.Exp[0]);

        Str.DeleteFirstCharacter(pnt.AsCIdentifier);
        for (var pos = Str.Start(pnt.AsCIdentifier); Str.InRange(pos); pos = Str.Forward(pos))
        {
            if (Str.Get(pos) == '-') Str.Put(pos, '_');
            if (Str.Get(pos) == '>')
            {
                Str.Put(pos, 0);
                break;
            }
        }
        F.WriteTo(pnt.AsCIdentifier, "_NTM");

        pnt.Voracious = form == AVoraciousNonterminal;
        pnt.AsFunction = form != AGrammarNonterminal;
        pnt.TakesPointerResult = false;
        if (Regexp.Match(mr, pnt.NtName, "<k-%c+")) pnt.TakesPointerResult = true;
        if (Regexp.Match(mr, pnt.NtName, "<s-%c+")) pnt.TakesPointerResult = true;
        int min = 1, max = form;
        if (form < 0) max = InfiniteWordCount;
        if (max == 0) min = 0;
        else if (max != InfiniteWordCount) min = max;
        pnt.MinWordCount = min;
        pnt.MaxWordCount = max;

        if (AlphabeticalListOfNonterminals is null) AlphabeticalListOfNonterminals = pnt;
        else
        {
            var placed = false;
            PreformNonterminal? last = null;
            for (var seq = AlphabeticalListOfNonterminals; seq is not null; seq = seq.NextPntAlphabetically)
            {
                if (Str.Cmp(pntname, seq.NtName) < 0)
                {
                    if (seq == AlphabeticalListOfNonterminals)
                    {
                        pnt.NextPntAlphabetically = AlphabeticalListOfNonterminals;
                        AlphabeticalListOfNonterminals = pnt;
                    }
                    else
                    {
                        last!.NextPntAlphabetically = pnt;
                        pnt.NextPntAlphabetically = seq;
                    }
                    placed = true;
                    break;
                }
                last = seq;
            }
            if (placed == false) last!.NextPntAlphabetically = pnt;
        }

        l!.PreformNonterminalDefined = pnt;
        ParagraphTags.TagWithCaption(par, Str.Literal("Preform"), null);
        lst.Classification.Operand1 = Str.Duplicate(header);
    }

    private void ParseGrammarLines(LsLine lst, LsParagraph par)
    {
        ParagraphTags.Tag(par, Str.Literal("Preform"));
        for (var aLst = lst; aLst is not null; aLst = aLst.NextLine)
        {
            var al = aLst.AnalysisRef;
            if (Regexp.StringIsWhiteSpace(aLst.Text)) break;
            al!.PreformGrammar = true;
            aLst.SuppressTangling = true;
            var mr = new MatchResults();
            if (Regexp.Match(mr, aLst.Text, "(%c+?) ==> (%c*)"))
            {
                aLst.Classification.Operand1 = Str.Duplicate(mr.Exp[0]);
                aLst.Classification.Operand2 = Str.Duplicate(mr.Exp[1]);
            }
            else
            {
                aLst.Classification.Operand1 = aLst.Text;
                aLst.Classification.Operand2 = Str.New();
            }
            var mrc = new MatchResults();
            if (Regexp.Match(mrc, aLst.Classification.Operand1, "(%c*)%/%*%c*%*%/ *"))
                aLst.Classification.Operand1 = Str.Duplicate(mrc.Exp[0]);

            var toScan = Str.New();
            Str.Copy(toScan, aLst.Classification.Operand2);
            var mrv = new MatchResults();
            while (Regexp.Match(mrv, toScan, "%c*?<<(%P+?)>> =(%c*)"))
            {
                var varGiven = Str.New();
                Str.Copy(varGiven, mrv.Exp[0]);
                var typeGiven = Str.New();
                F.WriteTo(typeGiven, "int");
                Str.Copy(toScan, mrv.Exp[1]);
                if (Regexp.Match(mrv, varGiven, "(%p+):%p+"))
                {
                    Str.Clear(typeGiven);
                    F.WriteTo(typeGiven, "%S *", mrv.Exp[0]);
                }
                NonterminalVariable? ntv = null;
                foreach (var candidate in NonterminalVariables)
                    if (Str.Eq(candidate.NtvName, varGiven))
                    {
                        ntv = candidate;
                        break;
                    }
                if (ntv is null)
                {
                    ntv = new NonterminalVariable { NtvName = Str.Duplicate(varGiven), NtvType = Str.Duplicate(typeGiven) };
                    NonterminalVariables.Add(ntv);
                    for (var p = Str.Start(varGiven); Str.InRange(p); p = Str.Forward(p))
                        if ((Str.Get(p) == '-') || (Str.Get(p) == ':'))
                            Str.Put(p, '_');
                    ntv.NtvIdentifier = Str.New();
                    F.WriteTo(ntv.NtvIdentifier, "%S_NTMV", varGiven);
                }
            }
        }
    }

    public void DetectILiterals(TextStream? line)
    {
        var quoted = false;
        for (var i = 0; i < Str.Len(line); i++)
        {
            if (Str.GetAt(line, i) == '"')
                if ((Str.GetAt(line, i - 1) != '\\') &&
                    ((Str.GetAt(line, i - 1) != '\'') || (Str.GetAt(line, i + 1) != '\'')))
                    quoted = !quoted;
            if ((quoted == false) && (Str.GetAt(line, i) == 'I') && (Str.GetAt(line, i + 1) == '"'))
            {
                var literal = Str.New();
                var iWas = i;
                var ended = false;
                i += 2;
                while (Str.GetAt(line, i) != 0)
                {
                    if (Str.GetAt(line, i) == '"')
                    {
                        ended = true;
                        break;
                    }
                    Streams.PutC(Str.GetAt(line, i++), literal);
                }
                if (ended)
                {
                    var tl = new TextLiteral { AllocationId = TextLiterals.Count };
                    TextLiterals.Add(tl);
                    tl.TlIdentifier = Str.New();
                    F.WriteTo(tl.TlIdentifier, "TL_IS_%d", tl.AllocationId);
                    tl.TlContent = Str.Duplicate(literal);
                    var before = Str.New();
                    var after = Str.New();
                    Str.Copy(before, line);
                    Str.Truncate(before, iWas);
                    Str.CopyTail(after, line, i + 1);
                    Str.Clear(line);
                    F.WriteTo(line, "%S%S", before, tl.TlIdentifier);
                    i = Str.Len(line);
                    F.WriteTo(line, "%S", after);
                }
            }
        }
    }

    public void AdditionalPredeclarations(ProgrammingLanguage self, TextStream? output, TangleDocket docket, LsWeb w)
    {
        foreach (var (_, _, _, lst) in TangleTargets.WithinCode(w, TangleTargets.PrimaryTarget(w)))
        {
            var l = lst.AnalysisRef!;
            if (l.PreformNonterminalDefined is not null)
            {
                var pnt = l.PreformNonterminalDefined;
                LanguageMethods.InsertLineMarker(output, WebStructure.WebLanguage(w)!, lst);
                F.WriteTo(output, "nonterminal *%S = NULL;\n", pnt.AsCIdentifier);
            }
        }
        foreach (var ntv in NonterminalVariables)
            F.WriteTo(output, "%S %S = %s;\n", ntv.NtvType, ntv.NtvIdentifier,
                Str.EqWideString(ntv.NtvType, "int") ? "0" : "NULL");
        F.WriteTo(output, "void Inweb_InC_register_nonterminals(void);\n");
        foreach (var tl in TextLiterals)
            F.WriteTo(output, "text_stream *%S = NULL;\n", tl.TlIdentifier);
        F.WriteTo(output, "void Inweb_InC_register_I_literals(void);\n");
    }

    public void Gnabehs(ProgrammingLanguage self, TextStream? output, LsWeb w)
    {
        F.WriteTo(output, "void Inweb_InC_register_nonterminals(void) {\n");
        foreach (var (_, _, _, lst) in TangleTargets.WithinCode(w, TangleTargets.PrimaryTarget(w)))
        {
            var l = lst.AnalysisRef!;
            if (l.PreformNonterminalDefined is not null)
            {
                var pnt = l.PreformNonterminalDefined;
                LanguageMethods.InsertLineMarker(output, WebStructure.WebLanguage(w)!, lst);
                if (pnt.AsFunction)
                {
                    F.WriteTo(output, "\tINTERNAL_NONTERMINAL(U\"%S\", %S, %d, %d);\n",
                        pnt.NtName, pnt.AsCIdentifier, pnt.MinWordCount, pnt.MaxWordCount);
                    F.WriteTo(output, "\t%S->voracious = %d;\n", pnt.AsCIdentifier, pnt.Voracious ? 1 : 0);
                }
                else
                {
                    F.WriteTo(output, "\tREGISTER_NONTERMINAL(U\"%S\", %S);\n", pnt.NtName, pnt.AsCIdentifier);
                }
            }
        }
        F.WriteTo(output, "}\n");
        F.WriteTo(output, "void Inweb_InC_register_I_literals(void) {\n");
        Streams.Indent(output);
        foreach (var tl in TextLiterals)
            F.WriteTo(output, "%S = Str::literal(U\"%S\");\n", tl.TlIdentifier, tl.TlContent);
        Streams.Outdent(output);
        F.WriteTo(output, "}\n");
    }

    public void InsertInTangle(ProgrammingLanguage self, TextStream? output, ref bool didInsert, LsLine lst, TangleDocket docket)
    {
        var l = lst.AnalysisRef!;
        if (l.PreformNonterminalDefined is not null)
        {
            var pnt = l.PreformNonterminalDefined;
            if (pnt.AsFunction)
            {
                F.WriteTo(output, "int %SR(wording W, int *X, void **XP) {\n", pnt.AsCIdentifier);
            }
            else
            {
                F.WriteTo(output, "int %SC(int *X, void **XP, int *R, void **RP, wording *FW, wording W) {\n", pnt.AsCIdentifier);
                CompileCompositorBody(output, lst, pnt, docket);
                F.WriteTo(output, "}\n");
            }
            didInsert = true;
        }
    }

    private void CompileCompositorBody(TextStream? output, LsLine lst, PreformNonterminal pnt, TangleDocket docket)
    {
        var needsCollation = false;
        for (var aLst = lst.NextLine; (aLst is not null) && aLst.AnalysisRef!.PreformGrammar; aLst = aLst.NextLine)
            if (Str.Len(aLst.Classification.Operand2) > 0)
                needsCollation = true;
        if (needsCollation)
        {
            F.WriteTo(output, "\tswitch(R[0]) {\n");
            var c = 0;
            for (var aLst = lst.NextLine; (aLst is not null) && aLst.AnalysisRef!.PreformGrammar; aLst = aLst.NextLine, c++)
            {
                var formula = aLst.Classification.Operand2;
                if (Str.Len(formula) > 0)
                {
                    LanguageMethods.InsertLineMarker(output,
                        WebStructure.SectionLanguage(LiterateSource.SectionOfLine(aLst)!)!, aLst);
                    F.WriteTo(output, "\t\tcase %d: ", c);
                    var mr = new MatchResults();
                    if (Regexp.Match(mr, formula, "{ *(%c*?) *} *(%c*)"))
                    {
                        var rewritten = Str.New();
                        F.WriteTo(rewritten, "==");
                        F.WriteTo(rewritten, "> { %S }", mr.Exp[0]);
                        TangleLineInner(output, aLst, pnt, rewritten);
                        ExpandFormula(output, aLst, pnt, mr.Exp[1], docket);
                    }
                    else
                    {
                        if (!Regexp.Match(mr, formula, "@<%c*"))
                        {
                            if (pnt.TakesPointerResult) F.WriteTo(output, "*XP = ");
                            else F.WriteTo(output, "*X = ");
                        }
                        ExpandFormula(output, aLst, pnt, formula, docket);
                    }
                    F.WriteTo(output, ";\n");
                    F.WriteTo(output, "#pragma clang diagnostic push\n");
                    F.WriteTo(output, "#pragma clang diagnostic ignored \"-Wunreachable-code\"\n");
                    F.WriteTo(output, "break;\n");
                    F.WriteTo(output, "#pragma clang diagnostic pop\n");
                }
            }
            F.WriteTo(output, "\t\tdefault: *X = R[0]; break;\n");
            F.WriteTo(output, "\t}\n");
        }
        else
        {
            F.WriteTo(output, "\t*X = R[0];\n");
        }
        F.WriteTo(output, "\treturn TRUE;\n");
    }

    public void ExpandFormula(TextStream? output, LsLine? aLst, PreformNonterminal? pnt, TextStream? formula, TangleDocket? docket)
    {
        var expanded = Str.New();
        for (var i = 0; i < Str.Len(formula); i++)
        {
            if ((Str.GetAt(formula, i) == 'W') && (Str.GetAt(formula, i + 1) == 'R') && (Str.GetAt(formula, i + 2) == '[') &&
                Characters.IsDigit(Str.GetAt(formula, i + 3)) && (Str.GetAt(formula, i + 4) == ']'))
            {
                if (pnt is null)
                {
                    lit.WebErrors.IssueAt(Str.Literal("'WR[...]' notation unavailable"), aLst);
                    if (aLst is null) F.WriteTo(F.StdErr, "%S\n", formula);
                }
                else
                {
                    F.WriteTo(expanded, "%S->range_result[%c]", pnt.AsCIdentifier, Str.GetAt(formula, i + 3));
                }
                i += 4;
            }
            else
            {
                Streams.PutC(Str.GetAt(formula, i), expanded);
            }
        }
        if (docket is not null) lit.Tangler.TangleLiterateCodeFragment(output, expanded, docket, aLst);
        else TangleLineInner(output, aLst, pnt, expanded);
    }

    public int TangleLine(ProgrammingLanguage self, TextStream? output, TextStream? original)
    {
        TangleLineInner(output, null, null, original);
        return 1;
    }

    public void TangleLineInner(TextStream? output, LsLine? aLst, PreformNonterminal? pnt, TextStream? original)
    {
        var fcallPos = -1;
        for (var i = 0; i < Str.Len(original); i++)
        {
            if ((i > 0) && (Str.GetAt(original, i) == ':') && (Str.GetAt(original, i + 1) == ':') &&
                Characters.IsAlpha(Str.GetAt(original, i + 2)) && Characters.IsAlnum(Str.GetAt(original, i - 1)))
            {
                F.WriteTo(output, "__");
                i++;
                continue;
            }
            if ((Str.GetAt(original, i) == '=') && (Str.GetAt(original, i + 1) == '=') && (Str.GetAt(original, i + 2) == '>') &&
                (Str.GetAt(original, i + 3) == ' ') && (Str.GetAt(original, i + 4) == '{'))
            {
                i = AssignPreformResults(output, aLst, pnt, original, i);
                continue;
            }
            if (Str.GetAt(original, i) == '<')
            {
                if (Str.GetAt(original, i + 1) == '<')
                {
                    var mr = new MatchResults();
                    var checkThis = Str.New();
                    Str.Substr(checkThis, Str.At(original, i), Str.End(original));
                    if (Regexp.Match(mr, checkThis, "<<(%P+)>>%c*"))
                    {
                        var putative = mr.Exp[0];
                        var pvIdentifier = NonterminalVariableIdentifier(putative);
                        if (pvIdentifier is not null)
                        {
                            F.WriteTo(output, "%S", pvIdentifier);
                            i += Str.Len(putative) + 3;
                            continue;
                        }
                    }
                }
                else
                {
                    var mr = new MatchResults();
                    var checkThis = Str.New();
                    Str.Substr(checkThis, Str.At(original, i), Str.End(original));
                    if (Regexp.Match(mr, checkThis, "(<%p+>)%c*"))
                    {
                        var putative = mr.Exp[0];
                        var found = NonterminalByName(putative);
                        if (found is not null)
                        {
                            i += Str.Len(putative) - 1;
                            if (Str.GetAt(original, i + 1) == '(')
                            {
                                for (int j = i + 2, bl = 1; (Str.GetAt(original, j) != 0) && (bl > 0); j++)
                                {
                                    if (Str.GetAt(original, j) == '(') bl++;
                                    if (Str.GetAt(original, j) == ')')
                                    {
                                        bl--;
                                        if (bl == 0) fcallPos = j;
                                    }
                                }
                                F.WriteTo(output, "Preform__parse_nt_against_word_range(");
                            }
                            F.WriteTo(output, "%S", found.AsCIdentifier);
                            if (fcallPos >= 0)
                            {
                                F.WriteTo(output, ", ");
                                i++;
                            }
                            continue;
                        }
                    }
                }
            }
            if (i == fcallPos)
            {
                fcallPos = -1;
                F.WriteTo(output, ", NULL, NULL");
            }
            Streams.PutC(Str.GetAt(original, i), output);
        }
    }

    /// <summary>Upstream's handling of <c>==&gt; { A, B }</c>; returns the new value of the scan position.</summary>
    private int AssignPreformResults(TextStream? output, LsLine? aLst, PreformNonterminal? pnt, TextStream? original, int i)
    {
        var err = false;
        var clause = new TextStream?[MaxPreformResultClauses];
        var clauses = 1;
        clause[0] = Str.New();
        var bl = 0;
        for (var j = i + 5; j < Str.Len(original); j++)
        {
            var c = Str.GetAt(original, j);
            if ((c == ',') && (bl == 0))
            {
                if (clauses >= MaxPreformResultClauses) err = true;
                else
                {
                    clause[clauses] = Str.New();
                    clauses++;
                }
                continue;
            }
            if ((c == '}') && (bl == 0))
            {
                i = j;
                break;
            }
            switch (c)
            {
                case '(':
                    bl++;
                    break;
                case ')':
                    bl--;
                    if (bl < 0) err = true;
                    break;
            }
            Streams.PutC(c, clause[clauses - 1]);
        }
        if (bl != 0) err = true;
        for (var c = 0; c < clauses; c++) Str.TrimWhiteSpace(clause[c]);

        var extra = Str.New();
        if (clauses == 1)
        {
            if (Str.Eq(clause[0], Str.Literal("fail")))
            {
                clause[1] = Str.New();
                clauses = 2;
                F.WriteTo(extra, "return FAIL_NONTERMINAL;");
                Str.Clear(clause[0]);
                F.WriteTo(clause[0], "-");
                F.WriteTo(clause[1], "-");
            }
            else if (Str.Eq(clause[0], Str.Literal("fail production")))
            {
                clause[1] = Str.New();
                clauses = 2;
                F.WriteTo(extra, "return FALSE;");
                Str.Clear(clause[0]);
                F.WriteTo(clause[0], "-");
                F.WriteTo(clause[1], "-");
            }
            else if (Str.Eq(clause[0], Str.Literal("fail nonterminal")))
            {
                clause[1] = Str.New();
                clauses = 2;
                F.WriteTo(extra, "return FALSE;");
                Str.Clear(clause[0]);
                F.WriteTo(clause[0], "-");
                F.WriteTo(clause[1], "-");
            }
            else if (Str.PrefixEq(clause[0], Str.Literal("advance "), 8))
            {
                clause[1] = Str.New();
                clauses = 2;
                F.WriteTo(extra, "return FAIL_NONTERMINAL + ");
                Str.Substr(extra, Str.At(clause[0], 8), Str.End(clause[0]));
                F.WriteTo(extra, ";");
                Str.Clear(clause[0]);
                F.WriteTo(clause[0], "0");
                F.WriteTo(clause[1], "NULL");
            }
            else if (Str.PrefixEq(clause[0], Str.Literal("pass "), 5))
            {
                clause[1] = Str.New();
                clauses = 2;
                var from = Str.New();
                Str.Substr(from, Str.At(clause[0], 5), Str.End(clause[0]));
                Str.Clear(clause[0]);
                F.WriteTo(clause[0], "R[%S]", from);
                F.WriteTo(clause[1], "RP[%S]", from);
            }
            else if (Str.Eq(clause[0], Str.Literal("lookahead")))
            {
                clause[1] = Str.New();
                clauses = 2;
                Str.Clear(clause[0]);
                F.WriteTo(clause[0], "0");
                F.WriteTo(clause[1], "NULL");
                F.WriteTo(extra, "return preform_lookahead_mode;");
            }
        }
        if (clauses < 2) err = true;
        if (err == false)
        {
            for (var c = 0; c < clauses; c++)
            {
                if (Str.Ne(clause[c], Str.Literal("-")))
                {
                    switch (c)
                    {
                        case 0:
                            F.WriteTo(output, "*X = ");
                            ExpandFormula(output, aLst, pnt, clause[c], null);
                            F.WriteTo(output, ";");
                            break;
                        case 1:
                            F.WriteTo(output, "*XP = ");
                            ExpandFormula(output, aLst, pnt, clause[c], null);
                            F.WriteTo(output, ";");
                            break;
                        default:
                            {
                                var mr = new MatchResults();
                                if (Regexp.Match(mr, clause[c], "<<(%P+)>> = *(%c*)"))
                                {
                                    var putative = mr.Exp[0];
                                    var pvIdentifier = NonterminalVariableIdentifier(putative);
                                    if (pvIdentifier is not null)
                                    {
                                        F.WriteTo(output, "%S = ", pvIdentifier);
                                        ExpandFormula(output, aLst, pnt, mr.Exp[1], null);
                                        F.WriteTo(output, ";");
                                    }
                                    else err = true;
                                }
                                else err = true;
                                break;
                            }
                    }
                }
            }
            if (Str.Ne(extra, Str.Literal("-")))
                ExpandFormula(output, aLst, pnt, extra, null);
        }
        if (err)
        {
            lit.WebErrors.IssueAt(Str.Literal("malformed '{ , }' formula"), aLst);
            if (aLst is null) F.WriteTo(F.StdErr, "%S\n", original);
        }
        return i;
    }

    public PreformNonterminal? NonterminalByName(TextStream? name)
    {
        foreach (var pnt in Nonterminals)
            if (Str.Eq(name, pnt.NtName))
                return pnt;
        return null;
    }

    public TextStream? NonterminalVariableIdentifier(TextStream? name)
    {
        if (Str.EqWideString(name, "r")) return Str.Literal("most_recent_result");
        if (Str.EqWideString(name, "rp")) return Str.Literal("most_recent_result_p");
        foreach (var ntv in NonterminalVariables)
            if (Str.Eq(ntv.NtvName, name))
                return ntv.NtvIdentifier;
        return null;
    }

    public void AdditionalTangling(ProgrammingLanguage self, LsWeb w, TangleTarget target)
    {
        if (Nonterminals.Count > 0)
        {
            var p = lit.WebStructure.TangledFolder(w);
            var syntax = Filenames.In(p, Str.Literal("Syntax.preform"));
            var output = Streams.OpenToFile(F, syntax, TextEncoding.IsoLatin1);
            if (output is null)
                F.Errors.FatalWithFile("unable to write Preform file", syntax);
            F.WriteTo(F.StdOut, "Writing Preform syntax to: %/f\n", syntax);
            F.WriteTo(output, "[Preform syntax generated by inweb: do not edit.]\n\n");
            if (Bibliographic.DataExists(w, Str.Literal("Preform Language")))
                F.WriteTo(output, "language %S\n", Bibliographic.GetDatum(w, Str.Literal("Preform Language")));
            foreach (var (_, _, _, lst) in TangleTargets.WithinCode(w, TangleTargets.PrimaryTarget(w)))
            {
                var l = lst.AnalysisRef!;
                if (l.PreformNonterminalDefined is not null)
                {
                    var pnt = l.PreformNonterminalDefined;
                    if (pnt.AsFunction) F.WriteTo(output, "\n%S internal\n", pnt.NtName);
                    else F.WriteTo(output, "\n%S ::=\n", lst.Classification.Operand1);
                    for (var aLst = lst.NextLine; (aLst is not null) && aLst.AnalysisRef!.PreformGrammar; aLst = aLst.NextLine)
                    {
                        F.WriteTo(output, "%S", aLst.Classification.Operand1);
                        var mr = new MatchResults();
                        if (Regexp.Match(mr, lst.Classification.Operand2, "%c+Issue (%c+) problem%c+"))
                            F.WriteTo(output, "[issues %S]", mr.Exp[0]);
                        F.WriteTo(output, "\n");
                    }
                }
            }
            Streams.Close(output);
        }
    }

    public void AnalyseCode(ProgrammingLanguage self, LsWeb w)
    {
        foreach (var pnt in Nonterminals)
            CodeAnalysis.FindHashEntryForSection(pnt.WhereDefined, pnt.UnangledName, true);
    }

    public int ShareElement(ProgrammingLanguage self, TextStream? elname)
    {
        if (Str.EqWideString(elname, "word_ref1")) return 1;
        if (Str.EqWideString(elname, "word_ref2")) return 1;
        if (Str.EqWideString(elname, "next")) return 1;
        if (Str.EqWideString(elname, "down")) return 1;
        if (Str.EqWideString(elname, "allocation_id")) return 1;
        if (Str.EqWideString(elname, "method_set")) return 1;
        return 0;
    }
}
