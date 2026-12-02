// Ported from Inform 7, inter/building-module: Chapter 2/Identifier Finders.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Building;

/// <summary>
/// The conventions for matching an identifier to a symbol (upstream's
/// <c>identifier_finder</c>, which is passed and copied by value).
/// </summary>
public struct IdentifierFinder
{
    public int NoPriorities;
    public InterSymbolsTable?[] Priorities;
    public TextStream? FromNamespace;

    /// <summary>A copy, as upstream's assignment of the structure makes.</summary>
    public readonly IdentifierFinder Copy() => this with { Priorities = (InterSymbolsTable?[])Priorities.Clone() };
}

/// <summary>Upstream's <c>IdentifierFinders::</c> functions.</summary>
public static class IdentifierFinders
{
    public const int MaxIdentifierPriorities = 3;

    public static IdentifierFinder CommonNamesOnly() =>
        new() { NoPriorities = 0, Priorities = new InterSymbolsTable?[MaxIdentifierPriorities], FromNamespace = null };

    public static void NextPriority(ref IdentifierFinder finder, InterSymbolsTable? where)
    {
        if (finder.NoPriorities >= MaxIdentifierPriorities)
            throw new InternalErrorException("too many identifier finder priorities");
        finder.Priorities[finder.NoPriorities++] = where;
    }

    public static void SetNamespace(ref IdentifierFinder finder, TextStream? ns)
    {
        if (Str.Len(ns) > 0)
        {
            if (Str.Len(finder.FromNamespace) > 0) throw new InternalErrorException("namespace twice");
            finder.FromNamespace = Str.Duplicate(ns);
        }
    }

    public static InterSymbol? Find(InterTree I, TextStream? name, IdentifierFinder finder)
    {
        if (Str.GetAt(name, 0) == 0x00A7)
        {
            var SR = Str.New();
            Str.Copy(SR, name);
            Str.DeleteFirstCharacter(SR);
            Str.DeleteLastCharacter(SR);
            var S = InterSymbolsTable.UrlToSymbol(I, SR);
            if (S is not null) return S;
        }
        else
        {
            return FindIdentifier(I, name, finder);
        }
        I.Module.Log("Defeated on %S\n", name);
        throw new InternalErrorException("unable to find identifier");
    }

    private static InterSymbol? FindIdentifier(InterTree I, TextStream? name, IdentifierFinder finder)
    {
        var seek = name;
        var N = Str.New();
        var addNamespace = false;
        if (Str.Len(finder.FromNamespace) > 0)
        {
            addNamespace = true;
            for (var i = 0; i < Str.Len(name); i++)
                if (Str.GetAt(name, i) == '`')
                    addNamespace = false;
            if (addNamespace)
            {
                I.Module.Foundation.WriteTo(N, "%S`%S", finder.FromNamespace, name);
                seek = N;
            }
        }
        InterSymbol? S;
        for (var i = 0; i < finder.NoPriorities; i++)
        {
            S = InterSymbolsTable.SymbolFromName(finder.Priorities[i], seek);
            if (S is not null) return S;
        }
        S = LargeScale.FindArchitecturalSymbol(I, name);
        if (S is not null) return S;
        S = InterSymbolsTable.SymbolFromName(LargeScale.ConnectorsScope(I), seek);
        if (S is not null) return S;
        S = InterSymbolsTable.SymbolFromName(LargeScale.MainScope(I), name);
        if (S is not null) return S;
        if (addNamespace)
            S = InterNames.ToSymbol(HierarchyLocations.FindByImpliedName(I, name, finder.FromNamespace)!);
        else
            S = InterNames.ToSymbol(HierarchyLocations.FindByName(I, seek)!);
        return S;
    }

    public static InterSymbol? FindToken(InterTree I, InterSchemaToken t, IdentifierFinder finder)
    {
        if (t.AsQuoted is not null) return InterNames.ToSymbol((InterName)t.AsQuoted);
        var localVariableSymbol = t.Owner?.ParentSchema?.Owner.LocalVariableSymbol;
        if (localVariableSymbol is not null)
        {
            var lvar = localVariableSymbol(t.Material);
            if (lvar is not null) return lvar;
        }
        I.Module.LogIf(I.Module.InterConnectorsDA, "Finding token %S from namespace '%S'\n",
            t.Material, finder.FromNamespace);
        return Find(I, t.Material, finder);
    }
}
