// Ported from Inform 7, inter/final-module: Chapter 5/C Literals.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Final;

/// <summary>Text, numerical and other literals in C (upstream's <c>CLiteralsModel::</c>).</summary>
public static class CLiteralsModel
{
    /// <summary>Upstream's <c>C_generation_literals_model_data</c>.</summary>
    public sealed class Data
    {
        public int TextCount;
        public List<TextStream> Texts = [];
    }

    /// <summary>Upstream's <c>NEWLINE_IN_STRING</c>.</summary>
    private const uint NewlineInString = 0x7F;

    public static void Initialise(CodeGenerator gtr)
    {
        gtr.CompileDictionaryWord = CompileDictionaryWord;
        gtr.CompileLiteralNumber = CompileLiteralNumber;
        gtr.CompileLiteralReal = CompileLiteralReal;
        gtr.CompileLiteralText = CompileLiteralText;
        gtr.CompileLiteralSymbol = CompileLiteralSymbol;
        gtr.NewAction = NewAction;
    }

    public static void InitialiseData(CodeGeneration gen)
    {
        var d = CTarget.Data(gen).Litdata;
        d.TextCount = 0;
        d.Texts = [];
    }

    public static void Begin(CodeGeneration gen)
    {
        InitialiseData(gen);
        BeginText(gen);
    }

    public static void End(CodeGeneration gen) => EndText(gen);

    public static void CompileLiteralSymbol(CodeGenerator gtr, CodeGeneration gen, InterSymbol aliased)
    {
        var OUT = CodeGen.Current(gen);
        var S = InterSymbol.Trans(aliased);
        Generators.Mangle(gen, OUT, S);
    }

    public static void CompileLiteralNumber(CodeGenerator gtr, CodeGeneration gen, uint val, bool hexMode)
    {
        var OUT = CodeGen.Current(gen);
        if (hexMode) CTarget.W(gen, OUT, "0x%x", val);
        else CTarget.W(gen, OUT, "%d", val);
    }

