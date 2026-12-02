// Ported from inweb, literate module: Chapter 3/Types and Functions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>A structure found in the code of a web (upstream's <c>language_type</c>).</summary>
public sealed class LanguageType
{
    public TextStream StructureName = Str.New();

    /// <summary>Upstream's <c>tangled</c>: <c>FALSE</c> (0), in progress (<c>NOT_APPLICABLE</c>, -1) or <c>TRUE</c> (1).</summary>
    public int Tangled;

    public LsSection? StructureHeaderIn;
    public LsLine? StructureHeaderAt;
    public LsLine? TypedefEnds;
    public List<LanguageType> Incorporates = [];
    public List<StructureElement> Elements = [];
    public LanguageType? NextCstAlphabetically;
    public bool Classdef;
    public TextStream? IdVal;
    public int AllocationSize;
}

/// <summary>An element of a structure (upstream's <c>structure_element</c>).</summary>
public sealed class StructureElement
{
    public TextStream ElementName = Str.New();
    public LsSection? ElementCreatedAt;
    public bool AllowSharing;
}

/// <summary>A function found in the code of a web (upstream's <c>language_function</c>).</summary>
public sealed class LanguageFunction
{
    public TextStream FunctionName = Str.New();
    public TextStream FunctionType = Str.New();
    public TextStream FunctionArguments = Str.New();
    public LsSection? FunctionSection;
    public LsLine? FunctionHeaderAt;
    public bool WithinNamespace;
    public bool CalledFromOtherSections;
    public bool CallFreely;
    public bool UsageDescribed;
    public int NoConditionals;
    public LsLine?[] WithinConditionals = new LsLine?[CLike.MaxConditionalCompilationStack];
}

/// <summary>Recognising structure and function declarations (upstream's <c>Functions::</c>).</summary>
public sealed class Functions(LiterateModule lit)
{
    /// <summary>Every structure found, in creation order (upstream loops over <c>language_type</c>).</summary>
    public List<LanguageType> AllTypes { get; } = [];

    /// <summary>Upstream's <c>first_cst_alphabetically</c>.</summary>
    public LanguageType? FirstCstAlphabetically { get; private set; }

    public LanguageType NewStruct(LsWeb w, TextStream? name, LsSection? s, LsParagraph? par, LsLine lst)
    {
        var str = new LanguageType
        {
            StructureName = Str.Duplicate(name),
            StructureHeaderAt = lst,
            StructureHeaderIn = s,
            Tangled = 0,
            TypedefEnds = null,
            Classdef = false,
            IdVal = null,
            AllocationSize = 1,
        };
        AllTypes.Add(str);
        CodeAnalysis.MarkReservedWordAtLine(lst, str.StructureName, (int)Painter.TypeColour);

        ParagraphTags.Tag(par, Str.Literal("Structures"));
        CodeAnalysis.LanguageTypesList(w).Add(str);
        var p = CodeAnalysis.ParagraphDetails(lst);
        p!.Structures.Add(str);
        WebIndexing.IndexStructureAt(str.StructureName, LiterateSource.ParOfLine(lst));

        str.NextCstAlphabetically = null;
        if (FirstCstAlphabetically is null) FirstCstAlphabetically = str;
        else
        {
            var placed = false;
            LanguageType? last = null;
            for (var seq = FirstCstAlphabetically; seq is not null; seq = seq.NextCstAlphabetically)
            {
                if (Str.Cmp(str.StructureName, seq.StructureName) < 0)
                {
                    if (seq == FirstCstAlphabetically)
                    {
                        str.NextCstAlphabetically = FirstCstAlphabetically;
                        FirstCstAlphabetically = str;
                    }
                    else
                    {
                        last!.NextCstAlphabetically = str;
                        str.NextCstAlphabetically = seq;
                    }
                    placed = true;
                    break;
                }
                last = seq;
            }
            if (placed == false) last!.NextCstAlphabetically = str;
        }
        return str;
    }

