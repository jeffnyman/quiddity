// Ported from Inform 7, inter/bytecode-module: Chapter 3/Inter in Text Files.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>Reading and writing Inter trees as text (upstream's <c>TextualInter::</c>).</summary>
public static class TextualInter
{
    private sealed class IrlState
    {
        public int NoBlankLinesStacked;
        public InterBookmark WritePos = null!;
    }

    private sealed class TextualWriteState
    {
        public TextStream? To;
        public Func<InterTreeNode, bool>? Filter;
    }

    // ------------------------------------------------------------------------
    // Reading

    /// <summary>Reads a textual Inter file into the tree.</summary>
    public static void Read(InterTree I, Filename F)
    {
        var m = I.Module;
        var f = m.Foundation;
        m.LogIf(m.InterFileReadDA, "Reading textual inter file %f\n", F);
        InterInstruction.SuspendCrossReferencing(I);
        var irl = new IrlState { NoBlankLinesStacked = 0, WritePos = InterBookmark.AtStartOfThisRepository(I) };
        TextFiles.Read<object?>(f, F, false, "can't open inter file", false, (line, tfp, _) => ReadLine(m, line, tfp, irl), null, null);
        FinishReading(I);
    }

    /// <summary>
    /// Reads textual Inter from the given bytes, as <see cref="Read(InterTree, Filename)"/>
    /// reads it from a file whose name is <paramref name="F"/>.
    /// </summary>
    public static void Read(InterTree I, Filename? F, byte[] contents)
    {
        var m = I.Module;
        m.LogIf(m.InterFileReadDA, "Reading textual inter file %f\n", F);
        InterInstruction.SuspendCrossReferencing(I);
        var irl = new IrlState { NoBlankLinesStacked = 0, WritePos = InterBookmark.AtStartOfThisRepository(I) };
        TextFiles.Read<object?>(contents, false, (line, tfp, _) => ReadLine(m, line, tfp, irl), null, null, F);
        FinishReading(I);
    }

    private static void FinishReading(InterTree I)
    {
        ResolveForwardReferences(I);
        Primitives.IndexPrimitivesInTree(I);
        InterInstruction.ResumeCrossReferencing(I);
        InterInstruction.TreeLint(I);
    }

    private static void ReadLine(BytecodeModule m, TextStream line, TextFilePosition tfp, IrlState irl)
    {
        var eloc = InterErrors.FileLocation(line, tfp);
        if (Str.Len(line) == 0)
        {
            irl.NoBlankLinesStacked++;
            return;
        }
        for (var i = 0; i < irl.NoBlankLinesStacked; i++)
        {
            var bEloc = InterErrors.FileLocation(Str.Literal(""), tfp);
            var EB = ParseSingleLine(Str.New(), bEloc, irl.WritePos);
            if (EB is not null) InterErrors.Issue(m, EB);
        }
        irl.NoBlankLinesStacked = 0;
        var E = ParseSingleLine(line, eloc, irl.WritePos);
        if (E is not null) InterErrors.Issue(m, E);
    }

