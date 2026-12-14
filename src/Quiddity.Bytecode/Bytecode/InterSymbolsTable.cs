// Ported from Inform 7, inter/bytecode-module: Chapter 2/Symbols Tables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>
/// The symbols of one package (upstream's <c>inter_symbols_table</c>), together with
/// upstream's <c>InterSymbolsTable::</c> functions. Tables are created through the
/// foundation registry because their allocation IDs determine sort orders and appear
/// in debugging output.
/// </summary>
public sealed class InterSymbolsTable : Allocated
{
    /// <summary>Upstream's <c>SYMBOL_BASE_VAL</c>: symbol IDs count up from here.</summary>
    public const uint SymbolBaseVal = 0x40000000;

    /// <summary>Upstream's <c>NO_SYMBOLS_WORTH_A_DICTIONARY</c>.</summary>
    public const int NoSymbolsWorthADictionary = 5;

    public BytecodeModule Module { get; private set; } = null!;
    public InterPackage? OwningPackage { get; internal set; }

    /// <summary>A dictionary of the symbols by name, made once the table is large enough.</summary>
    public Dict? SymbolsDictionary { get; internal set; }

    /// <summary>The symbols, indexed by ID minus <see cref="SymbolBaseVal"/>; entries may be null.</summary>
    public InterSymbol?[] SymbolArray { get; internal set; } = [];
    public int SymbolArraySize { get; internal set; }
    public uint NextFreeSymbolId { get; internal set; }
    public uint ResourceId { get; internal set; }

    public static InterSymbolsTable New(BytecodeModule m, uint resourceId)
    {
        var ST = m.Foundation.Memory.Create<InterSymbolsTable>();
        ST.Module = m;
        ST.OwningPackage = null;
        ST.SymbolsDictionary = null;
        ST.SymbolArraySize = 16;
        ST.SymbolArray = new InterSymbol?[ST.SymbolArraySize];
        ST.NextFreeSymbolId = SymbolBaseVal;
        ST.ResourceId = resourceId;
        return ST;
    }

    public static InterPackage? Package(InterSymbolsTable? ST) => ST?.OwningPackage;

    /// <summary>Upstream's <c>LOOP_OVER_SYMBOLS_TABLE(S, T)</c>: the symbols in ID order, skipping gaps.</summary>
    public static IEnumerable<InterSymbol> Symbols(InterSymbolsTable? T)
    {
        for (var i = 0; i < (T?.SymbolArraySize ?? 0); i++)
            if (T!.SymbolArray[i] is { } S) yield return S;
    }

    public static InterSymbol? SearchInner(InterSymbolsTable? T, TextStream? name, bool create, uint ID, bool wireFollowing)
    {
        if (T is null) InternalErrorException.Raise("no symbols table", "inter/bytecode-module/Chapter 2/Symbols Tables.w", 102);
        if (Str.Len(name) == 0)
        {
            if (create) InternalErrorException.Raise("cannot create a symbol with the empty name", "inter/bytecode-module/Chapter 2/Symbols Tables.w", 111);
            return null;
        }

        InterSymbol? S = null;
        if (T!.SymbolsDictionary is null)
        {
            foreach (var A in Symbols(T))
                if (Str.Eq(name, InterSymbol.Identifier(A)))
                {
                    S = A;
                    break;
                }
        }
        else
        {
            var de = Dictionaries.Find(T.SymbolsDictionary, name);
            if (de is not null) S = (InterSymbol?)Dictionaries.ValueForEntry(de);
        }
        if (S is not null)
        {
            if (wireFollowing) S = Wiring.CableEnd(S);
            return S;
        }

        if (!create) return null;

        if (ID == 0) ID = T.NextFreeSymbolId++;
        else if (T.NextFreeSymbolId <= ID) T.NextFreeSymbolId = ID + 1;
        S = InterSymbol.NewForSymbolsTable(name, T, ID);
        var index = (int)ID - (int)SymbolBaseVal;
        if (index < 0) InternalErrorException.Raise("bad symbol ID index", "inter/bytecode-module/Chapter 2/Symbols Tables.w", 146);
        if (index >= T.SymbolArraySize)
        {
            var newSize = T.SymbolArraySize;
            while (index >= newSize) newSize *= 4;
            var enlarged = new InterSymbol?[newSize];
            Array.Copy(T.SymbolArray, enlarged, T.SymbolArraySize);
            T.SymbolArraySize = newSize;
            T.SymbolArray = enlarged;
        }
        if (index >= T.SymbolArraySize) InternalErrorException.Raise("inter symbols expansion failed", "inter/bytecode-module/Chapter 2/Symbols Tables.w", 162);
        T.SymbolArray[index] = S;
        if (T.SymbolsDictionary is not null)
        {
            Dictionaries.Create(T.SymbolsDictionary, name);
            Dictionaries.WriteValue(T.SymbolsDictionary, name, S);
        }
        else if (T.NextFreeSymbolId - SymbolBaseVal >= NoSymbolsWorthADictionary)
        {
            T.SymbolsDictionary = Dictionaries.New(16, false);
            foreach (var A in Symbols(T))
            {
                Dictionaries.Create(T.SymbolsDictionary, InterSymbol.Identifier(A));
                Dictionaries.WriteValue(T.SymbolsDictionary, InterSymbol.Identifier(A), A);
            }
        }
        return S;
    }

