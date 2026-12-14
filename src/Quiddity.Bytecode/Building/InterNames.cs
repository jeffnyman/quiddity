// Ported from Inform 7, inter/building-module: Chapter 1/Inter Namespace.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Building;

/// <summary>Upstream's <c>inter_name_generator</c>: makes names, uniquely, by number, or derived from others.</summary>
public sealed class InterNameGenerator
{
    public int Ingen;
    public TextStream? NameStem;
    public int NoGenerated;
    public TextStream? DerivedPrefix;
    public TextStream? DerivedSuffix;
}

/// <summary>
/// Upstream's <c>inter_name</c>, or "iname": a name for something in Inter, which
/// becomes a symbol only when needed.
/// </summary>
public sealed class InterName
{
    public InterNameGenerator? GeneratedBy;
    public int UniqueNumber;
    public InterSymbol? Symbol;
    public PackageRequest? LocationInHierarchy;
    public TextStream? Memo;
    public InterName? DerivedFrom;
}

/// <summary>Upstream's <c>InterNames::</c>.</summary>
public static class InterNames
{
    public const int UniqueIngen = 1;
    public const int MultipleIngen = 2;
    public const int DerivedIngen = 3;

    /// <summary>Upstream's <c>DEFAULT_INAME_TRUNCATION</c>.</summary>
    public const int DefaultInameTruncation = 28;

    public static InterNameGenerator SingleUseGenerator(TextStream? name) => new()
    {
        Ingen = UniqueIngen,
        NameStem = Str.Duplicate(name),
        DerivedPrefix = null,
    };

    public static InterNameGenerator MultipleUseGenerator(TextStream? prefix, TextStream? stem, TextStream? suffix)
    {
        var gen = SingleUseGenerator(stem);
        if (Str.Len(prefix) > 0)
        {
            gen.Ingen = DerivedIngen;
            gen.DerivedPrefix = Str.Duplicate(prefix);
        }
        else if (Str.Len(suffix) > 0)
        {
            gen.Ingen = DerivedIngen;
            gen.DerivedSuffix = Str.Duplicate(suffix);
        }
        else gen.Ingen = MultipleIngen;
        return gen;
    }

    /// <summary>The writer <c>%n</c>.</summary>
    public static void Writer(TextStream? OUT, string formatString, InterName? iname)
    {
        if (iname is null) Streams.Literal(OUT, "<no-inter-name>");
        else
        {
            if (iname.GeneratedBy is null) InternalErrorException.Raise("bad inter_name", "inter/building-module/Chapter 1/Inter Namespace.w", 83);
            switch (iname.GeneratedBy!.Ingen)
            {
                case DerivedIngen:
                    {
                        var original = Str.New();
                        Writer(original, formatString, iname.DerivedFrom);
                        Str.Truncate(original, 30 - Str.Len(iname.GeneratedBy.DerivedPrefix)
                            - Str.Len(iname.GeneratedBy.DerivedSuffix));
                        Streams.Copy(OUT, iname.GeneratedBy.DerivedPrefix);
                        Streams.Copy(OUT, original);
                        Streams.Copy(OUT, iname.GeneratedBy.DerivedSuffix);
                        break;
                    }
                case UniqueIngen:
                    Streams.Copy(OUT, iname.GeneratedBy.NameStem);
                    break;
                case MultipleIngen:
                    Streams.Copy(OUT, iname.GeneratedBy.NameStem);
                    if (iname.UniqueNumber >= 0) Streams.Literal(OUT, iname.UniqueNumber.ToString(System.Globalization.CultureInfo.InvariantCulture));
                    break;
                default:
                    InternalErrorException.Raise("unknown ingen", "inter/building-module/Chapter 1/Inter Namespace.w", 103);
                    break;
            }
            if (Str.Len(iname.Memo) > 0)
            {
                Streams.PutC('_', OUT);
                Streams.Copy(OUT, iname.Memo);
            }
        }
    }

    public static InterName New(InterNameGenerator F, PackageRequest? R, Wording W, int truncation, WordsModule? words = null)
    {
        var iname = new InterName
        {
            GeneratedBy = F,
            UniqueNumber = 0,
            Symbol = null,
            DerivedFrom = null,
            LocationInHierarchy = R,
        };
        if (Wordings.Empty(W))
        {
            iname.Memo = null;
        }
        else
        {
            var w = WordsOf(R, words);
            iname.Memo = Str.New();
            // Compose the memo
            var c = 0;
            foreach (var j in W.WordNumbers())
            {
                if (c++ > 0) Streams.PutC(' ', iname.Memo);
                if (w.Lexer.WordText(j).Length > 30)
                    Streams.Literal(iname.Memo, "etc");
                else w.Foundation.WriteTo(iname.Memo, "%N", j);
                if (Str.Len(iname.Memo) > 32) break;
            }
            Str.Truncate(iname.Memo, truncation);
            // Make the memo a valid Inter identifier, and fit it within the truncation
            Identifiers.Purify(iname.Memo);
            var NBUFF = Str.New();
            Writer(NBUFF, "%n", iname);
            var L = Str.Len(NBUFF);
            if (L > truncation)
                Str.Truncate(iname.Memo, Str.Len(iname.Memo) - (L - truncation));
        }
        return iname;
    }

