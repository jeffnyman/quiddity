// Ported from inweb, literate module: Chapter 1/Conventions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>A set of convention settings at one level (upstream's <c>ls_conventions</c>).</summary>
public sealed class LsConventions
{
    public int Level;
    public bool[] SettingMade = new bool[Conventions.NoDefinedValues];
    public int[] IntegerValue = new int[Conventions.NoDefinedValues];
    public TextStream?[] TextualValue = new TextStream?[Conventions.NoDefinedValues];
    public TextStream?[] TextualValue2 = new TextStream?[Conventions.NoDefinedValues];
}

/// <summary>Conventions for how webs are written (upstream's <c>Conventions::</c>).</summary>
public sealed class Conventions(LiterateModule lit)
{
    public const int GenericLevel = 1;
    public const int LanguageLevel = 2;
    public const int NotationLevel = 3;
    public const int PersonalLevel = 4;
    public const int ColonyLevel = 5;
    public const int WebLevel = 6;

    public const int ParagraphNumbersVisible = 0;
    public const int NamespacesEnforced = 1;
    public const int SectionsNumberedSequentially = 2;
    public const int ParagraphsNumberedSequentially = 3;
    public const int TexNotation = 4;
    public const int Footnotes = 5;
    public const int HolonNameSyntax = 6;
    public const int FileHolonNameSyntax = 7;
    public const int Verbatim = 8;
    public const int MetadataInStringsSyntax = 9;
    public const int TagsSyntax = 10;
    public const int HolonsCanBeAbbreviated = 11;
    public const int HolonsStyled = 12;
    public const int CommentsStyled = 13;
    public const int HolonsAreTrimmedAbove = 14;
    public const int HolonsAreTrimmedBelow = 15;
    public const int TangledBetween = 16;
    public const int CommentaryMarkup = 17;
    public const int SummaryUnderTitle = 18;
    public const int SingleFileMetadataPairs = 19;
    public const int LibraryIncludesEarly = 20;
    public const int TypedefsEarly = 21;
    public const int TypedefStructsEarly = 22;
    public const int FunctionPredeclarations = 23;
    public const int Comments = 24;
    public const int Index = 25;
    public const int ImportantIndex = 26;
    public const int TtIndex = 27;
    public const int ImportantTtIndex = 28;
    public const int NsIndex = 29;
    public const int ImportantNsIndex = 30;
    public const int LiteralCharacters = 31;
    public const int NoDefinedValues = 32;

    public const int IntType = 1;
    public const int TextualType = 2;
    public const int TextualPairType = 3;
    public const int BothType = 4;

    public const int MarkdownCommentaryMarkup = 1;
    public const int SimplifiedCommentaryMarkup = 2;
    public const int TexCommentaryMarkup = 3;

    public const int PurposeSummary = 1;
    public const int PurposeIfItalicSummary = 2;
    public const int NoSummary = 3;

    public const int NoAbbrev = 1;
    public const int YesAbbrev = 2;
    public const int EvenAbbrev = 3;

    public static int Type(int conv)
    {
        if ((conv < 0) || (conv >= NoDefinedValues)) throw new InternalErrorException("convention out of range");
        switch (conv)
        {
            case ParagraphNumbersVisible:
            case NamespacesEnforced:
            case SectionsNumberedSequentially:
            case ParagraphsNumberedSequentially:
            case TexNotation:
            case Footnotes:
            case HolonsCanBeAbbreviated:
            case HolonsStyled:
            case CommentsStyled:
            case HolonsAreTrimmedAbove:
            case HolonsAreTrimmedBelow:
            case CommentaryMarkup:
            case SummaryUnderTitle:
            case SingleFileMetadataPairs:
            case LibraryIncludesEarly:
            case TypedefsEarly:
            case TypedefStructsEarly:
            case FunctionPredeclarations:
                return IntType;
            case HolonNameSyntax:
            case FileHolonNameSyntax:
            case MetadataInStringsSyntax:
            case TagsSyntax:
            case TangledBetween:
            case Verbatim:
            case Comments:
            case Index:
            case ImportantIndex:
            case TtIndex:
            case ImportantTtIndex:
            case NsIndex:
            case ImportantNsIndex:
            case LiteralCharacters:
                return TextualPairType;
        }
        throw new InternalErrorException("unimplemented convention");
    }

    public static LsConventions NewSet(int level) => new() { Level = level };

    public static void SetBoth(LsConventions? conventions, int conv, int val, TextStream? text, TextStream? text2)
    {
        if (conventions is null) throw new InternalErrorException("no conventions");
        if ((conv < 0) || (conv >= NoDefinedValues)) throw new InternalErrorException("convention out of range");
        conventions.SettingMade[conv] = true;
        conventions.IntegerValue[conv] = val;
        conventions.TextualValue[conv] = ConvertFromAngled(text);
        conventions.TextualValue2[conv] = ConvertFromAngled(text2);
    }