    public static void CompileLiteralReal(CodeGenerator gtr, CodeGeneration gen, TextStream? textual)
    {
        var n = VanillaConstants.TextualRealToUint32(gen.Module.Foundation, textual);
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "(i7word_t) 0x%08x", n);
    }

    public static void BeginText(CodeGeneration gen)
    {
    }

    /// <summary>
    /// Text literals are compiled as references into an array of C strings, unless
    /// they are printed or boxed, when they are compiled as C string literals.
    /// </summary>
    public static void CompileLiteralText(CodeGenerator gtr, CodeGeneration gen, TextStream? S,
        bool noSpecialCharacters)
    {
        var OUT = CodeGen.Current(gen);
        if (gen.LiteralTextMode == CodeGen.RegularLtm)
        {
            var d = CTarget.Data(gen).Litdata;
            CTarget.W(gen, OUT, "(I7VAL_STRINGS_BASE + %d)", d.TextCount++);
            var T = Str.New();
            CompileTextLiteral(gen, T, S, noSpecialCharacters);
            d.Texts.Add(T);
        }
        else
        {
            CompileTextLiteral(gen, OUT, S, noSpecialCharacters);
        }
    }

    private static void CompileTextLiteral(CodeGeneration gen, TextStream? OUT, TextStream? S, bool noSpecialCharacters)
    {
        CTarget.W(gen, OUT, "\"");
        if (noSpecialCharacters)
        {
            // Print text almost raw
            for (var i = 0; i < Str.Len(S); i++)
            {
                var c = Str.GetAt(S, i);
                switch (c)
                {
                    case '"': CTarget.W(gen, OUT, "\\\""); break;
                    case '\\': CTarget.W(gen, OUT, "\\\\"); break;
                    case '\t': CTarget.W(gen, OUT, " "); break;
                    case '\n': CTarget.W(gen, OUT, "\\n"); break;
                    case NewlineInString: CTarget.W(gen, OUT, "\\n"); break;
                    default: Streams.PutC(c, OUT); break;
                }
            }
        }
        else
        {
            // Print text expanding out Inform 6 escape characters
            for (var i = 0; i < Str.Len(S); i++)
            {
                var c = Str.GetAt(S, i);
                switch (c)
                {
                    case '@':
                        if (Str.GetAt(S, i + 1) == '@')
                        {
                            uint cc = 0; i++;
                            while (Characters.IsDigit(Str.GetAt(S, ++i)))
                                cc = unchecked(10 * cc + (Str.GetAt(S, i) - '0'));
                            if (cc == '\n' || cc == '"' || cc == '\\') Streams.PutC('\\', OUT);
                            Streams.PutC(cc, OUT);
                            i--;
                        }
                        else if (Str.GetAt(S, i + 1) == '{')
                        {
                            uint cc = 0; i++;
                            while (Str.GetAt(S, ++i) != '}' && Str.GetAt(S, i) != 0)
                                cc = unchecked(16 * cc + HexVal(Str.GetAt(S, i)));
                            if (cc == '\n' || cc == '"' || cc == '\\') Streams.PutC('\\', OUT);
                            Streams.PutC(cc, OUT);
                        }
                        else CTarget.W(gen, OUT, "@");
                        break;
                    case '~':
                    case '"': CTarget.W(gen, OUT, "\\\""); break;
                    case '\\': CTarget.W(gen, OUT, "\\\\"); break;
                    case '\t': CTarget.W(gen, OUT, " "); break;
                    case '^':
                    case '\n': CTarget.W(gen, OUT, "\\n"); break;
                    case NewlineInString: CTarget.W(gen, OUT, "\\n"); break;
                    default: Streams.PutC(c, OUT); break;
                }
            }
        }
        CTarget.W(gen, OUT, "\"");
    }

    public static uint HexVal(uint c)
    {
        if (c >= '0' && c <= '9') return c - '0';
        if (c >= 'a' && c <= 'f') return c - 'a' + 10;
        if (c >= 'A' && c <= 'F') return c - 'A' + 10;
        return 0;
    }

    public static void EndText(CodeGeneration gen)
    {
        var saved = CodeGen.Select(gen, CTarget.CQuotedTextI7cgs);
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "#define i7_mgl_Grammar__Version 2\n");
        CTarget.W(gen, OUT, "char *i7_texts[] = {\n");
        foreach (var T in CTarget.Data(gen).Litdata.Texts)
            CTarget.W(gen, OUT, "%S, ", T);
        CTarget.W(gen, OUT, "\"\" };\n");
        CodeGen.Deselect(gen, saved);
    }

    public static int SizeOfStringArea(CodeGeneration gen) => CTarget.Data(gen).Litdata.TextCount;

    public static void NewAction(CodeGenerator gtr, CodeGeneration gen, TextStream name, bool trueAction, int N)
    {
        if (trueAction)
        {
            var saved2 = CodeGen.Select(gen, CTarget.CActionsSymbolsI7cgs);
            var OUT2 = CodeGen.Current(gen);
            CTarget.W(gen, OUT2, "#define %S %d\n", CTarget.SymbolsHeaderIdentifier(gen, "A", name), N);
            CodeGen.Deselect(gen, saved2);
        }
        var O = Str.New();
        var M = Str.New();
        CTarget.W(gen, O, "##%S", name);
        CNamespace.Mangle(gtr, M, O);

        var saved = CodeGen.Select(gen, CTarget.CActionsI7cgs);
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "#define %S %d\n", M, N);
        CodeGen.Deselect(gen, saved);
    }

    public static void CompileDictionaryWord(CodeGenerator gtr, CodeGeneration gen, TextStream? S, bool pluralise)
    {
        var OUT = CodeGen.Current(gen);
        var dw = VanillaIF.TextToNounDword(gen, S, pluralise);
        CNamespace.Mangle(gtr, OUT, dw.Identifier);
    }
}
