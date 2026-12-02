// Ported from Inform 7, inter/final-module: Chapter 5/C Namespace.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Final;

/// <summary>How identifiers are used in the C code generated (upstream's <c>CNamespace::</c>).</summary>
public static class CNamespace
{
    public static void Initialise(CodeGenerator gtr)
    {
        gtr.MangleIdentifier = Mangle;
        gtr.DeclareConstant = DeclareConstant;
    }

    /// <summary>
    /// Mangles an Inter identifier into a C one: an identifier beginning <c>#</c>, used
    /// for actions and such, becomes <c>i7_ss_</c> followed by the identifier less any
    /// <c>#</c> or <c>$</c> characters; anything else gains the prefix <c>i7_mgl_</c>.
    /// </summary>
    public static void Mangle(CodeGenerator? gtr, TextStream? OUT, TextStream? identifier)
    {
        if (Str.GetFirstChar(identifier) == '#')
        {
            WriteLiteral(OUT, "i7_ss_");
            for (var i = 0; i < Str.Len(identifier); i++)
            {
                var c = Str.GetAt(identifier, i);
                if (c != '#' && c != '$') Streams.PutC(c, OUT);
            }
        }
        else
        {
            WriteLiteral(OUT, "i7_mgl_");
            Streams.Copy(OUT, identifier);
        }
    }

    public static void MangleWith(CodeGenerator? gtr, TextStream? OUT, TextStream? identifier, string modifier)
    {
        WriteLiteral(OUT, "i7_");
        WriteLiteral(OUT, modifier);
        Streams.PutC('_', OUT);
        Streams.Copy(OUT, identifier);
    }

    /// <summary>Opcodes such as <c>@fadd</c> become functions such as <c>i7_opcode_fadd</c>.</summary>
    public static void MangleOpcode(TextStream? OUT, TextStream? opcode)
    {
        WriteLiteral(OUT, "i7_opcode_");
        for (var i = 0; i < Str.Len(opcode); i++)
        {
            var c = Str.GetAt(opcode, i);
            if (c != '@') Streams.PutC(c, OUT);
        }
    }

    public static void MangleVariable(TextStream? OUT, TextStream? var)
    {
        WriteLiteral(OUT, "i7_var_");
        Streams.Copy(OUT, var);
    }

    internal static void WriteLiteral(TextStream? OUT, string s)
    {
        foreach (var c in s) Streams.PutC(c, OUT);
    }

    /// <summary>Local variables are translated to <c>local_</c> plus their names.</summary>
    public static void FixLocals(CodeGeneration gen) =>
        InterTree.Traverse(gen.From, SweepForLocals, gen, null, (int)InterInstruction.LocalIst);

    public static void SweepForLocals(InterTree I, InterTreeNode P, object? state)
    {
        var varName = LocalInstruction.Variable(P);
        var T = Str.New();
        WriteLiteral(T, "local_");
        Streams.Copy(T, InterSymbol.Identifier(varName));
        InterSymbol.SetTranslate(varName, T);
    }

    /// <summary>
    /// Constants become <c>#define</c>s; a few, which the C library needs early, go into
    /// the IDs and maxima segment.
    /// </summary>
    public static void DeclareConstant(CodeGenerator gtr, CodeGeneration gen, InterSymbol constS, int form,
        TextStream? val)
    {
        var name = InterSymbol.Trans(constS);
        var seg = CTarget.CConstantsI7cgs;
        if (Str.Eq(name, Str.Literal("Serial"))) seg = CTarget.CIdsAndMaximaI7cgs;
        if (Str.Eq(name, Str.Literal("Release"))) seg = CTarget.CIdsAndMaximaI7cgs;
        if (Str.Eq(name, Str.Literal("BASICINFORMKIT"))) seg = CTarget.CIdsAndMaximaI7cgs;
        if (Str.Eq(name, Str.Literal("DICT_WORD_SIZE"))) seg = CTarget.CIdsAndMaximaI7cgs;
        var saved = CodeGen.SelectLayered(gen, seg, ConstantInstruction.ConstantDepth(constS));
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "#define ");
        Mangle(gtr, OUT, name);
        CTarget.W(gen, OUT, " ");
        VanillaConstants.DefinitionValue(gen, form, constS, val);
        CTarget.W(gen, OUT, "\n");
        CodeGen.Deselect(gen, saved);
    }
}
