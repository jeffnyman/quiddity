// Ported from Inform 7, inter/final-module: Chapter 3/Final Textual Inter.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;

namespace Quiddity.Final;

/// <summary>The generator to textual Inter (upstream's <c>TextualTarget::</c>).</summary>
public static class TextualTarget
{
    public static void CreateGenerator(FinalModule m)
    {
        var textualInterCgt = Generators.New(m, "text");
        textualInterCgt.BeginGeneration = Text;
    }

    public static bool Text(CodeGenerator gtr, CodeGeneration gen)
    {
        if (gen.ToStream is not null) TextualInter.Write(gen.ToStream, gen.From, null);
        return true;
    }
}