    public static InterErrorMessage? ParseSingleLine(TextStream line, InterErrorLocation eloc, InterBookmark writePos)
    {
        var ilp = new InterLineParse { Line = line, Set = SymbolAnnotation.NewAnnotationSet(), IndentLevel = 0 };

        for (var i = 0; i < Str.Len(ilp.Line); i++)
        {
            var c = Str.GetAt(ilp.Line, i);
            if (c == '\t') ilp.IndentLevel++;
            else if (c == ' ') return InterErrors.Plain(Str.Literal("spaces (rather than tabs) at beginning of line"), eloc);
            else break;
        }
        Str.TrimWhiteSpace(ilp.Line);
        if (Str.Len(ilp.Line) == 0) Streams.PutC('#', ilp.Line);

        while (InterBookmark.Package(writePos) is { } wp &&
            !InterPackage.IsARootPackage(wp) &&
            ilp.IndentLevel <= InterBookmark.Baseline(writePos))
            InterBookmark.MoveIntoPackage(writePos, InterPackage.Parent(wp));

        bool quoted = false;
        var cutoff = -1;
        for (var i = 0; i < Str.Len(ilp.Line); i++)
        {
            var c = Str.GetAt(ilp.Line, i);
            if (c == '"') quoted = !quoted;
            else if (c == '\\') i++;
            else if (!quoted && i > 0 &&
                Characters.IsWhitespace(Str.GetAt(ilp.Line, i - 1)) &&
                c == '_' && Str.GetAt(ilp.Line, i + 1) == '_')
            {
                if (cutoff == -1) cutoff = i - 1;
                var annot = Str.New();
                while (i < Str.Len(ilp.Line) && (quoted || !Characters.IsWhitespace(Str.GetAt(ilp.Line, i))))
                {
                    c = Str.GetAt(ilp.Line, i);
                    if (c == '"' && Str.GetAt(ilp.Line, i - 1) != '\\') quoted = !quoted;
                    Streams.PutC(c, annot);
                    i++;
                }
                var IA = SymbolAnnotation.ReadAnnotation(InterBookmark.Tree(writePos)!, annot, eloc, out var E);
                if (E is not null) return E;
                SymbolAnnotation.WriteToSet(InterBookmark.Tree(writePos)!.Module, IA.Annot!.Iatype, ilp.Set, IA);
            }
        }
        if (cutoff >= 0) Str.PutAt(ilp.Line, cutoff, 0);

        return InterInstruction.Match(ilp, eloc, writePos);
    }

    public static InterSymbol? NewSymbol(InterErrorLocation? eloc, InterSymbolsTable? T, TextStream? name, out InterErrorMessage? E)
    {
        E = null;
        var S = InterSymbolsTable.SymbolFromName(T, name);
        if (S is not null)
        {
            if (InterSymbol.MiscButUndefined(S)) return S;
            E = InterErrors.Quoted(Str.Literal("symbol already exists"), name, eloc);
            return null;
        }
        return InterSymbolsTable.SymbolFromNameCreating(T, name);
    }

    public static InterSymbol? FindSymbol(InterBookmark IBM, InterErrorLocation? eloc, TextStream? name, uint construct, out InterErrorMessage? E) =>
        FindSymbolInTable(InterBookmark.Scope(IBM), eloc, name, construct, out E);

    public static InterSymbol? FindSymbolInTable(InterSymbolsTable? T, InterErrorLocation? eloc, TextStream? name, uint construct, out InterErrorMessage? E)
    {
        E = null;
        InterSymbol? S;
        if (Str.GetFirstChar(name) == '/')
        {
            S = InterSymbolsTable.UrlToSymbol(InterPackage.Tree(InterSymbolsTable.Package(T))!, name);
            if (S is null)
            {
                var leaf = Str.New();
                for (var i = 0; i < Str.Len(name); i++)
                {
                    var c = Str.GetAt(name, i);
                    if (c == '/') Str.Clear(leaf);
                    else Streams.PutC(c, leaf);
                }
                if (Str.Len(leaf) == 0)
                {
                    E = InterErrors.Quoted(Str.Literal("URL ends in '/'"), name, eloc);
                    return null;
                }
                S = InterSymbolsTable.SymbolFromName(T, leaf);
                if (!(S is not null && Wiring.IsWiredToName(S) && Str.Eq(Wiring.WiredToName(S), name)))
                {
                    S = InterSymbolsTable.CreateWithUniqueName(T, leaf);
                    Wiring.WireToName(S, name);
                }
                return S;
            }
        }
        else S = InterSymbolsTable.SymbolFromName(T, name);
        if (S is null)
        {
            E = InterErrors.Quoted(Str.Literal("no such symbol"), name, eloc);
            return null;
        }
        if (construct != 0) return CheckConstruct(S, name, construct, eloc, out E);
        return S;
    }