    public static bool Unname(InterSymbolsTable T, TextStream? name)
    {
        var f = T.Module.Foundation;
        if (T.SymbolsDictionary is not null)
        {
            var E = Dictionaries.Find(T.SymbolsDictionary, name);
            if (E is not null)
            {
                var A = (InterSymbol)E.Value!;
                E.Value = null;
                A.IdentifierText = Str.New();
                f.WriteTo(A.IdentifierText, "nameless__%d", A.SymbolId);
                return true;
            }
        }
        else
        {
            foreach (var A in Symbols(T))
            {
                if (Str.Eq(InterSymbol.Identifier(A), name))
                {
                    A.IdentifierText = Str.New();
                    f.WriteTo(A.IdentifierText, "nameless__%d", A.SymbolId);
                    return true;
                }
            }
        }
        return false;
    }

    public static InterSymbol? SymbolFromName(InterSymbolsTable? T, TextStream? name) =>
        SearchInner(T, name, false, 0, true);

    public static InterSymbol? SymbolFromNameNotFollowing(InterSymbolsTable? T, TextStream? name) =>
        SearchInner(T, name, false, 0, false);

    public static InterSymbol SymbolFromNameCreating(InterSymbolsTable? T, TextStream? name) =>
        SearchInner(T, name, true, 0, true)!;

    public static InterSymbol SymbolFromNameCreatingAtId(InterSymbolsTable? T, TextStream? name, uint ID) =>
        SearchInner(T, name, true, ID, true)!;

    public static InterSymbol CreateWithUniqueName(InterSymbolsTable? T, TextStream? name) =>
        SymbolFromNameCreating(T, RenderIdentifierUnique(T, name));

    public static TextStream? RenderIdentifierUnique(InterSymbolsTable? T, TextStream? name)
    {
        int N = 1, A = 0;
        var stillUnduplicated = true;
        while (SymbolFromName(T, name) is not null)
        {
            if (stillUnduplicated)
            {
                name = Str.Duplicate(name);
                stillUnduplicated = false;
            }
            var tail = Str.New();
            T!.Module.Foundation.WriteTo(tail, "_%d", N++);
            if (A > 0) Str.Truncate(name, Str.Len(name) - A);
            A = Str.Len(tail);
            T.Module.Foundation.WriteTo(name, "%S", tail);
            Str.Truncate(name, 31);
        }
        return name;
    }

    public static InterSymbol? SymbolFromIdNotFollowing(InterSymbolsTable? T, uint ID)
    {
        if (T is null) return null;
        var index = unchecked((int)ID - (int)SymbolBaseVal);
        if (index < 0) return null;
        if (index >= T.SymbolArraySize) return null;
        return T.SymbolArray[index];
    }

    public static InterSymbol? SymbolFromId(InterSymbolsTable? T, uint ID) =>
        Wiring.CableEnd(SymbolFromIdNotFollowing(T, ID));

    public static InterSymbol? SymbolFromIdAtNode(InterTreeNode P, int x) =>
        SymbolFromId(InterPackage.ScopeOf(P), P.W.Instruction[x]);

    public static InterSymbol? GlobalSymbolFromIdAtNode(InterTreeNode P, int x) =>
        SymbolFromId(Inode.Globals(P), P.W.Instruction[x]);

    public static InterSymbol? SymbolFromIdInPackage(InterPackage? owner, uint ID) =>
        SymbolFromId(InterPackage.Scope(owner), ID);

    public static uint IdFromSymbolNotCreating(InterTree I, InterPackage? P, InterSymbol? S)
    {
        if (S is null) InternalErrorException.Raise("no symbol", "inter/bytecode-module/Chapter 2/Symbols Tables.w", 338);
        var T = InterPackage.Scope(P) ?? InterTree.GlobalScope(I);
        if (T != S!.OwningTable)
        {
            I.Module.Log("Symbol is $3, owned by $4, but we wanted ID from $4\n", S, S.OwningTable, T);
            InternalErrorException.Raise("ID not available in this scope", "inter/bytecode-module/Chapter 2/Symbols Tables.w", 343);
        }
        return S.SymbolId;
    }

    public static uint IdFromGlobalSymbol(InterTree I, InterSymbol? S) => IdFromSymbolNotCreating(I, null, S);

