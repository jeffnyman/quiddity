// Ported from inweb, literate module: Chapter 3/Language Methods.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

// The method types a programming language can provide (upstream's *_MTID method IDs).
// As upstream, each method receives the language as its first argument.

public delegate void ParseTypesMethod(ProgrammingLanguage self, LsWeb w);

public delegate void ParseFunctionsMethod(ProgrammingLanguage self, LsWeb w);

public delegate void FurtherParsingMethod(ProgrammingLanguage self, LsWeb w, bool weaving);

public delegate void SubcategoriseLineMethod(ProgrammingLanguage self, LsLine lst);

public delegate int ParseCommentMethod(ProgrammingLanguage self, TextStream? line, TextStream before, TextStream within);

public delegate void ShebangMethod(ProgrammingLanguage self, TextStream? output, LsWeb? w, TangleTarget? target);

public delegate void AdditionalEarlyMatterMethod(ProgrammingLanguage self, TextStream? output, LsWeb w, TangleTarget target, TangleDocket docket);

public delegate int StartDefinitionMethod(ProgrammingLanguage self, TextStream? output, TextStream? term, LsCodeExcerpt? body,
    LsSection? s, LsLine? lst, TangleDocket docket);

public delegate int ProlongDefinitionMethod(ProgrammingLanguage self, TextStream? output, TextStream? more, LsSection? s,
    LsLine? lst, TangleDocket docket);

public delegate int EndDefinitionMethod(ProgrammingLanguage self, TextStream? output, LsSection? s, LsLine? lst, TangleDocket docket);

public delegate void AdditionalPredeclarationsMethod(ProgrammingLanguage self, TextStream? output, TangleDocket docket, LsWeb w);

public delegate int TangleCommandMethod(ProgrammingLanguage self, TextStream? output, TextStream? data);

public delegate void TangleExtraLineMethod(ProgrammingLanguage self, TextStream? output, ref bool didInsert, LsLine lst, TangleDocket docket);

public delegate void InsertLineMarkerMethod(ProgrammingLanguage self, TextStream? output, LsLine lst);

public delegate void HolonExpansionMethod(ProgrammingLanguage self, TangleDocket docket, TextStream? output, LsParagraph? par);

public delegate void IfdefMethod(ProgrammingLanguage self, TextStream? output, TextStream? symbol, bool sense);

public delegate void CommentMethod(ProgrammingLanguage self, TextStream? output, TextStream? comment);

public delegate int TangleLineUnusuallyMethod(ProgrammingLanguage self, TextStream? output, TextStream? original);

public delegate void GnabehsMethod(ProgrammingLanguage self, TextStream? output, LsWeb w);

public delegate void AdditionalTanglingMethod(ProgrammingLanguage self, LsWeb w, TangleTarget target);

/// <summary>Upstream's <c>BEGIN_WEAVE_WEA_MTID</c>; the weave order is opaque here, since weaving is not ported.</summary>
public delegate void BeginWeaveMethod(ProgrammingLanguage self, LsSection s, object? wv);

public delegate void ResetSyntaxColouringMethod(ProgrammingLanguage self);

/// <summary>Upstream's <c>SYNTAX_COLOUR_WEA_MTID</c>; the weave order is opaque here, since weaving is not ported.</summary>
public delegate int SyntaxColourMethod(ProgrammingLanguage self, object? wv, LsLine lst, TextStream? matter, TextStream colouring);

public delegate void AnalysisMethod(ProgrammingLanguage self, LsWeb w);

public delegate int ShareElementMethod(ProgrammingLanguage self, TextStream? elementName);