    public static StructureElement NewElement(LanguageType str, TextStream? elname, LsLine lst, LsSection? s)
    {
        CodeAnalysis.MarkReservedWordAtLine(lst, elname, (int)Painter.ElementColour);
        var elt = new StructureElement { ElementName = Str.Duplicate(elname), AllowSharing = false, ElementCreatedAt = s };
        if (LanguageMethods.ShareElement(WebStructure.SectionLanguage(s!), elname))
            elt.AllowSharing = true;
        str.Elements.Add(elt);
        return elt;
    }

    public LanguageFunction NewFunction(TextStream? fname, LsLine lst, LsSection s)
    {
        var l = lst.AnalysisRef;

        var p = CodeAnalysis.ParagraphDetails(lst);
        foreach (var existing in p!.Functions)
            if (Str.Eq(fname, existing.FunctionName))
                return existing;

        var hte = CodeAnalysis.MarkReservedWordAtLine(lst, fname, (int)Painter.FunctionColour);
        var fn = new LanguageFunction();
        hte.AsFunction = fn;

        fn.FunctionName = Str.Duplicate(fname);
        fn.FunctionArguments = Str.New();
        fn.FunctionType = Str.New();
        fn.WithinNamespace = false;
        fn.CalledFromOtherSections = false;
        fn.CallFreely = false;
        fn.FunctionSection = s;
        fn.FunctionHeaderAt = lst;
        fn.UsageDescribed = false;
        if (Str.EqWideString(fname, "main") && WebStructure.SectionLanguage(s)!.CLike)
            fn.UsageDescribed = true;
        fn.NoConditionals = 0;

        p = CodeAnalysis.ParagraphDetails(lst);
        p?.Functions.Add(fn);
        l!.FunctionDefined = fn;
        var w = s.OwningChapter.OwningWeb;
        CodeAnalysis.LanguageFunctionsList(w).Add(fn);
        WebIndexing.IndexFunctionAt(fn.FunctionName, LiterateSource.ParOfLine(lst));

        if (WebStructure.SectionLanguage(s)!.SupportsNamespaces)
        {
            TextStream? declaredNamespace = null;
            var ambientNamespace = LiterateSource.UnitNamespace(s.LiterateSource);
            var mr = new MatchResults();
            if (Regexp.Match(mr, fname, "(%c+::)%c*"))
            {
                declaredNamespace = mr.Exp[0];
                fn.WithinNamespace = true;
            }
            else if (Str.EqWideString(fname, "main") && Str.EqWideString(ambientNamespace, "Main::"))
            {
                declaredNamespace = Str.Literal("Main::");
            }
            if (Str.Ne(declaredNamespace, ambientNamespace) &&
                (LiterateSource.ParContainsVeryEarlyCode(LiterateSource.ParOfLine(lst)) == false))
            {
                var errMess = Str.New();
                if (Str.Len(declaredNamespace) == 0)
                    lit.Foundation.WriteTo(errMess, "Function '%S' should have namespace prefix '%S'", fname, ambientNamespace);
                else if (Str.Len(ambientNamespace) == 0)
                    lit.Foundation.WriteTo(errMess, "Function '%S' declared in a section with no namespace", fname);
                else
                    lit.Foundation.WriteTo(errMess, "Function '%S' declared in a section with the wrong namespace '%S'",
                        fname, ambientNamespace);
                lit.WebErrors.IssueAt(errMess, lst);
            }
        }
        return fn;
    }

    /// <summary>
    /// Finds a function, then a structure, named <paramref name="text"/> for a cross-reference
    /// (installed as <see cref="Colonies.CodeReferenceResolver"/>). As upstream, the function
    /// search needs the web to have been analysed, which the Inform tools never do.
    /// </summary>
    public (LsParagraph Paragraph, TextStream Name)? ResolveCodeReference(LsWeb w, TextStream text)
    {
        foreach (var fn in CodeAnalysis.LanguageFunctionsList(w))
            if (Str.EqInsensitive(fn.FunctionName, text))
                return (DeclarationLsParagraph(fn)!, fn.FunctionName);
        foreach (var str in AllTypes)
            if (Str.EqInsensitive(str.StructureName, text))
                return (LiterateSource.ParOfLine(str.StructureHeaderAt)!, str.StructureName);
        return null;
    }

    public static LsParagraph? DeclarationLsParagraph(LanguageFunction fn) => LiterateSource.ParOfLine(fn.FunctionHeaderAt);
}
