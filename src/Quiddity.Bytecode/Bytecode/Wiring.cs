// Ported from Inform 7, inter/bytecode-module: Chapter 2/The Wiring.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>How a symbol is wired to another (upstream's <c>wiring_data</c>, held by value).</summary>
public struct WiringData
{
    public InterSymbol? ConnectsTo;
    public TextStream? WantsToConnectTo;
    public int IncomingWireCount;
}

/// <summary>Wiring symbols to each other, and plugs and sockets (upstream's <c>Wiring::</c>).</summary>
public static class Wiring
{
    public static WiringData NewWiringData(InterSymbol S) => new() { ConnectsTo = null, WantsToConnectTo = null, IncomingWireCount = 0 };

    public static bool IsWired(InterSymbol? S) => WiredTo(S) is not null;

    public static InterSymbol? WiredTo(InterSymbol? S) => S?.WiringInfo.ConnectsTo;

    public static InterSymbol? CableEnd(InterSymbol? S)
    {
        while (S is not null && S.WiringInfo.ConnectsTo is not null) S = S.WiringInfo.ConnectsTo;
        return S;
    }

    public static bool HasNoIncomingConnections(InterSymbol? S) => S is not null && S.WiringInfo.IncomingWireCount == 0;

    public static void WireTo(InterSymbol? S, InterSymbol? T)
    {
        if (S is null) InternalErrorException.Raise("null symbol cannot be wired", "inter/bytecode-module/Chapter 2/The Wiring.w", 98);
        if (InterSymbol.IsMetadataKey(S) || (T is not null && InterSymbol.IsMetadataKey(T)))
            InternalErrorException.Raise("metadata keys cannot be wired", "inter/bytecode-module/Chapter 2/The Wiring.w", 100);

        if (S!.WiringInfo.ConnectsTo == T) return;

        if (S.WiringInfo.ConnectsTo is { } old) old.WiringInfo.IncomingWireCount--;

        S.WiringInfo.ConnectsTo = T;
        S.WiringInfo.WantsToConnectTo = null;
        if (T is not null) T.WiringInfo.IncomingWireCount++;

        var m = S.OwningTable.Module;
        var f = m.Foundation;
        m.LogIf(m.InterSymbolsDA, "Wired $3 to $3\n", S, T);

        var c = 0;
        for (var W = S; W is not null; W = W.WiringInfo.ConnectsTo, c++)
            if (c == 1000)
            {
                f.WriteTo(f.StdErr, "Wiring caused circuit:\n");
                c = 0;
                for (var W2 = S; W2 is not null && c < 20; W2 = W2.WiringInfo.ConnectsTo, c++)
                    f.WriteTo(f.StdErr, "%d. %S\n", c, InterSymbol.Identifier(W2));
                f.WriteTo(f.StdErr, "...");
                InternalErrorException.Raise("made a circuit in wiring", "inter/bytecode-module/Chapter 2/The Wiring.w", 138);
            }
        c = 0;
        for (var W = S; W is not null; W = W.WiringInfo.ConnectsTo, c++)
            if (c == 100)
            {
                c = 0;
                for (var W2 = S; W2 is not null && c < 20; W2 = W2.WiringInfo.ConnectsTo, c++)
                    m.Log("%d. %S\n", c, InterSymbol.Identifier(W2));
                m.Log("...");
                InternalErrorException.Raise("probably made a circuit in wiring", "inter/bytecode-module/Chapter 2/The Wiring.w", 122);
            }
    }

    public static void ShortenWiring(InterSymbol S)
    {
        var E = CableEnd(S);
        if (S != E && WiredTo(S) != E) WireTo(S, E);
    }

    public static void WireToName(InterSymbol? S, TextStream? T)
    {
        if (S is null) InternalErrorException.Raise("null symbol cannot be wired", "inter/bytecode-module/Chapter 2/The Wiring.w", 165);
        if (InterSymbol.IsMetadataKey(S)) InternalErrorException.Raise("metadata keys cannot be wired", "inter/bytecode-module/Chapter 2/The Wiring.w", 166);
        if (Str.Len(T) == 0) InternalErrorException.Raise("symbols cannot be wired to the empty name", "inter/bytecode-module/Chapter 2/The Wiring.w", 167);
        WireTo(S, null);
        S!.WiringInfo.WantsToConnectTo = Str.Duplicate(T);
    }

    public static bool IsWiredToName(InterSymbol? S) => S is not null && Str.Len(S.WiringInfo.WantsToConnectTo) > 0;