    /// <summary>
    /// Expands the angled escapes in a convention's text. Note that, as upstream,
    /// <c>&lt;SPACE&gt;</c> expands to a newline.
    /// </summary>
    public static TextStream? ConvertFromAngled(TextStream? text)
    {
        if (text is null) return null;
        var output = Str.New();
        for (var i = 0; i < Str.Len(text); i++)
        {
            if (Str.IncludesAt(text, i, Str.Literal("<NEWLINE>")))
            {
                Streams.PutC('\n', output); i += 8;
            }
            else if (Str.IncludesAt(text, i, Str.Literal("<NOTHING>")))
            {
                i += 8;
            }
            else if (Str.IncludesAt(text, i, Str.Literal("<SPACE>")))
            {
                Streams.PutC('\n', output); i += 6;
            }
            else if (Str.IncludesAt(text, i, Str.Literal("<TAB>")))
            {
                Streams.PutC('\t', output); i += 4;
            }
            else if (Str.IncludesAt(text, i, Str.Literal("<LEFTANGLE>")))
            {
                Streams.PutC('<', output); i += 10;
            }
            else if (Str.IncludesAt(text, i, Str.Literal("<RIGHTANGLE>")))
            {
                Streams.PutC('>', output); i += 11;
            }
            else
            {
                Streams.PutC(Str.GetAt(text, i), output);
            }
        }
        return output;
    }

    public static void SetInt(LsConventions conventions, int conv, int val) => SetBoth(conventions, conv, val, null, null);

    public static void SetTextual(LsConventions conventions, int conv, TextStream? text, TextStream? text2) =>
        SetBoth(conventions, conv, 0, text, text2);

    public void ParseDeclaration(WclDeclaration d)
    {
        var conventions = NewSet(GenericLevel);
        var tfp = d.BodyPosition.Clone();
        foreach (var l in d.DeclarationLines)
        {
            var line = Str.New();
            Str.Copy(line, l);
            Str.TrimWhiteSpace(line);
            var err = ParseLine(conventions, line);
            if (Str.Len(err) > 0) Wcl.Error(d, tfp, err);
            tfp.LineCount++;
        }
        d.ObjectDeclared = conventions;
    }

