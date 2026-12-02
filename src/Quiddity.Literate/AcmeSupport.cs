// Ported from inweb, literate module: Chapter 3/ACME Support.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>
/// Fallback methods for languages declared in WCL (upstream's <c>ACMESupport::</c>): what
/// a language does when it provides nothing more specific.
/// </summary>
public sealed class AcmeSupport(LiterateModule lit)
{
    private FoundationModule F => lit.Foundation;

    public void AddFallbacks(ProgrammingLanguage pl)
    {
        var m = pl.Methods;
        if (m.Provided(LanguageMethods.ParseTypesPar) == false)
            m.Add(LanguageMethods.ParseTypesPar, new ParseTypesMethod(ParseTypes));
        if (m.Provided(LanguageMethods.ParseFunctionsPar) == false)
            m.Add(LanguageMethods.ParseFunctionsPar, new ParseFunctionsMethod(ParseFunctions));
        if (m.Provided(LanguageMethods.AnalysisAna) == false)
            m.Add(LanguageMethods.AnalysisAna, new AnalysisMethod(AnalyseCode));
        if (m.Provided(LanguageMethods.PostAnalysisAna) == false)
            m.Add(LanguageMethods.PostAnalysisAna, new AnalysisMethod(PostAnalysis));
        if (m.Provided(LanguageMethods.ParseCommentTan) == false)
            m.Add(LanguageMethods.ParseCommentTan, new ParseCommentMethod(Painter.ParseComment));
        if (m.Provided(LanguageMethods.CommentTan) == false)
            m.Add(LanguageMethods.CommentTan, new CommentMethod(Comment));
        if (m.Provided(LanguageMethods.ShebangTan) == false)
            m.Add(LanguageMethods.ShebangTan, new ShebangMethod(Shebang));
        if (m.Provided(LanguageMethods.BeforeHolonExpansionTan) == false)
            m.Add(LanguageMethods.BeforeHolonExpansionTan, new HolonExpansionMethod(BeforeHolonExpansion));
        if (m.Provided(LanguageMethods.AfterHolonExpansionTan) == false)
            m.Add(LanguageMethods.AfterHolonExpansionTan, new HolonExpansionMethod(AfterHolonExpansion));
        if (m.Provided(LanguageMethods.StartDefnTan) == false)
            m.Add(LanguageMethods.StartDefnTan, new StartDefinitionMethod(StartDefinition));
        if (m.Provided(LanguageMethods.ProlongDefnTan) == false)
            m.Add(LanguageMethods.ProlongDefnTan, new ProlongDefinitionMethod(ProlongDefinition));
        if (m.Provided(LanguageMethods.EndDefnTan) == false)
            m.Add(LanguageMethods.EndDefnTan, new EndDefinitionMethod(EndDefinition));
        if (m.Provided(LanguageMethods.OpenIfdefTan) == false)
            m.Add(LanguageMethods.OpenIfdefTan, new IfdefMethod(I6OpenIfdef));
        if (m.Provided(LanguageMethods.CloseIfdefTan) == false)
            m.Add(LanguageMethods.CloseIfdefTan, new IfdefMethod(I6CloseIfdef));
        if (m.Provided(LanguageMethods.InsertLineMarkerTan) == false)
            m.Add(LanguageMethods.InsertLineMarkerTan, new InsertLineMarkerMethod(InsertLineMarker));
        if (m.Provided(LanguageMethods.BeginWeaveWea) == false)
            m.Add(LanguageMethods.BeginWeaveWea, new BeginWeaveMethod(BeginWeave));
        if (m.Provided(LanguageMethods.ResetSyntaxColouringWea) == false)
            m.Add(LanguageMethods.ResetSyntaxColouringWea, new ResetSyntaxColouringMethod(ResetSyntaxColouring));
        if (m.Provided(LanguageMethods.SyntaxColourWea) == false)
            m.Add(LanguageMethods.SyntaxColourWea, new SyntaxColourMethod(SyntaxColour));
    }

