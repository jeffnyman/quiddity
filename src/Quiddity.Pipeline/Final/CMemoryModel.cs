// Ported from Inform 7, inter/final-module: Chapter 5/C Memory Model.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Runtime.CompilerServices;
using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Final;

/// <summary>
/// How arrays of all kinds are stored in C, as a single byte array of initial memory
/// (upstream's <c>CMemoryModel::</c>).
/// </summary>
public static class CMemoryModel
{
    /// <summary>Upstream's <c>C_generation_memory_model_data</c>.</summary>
    public sealed class Data
    {
        /// <summary>1 more than the largest legal byte address.</summary>
        public int Himem;

        /// <summary>The name of the array currently being compiled.</summary>
        public TextStream ArrayName = null!;

        /// <summary>The number of entries so far in the array currently being compiled.</summary>
        public int EntryCount;
    }

    public static void Initialise(CodeGenerator gtr)
    {
        gtr.WordToByte = WordToByte;
        gtr.BeginArray = BeginArray;
        gtr.ArrayEntry = ArrayEntry;
        gtr.EndArray = (g, gen, format, zeroCount, saved) => EndArray(g, gen, format, zeroCount, saved);
    }

    public static void InitialiseData(CodeGeneration gen)
    {
        var d = CTarget.Data(gen).Memdata;
        d.Himem = 0;
        d.ArrayName = Str.New();
        d.EntryCount = 0;
    }