    public static uint IdFromSymbol(InterTree? I, InterPackage? P, InterSymbol? S)
    {
        if (S is null) InternalErrorException.Raise("no symbol", "inter/bytecode-module/Chapter 2/Symbols Tables.w", 426);
        var pTable = InterPackage.Scope(P) ?? InterTree.GlobalScope(I!);
        return IdFromSymbolInTable(pTable, S);
    }

    public static uint IdFromSymbolInTable(InterSymbolsTable? pTable, InterSymbol? S)
    {
        if (S is null) InternalErrorException.Raise("no symbol", "inter/bytecode-module/Chapter 2/Symbols Tables.w", 433);
        if (pTable is null) InternalErrorException.Raise("no table", "inter/bytecode-module/Chapter 2/Symbols Tables.w", 434);
        var spTable = S!.OwningTable;
        if (pTable != spTable)
        {
            pTable!.Module.LogIf(pTable.Module.InterSymbolsDA,
                "Seek ID of $3 from $4, which is not its owner $4\n", S, pTable, spTable);
            foreach (var E in Symbols(pTable))
                if (Wiring.WiredTo(E) == S)
                    return E.SymbolId;
            var X = CreateWithUniqueName(pTable, InterSymbol.Identifier(S));
            Wiring.WireTo(X, S);
            return X.SymbolId;
        }
        return S.SymbolId;
    }

    public static uint IdAtBookmark(InterBookmark IBM, InterSymbol? S) =>
        IdFromSymbol(InterBookmark.Tree(IBM), InterBookmark.Package(IBM), S);

    // ------------------------------------------------------------------------
    // URLs

    public static void WriteSymbolUrl(TextStream? OUT, InterSymbol S)
    {
        var f = S.OwningTable.Module.Foundation;
        var P = Package(S.OwningTable);
        if (P is null)
        {
            f.WriteTo(OUT, "%S", InterSymbol.Identifier(S));
            return;
        }
        var chain = new List<InterPackage>();
        while (P is not null)
        {
            if (chain.Count >= InterPackage.MaxUrlSymbolNameDepth) InternalErrorException.Raise("package nesting too deep", "inter/bytecode-module/Chapter 2/Symbols Tables.w", 490);
            chain.Add(P);
            P = InterPackage.Parent(P);
        }
        for (var i = chain.Count - 1; i >= 0; i--) f.WriteTo(OUT, "/%S", InterPackage.Name(chain[i]));
        f.WriteTo(OUT, "/%S", InterSymbol.Identifier(S));
    }

    public static InterSymbol? UrlToSymbol(InterTree I, TextStream? URL)
    {
        if (Str.GetFirstChar(URL) == '/')
        {
            InterPackage? atP = I.RootPackage;
            var C = Str.New();
            for (var i = 0; i < Str.Len(URL); i++)
            {
                var c = Str.GetAt(URL, i);
                if (c == '/')
                {
                    if (Str.Len(C) > 0)
                    {
                        atP = InterPackage.FromName(atP, C);
                        if (atP is null) return null;
                    }
                    Str.Clear(C);
                }
                else Streams.PutC(c, C);
            }
            return SymbolFromName(InterPackage.Scope(atP), C);
        }
        return SymbolFromName(InterTree.GlobalScope(I), URL);
    }

    public static InterSymbol? WireToUrl(InterTree I, TextStream? URL, InterSymbolsTable? T)
    {
        var S = UrlToSymbol(I, URL);
        if (S is null)
        {
            var leaf = Str.New();
            for (var i = 0; i < Str.Len(URL); i++)
            {
                var c = Str.GetAt(URL, i);
                if (c == '/') Str.Clear(leaf);
                else Streams.PutC(c, leaf);
            }
            if (Str.Len(leaf) == 0) return null;
            S = SymbolFromName(T, leaf);
            if (!(S is not null && Wiring.IsWiredToName(S) && Str.Eq(Wiring.WiredToName(S), URL)))
            {
                S = CreateWithUniqueName(T, leaf);
                Wiring.WireToName(S, URL);
            }
        }
        return S;
    }

    public static void RemoveSymbol(InterSymbol S)
    {
        var index = (int)S.SymbolId - (int)SymbolBaseVal;
        Wiring.WireTo(S, null);
        S.OwningTable.SymbolArray[index] = null;
    }

    /// <summary>The <c>$4</c> logger.</summary>
    public static void Log(TextStream OUT, InterSymbolsTable? ST)
    {
        if (ST is null)
        {
            Writers.WriteLiteral(OUT, "<null-stable>");
            return;
        }
        var f = ST.Module.Foundation;
        f.WriteTo(OUT, "<%d:", ST.AllocationId);
        var P = Package(ST);
        if (P is null) Writers.WriteLiteral(OUT, "(root)");
        else f.WriteTo(OUT, "$6", P);
        Writers.WriteLiteral(OUT, ">");
    }
}
