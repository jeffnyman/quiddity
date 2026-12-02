// Ported from inweb, literate module: Chapter 3/Code Analysis.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>Analysis details attached to a web (upstream's <c>ls_web_analysis</c>).</summary>
public sealed class LsWebAnalysis
{
    public bool Analysed;
    public List<LanguageType> LanguageTypes = [];
    public List<LanguageFunction> LanguageFunctions = [];
}

/// <summary>Upstream's <c>ls_paragraph_analysis</c>.</summary>
public sealed class LsParagraphAnalysis
{
    public List<LanguageFunction> Functions = [];
    public List<LanguageType> Structures = [];
}

/// <summary>Upstream's <c>ls_line_analysis</c>.</summary>
public sealed class LsLineAnalysis
{
    public LanguageFunction? FunctionDefined;
    public PreformNonterminal? PreformNonterminalDefined;
    public bool PartOfTypedef;
    public bool PreformGrammar;
    public bool CInclusion;
}

/// <summary>A record that an identifier is used in a paragraph (upstream's <c>hash_table_entry_usage</c>).</summary>
public sealed class HashTableEntryUsage
{
    public LsParagraph? UsageRecordedAt;
    public int FormOfUsage;
}

/// <summary>
/// Code analysis (upstream's <c>CodeAnalysis::</c>): the parts reachable from the Inform
/// tools. Upstream's analysis of a whole web (<c>CodeAnalysis::analyse_web</c> and
/// <c>CodeAnalysis::initialise_analysis_details</c>) is reached only by inweb itself, so
/// in the tools webs never have analysis details, and the functions here that need them
/// fail as upstream's would.
/// </summary>
public static class CodeAnalysis
{
    public const int ElementAccessUsage = 0x00000001;
    public const int FcallUsage = 0x00000002;
    public const int PreformInCodeUsage = 0x00000004;
    public const int PreformInGrammarUsage = 0x00000008;
    public const int MiscUsage = 0x00000010;
    public const int AnyUsage = 0x7fffffff;

    public static List<LanguageType> LanguageTypesList(LsWeb w) => w.AnalysisRef!.LanguageTypes;

    public static List<LanguageFunction> LanguageFunctionsList(LsWeb w) => w.AnalysisRef!.LanguageFunctions;

    public static LsParagraphAnalysis? ParagraphDetails(LsLine? lst)
    {
        var par = LiterateSource.ParOfLine(lst);
        return par?.AnalysisRef;
    }

    public static HashTableEntry? FindHashEntryForSection(LsSection? s, TextStream? text, bool create) =>
        ReservedWords.FindHashEntry(TangleTargets.OfSection(s!).Symbols, text, create);

    public static void MarkReservedWordForSection(LsSection s, TextStream? p, int e) =>
        ReservedWords.MarkReservedWord(TangleTargets.OfSection(s).Symbols, p, e);

    public static HashTableEntry MarkReservedWordAtLine(LsLine? lst, TextStream? p, int e)
    {
        if (lst is null) throw new InternalErrorException("no line for rw");
        var hte = ReservedWords.MarkReservedWord(TangleTargets.OfSection(LiterateSource.SectionOfLine(lst)!).Symbols, p, e);
        hte.DefinitionLine = lst;
        return hte;
    }
}
