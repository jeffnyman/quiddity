// Ported from inweb, literate module: Chapter 3/Enumerated Constants.w and
// Chapter 3/Conditional Compilation.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>A family of enumerated constants such as <c>*_ST</c> (upstream's <c>enumeration_set</c>).</summary>
public sealed class EnumerationSet
{
    public TextStream Postfix = Str.New();
    public TextStream? Stub;
    public int FirstValue;
    public int NextFreeValue;
    public LsLine? LastObservedAt;
    public LsSection? LastObservedIn;
}

/// <summary>
/// Sequentially numbered constants (upstream's <c>Enumerations::</c>). The sets are kept
/// for the whole run, in creation order, as upstream loops over them.
/// </summary>
public sealed class Enumerations(LiterateModule lit)
{
    public List<EnumerationSet> All { get; } = [];

    public EnumerationSet? Find(TextStream? post)
    {
        foreach (var es in All)
            if (Str.Eq(post, es.Postfix))
                return es;
        return null;
    }

    public void Define(TextStream? output, TextStream? symbol, TextStream? from, LsLine? lst, LsSection? s)
    {
        var f = lit.Foundation;
        var pf = Str.New();
        var mr = new MatchResults();
        if (Regexp.Match(mr, symbol, "%c*_(%C+?)")) Str.Copy(pf, mr.Exp[0]);
        else
        {
            lit.WebErrors.IssueAt(Str.Literal("enumeration constants must belong to a _FAMILY"), lst);
            f.WriteTo(pf, "BOGUS");
        }
        var es = Find(pf);
        if (Str.Len(from) == 0)
        {
            if (es is not null)
            {
                if (es.Stub is not null) f.WriteTo(output, "(%S+", es.Stub);
                f.WriteTo(output, "%d", es.NextFreeValue++);
                if (es.Stub is not null) f.WriteTo(output, ")");
            }
            else lit.WebErrors.IssueAt(Str.Literal("this enumeration _FAMILY is unknown"), lst);
        }
        else
        {
            if (es is not null) lit.WebErrors.IssueAt(Str.Literal("this enumeration _FAMILY already exists"), lst);
            else
            {
                es = new EnumerationSet { Postfix = Str.Duplicate(pf), Stub = null };
                All.Add(es);
                if ((Str.Len(from) < 8) &&
                    (Regexp.Match(null, from, "%d+") || Regexp.Match(null, from, "-%d+")))
                {
                    es.FirstValue = Str.Atoi(from, 0);
                    es.NextFreeValue = es.FirstValue + 1;
                }
                else
                {
                    es.Stub = Str.Duplicate(from);
                    es.FirstValue = 0;
                    es.NextFreeValue = 1;
                }
            }
            if (es.Stub is not null) f.WriteTo(output, "(%S+", es.Stub);
            f.WriteTo(output, "%d", es.FirstValue);
            if (es.Stub is not null) f.WriteTo(output, ")");
        }
        if (es is not null)
        {
            es.LastObservedAt = lst;
            es.LastObservedIn = s;
        }
    }

    /// <summary>Defines <c>NO_DEFINED_*_VALUES</c> for each set, as if at the last line defining a member.</summary>
    public void DefineExtents(TextStream? output, TangleTarget target, ProgrammingLanguage lang, TangleDocket docket)
    {
        foreach (var es in All)
        {
            var symbol = Str.New();
            var value = Str.New();
            lit.Foundation.WriteTo(symbol, "NO_DEFINED_%S_VALUES", es.Postfix);
            lit.Foundation.WriteTo(value, "%d", es.NextFreeValue - es.FirstValue);
            var miniature = CodeExcerpts.FromIlliterateUncommentedCode(value, es.LastObservedAt);
            lit.LanguageMethods.StartDefinition(output, lang, symbol, miniature, es.LastObservedIn, es.LastObservedAt, docket);
        }
    }
}

/// <summary>Conditional compilation marked by paragraph tags such as <c>ifdef-WINDOWS</c> (upstream's <c>IfdefTags::</c>).</summary>
public static class IfdefTags
{
    public static int IfdefValency(TextStream? tag)
    {
        if (Str.BeginsWith(tag, Str.Literal("ifdef-"))) return 1;
        if (Str.BeginsWith(tag, Str.Literal("ifndef-"))) return -1;
        return 0;
    }

    public static void ConditionalIdentifier(TextStream? output, TextStream? tag)
    {
        switch (IfdefValency(tag))
        {
            case 1: Str.Substr(output, Str.At(tag, 6), Str.End(tag)); break;
            case -1: Str.Substr(output, Str.At(tag, 7), Str.End(tag)); break;
        }
    }

    public static void OpenIfdefs(TextStream? output, LsParagraph? par) => Ifdefs(output, par, true);

    /// <summary>As upstream, closes the conditionals in the order they were opened, not reversed.</summary>
    public static void CloseIfdefs(TextStream? output, LsParagraph? par) => Ifdefs(output, par, false);

    private static void Ifdefs(TextStream? output, LsParagraph? par, bool open)
    {
        if ((par is not null) && (par.Taggings is not null))
        {
            var identifier = Str.New();
            var s = LiterateSource.SectionOfPar(par);
            foreach (var pt in par.Taggings)
            {
                var valency = IfdefValency(pt.TheTag);
                if (valency != 0)
                {
                    Str.Clear(identifier);
                    ConditionalIdentifier(identifier, pt.TheTag);
                    if (open) LanguageMethods.OpenIfdef(output, WebStructure.SectionLanguage(s!), identifier, valency == 1);
                    else LanguageMethods.CloseIfdef(output, WebStructure.SectionLanguage(s!), identifier, valency == 1);
                }
            }
        }
    }
}