    /// <summary>
    /// The words module whose lexer holds a memo's wording. Upstream's lexer is global;
    /// here it is the one the building module of the name's tree was started with, or,
    /// for a name with no location, the one given explicitly.
    /// </summary>
    private static WordsModule WordsOf(PackageRequest? R, WordsModule? words = null) =>
        R?.Tree.Module.Building?.Words ?? words
        ?? throw new InternalErrorException("a memo needs the words module");

    public static InterName ExplicitlyNamedWithMemo(TextStream? name, PackageRequest? R, Wording W, int truncation) =>
        New(SingleUseGenerator(name), R, W, truncation);

    public static InterName ExplicitlyNamed(TextStream? name, PackageRequest? R) =>
        ExplicitlyNamedWithMemo(name, R, Wordings.EmptyWording, DefaultInameTruncation);

    public static InterName ExplicitlyNamedPlug(InterTree I, TextStream? name)
    {
        var iname = ExplicitlyNamed(name, LargeScale.ConnectorsRequest(I));
        iname.Symbol = Wiring.Plug(I, name);
        return iname;
    }

    public static InterName Multiple(InterNameGenerator? G, PackageRequest? R, Wording W, WordsModule? words = null)
    {
        if (G is null) InternalErrorException.Raise("no generator", "inter/building-module/Chapter 1/Inter Namespace.w", 189);
        if (G!.Ingen == UniqueIngen) InternalErrorException.Raise("not a generator name", "inter/building-module/Chapter 1/Inter Namespace.w", 190);
        var iname = New(G!, R, W, DefaultInameTruncation, words);
        if (G.Ingen != DerivedIngen) iname.UniqueNumber = ++G.NoGenerated;
        return iname;
    }

    public static InterName GeneratedIn(InterNameGenerator? G, int fix, Wording W, PackageRequest? R, WordsModule? words = null)
    {
        var iname = Multiple(G, R, W, words);
        if (fix != -1) iname.UniqueNumber = fix;
        return iname;
    }

    /// <summary>
    /// Upstream's <c>InterNames::generated</c>. The name has no location, so a memo needs
    /// the words module given explicitly.
    /// </summary>
    public static InterName Generated(InterNameGenerator? G, int fix, Wording W, WordsModule? words = null) =>
        GeneratedIn(G, fix, W, null, words);

    public static InterName Derived(InterNameGenerator G, InterName from, Wording W, WordsModule? words = null)
    {
        if (G.Ingen != DerivedIngen) InternalErrorException.Raise("not a derived generator", "inter/building-module/Chapter 1/Inter Namespace.w", 208);
        var iname = Multiple(G, from.LocationInHierarchy, W, words);
        iname.DerivedFrom = from;
        return iname;
    }

    public static PackageRequest? Location(InterName? iname) => iname?.LocationInHierarchy;

    public static InterSymbolsTable? Scope(InterName? iname)
    {
        if (iname is null) InternalErrorException.Raise("can't determine scope of null name", "inter/building-module/Chapter 1/Inter Namespace.w", 223);
        var P = Location(iname);
        if (P is null) InternalErrorException.Raise("can't determine scope of unlocated name", "inter/building-module/Chapter 1/Inter Namespace.w", 225);
        return InterPackage.Scope(Packaging.Incarnate(P));
    }

    public static InterSymbol ToSymbol(InterName iname)
    {
        if (iname.Symbol is null)
        {
            var identifier = Str.New();
            Writer(identifier, "%n", iname);
            var T = Scope(iname);
            iname.Symbol = InterSymbolsTable.CreateWithUniqueName(T, identifier);
        }
        return iname.Symbol;
    }

    public static TextStream? ToText(InterName? iname)
    {
        if (iname is null) return null;
        return InterSymbol.Identifier(ToSymbol(iname));
    }

    public static bool IsDefined(InterName? iname)
    {
        if (iname is null) return false;
        var S = ToSymbol(iname);
        return InterSymbol.IsDefined(S);
    }

    public static void AnnotateI(InterName iname, uint annotId, uint V) => SymbolAnnotation.SetI(ToSymbol(iname), annotId, V);

    public static void AnnotateB(InterName iname, uint annotId, uint V) => SymbolAnnotation.SetB(ToSymbol(iname), annotId, V);

    public static void AnnotateW(InterName iname, uint annotId, Wording W)
    {
        var S = ToSymbol(iname);
        var temp = Str.New();
        WordsOf(iname.LocationInHierarchy).Foundation.WriteTo(temp, "%W", W);
        SymbolAnnotation.SetT(InterPackage.Tree(InterSymbol.Package(S))!, InterSymbol.Package(S), S, annotId, temp);
    }

    public static int ReadAnnotation(InterName iname, uint annot) => SymbolAnnotation.GetI(ToSymbol(iname), annot);

    public static bool ReadAnnotationB(InterName iname, uint annot) => SymbolAnnotation.GetB(ToSymbol(iname), annot);

    public static void SetFlag(InterName iname, int f) => InterSymbol.SetFlag(ToSymbol(iname), f);

    public static void ClearFlag(InterName iname, int f) => InterSymbol.ClearFlag(ToSymbol(iname), f);

    public static void SetTranslation(InterName iname, TextStream? newText) => InterSymbol.SetTranslate(ToSymbol(iname), newText);

    public static TextStream? GetTranslation(InterName iname) => InterSymbol.GetTranslate(ToSymbol(iname));
}
