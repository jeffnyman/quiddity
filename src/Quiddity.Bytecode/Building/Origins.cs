// Ported from Inform 7, inter/building-module: Chapter 1/Origins.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Building;

/// <summary>Symbols standing for the source files that Inter code came from (upstream's <c>Origins::</c>).</summary>
public static class Origins
{
    public static void ClearSiteData(InterTree I)
    {
        var B = I.Site;
        B.OriginsCount = 0;
        B.LastFilename = Str.New();
        B.LastSymbol = null;
        B.FilenamesToSymbols = Dictionaries.New(32, false);
    }

    public static InterSymbol? FilenameToOrigin(InterTree I, TextStream? fn)
    {
        if (Str.Len(fn) == 0 || Str.Eq(fn, Str.Literal("-"))) return null;

        var B = I.Site;
        if (Str.Eq(fn, B.LastFilename)) return B.LastSymbol;

        InterSymbol symbol;
        var D = B.FilenamesToSymbols;
        if (Dictionaries.Find(D, fn) is not null)
        {
            symbol = (InterSymbol)Dictionaries.ReadValue(D, fn)!;
        }
        else
        {
            var scope = InterTree.GlobalScope(I);
            var sname = Str.New();
            I.Module.Foundation.WriteTo(sname, "origin_%d", ++B.OriginsCount);
            symbol = InterSymbolsTable.CreateWithUniqueName(scope, sname);
            LargeScale.EmitOrigin(I, symbol, fn);
            Dictionaries.Create(D, fn);
            Dictionaries.WriteValue(D, fn, symbol);
        }

        Str.Clear(B.LastFilename);
        Str.Copy(B.LastFilename, fn);
        B.LastSymbol = symbol;
        return symbol;
    }
}