    /// <summary>Memory begins with a 64-byte header, all zero.</summary>
    public static void Begin(CodeGeneration gen)
    {
        var saved = CodeGen.Select(gen, CTarget.CMemoryArrayI7cgs);
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "i7byte_t i7_initial_memory[] = {\n");
        for (var i = 0; i < 64; i++) CTarget.W(gen, OUT, "0, ");
        CTarget.W(gen, OUT, "/* header */\n");
        CTarget.Data(gen).Memdata.Himem += 64;
        CodeGen.Deselect(gen, saved);
    }

    public static void End(CodeGeneration gen)
    {
        var saved = CodeGen.Select(gen, CTarget.CMemoryArrayI7cgs);
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "};\n");
        CodeGen.Deselect(gen, saved);

        saved = CodeGen.Select(gen, CTarget.CIdsAndMaximaI7cgs);
        OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "#define i7_static_himem %d\n", CTarget.Data(gen).Memdata.Himem);
        CodeGen.Deselect(gen, saved);
    }

    public static bool BeginArray(CodeGenerator? gtr, CodeGeneration gen, TextStream? arrayName, InterSymbol? arrayS,
        InterTreeNode? P, int format, int zeroCount, StrongBox<SegmentationPos>? saved)
    {
        var d = CTarget.Data(gen).Memdata;
        Str.Clear(d.ArrayName);
        CTarget.W(gen, d.ArrayName, "%S", arrayName);
        d.EntryCount = 0;
        if (ConstantInstruction.ListFormat(P) == ConstantInstruction.ConstListFormatGrammar)
        {
            // Short-circuit the usual Vanilla algorithm by compiling the whole array now
            if (saved is not null) saved.Value = CodeGen.Select(gen, CTarget.CVerbArraysI7cgs);
            VanillaIF.VerbGrammar(gtr!, gen, arrayS, P!);
            return false;
        }
        // Declare this array in concert with the Vanilla algorithm
        if (saved is not null) saved.Value = CodeGen.Select(gen, CTarget.CArraysI7cgs);
        var formatName = Str.Literal("unknown");
        switch (format)
        {
            case Generators.ByteArrayFormat: formatName = Str.Literal("byte"); break;
            case Generators.WordArrayFormat: formatName = Str.Literal("word"); break;
            case Generators.BufferArrayFormat: formatName = Str.Literal("buffer"); break;
            case Generators.TableArrayFormat: formatName = Str.Literal("table"); break;
        }
        // Define a constant for the byte address in memory where the array begins
        {
            var saved2 = CodeGen.Select(gen, CTarget.CPredeclarationsI7cgs);
            var OUT = CodeGen.Current(gen);
            CTarget.W(gen, OUT, "#define ");
            CNamespace.Mangle(gtr, OUT, arrayName);
            CTarget.W(gen, OUT, " %d /* = position in memory of %S array %S */\n", d.Himem, formatName, arrayName);
            if (arrayS is not null)
                SymbolAnnotation.SetI(arrayS, SymbolAnnotation.CArrayAddressIann, (uint)d.Himem);
            CodeGen.Deselect(gen, saved2);
        }
        if (format == Generators.TableArrayFormat || format == Generators.BufferArrayFormat)
        {
            // Place the extent entry N at index 0
            var extname = Str.New();
            CNamespace.Mangle(gtr, extname, arrayName);
            CNamespace.WriteLiteral(extname, "__xt");
            ArrayEntry(gtr, gen, extname, format);
        }
        for (var i = 0; i < zeroCount; i++) ArrayEntry(gtr, gen, Str.Literal("0"), format);
        return true;
    }

    /// <summary>
    /// Writes an entry into initial memory: a word, as four bytes in big-endian order,
    /// or a single byte.
    /// </summary>
    public static void ArrayEntry(CodeGenerator? gtr, CodeGeneration gen, TextStream? entry, int format)
    {
        var d = CTarget.Data(gen).Memdata;
        var saved = CodeGen.Select(gen, CTarget.CMemoryArrayI7cgs);
        var OUT = CodeGen.Current(gen);
        if (format == Generators.TableArrayFormat || format == Generators.WordArrayFormat)
        {
            CTarget.W(gen, OUT, "    I7BYTE_0(%S), I7BYTE_1(%S), I7BYTE_2(%S), I7BYTE_3(%S), /* %d */\n",
                entry, entry, entry, entry, d.Himem);
            d.Himem += 4;
        }
        else
        {
            CTarget.W(gen, OUT, "    (i7byte_t) %S, /* %d */\n", entry, d.Himem);
            d.Himem += 1;
        }
        CodeGen.Deselect(gen, saved);
        d.EntryCount++;
    }

    public static void EndArray(CodeGenerator? gtr, CodeGeneration gen, int format, int zeroCount,
        StrongBox<SegmentationPos>? saved)
    {
        var d = CTarget.Data(gen).Memdata;
        var xSaved = CodeGen.Select(gen, CTarget.CPredeclarationsI7cgs);
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "#define ");
        CNamespace.Mangle(gtr, OUT, d.ArrayName);
        CTarget.W(gen, OUT, "__xt %d\n", d.EntryCount - 1);
        CodeGen.Deselect(gen, xSaved);
        if (saved is not null) CodeGen.Deselect(gen, saved.Value);
    }

    /// <summary>Whether a store through this reference is handled by the memory model.</summary>
    public static bool HandleStoreByRef(CodeGeneration gen, InterTreeNode? refNode)
    {
        if (ReferenceInstruction.NodeIsRefTo(gen.From, refNode, Primitives.LookupBip)) return true;
        if (ReferenceInstruction.NodeIsRefTo(gen.From, refNode, Primitives.LookupbyteBip)) return true;
        return false;
    }

    public static int InvokePrimitive(CodeGeneration gen, uint bip, InterTreeNode P)
    {
        var OUT = CodeGen.Current(gen);
        switch (bip)
        {
            case Primitives.LookupBip:
                CTarget.W(gen, OUT, "i7_read_word(proc, "); CTarget.VNode(gen, P, 1);
                CTarget.W(gen, OUT, ", "); CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ")");
                break;
            case Primitives.LookupbyteBip:
                CTarget.W(gen, OUT, "i7_read_byte(proc, "); CTarget.VNode(gen, P, 1);
                CTarget.W(gen, OUT, " + "); CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ")");
                break;
            default:
                return CProgramControl.NotApplicable;
        }
        return 0;
    }

    public static void WordToByte(CodeGenerator gtr, CodeGeneration gen, TextStream? OUT, TextStream? val, int b) =>
        CTarget.W(gen, OUT, "I7BYTE_%d(%S)", b, val);
}