    public static InterSymbol? FindGlobalSymbol(InterBookmark IBM, InterErrorLocation? eloc, TextStream? name, uint construct, out InterErrorMessage? E)
    {
        var I = InterBookmark.Tree(IBM)!;
        var T = InterTree.GlobalScope(I);
        E = null;
        var S = InterSymbolsTable.SymbolFromName(T, name);
        if (S is null)
        {
            E = InterErrors.Quoted(Str.Literal("no such symbol"), name, eloc);
            return null;
        }
        if (construct != 0) return CheckConstruct(S, name, construct, eloc, out E);
        return S;
    }

    private static InterSymbol? CheckConstruct(InterSymbol S, TextStream? name, uint construct, InterErrorLocation? eloc, out InterErrorMessage? E)
    {
        E = null;
        if (InterSymbol.DefinedElsewhere(S)) return S;
        if (InterSymbol.MiscButUndefined(S)) return S;
        var D = InterSymbol.Definition(S);
        if (D is not null && Inode.Isnt(D, construct))
        {
            var err = Str.New();
            S.OwningTable.Module.Foundation.WriteTo(err, "symbol has type %d not %d: ", Inode.GetConstructId(D), construct);
            InterSymbolsTable.WriteSymbolUrl(err, S);
            E = InterErrors.Quoted(err, name, eloc);
            return null;
        }
        return S;
    }

    public static void ResolveForwardReferences(InterTree I)
    {
        var eloc = InterErrors.FileLocation(null, null);
        InterTree.Traverse(I, RfrVisitor, eloc, null, (int)InterInstruction.PackageIst);
    }

    private static void RfrVisitor(InterTree I, InterTreeNode P, object? state)
    {
        var eloc = (InterErrorLocation)state!;
        var pack = PackageInstruction.AtThisHead(P);
        if (pack is null) InternalErrorException.Raise("no package defined here", "inter/bytecode-module/Chapter 3/Inter in Text Files.w", 272);
        var T = InterPackage.Scope(pack);
        if (T is null) InternalErrorException.Raise("package with no symbols", "inter/bytecode-module/Chapter 3/Inter in Text Files.w", 274);
        for (var i = 0; i < T!.SymbolArraySize; i++)
        {
            var S = T.SymbolArray[i];
            if (!Wiring.IsWiredToName(S)) continue;
            if (InterSymbol.IsPlug(S)) continue;
            var N = Wiring.WiredToName(S);
            InterSymbol? sTo;
            if (Str.GetFirstChar(N) == '/') sTo = InterSymbolsTable.UrlToSymbol(InterPackage.Tree(pack)!, N);
            else sTo = InterSymbolsTable.SymbolFromName(T, N);
            if (sTo is null)
                InterErrors.Issue(I.Module, InterErrors.Quoted(Str.Literal("unable to locate symbol"), N, eloc));
            else if (InterSymbol.IsSocket(S))
                Wiring.MakeSocketTo(S!, sTo);
            else
                Wiring.WireTo(S, sTo);
        }
    }

    // ------------------------------------------------------------------------
    // Writing

    /// <summary>The <c>%t</c> writer.</summary>
    public static void Writer(TextStream OUT, InterTree? I) => Write(OUT, I, null);

    public static void Write(TextStream? OUT, InterTree? I, Func<InterTreeNode, bool>? filter)
    {
        if (I is null)
        {
            Writers.WriteLiteral(OUT, "<no-inter>\n");
            return;
        }
        var tws = new TextualWriteState { To = OUT, Filter = filter };
        InterTree.TraverseRootOnly(I, Visitor, tws, -(int)InterInstruction.PackageIst);
        InterTree.Traverse(I, Visitor, tws, null, 0);
    }

    public static void WritePackage(TextStream? OUT, InterTree? I, InterPackage? pack)
    {
        if (I is null)
        {
            Writers.WriteLiteral(OUT, "<no-inter>\n");
            return;
        }
        var tws = new TextualWriteState { To = OUT, Filter = null };
        InterTree.Traverse(I, Visitor, tws, pack, 0);
    }