/// <summary>
/// Calling the methods of a programming language (upstream's <c>LanguageMethods::</c>):
/// each language may provide any of these, and ACME fallbacks are supplied for most.
/// The weaving methods <c>SKIP_IN_WEAVING_WEA_MTID</c> and <c>WEAVE_CODE_LINE_WEA_MTID</c>
/// are not ported, since nothing reachable from the Inform tools weaves.
/// </summary>
public sealed class LanguageMethods(LiterateModule lit)
{
    public const int ParseTypesPar = 1;
    public const int ParseFunctionsPar = 2;
    public const int FurtherParsingPar = 3;
    public const int SubcategoriseLinePar = 4;
    public const int ParseCommentTan = 5;
    public const int ShebangTan = 6;
    public const int AdditionalEarlyMatterTan = 7;
    public const int StartDefnTan = 8;
    public const int ProlongDefnTan = 9;
    public const int EndDefnTan = 10;
    public const int AdditionalPredeclarationsTan = 11;
    public const int TangleCommandTan = 12;
    public const int TangleExtraLineTan = 13;
    public const int InsertLineMarkerTan = 14;
    public const int BeforeHolonExpansionTan = 15;
    public const int AfterHolonExpansionTan = 16;
    public const int OpenIfdefTan = 17;
    public const int CloseIfdefTan = 18;
    public const int CommentTan = 19;
    public const int TangleLineUnusuallyTan = 20;
    public const int GnabehsTan = 21;
    public const int AdditionalTanglingTan = 22;
    public const int BeginWeaveWea = 23;
    public const int SkipInWeavingWea = 24;
    public const int ResetSyntaxColouringWea = 25;
    public const int SyntaxColourWea = 26;
    public const int WeaveCodeLineWea = 27;
    public const int AnalysisAna = 28;
    public const int PostAnalysisAna = 29;
    public const int ShareElementAna = 30;

    public static void ParseTypes(LsWeb w, ProgrammingLanguage pl) =>
        pl.Methods.VoidCall<ParseTypesMethod>(ParseTypesPar, m => m(pl, w));

    public static void ParseFunctions(LsWeb w, ProgrammingLanguage pl) =>
        pl.Methods.VoidCall<ParseFunctionsMethod>(ParseFunctionsPar, m => m(pl, w));

    public static void FurtherParsing(LsWeb w, ProgrammingLanguage pl, bool weaving) =>
        pl.Methods.VoidCall<FurtherParsingMethod>(FurtherParsingPar, m => m(pl, w, weaving));

    public static void SubcategoriseLine(ProgrammingLanguage? pl, LsLine lst) =>
        pl!.Methods.VoidCall<SubcategoriseLineMethod>(SubcategoriseLinePar, m => m(pl, lst));

    public static void SubcategoriseLines(LsWeb w)
    {
        foreach (var c in w.Chapters)
            foreach (var s in c.Sections)
                for (var par = s.LiterateSource.FirstPar; par is not null; par = par.NextPar)
                    for (var chunk = par.FirstChunk; chunk is not null; chunk = chunk.NextChunk)
                        for (var lst = chunk.FirstLine; lst is not null; lst = lst.NextLine)
                            if (LiterateSource.IsCodeChunk(chunk))
                                SubcategoriseLine(WebStructure.SectionLanguage(s), lst);
    }

    public static bool ParseComment(ProgrammingLanguage pl, TextStream? line, TextStream before, TextStream within) =>
        pl.Methods.IntCall<ParseCommentMethod>(ParseCommentTan, m => m(pl, line, before, within)) != 0;

    public static void Shebang(TextStream? output, ProgrammingLanguage pl, LsWeb? w, TangleTarget? target) =>
        pl.Methods.VoidCall<ShebangMethod>(ShebangTan, m => m(pl, output, w, target));

    public static void AdditionalEarlyMatter(TextStream? output, ProgrammingLanguage pl, LsWeb w, TangleTarget target, TangleDocket docket) =>
        pl.Methods.VoidCall<AdditionalEarlyMatterMethod>(AdditionalEarlyMatterTan, m => m(pl, output, w, target, docket));

    public void StartDefinition(TextStream? output, ProgrammingLanguage pl, TextStream? term, LsCodeExcerpt? body,
        LsSection? s, LsLine? lst, TangleDocket docket)
    {
        var rv = pl.Methods.IntCall<StartDefinitionMethod>(StartDefnTan, m => m(pl, output, term, body, s, lst, docket));
        if (rv == 0)
            lit.WebErrors.IssueAt(Str.Literal("this programming language does not support defined constants"), lst);
    }

    public void ProlongDefinition(TextStream? output, ProgrammingLanguage pl, TextStream? more, LsSection? s, LsLine? lst,
        TangleDocket docket)
    {
        var rv = pl.Methods.IntCall<ProlongDefinitionMethod>(ProlongDefnTan, m => m(pl, output, more, s, lst, docket));
        if (rv == 0)
            lit.WebErrors.IssueAt(Str.Literal("this programming language does not support multiline @d"), lst);
    }

    public static void EndDefinition(TextStream? output, ProgrammingLanguage pl, LsSection? s, LsLine? lst, TangleDocket docket) =>
        pl.Methods.IntCall<EndDefinitionMethod>(EndDefnTan, m => m(pl, output, s, lst, docket));