    private static readonly (string Pattern, int Conv, int Iv, int Kind)[] IntLines =
    [
        (" *paragraph numbers are visible *", ParagraphNumbersVisible, 1, 0),
        (" *paragraph numbers are invisible *", ParagraphNumbersVisible, 0, 0),
        (" *namespaces are enforced *", NamespacesEnforced, 1, 0),
        (" *namespaces are unenforced *", NamespacesEnforced, 0, 0),
        (" *sections are numbered sequentially *", SectionsNumberedSequentially, 1, 0),
        (" *sections are not numbered sequentially *", SectionsNumberedSequentially, 0, 0),
        (" *paragraphs are numbered sequentially *", ParagraphsNumberedSequentially, 1, 0),
        (" *paragraphs are numbered hierarchically *", ParagraphsNumberedSequentially, 0, 0),
        (" *metadata key-value pairs are allowed at the top of single-file webs *", SingleFileMetadataPairs, 1, 0),
        (" *metadata key-value pairs are not allowed at the top of single-file webs *", SingleFileMetadataPairs, 0, 0),
        (" *TeX notation is used for mathematics *", TexNotation, 1, 0),
        (" *TeX notation is not used for mathematics *", TexNotation, 0, 0),
        (" *footnotes are recognised *", Footnotes, 1, 0),
        (" *footnotes are not recognised *", Footnotes, 0, 0),
        (" *whitespace lines opening holons are not tangled *", HolonsAreTrimmedAbove, 1, 0),
        (" *whitespace lines opening holons are tangled *", HolonsAreTrimmedAbove, 0, 0),
        (" *whitespace lines closing holons are not tangled *", HolonsAreTrimmedBelow, 1, 0),
        (" *whitespace lines closing holons are tangled *", HolonsAreTrimmedBelow, 0, 0),
        (" *holon names can be abbreviated *", HolonsCanBeAbbreviated, YesAbbrev, 0),
        (" *holon names can be abbreviated even at declarations *", HolonsCanBeAbbreviated, EvenAbbrev, 0),
        (" *holon names cannot be abbreviated *", HolonsCanBeAbbreviated, NoAbbrev, 0),
        (" *holon names can contain styling *", HolonsStyled, 1, 0),
        (" *holon names cannot contain styling *", HolonsStyled, 0, 0),
        (" *comments can contain styling *", CommentsStyled, 1, 0),
        (" *comments cannot contain styling *", CommentsStyled, 0, 0),
        (" *holon names are written between (%c+) and (%c+) *", HolonNameSyntax, 0, 2),
        (" *holons are not named *", HolonNameSyntax, 0, 1),
        (" *holon names to be extracted to files are written between (%c+) and (%c+) *", FileHolonNameSyntax, 0, 2),
        (" *holons are not extracted to files *", FileHolonNameSyntax, 0, 1),
        (" *verbatim tangle material is written between (%c+) and (%c+) *", Verbatim, 0, 2),
        (" *there is no verbatim tangle material syntax *", Verbatim, 0, 1),
        (" *web comments are written between (%c+) and (%c+) *", Comments, 0, 2),
        (" *there is no web comment syntax *", Comments, 0, 1),
        (" *index entries are written between (%c+) and (%c+) *", Index, 0, 2),
        (" *there is no index entry syntax *", Index, 0, 1),
        (" *important index entries are written between (%c+) and (%c+) *", ImportantIndex, 0, 2),
        (" *there is no important index entry syntax *", ImportantIndex, 0, 1),
        (" *typewritten index entries are written between (%c+) and (%c+) *", TtIndex, 0, 2),
        (" *there is no typewritten index entry syntax *", TtIndex, 0, 1),
        (" *important typewritten index entries are written between (%c+) and (%c+) *", ImportantTtIndex, 0, 2),
        (" *there is no important typewritten index entry syntax *", ImportantTtIndex, 0, 1),
        (" *nonstandard index entries are written between (%c+) and (%c+) *", NsIndex, 0, 2),
        (" *there is no nonstandard index entry syntax *", NsIndex, 0, 1),
        (" *important nonstandard index entries are written between (%c+) and (%c+) *", ImportantNsIndex, 0, 2),
        (" *there is no important nonstandard index entry syntax *", ImportantNsIndex, 0, 1),
        (" *literal (%c+) is written (%c+) *", LiteralCharacters, 0, 2),
        (" *there is no literal character syntax *", LiteralCharacters, 0, 1),
        (" *metadata in strings are written between (%c+) and (%c+) *", MetadataInStringsSyntax, 0, 2),
        (" *metadata in strings are not recognised *", MetadataInStringsSyntax, 0, 1),
        (" *paragraph tags are written between (%c+) and (%c+) *", TagsSyntax, 0, 2),
        (" *paragraph tags are not recognised *", TagsSyntax, 0, 1),
        (" *named holons are tangled between (%c+) and (%c+) *", TangledBetween, 0, 2),
        (" *named holons are not tangled with prefix or suffix *", TangledBetween, 0, 1),
        (" *commentary uses Markdown markup *", CommentaryMarkup, MarkdownCommentaryMarkup, 0),
        (" *commentary uses simplified markup *", CommentaryMarkup, SimplifiedCommentaryMarkup, 0),
        (" *commentary uses TeX markup *", CommentaryMarkup, TexCommentaryMarkup, 0),
        (" *a summary under the title is read as the purpose *", SummaryUnderTitle, PurposeSummary, 0),
        (" *an italicized summary under the title is read as the purpose *", SummaryUnderTitle, PurposeIfItalicSummary, 0),
        (" *an italicised summary under the title is read as the purpose *", SummaryUnderTitle, PurposeIfItalicSummary, 0),
        (" *a summary under the title is not read as the purpose *", SummaryUnderTitle, NoSummary, 0),
        (" *standard library #includes are tangled early in the program *", LibraryIncludesEarly, 1, 0),
        (" *standard library #includes are treated like any other code *", LibraryIncludesEarly, 0, 0),
        (" *typedefs are tangled early in the program *", TypedefsEarly, 1, 0),
        (" *typedefs are treated like any other code *", TypedefsEarly, 0, 0),
        (" *typedef structs are tangled early and reordered logically *", TypedefStructsEarly, 1, 0),
        (" *typedef structs are treated like any other code *", TypedefStructsEarly, 0, 0),
        (" *function predeclarations are tangled automatically *", FunctionPredeclarations, 1, 0),
        (" *functions are treated like any other code *", FunctionPredeclarations, 0, 0),
    ];

    /// <summary>Parses one line of a Conventions declaration, returning an error message or null.</summary>
    public TextStream? ParseLine(LsConventions conventions, TextStream? line)
    {
        var iv = 0;
        TextStream? tv = null, tv2 = null;
        var conv = -1;
        var mr = new MatchResults();
        foreach (var (pattern, c, value, kind) in IntLines)
        {
            if (Regexp.Match(mr, line, pattern))
            {
                conv = c;
                iv = value;
                if (kind == 2) { tv = mr.Exp[0]; tv2 = mr.Exp[1]; }
                break;
            }
        }
        if (conv == -1)
        {
            var err = Str.New();
            lit.Foundation.WriteTo(err, "unknown convention: %S", line);
            return err;
        }
        switch (Type(conv))
        {
            case IntType: SetInt(conventions, conv, iv); break;
            case TextualType: SetTextual(conventions, conv, tv, null); break;
            case TextualPairType: SetTextual(conventions, conv, tv, tv2); break;
            case BothType: SetBoth(conventions, conv, iv, tv, null); break;
        }
        return null;
    }