    private static void Visitor(InterTree I, InterTreeNode P, object? state)
    {
        var tws = (TextualWriteState)state!;
        if (tws.Filter is not null && !tws.Filter(P)) return;
        var E = InterInstruction.WriteConstructText(tws.To, P);
        if (E is not null) InterErrors.Issue(I.Module, E);
    }

    public static void WriteSymbol(TextStream? OUT, InterSymbol? S)
    {
        if (Wiring.IsWired(S)) InterSymbolsTable.WriteSymbolUrl(OUT, Wiring.CableEnd(S)!);
        else if (S is not null) S.OwningTable.Module.Foundation.WriteTo(OUT, "%S", InterSymbol.Identifier(S));
        else Writers.WriteLiteral(OUT, "<invalid-symbol>");
    }

    public static void WriteSymbolFrom(TextStream? OUT, InterTreeNode P, int field)
    {
        var S = InterSymbolsTable.SymbolFromIdNotFollowing(InterPackage.ScopeOf(P), P.W.Instruction[field]);
        WriteSymbol(OUT, S);
    }

    public static void WriteText(TextStream? OUT, TextStream? S)
    {
        Streams.PutC('"', OUT);
        for (var i = 0; i < Str.Len(S); i++)
        {
            var c = Str.GetAt(S, i);
            switch (c)
            {
                case 9:
                    Streams.PutC('\\', OUT);
                    Streams.PutC('t', OUT);
                    break;
                case 10:
                    Streams.PutC('\\', OUT);
                    Streams.PutC('n', OUT);
                    break;
                case '"':
                    Streams.PutC('\\', OUT);
                    Streams.PutC('"', OUT);
                    break;
                case '\\':
                    Streams.PutC('\\', OUT);
                    Streams.PutC('\\', OUT);
                    break;
                default:
                    Streams.PutC(c, OUT);
                    break;
            }
        }
        Streams.PutC('"', OUT);
    }

    public static InterErrorMessage? ParseLiteralText(TextStream parsedText, TextStream? S, int from, int to, InterErrorLocation? eloc)
    {
        InterErrorMessage? E = null;
        var literalMode = false;
        for (var i = 0; i < Str.Len(S); i++)
        {
            if (i < from || i > to) continue;
            var c = Str.GetAt(S, i);
            if (!literalMode)
            {
                if (c == '\\')
                {
                    literalMode = true;
                    continue;
                }
            }
            else
            {
                switch (c)
                {
                    case '\\': break;
                    case '"': break;
                    case 't': c = 9; break;
                    case 'n': c = 10; break;
                    default: E = InterErrors.Plain(Str.Literal("no such backslash escape"), eloc); break;
                }
            }
            if (!CharAcceptable(c)) E = InterErrors.Quoted(Str.Literal("bad character in text"), S, eloc);
            Streams.PutC(c, parsedText);
            literalMode = false;
        }
        if (E is not null) Str.Clear(parsedText);
        return E;
    }

    public static bool CharAcceptable(uint c) => !(c < 0x20 && c != 0x09 && c != 0x0a);

    // ------------------------------------------------------------------------
    // Value pairs

