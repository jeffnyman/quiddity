// Ported from Inform 7, inter/bytecode-module: Chapter 1/The Inter Version.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The version of the Inter specification which this code reads and writes.</summary>
public static class InterVersion
{
    public static SemanticVersionNumber Current()
    {
        var v = VersionNumbers.FromText(Str.Literal("8.0.0"));
        if (VersionNumbers.IsNull(v)) InternalErrorException.Raise("malformed version number", "inter/bytecode-module/Chapter 1/The Inter Version.w", 74);
        return v;
    }

    public static bool CheckReadable(SemanticVersionNumber fileVersion) =>
        VersionNumberRanges.InRange(Current(), VersionNumberRanges.CompatibilityRange(fileVersion));

    public static void ToThreeWords(out uint w1, out uint w2, out uint w3)
    {
        var v = Current();
        w1 = unchecked((uint)v.VersionNumbers[0]);
        w2 = unchecked((uint)v.VersionNumbers[1]);
        w3 = unchecked((uint)v.VersionNumbers[2]);
    }

    public static SemanticVersionNumber FromThreeWords(FoundationModule f, uint w1, uint w2, uint w3)
    {
        var textual = Str.New();
        f.WriteTo(textual, "%d.%d.%d", w1, w2, w3);
        return VersionNumbers.FromText(textual);
    }
}