    public static TextStream? WiredToName(InterSymbol? S) => S?.WiringInfo.WantsToConnectTo;

    // ------------------------------------------------------------------------
    // Sockets and plugs

    public static InterSymbol? FindSocket(InterTree I, TextStream? name)
    {
        var connectors = LargeScale.ConnectorsPackageIfItExists(I);
        var CT = InterPackage.Scope(connectors);
        if (connectors is not null)
        {
            var S = InterSymbolsTable.SymbolFromNameNotFollowing(CT, name);
            if (InterSymbol.IsSocket(S)) return S;
        }
        return null;
    }

    public static InterSymbol Socket(InterTree I, TextStream? name, InterSymbol? defn) =>
        SocketInner(I, name, defn, false);

    public static InterSymbol SocketOnePerNameOnly(InterTree I, TextStream? name, InterSymbol? defn) =>
        SocketInner(I, name, defn, true);

    public static InterSymbol SocketInner(InterTree I, TextStream? name, InterSymbol? defn, bool allowMultipleSocketsWithTheSameName)
    {
        var m = I.Module;
        var f = m.Foundation;
        if (defn is null) InternalErrorException.Raise("tried to make socket for nothing", "inter/bytecode-module/Chapter 2/The Wiring.w", 318);
        if (InterSymbol.IsSocket(defn))
        {
            if (I == InterPackage.Tree(InterSymbol.Package(defn)))
            {
                f.WriteTo(f.StdErr, "Socket '%S' ~~> socket ", name);
                InterSymbolsTable.WriteSymbolUrl(f.StdErr, defn!);
                f.WriteTo(f.StdErr, " ~~> ");
                InterSymbolsTable.WriteSymbolUrl(f.StdErr, CableEnd(defn)!);
                f.WriteTo(f.StdErr, "\n");
                InternalErrorException.Raise("tried to make socket for another socket in the same tree", "inter/bytecode-module/Chapter 2/The Wiring.w", 326);
            }
        }
        else if (IsWired(defn))
        {
            f.WriteTo(f.StdErr, "Socket %S ~~> ", name);
            InterSymbolsTable.WriteSymbolUrl(f.StdErr, defn!);
            f.WriteTo(f.StdErr, " ~~> ");
            InterSymbolsTable.WriteSymbolUrl(f.StdErr, CableEnd(defn)!);
            f.WriteTo(f.StdErr, "\n");
            InternalErrorException.Raise("tried to make socket for wired symbol", "inter/bytecode-module/Chapter 2/The Wiring.w", 334);
        }
        var connectors = LargeScale.EnsureConnectorsPackage(I);
        var CT = InterPackage.Scope(connectors);
        var socket = InterSymbolsTable.SymbolFromNameNotFollowing(CT, name);
        if (socket is not null)
        {
            if (!InterSymbol.IsSocket(socket))
                InternalErrorException.Raise("tried to make socket with same name as a plug", "inter/bytecode-module/Chapter 2/The Wiring.w", 341);
            if (!allowMultipleSocketsWithTheSameName && WiredTo(socket) != defn)
            {
                f.WriteTo(f.StdErr, "Socket %S has two defns\n", name);
                InterSymbolsTable.WriteSymbolUrl(f.StdErr, WiredTo(socket)!);
                f.WriteTo(f.StdErr, "\n");
                InterSymbolsTable.WriteSymbolUrl(f.StdErr, defn!);
                f.WriteTo(f.StdErr, "\n");
                InternalErrorException.Raise("tried to make inconsistent socket", "inter/bytecode-module/Chapter 2/The Wiring.w", 349);
            }
        }
        else
        {
            socket = InterSymbolsTable.CreateWithUniqueName(CT, name);
            MakeSocketTo(socket, defn);
            m.LogIf(m.InterConnectorsDA, "Socket $3 ~~> $3\n", socket, defn);
        }
        return socket;
    }

    public static void MakeSocketTo(InterSymbol S, InterSymbol? defn)
    {
        WireTo(S, defn);
        InterSymbol.MakeSocket(S);
    }