    public void ResolveDeclaration(WclDeclaration d)
    {
    }

    public void SetLevel(WclDeclaration d, int level)
    {
        foreach (var x in d.Declarations)
            if (x.DeclarationType == Wcl.ConventionsType)
                ((LsConventions)x.ObjectDeclared!).Level = level;
    }

    public static void Apply(List<LsConventions> l, WclDeclaration? d)
    {
        if (d is null) return;
        foreach (var x in d.Declarations)
            if (x.DeclarationType == Wcl.ConventionsType)
                l.Add((LsConventions)x.ObjectDeclared!);
    }

    public static LsConventions Find(List<LsConventions>? l, int conv)
    {
        if (l is null) throw new InternalErrorException("no list");
        if ((conv < 0) || (conv >= NoDefinedValues)) throw new InternalErrorException("convention out of range");
        LsConventions? conventions = null;
        foreach (var c in l)
            if (c.SettingMade[conv])
                conventions = c;
        return conventions ?? throw new InternalErrorException("unresolved convention");
    }

    public static int GetIntFrom(List<LsConventions> l, int conv) => Find(l, conv).IntegerValue[conv];

    public static TextStream? GetTextualFrom(List<LsConventions> l, int conv) => Find(l, conv).TextualValue[conv];

    public static TextStream? GetTextual2From(List<LsConventions> l, int conv) => Find(l, conv).TextualValue2[conv];

    private LsConventions? generic;

    public LsConventions Generic()
    {
        if (generic is null)
        {
            generic = NewSet(GenericLevel);
            SetInt(generic, ParagraphNumbersVisible, 1);
            SetInt(generic, NamespacesEnforced, 0);
            SetInt(generic, SectionsNumberedSequentially, 0);
            SetInt(generic, ParagraphsNumberedSequentially, 0);
            SetInt(generic, SingleFileMetadataPairs, 1);
            SetInt(generic, HolonsAreTrimmedAbove, 0);
            SetInt(generic, HolonsAreTrimmedBelow, 0);
            SetInt(generic, HolonsStyled, 1);
            SetInt(generic, CommentsStyled, 0);
            SetInt(generic, TexNotation, 1);
            SetInt(generic, Footnotes, 1);
            SetInt(generic, HolonsCanBeAbbreviated, YesAbbrev);
            SetInt(generic, CommentaryMarkup, MarkdownCommentaryMarkup);
            SetInt(generic, SummaryUnderTitle, NoSummary);
            SetInt(generic, LibraryIncludesEarly, 0);
            SetInt(generic, TypedefsEarly, 0);
            SetInt(generic, TypedefStructsEarly, 0);
            SetInt(generic, FunctionPredeclarations, 0);

            SetTextual(generic, HolonNameSyntax, Str.Literal("{{"), Str.Literal("}}"));
            SetTextual(generic, FileHolonNameSyntax, null, null);
            SetTextual(generic, Verbatim, null, null);
            SetTextual(generic, MetadataInStringsSyntax, null, null);
            SetTextual(generic, TagsSyntax, null, null);
            SetTextual(generic, TangledBetween, Str.Literal("\n"), Str.Literal("\n"));

            SetTextual(generic, Comments, null, null);
            SetTextual(generic, Index, null, null);
            SetTextual(generic, ImportantIndex, null, null);
            SetTextual(generic, TtIndex, null, null);
            SetTextual(generic, ImportantTtIndex, null, null);
            SetTextual(generic, NsIndex, null, null);
            SetTextual(generic, ImportantNsIndex, null, null);
            SetTextual(generic, LiteralCharacters, null, null);
        }
        return generic;
    }

    public List<LsConventions> GenericSet() => [Generic()];

    public List<LsConventions> Applicable(LsWeb? w, LsColony? c)
    {
        var l = new List<LsConventions> { Generic() };
        if (w is not null)
        {
            var pl = w.WebLanguage;
            if (pl is not null) Apply(l, pl.Declaration);
            var ntn = w.WebNotation;
            if (ntn is not null) Apply(l, ntn.Declaration);
        }
        SetLevel(lit.Wcl.GlobalResourcesDeclaration(), PersonalLevel);
        Apply(l, lit.Wcl.GlobalResourcesDeclaration());
        if (c is not null) Apply(l, c.Declaration);
        if (w is not null) Apply(l, w.Declaration);
        return l;
    }

    public void Establish(LsWeb w, LsColony? c) => w.Conventions = Applicable(w, c);

    public static int GetInt(LsWeb w, int conv) => GetIntFrom(w.Conventions, conv);
}