    /// <summary>Expands a prototype such as a language's line-marker text, with <c>%S</c>, <c>%d</c> and <c>%f</c> escapes.</summary>
    public void Expand(TextStream? output, TextStream? prototype, TextStream? s, int n, Filename? file)
    {
        if (Str.Len(prototype) > 0)
        {
            for (var i = 0; i < Str.Len(prototype); i++)
            {
                var c = Str.GetAt(prototype, i);
                if ((c == '%') && (Str.GetAt(prototype, i + 1) == 'S') && (s is not null))
                {
                    F.WriteTo(output, "%S", s);
                    i++;
                }
                else if ((c == '%') && (Str.GetAt(prototype, i + 1) == 'd') && (n >= 0))
                {
                    F.WriteTo(output, "%d", n);
                    i++;
                }
                else if ((c == '%') && (Str.GetAt(prototype, i + 1) == 'f') && (file is not null))
                {
                    F.WriteTo(output, "%/f", file);
                    i++;
                }
                else
                {
                    Streams.PutC(c, output);
                }
            }
        }
    }

    public void Shebang(ProgrammingLanguage pl, TextStream? output, LsWeb? w, TangleTarget? target) =>
        Expand(output, pl.Shebang, null, -1, null);

    public void BeforeHolonExpansion(ProgrammingLanguage pl, TangleDocket docket, TextStream? output, LsParagraph? par)
    {
        var prefix = Conventions.GetTextualFrom(docket.Conventions, Conventions.TangledBetween);
        if (Str.Len(prefix) > 0) Expand(output, prefix, null, -1, null);
    }

    public void AfterHolonExpansion(ProgrammingLanguage pl, TangleDocket docket, TextStream? output, LsParagraph? par)
    {
        var suffix = Conventions.GetTextual2From(docket.Conventions, Conventions.TangledBetween);
        if (Str.Len(suffix) > 0) Expand(output, suffix, null, -1, null);
    }

    public int StartDefinition(ProgrammingLanguage pl, TextStream? output, TextStream? term, LsCodeExcerpt? body,
        LsSection? s, LsLine? lst, TangleDocket docket)
    {
        if (LanguageMethods.SupportsDefinitions(pl))
        {
            var header = Str.New();
            Expand(header, pl.StartDefinition, term, -1, null);
            lit.Tangler.TangleCodeExcerpt(output, header, body, pl.EndDefinition, Str.Literal("\\"), docket, Str.Literal("    "));
            F.WriteTo(output, "\n");
            return 1;
        }
        return 0;
    }

    public int ProlongDefinition(ProgrammingLanguage pl, TextStream? output, TextStream? more, LsSection? s, LsLine? lst,
        TangleDocket docket)
    {
        if (LanguageMethods.SupportsDefinitions(pl))
        {
            Expand(output, pl.ProlongDefinition, null, -1, null);
            lit.Tangler.TangleLiterateCodeFragment(output, more, docket, lst);
            return 1;
        }
        return 0;
    }

    public int EndDefinition(ProgrammingLanguage pl, TextStream? output, LsSection? s, LsLine? lst, TangleDocket docket)
    {
        if (LanguageMethods.SupportsDefinitions(pl))
        {
            Expand(output, pl.EndDefinition, null, -1, null);
            return 1;
        }
        return 0;
    }

    public void I6OpenIfdef(ProgrammingLanguage pl, TextStream? output, TextStream? symbol, bool sense)
    {
        if (sense) Expand(output, pl.StartIfdef, symbol, -1, null);
        else Expand(output, pl.StartIfndef, symbol, -1, null);
    }

    public void I6CloseIfdef(ProgrammingLanguage pl, TextStream? output, TextStream? symbol, bool sense)
    {
        if (sense) Expand(output, pl.EndIfdef, symbol, -1, null);
        else Expand(output, pl.EndIfndef, symbol, -1, null);
    }

    public void InsertLineMarker(ProgrammingLanguage pl, TextStream? output, LsLine lst) =>
        Expand(output, pl.LineMarker, null, lst.Origin.LineCount, lst.Origin.TextFileFilename);

    public void Comment(ProgrammingLanguage pl, TextStream? output, TextStream? comment)
    {
        if (Str.Len(pl.MultilineCommentOpen) > 0)
        {
            Expand(output, pl.MultilineCommentOpen, null, -1, null);
            F.WriteTo(output, " %S ", comment);
            Expand(output, pl.MultilineCommentClose, null, -1, null);
            F.WriteTo(output, "\n");
        }
        else if (Str.Len(pl.LineComment) > 0)
        {
            Expand(output, pl.LineComment, null, -1, null);
            F.WriteTo(output, " %S\n", comment);
        }
        else if (Str.Len(pl.WholeLineComment) > 0)
        {
            Expand(output, pl.WholeLineComment, null, -1, null);
            F.WriteTo(output, " %S\n", comment);
        }
    }