    public static void AdditionalPredeclarations(TextStream? output, ProgrammingLanguage pl, TangleDocket docket, LsWeb w) =>
        pl.Methods.VoidCall<AdditionalPredeclarationsMethod>(AdditionalPredeclarationsTan, m => m(pl, output, docket, w));

    public static bool SpecialTangleCommand(TextStream? output, ProgrammingLanguage pl, TextStream? data) =>
        pl.Methods.IntCall<TangleCommandMethod>(TangleCommandTan, m => m(pl, output, data)) != 0;

    public static void InsertInTangle(TextStream? output, ref bool did, ProgrammingLanguage pl, LsLine lst, TangleDocket docket)
    {
        var result = did;
        pl.Methods.VoidCall<TangleExtraLineMethod>(TangleExtraLineTan, m => m(pl, output, ref result, lst, docket));
        did = result;
    }

    public static void InsertLineMarker(TextStream? output, ProgrammingLanguage pl, LsLine lst)
    {
        var over = WebStructure.LineLanguage(lst);
        if (over is not null) pl = over;
        pl.Methods.VoidCall<InsertLineMarkerMethod>(InsertLineMarkerTan, m => m(pl, output, lst));
    }

    public static void BeforeHolonExpansion(TextStream? output, ProgrammingLanguage pl, TangleDocket d, LsParagraph? par) =>
        pl.Methods.VoidCall<HolonExpansionMethod>(BeforeHolonExpansionTan, m => m(pl, d, output, par));

    public static void AfterHolonExpansion(TextStream? output, ProgrammingLanguage pl, TangleDocket d, LsParagraph? par) =>
        pl.Methods.VoidCall<HolonExpansionMethod>(AfterHolonExpansionTan, m => m(pl, d, output, par));

    public static void OpenIfdef(TextStream? output, ProgrammingLanguage? pl, TextStream? symbol, bool sense) =>
        pl!.Methods.VoidCall<IfdefMethod>(OpenIfdefTan, m => m(pl, output, symbol, sense));

    public static void CloseIfdef(TextStream? output, ProgrammingLanguage? pl, TextStream? symbol, bool sense) =>
        pl!.Methods.VoidCall<IfdefMethod>(CloseIfdefTan, m => m(pl, output, symbol, sense));

    public static void Comment(TextStream? output, ProgrammingLanguage pl, TextStream? comment) =>
        pl.Methods.VoidCall<CommentMethod>(CommentTan, m => m(pl, output, comment));

    public void TangleLine(TextStream? output, ProgrammingLanguage pl, TextStream? original)
    {
        var rv = pl.Methods.IntCall<TangleLineUnusuallyMethod>(TangleLineUnusuallyTan, m => m(pl, output, original));
        if (rv == 0) lit.Foundation.WriteTo(output, "%S", original);
    }

    public static void Gnabehs(TextStream? output, ProgrammingLanguage pl, LsWeb w) =>
        pl.Methods.VoidCall<GnabehsMethod>(GnabehsTan, m => m(pl, output, w));

    public static void AdditionalTangling(ProgrammingLanguage pl, LsWeb w, TangleTarget target) =>
        pl.Methods.VoidCall<AdditionalTanglingMethod>(AdditionalTanglingTan, m => m(pl, w, target));

    public static void ResetSyntaxColouring(ProgrammingLanguage pl) =>
        pl.Methods.VoidCall<ResetSyntaxColouringMethod>(ResetSyntaxColouringWea, m => m(pl));

    public static void EarlyPreweaveAnalysis(ProgrammingLanguage pl, LsWeb w) =>
        pl.Methods.VoidCall<AnalysisMethod>(AnalysisAna, m => m(pl, w));

    public static void LatePreweaveAnalysis(ProgrammingLanguage pl, LsWeb w) =>
        pl.Methods.VoidCall<AnalysisMethod>(PostAnalysisAna, m => m(pl, w));

    public static bool ShareElement(ProgrammingLanguage? pl, TextStream? elementName) =>
        pl!.Methods.IntCall<ShareElementMethod>(ShareElementAna, m => m(pl, elementName)) != 0;

    public static bool SupportsDefinitions(ProgrammingLanguage pl) =>
        (Str.Len(pl.StartDefinition) > 0) || (Str.Len(pl.ProlongDefinition) > 0) || (Str.Len(pl.EndDefinition) > 0);
}