    public static void WritePair(TextStream? OUT, InterTreeNode P, InterPair pair)
    {
        var I = Inode.Tree(P)!;
        var f = I.Module.Foundation;
        if (InterValuePairs.IsNumber(pair))
        {
            switch (InterValuePairs.ToBase(pair))
            {
                case 10: f.WriteTo(OUT, "%d", InterValuePairs.ToNumber(pair)); break;
                case 2:
                case 16: f.WriteTo(OUT, "0x%x", InterValuePairs.ToNumber(pair)); break;
                default: Writers.WriteLiteral(OUT, "???"); break;
            }
        }
        else if (InterValuePairs.IsText(pair)) WriteText(OUT, InterValuePairs.ToText(I, pair));
        else if (InterValuePairs.IsReal(pair))
        {
            Writers.WriteLiteral(OUT, "r");
            WriteText(OUT, InterValuePairs.ToTextualReal(I, pair));
        }
        else if (InterValuePairs.IsSingularDword(pair))
        {
            Writers.WriteLiteral(OUT, "dw");
            WriteText(OUT, InterValuePairs.ToDictionaryWord(I, pair));
        }
        else if (InterValuePairs.IsPluralDword(pair))
        {
            Writers.WriteLiteral(OUT, "dwp");
            WriteText(OUT, InterValuePairs.ToDictionaryWord(I, pair));
        }
        else if (InterValuePairs.IsGlob(pair))
        {
            Writers.WriteLiteral(OUT, "glob");
            WriteText(OUT, InterValuePairs.ToGlobText(I, pair));
        }
        else if (InterValuePairs.IsUndef(pair)) Writers.WriteLiteral(OUT, "!undef");
        else if (InterValuePairs.IsSymbolic(pair))
            WriteSymbol(OUT, InterValuePairs.ToSymbolNotFollowing(pair, InterPackage.ScopeOf(P)));
        else Writers.WriteLiteral(OUT, "<invalid-value-type>");
    }

