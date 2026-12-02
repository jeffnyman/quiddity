// Ported from Inform 7, inter/final-module: Chapter 3/Final Binary Inter.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;

namespace Quiddity.Final;

/// <summary>The generator to binary Inter (upstream's <c>BinaryTarget::</c>).</summary>
public static class BinaryTarget
{
    public static void CreateGenerator(FinalModule m)
    {
        var binaryInterCgt = Generators.New(m, "binary");
        binaryInterCgt.BeginGeneration = Text;
    }

    public static bool Text(CodeGenerator gtr, CodeGeneration gen)
    {
        if (gen.ToFile is not null) BinaryInter.Write(gen.ToFile, gen.From);
        return true;
    }
}