    public static InterSymbol Plug(InterTree I, TextStream? wanted)
    {
        var m = I.Module;
        var connectors = LargeScale.EnsureConnectorsPackage(I);
        var CT = InterPackage.Scope(connectors);
        var name = Str.New();
        m.Foundation.WriteTo(name, "_plug_%S", wanted);
        var plug = InterSymbolsTable.SymbolFromNameNotFollowing(CT, name);
        if (plug is not null)
        {
            if (!InterSymbol.IsPlug(plug))
                InternalErrorException.Raise("tried to make plug with same name as a socket", "inter/bytecode-module/Chapter 2/The Wiring.w", 379);
        }
        else
        {
            plug = InterSymbolsTable.CreateWithUniqueName(CT, name);
            MakePlugWantingIdentifier(plug, wanted);
            m.LogIf(m.InterConnectorsDA, "Plug $3 ~~> \"%S\"\n", plug, NameSoughtByLoosePlug(plug));
        }
        return plug;
    }

    public static void MakePlugWantingIdentifier(InterSymbol S, TextStream? wanted)
    {
        WireToName(S, wanted);
        InterSymbol.MakePlug(S);
    }

    public static bool IsLoosePlug(InterSymbol? S) => InterSymbol.IsPlug(S) && !IsWired(S);

    public static TextStream? NameSoughtByLoosePlug(InterSymbol? S) => IsLoosePlug(S) ? WiredToName(S) : null;

    public static void ConnectPlugsToSockets(InterTree I)
    {
        var m = I.Module;
        var connectors = LargeScale.ConnectorsPackageIfItExists(I);
        if (connectors is null) return;
        var ST = InterPackage.Scope(connectors);
        foreach (var S in InterSymbolsTable.Symbols(ST))
        {
            if (!IsLoosePlug(S)) continue;
            var name = NameSoughtByLoosePlug(S);
            var socket = FindSocket(I, name);
            if (socket is not null)
            {
                WirePlug(S, socket);
                continue;
            }
            var lastTick = -1;
            for (var i = 0; i < Str.Len(name); i++)
                if (Str.GetAt(name, i) == '`') lastTick = i;
            if (lastTick >= 0)
            {
                if (Str.PrefixEq(name, Str.Literal("implied`"), 8) || Str.PrefixEq(name, Str.Literal("main`"), 5))
                {
                    var N = Str.New();
                    var NS = Str.New();
                    for (var i = 8; i < lastTick; i++) Streams.PutC(Str.GetAt(name, i), NS);
                    if (Str.Eq(NS, Str.Literal("main"))) Str.Clear(NS);
                    for (var i = lastTick + 1; i < Str.Len(name); i++) Streams.PutC(Str.GetAt(name, i), N);
                    socket = FindSocket(I, N);
                    if (socket is not null)
                    {
                        m.LogIf(m.InterConnectorsDA, "Wire implied plug '%S' to socket with global name: $3\n", name, S);
                        WirePlug(S, socket);
                    }
                }
            }
        }
    }

    public static void WirePlug(InterSymbol? plug, InterSymbol to)
    {
        if (plug is null) InternalErrorException.Raise("no plug", "inter/bytecode-module/Chapter 2/The Wiring.w", 454);
        if (!InterSymbol.IsSocket(to)) InternalErrorException.Raise("not a socket", "inter/bytecode-module/Chapter 2/The Wiring.w", 455);
        var m = to.OwningTable.Module;
        m.LogIf(m.InterConnectorsDA, "Plug $3 ~~> socket $3\n", plug, to);
        WireTo(plug, to);
    }

    public static void LogConnectors(InterTree I)
    {
        var m = I.Module;
        var f = m.Foundation;
        m.Log("Connectors in tree %d:\n", I.AllocationId);
        Streams.Indent(f.DebugLog);
        var connectors = LargeScale.ConnectorsPackageIfItExists(I);
        if (connectors is not null)
        {
            var T = InterPackage.Scope(connectors);
            if (T is null) InternalErrorException.Raise("package with no symbols", "inter/bytecode-module/Chapter 2/The Wiring.w", 469);
            foreach (var S in InterSymbolsTable.Symbols(T))
            {
                if (InterSymbol.IsSocket(S))
                    m.Log("Socket (%dx ~~>) $3 ~~> $3\n", S.WiringInfo.IncomingWireCount, S, WiredTo(S));
                else if (InterSymbol.IsPlug(S))
                {
                    if (IsWired(S))
                        m.Log("Wired plug (%dx ~~>) $3 ~~> $3\n", S.WiringInfo.IncomingWireCount, S, WiredTo(S));
                    else
                        m.Log("Loose plug (%dx ~~>) $3 ~~> \"%S\"\n", S.WiringInfo.IncomingWireCount, S, NameSoughtByLoosePlug(S));
                }
                else m.Log("Anomalous $3\n", S);
            }
        }
        Streams.Outdent(f.DebugLog);
    }
}