    public static InterErrorMessage? ParsePair(TextStream? line, InterErrorLocation? eloc, InterBookmark IBM, InterType typeWanted, TextStream S, out InterPair pair)
    {
        pair = default;
        var scope = InterBookmark.Scope(IBM);
        var I = InterBookmark.Tree(IBM)!;

        var firstChar = Str.GetFirstChar(S);
        var lastChar = Str.GetLastChar(S);
        var isIdentifier = false;
        if (Characters.IsAlpha(firstChar) || firstChar == '_')
        {
            isIdentifier = true;
            for (var i = 0; i < Str.Len(S); i++)
            {
                var ch = Str.GetAt(S, i);
                if (!Characters.IsAlpha(ch) && !Characters.IsDigit(ch) && ch != '_') isIdentifier = false;
            }
        }
        int quotedFrom = -1, quotedTo = -1;
        if (lastChar == '"')
        {
            for (var i = 0; i < Str.Len(S); i++)
                if (Str.GetAt(S, i) == '"')
                {
                    quotedFrom = i + 1;
                    quotedTo = Str.Len(S) - 2;
                    if (quotedFrom > quotedTo + 1) return InterErrors.Quoted(Str.Literal("mismatched quotes"), S, eloc);
                    break;
                }
        }
        if (Str.GetAt(S, 0) == '#' && Str.GetAt(S, 1) == '#') isIdentifier = true;

        var c0 = firstChar;
        if (c0 == '-' || Characters.IsDigit(c0))
        {
            int sign = 1, from = 0;
            uint numberBase = 10;
            if (Str.PrefixEq(S, Str.Literal("-"), 1)) { sign = -1; from = 1; }
            if (Str.PrefixEq(S, Str.Literal("0b"), 2)) { numberBase = 2; from = 2; }
            if (Str.PrefixEq(S, Str.Literal("0x"), 2)) { numberBase = 16; from = 2; }
            long N = 0;
            for (var i = 0; i < Str.Len(S); i++)
            {
                if (i < from) continue;
                var c = Str.GetAt(S, i);
                uint d;
                if (c >= 'a' && c <= 'z') d = c - 'a' + 10;
                else if (c >= 'A' && c <= 'Z') d = c - 'A' + 10;
                else if (c >= '0' && c <= '9') d = c - '0';
                else return InterErrors.Quoted(Str.Literal("bad digit"), S, eloc);
                if (d > numberBase) return InterErrors.Quoted(Str.Literal("bad digit for this number base"), S, eloc);
                N = unchecked(numberBase * N + d);
                if (i > 34) return InterErrors.Quoted(Str.Literal("value out of range"), S, eloc);
            }
            N = sign * N;
            if (numberBase == 10)
            {
                if (!InterTypes.LiteralIsInRange(N, typeWanted)) return InterErrors.Quoted(Str.Literal("value out of range"), S, eloc);
            }
            else if (!InterTypes.UnsignedLiteralIsInRange(N, typeWanted))
                return InterErrors.Quoted(Str.Literal("value out of range"), S, eloc);
            if (sign == -1) pair = InterValuePairs.SignedNumber(unchecked((int)N));
            else pair = InterValuePairs.NumberInBase(unchecked((uint)N), numberBase);
            return null;
        }

        if (quotedFrom == 1)
        {
            var text = Str.New();
            var E = ParseLiteralText(text, S, quotedFrom, quotedTo, eloc);
            pair = InterValuePairs.FromText(IBM, text);
            return E;
        }
        if (quotedFrom == 2 && Str.BeginsWithWideString(S, "r"))
        {
            var text = Str.New();
            var E = ParseLiteralText(text, S, quotedFrom, quotedTo, eloc);
            pair = InterValuePairs.RealFromI6Notation(IBM, text);
            return E;
        }
        if (quotedFrom == 3 && Str.BeginsWithWideString(S, "dw"))
        {
            var text = Str.New();
            var E = ParseLiteralText(text, S, quotedFrom, quotedTo, eloc);
            pair = InterValuePairs.FromSingularDword(IBM, text);
            return E;
        }
        if (quotedFrom == 4 && Str.BeginsWithWideString(S, "dwp"))
        {
            var text = Str.New();
            var E = ParseLiteralText(text, S, quotedFrom, quotedTo, eloc);
            pair = InterValuePairs.FromPluralDword(IBM, text);
            return E;
        }
        if (quotedFrom == 5 && Str.BeginsWithWideString(S, "glob"))
        {
            var text = Str.New();
            var E = ParseLiteralText(text, S, quotedFrom, quotedTo, eloc);
            pair = InterValuePairs.Glob(IBM, text);
            return E;
        }

        if (firstChar == '/')
        {
            var symb = InterSymbolsTable.WireToUrl(I, S, InterBookmark.Scope(IBM));
            var E = InterTypes.CanBeUsedAs(InterTypes.OfSymbol(symb), typeWanted, S, eloc);
            if (E is not null) return E;
            pair = InterValuePairs.Symbolic(IBM, symb);
            return null;
        }
        if (isIdentifier)
        {
            var symb = InterSymbolsTable.SymbolFromName(scope, S);
            if (symb is not null)
            {
                var E = InterTypes.CanBeUsedAs(InterTypes.OfSymbol(symb), typeWanted, S, eloc);
                if (E is not null) return E;
                pair = InterValuePairs.Symbolic(IBM, symb);
                return null;
            }
            symb = InterSymbolsTable.CreateWithUniqueName(InterBookmark.Scope(IBM), S);
            pair = InterValuePairs.Symbolic(IBM, symb);
            InterSymbol.SetFlag(symb, InterSymbol.SpeculativeIsymf);
            return null;
        }

        if (Str.Eq(S, Str.Literal("!undef")))
        {
            pair = InterValuePairs.Undef();
            return null;
        }

        return InterErrors.Quoted(Str.Literal("unrecognised value"), S, eloc);
    }

    public static void WriteOptionalTypeMarker(TextStream? OUT, InterTreeNode P, int field)
    {
        var type = InterTypes.FromTidInField(P, field);
        if (type.TypeName is not null)
        {
            Streams.PutC('(', OUT);
            WriteSymbolFrom(OUT, P, field);
            Writers.WriteLiteral(OUT, ") ");
        }
        else if (!InterTypes.IsUnchecked(type))
        {
            Streams.PutC('(', OUT);
            InterTypes.WriteType(OUT, type);
            Writers.WriteLiteral(OUT, ") ");
        }
    }

    public static void WriteCompulsoryTypeMarker(TextStream? OUT, InterTreeNode P, int field)
    {
        var type = InterTypes.FromTidInField(P, field);
        if (type.TypeName is not null) WriteSymbolFrom(OUT, P, field);
        else if (!InterTypes.IsUnchecked(type)) InterTypes.WriteType(OUT, type);
    }
}