    public void ParseTypes(ProgrammingLanguage self, LsWeb w)
    {
        if (Languages.NonemptyRegexpSet(WebStructure.WebLanguage(w)!.TypeNotation))
        {
            foreach (var (s, _, _, lst) in TangleTargets.WithinCode(w, TangleTargets.PrimaryTarget(w)))
            {
                if (WebStructure.SectionLanguage(s) == WebStructure.WebLanguage(w))
                {
                    var line = lst.Classification.Operand1;
                    var mr = new MatchResults();
                    if (Languages.MatchRegexpSet(mr, line, WebStructure.WebLanguage(w)!.TypeNotation))
                        CodeAnalysis.MarkReservedWordAtLine(lst, mr.Exp[0], (int)Painter.TypeColour);
                }
            }
        }
    }

    public void ParseFunctions(ProgrammingLanguage self, LsWeb w)
    {
        if (Languages.NonemptyRegexpSet(WebStructure.WebLanguage(w)!.FunctionNotation))
        {
            foreach (var (s, _, _, lst) in TangleTargets.WithinCode(w, TangleTargets.PrimaryTarget(w)))
            {
                if (WebStructure.SectionLanguage(s) == WebStructure.WebLanguage(w))
                {
                    var line = lst.Classification.Operand1;
                    var mr = new MatchResults();
                    if (Languages.MatchRegexpSet(mr, line, WebStructure.SectionLanguage(s)!.FunctionNotation))
                        lit.Functions.NewFunction(mr.Exp[0], lst, s);
                }
            }
        }
    }

    public void PostAnalysis(ProgrammingLanguage self, LsWeb w)
    {
        var checkNamespaces = Conventions.GetInt(w, Conventions.NamespacesEnforced);
        foreach (var fn in CodeAnalysis.LanguageFunctionsList(w))
        {
            var hte = CodeAnalysis.FindHashEntryForSection(fn.FunctionSection, fn.FunctionName, false);
            if (hte is not null)
                foreach (var hteu in hte.Usages)
                    if (((hteu.FormOfUsage & CodeAnalysis.FcallUsage) != 0) || fn.WithinNamespace)
                        if (LiterateSource.SectionOfPar(hteu.UsageRecordedAt) != fn.FunctionSection)
                            fn.CalledFromOtherSections = true;
            if ((fn.WithinNamespace != fn.CalledFromOtherSections) && (checkNamespaces != 0) && (fn.CallFreely == false))
            {
                if (fn.WithinNamespace)
                    lit.WebErrors.IssueAt(
                        Str.Literal("Being internally called, this function mustn't belong to a :: namespace"),
                        fn.FunctionHeaderAt);
                else
                    lit.WebErrors.IssueAt(
                        Str.Literal("Being externally called, this function must belong to a :: namespace"),
                        fn.FunctionHeaderAt);
            }
        }
    }

    public void AnalyseCode(ProgrammingLanguage self, LsWeb w)
    {
        foreach (var fn in CodeAnalysis.LanguageFunctionsList(w))
            CodeAnalysis.FindHashEntryForSection(fn.FunctionSection, fn.FunctionName, true);
        foreach (var str in CodeAnalysis.LanguageTypesList(w))
            foreach (var elt in str.Elements)
                if (elt.AllowSharing == false)
                    CodeAnalysis.FindHashEntryForSection(elt.ElementCreatedAt, elt.ElementName, true);
    }

    public void BeginWeave(ProgrammingLanguage pl, LsSection s, object? wv)
    {
        foreach (var rw in pl.ReservedWords)
            CodeAnalysis.MarkReservedWordForSection(s, rw.Word, rw.Colour);
    }

    public void ResetSyntaxColouring(ProgrammingLanguage pl) => Painter.ResetSyntaxColouring(lit.PainterState, pl);

    public int SyntaxColour(ProgrammingLanguage pl, object? wv, LsLine lst, TextStream? matter, TextStream colouring)
    {
        var s = LiterateSource.SectionOfLine(lst)!;
        var ht = TangleTargets.OfSection(s).Symbols;
        if (pl != WebStructure.SectionLanguage(s)) ht = pl.BuiltInKeywords;
        return Painter.SyntaxColour(lit.PainterState, pl, ht, matter, colouring, false, true) ? 1 : 0;
    }
}
