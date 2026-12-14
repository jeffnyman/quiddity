// Ported from Inform 7, inter/final-module: Chapter 4/Inform 6 Constants.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Runtime.CompilerServices;
using Quiddity.Arch;
using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Pipeline;

namespace Quiddity.Final;

/// <summary>Declaring Inform 6 constants and arrays (upstream's <c>I6TargetConstants::</c>).</summary>
public static class I6TargetConstants
{
    public static void CreateGenerator(CodeGenerator gtr)
    {
        gtr.DeclareConstant = DeclareConstant;
        gtr.BeginArray = BeginArray;
        gtr.ArrayEntry = ArrayEntry;
        gtr.EndArray = EndArray;
        gtr.NewAction = NewAction;
        gtr.CompileDictionaryWord = CompileDictionaryWord;
        gtr.CompileLiteralNumber = CompileLiteralNumber;
        gtr.CompileLiteralReal = CompileLiteralReal;
        gtr.CompileLiteralText = CompileLiteralText;
        gtr.CompileLiteralSymbol = CompileLiteralSymbol;
    }

    // ------------------------------------------------------------------------
    // Constant values

    /// <summary>
    /// Constants are layered by depth, so that a constant is always declared after any
    /// on which its value depends.
    /// </summary>
    public static void DeclareConstant(CodeGenerator gtr, CodeGeneration gen, InterSymbol constS, int form,
        TextStream? val)
    {
        var f = gen.Module.Foundation;
        var constName = InterSymbol.Trans(constS);
        // Leave undeclared any array used as a value of a property: it is compiled inline
        if (ConstantInstruction.IsInline(constS))
            return;
        // Leave undeclared any constant auto-declared by the I6 compiler
        if (Str.Eq(constName, Str.Literal("FLOAT_INFINITY")) ||
            Str.Eq(constName, Str.Literal("FLOAT_NINFINITY")) ||
            Str.Eq(constName, Str.Literal("FLOAT_NAN")) ||
            Str.Eq(constName, Str.Literal("nothing")) ||
            Str.Eq(constName, Str.Literal("#dict_par1")) ||
            Str.Eq(constName, Str.Literal("#dict_par2")))
            return;

        var depth = 1;
        if (constS is not null) depth = ConstantInstruction.ConstantDepth(constS);
        var saved = CodeGen.SelectLayered(gen, I6Target.ConstantsI7cgs, depth);
        var OUT = CodeGen.Current(gen);

        // The release number and serial code are declared with directives. (Upstream
        // returns here without deselecting, and so does this.)
        if (Str.Eq(constName, Str.Literal("Release")))
        {
            f.WriteTo(OUT, "Release ");
            VanillaConstants.DefinitionValue(gen, form, constS!, val);
            f.WriteTo(OUT, ";\n");
            return;
        }
        if (Str.Eq(constName, Str.Literal("Serial")))
        {
            f.WriteTo(OUT, "Serial ");
            VanillaConstants.DefinitionValue(gen, form, constS!, val);
            f.WriteTo(OUT, ";\n");
            return;
        }

        // Certain constants should be declared only if I6 has not already declared them
        var ifndefMe = Str.Eq(constName, Str.Literal("WORDSIZE")) ||
            Str.Eq(constName, Str.Literal("TARGET_ZCODE")) ||
            Str.Eq(constName, Str.Literal("TARGET_GLULX")) ||
            Str.Eq(constName, Str.Literal("DICT_WORD_SIZE")) ||
            Str.Eq(constName, Str.Literal("DICT_ENTRY_BYTES")) ||
            Str.Eq(constName, Str.Literal("DEBUG")) ||
            Str.Eq(constName, Str.Literal("cap_short_name"));
        if (ifndefMe) f.WriteTo(OUT, "#ifndef %S;\n", constName);
        f.WriteTo(OUT, "Constant %S = ", constName);
        VanillaConstants.DefinitionValue(gen, form, constS!, val);
        f.WriteTo(OUT, ";\n");
        if (ifndefMe) f.WriteTo(OUT, "#endif;\n");
        CodeGen.Deselect(gen, saved);
    }

    // ------------------------------------------------------------------------
    // Arrays

    /// <summary>
    /// Returns false for a command grammar array, which is written here entirely as an
    /// I6 <c>Verb</c> directive; true for an <c>Array</c>, whose entries Vanilla then gives.
    /// </summary>
    public static bool BeginArray(CodeGenerator gtr, CodeGeneration gen, TextStream? arrayName, InterSymbol? arrayS,
        InterTreeNode? P, int format, int zeroCount, StrongBox<SegmentationPos>? saved)
    {
        var f = gen.Module.Foundation;
        if (ConstantInstruction.ListFormat(P) == ConstantInstruction.ConstListFormatGrammar)
        {
            // Write a complete I6 Verb directive
            if (saved is not null) saved.Value = CodeGen.Select(gen, I6Target.CommandGrammarI7cgs);
            var OUT = CodeGen.Current(gen);
            f.WriteTo(OUT, "Verb");
            var marker = 2; // NOT_APPLICABLE
            var step = gen.FromStep;
            for (var i = 0; i < ConstantInstruction.ListLen(P); i++)
            {
                f.WriteTo(OUT, " ");
                var val = ConstantInstruction.ListEntry(P, i);
                if (InterValuePairs.IsSymbolic(val))
                {
                    var A = InterValuePairs.ToSymbolAt(val, P!);
                    if (A is null) InternalErrorException.Raise("bad aliased symbol", "inter/final-module/Chapter 4/Inform 6 Constants.w", 150);
                    var S = InterSymbol.Trans(A);
                    if (A == RunningPipelines.GetSymbol(step, RunningPipelines.VerbDirectiveMetaRpsym)) f.WriteTo(OUT, "meta");
                    else if (A == RunningPipelines.GetSymbol(step, RunningPipelines.VerbDirectiveDividerRpsym)) f.WriteTo(OUT, "\n\t*");
                    else if (A == RunningPipelines.GetSymbol(step, RunningPipelines.VerbDirectiveReverseRpsym)) f.WriteTo(OUT, "reverse");
                    else if (A == RunningPipelines.GetSymbol(step, RunningPipelines.VerbDirectiveSlashRpsym)) f.WriteTo(OUT, "/");
                    else if (A == RunningPipelines.GetSymbol(step, RunningPipelines.VerbDirectiveResultRpsym)) f.WriteTo(OUT, "->");
                    else if (A == RunningPipelines.GetSymbol(step, RunningPipelines.VerbDirectiveSpecialRpsym)) f.WriteTo(OUT, "special");
                    else if (A == RunningPipelines.GetSymbol(step, RunningPipelines.VerbDirectiveNumberRpsym)) f.WriteTo(OUT, "number");
                    else if (A == RunningPipelines.GetSymbol(step, RunningPipelines.VerbDirectiveNounRpsym)) f.WriteTo(OUT, "noun");
                    else if (A == RunningPipelines.GetSymbol(step, RunningPipelines.VerbDirectiveMultiRpsym)) f.WriteTo(OUT, "multi");
                    else if (A == RunningPipelines.GetSymbol(step, RunningPipelines.VerbDirectiveMultiinsideRpsym)) f.WriteTo(OUT, "multiinside");
                    else if (A == RunningPipelines.GetSymbol(step, RunningPipelines.VerbDirectiveMultiheldRpsym)) f.WriteTo(OUT, "multiheld");
                    else if (A == RunningPipelines.GetSymbol(step, RunningPipelines.VerbDirectiveHeldRpsym)) f.WriteTo(OUT, "held");
                    else if (A == RunningPipelines.GetSymbol(step, RunningPipelines.VerbDirectiveCreatureRpsym)) f.WriteTo(OUT, "creature");
                    else if (A == RunningPipelines.GetSymbol(step, RunningPipelines.VerbDirectiveTopicRpsym)) f.WriteTo(OUT, "topic");
                    else if (A == RunningPipelines.GetSymbol(step, RunningPipelines.VerbDirectiveMultiexceptRpsym)) f.WriteTo(OUT, "multiexcept");
                    else if (A == RunningPipelines.GetSymbol(step, RunningPipelines.VerbDirectiveNounFilterRpsym)) marker = 1;
                    else if (A == RunningPipelines.GetSymbol(step, RunningPipelines.VerbDirectiveScopeFilterRpsym)) marker = 0;
                    else if (Str.BeginsWithWideString(S, "##"))
                    {
                        // Write without sharps: I6 wants "-> Help", not "-> ##Help"
                        for (var j = 2; j < Str.Len(S); j++) Streams.PutC(Str.GetAt(S, j), OUT);
                    }
                    else
                    {
                        if (marker == 0) f.WriteTo(OUT, "scope=");
                        if (marker == 1) f.WriteTo(OUT, "noun=");
                        CompileLiteralSymbol(gtr, gen, A!);
                        marker = 2;
                    }
                }
                else
                {
                    CodeGen.Pair(gen, P, val);
                }
            }
            f.WriteTo(OUT, ";\n");
            return false;
        }
        else
        {
            // Begin an I6 Array directive. A table of one entry is written with the
            // bracketed syntax, since "table 10" would make ten blank entries
            if (saved is not null) saved.Value = CodeGen.Select(gen, I6Target.ArraysI7cgs);
            var OUT = CodeGen.Current(gen);
            f.WriteTo(OUT, "Array %S ", arrayName);
            switch (format)
            {
                case Generators.WordArrayFormat: f.WriteTo(OUT, "-->"); break;
                case Generators.ByteArrayFormat: f.WriteTo(OUT, "->"); break;
                case Generators.TableArrayFormat: f.WriteTo(OUT, "table"); break;
                case Generators.BufferArrayFormat: f.WriteTo(OUT, "buffer"); break;
            }
            if (zeroCount >= 0)
                f.WriteTo(OUT, " %d", zeroCount);
            else
                f.WriteTo(OUT, " [");
            return true;
        }
    }

    /// <summary>Entries are each followed by a semicolon, so that <c>4 -5</c> is not read as a subtraction.</summary>
    public static void ArrayEntry(CodeGenerator gtr, CodeGeneration gen, TextStream? entry, int format)
    {
        var OUT = CodeGen.Current(gen);
        gen.Module.Foundation.WriteTo(OUT, " %S;", entry);
    }

    public static void EndArray(CodeGenerator gtr, CodeGeneration gen, int format, int zeroCount,
        StrongBox<SegmentationPos>? saved)
    {
        var f = gen.Module.Foundation;
        var OUT = CodeGen.Current(gen);
        if (zeroCount < 0) f.WriteTo(OUT, " ];\n");
        else f.WriteTo(OUT, "; ! blank with extent %d\n", zeroCount);
        if (saved is not null) CodeGen.Deselect(gen, saved.Value);
    }

    // ------------------------------------------------------------------------
    // Actions

    /// <summary>
    /// True actions are created implicitly by <c>Verb</c> directives; fake actions are
    /// declared with <c>Fake_Action</c>.
    /// </summary>
    public static void NewAction(CodeGenerator gtr, CodeGeneration gen, TextStream name, bool trueAction, int N)
    {
        if (trueAction) return;
        var saved = CodeGen.Select(gen, I6Target.FakeActionsI7cgs);
        var OUT = CodeGen.Current(gen);
        gen.Module.Foundation.WriteTo(OUT, "Fake_Action %S;\n", name);
        CodeGen.Deselect(gen, saved);
    }

    // ------------------------------------------------------------------------
    // Literals

    public static void CompileLiteralNumber(CodeGenerator gtr, CodeGeneration gen, uint val, bool hexMode)
    {
        var OUT = CodeGen.Current(gen);
        if (hexMode) gen.Module.Foundation.WriteTo(OUT, "$%x", unchecked((int)val));
        else gen.Module.Foundation.WriteTo(OUT, "%d", unchecked((int)val));
    }

    public static void CompileLiteralReal(CodeGenerator gtr, CodeGeneration gen, TextStream? textual)
    {
        var OUT = CodeGen.Current(gen);
        if (Str.GetFirstChar(textual) != '-' && Str.GetFirstChar(textual) != '+')
            gen.Module.Foundation.WriteTo(OUT, "$+%S", textual);
        else
            gen.Module.Foundation.WriteTo(OUT, "$%S", textual);
    }

    /// <summary>
    /// Dictionary words are written in single quotation marks, with their own escapes; a
    /// one-character word gets <c>//</c> to tell it from a character constant.
    /// </summary>
    public static void CompileDictionaryWord(CodeGenerator gtr, CodeGeneration gen, TextStream? S, bool pluralise)
    {
        var f = gen.Module.Foundation;
        var OUT = CodeGen.Current(gen);
        var n = 0;
        f.WriteTo(OUT, "'");
        for (var i = 0; i < Str.Len(S); i++)
        {
            var c = Str.GetAt(S, i);
            if (c >= 0x100) f.WriteTo(OUT, "@{%04x}", unchecked((int)c));
            else
            {
                switch (c)
                {
                    case '/': if (Str.Len(S) == 1) f.WriteTo(OUT, "@{2F}"); else f.WriteTo(OUT, "/"); break;
                    case '\'': f.WriteTo(OUT, "^"); break;
                    case '^': f.WriteTo(OUT, "@{5E}"); break;
                    case '~': f.WriteTo(OUT, "@{7E}"); break;
                    case '@': f.WriteTo(OUT, "@{40}"); break;
                    default: Streams.PutC(c, OUT); break;
                }
            }
            if (TargetVMs.Is16Bit(gen.ForVM) && n++ > 32) break;
        }
        if (pluralise) f.WriteTo(OUT, "//p");
        else if (Str.Len(S) == 1) f.WriteTo(OUT, "//");
        f.WriteTo(OUT, "'");
    }

    /// <summary>
    /// Literal texts in double quotation marks, with escapes which differ between
    /// values, <c>print</c> statements and <c>box</c> quotations.
    /// </summary>
    public static void CompileLiteralText(CodeGenerator gtr, CodeGeneration gen, TextStream? S, bool escapeMode)
    {
        var f = gen.Module.Foundation;
        var OUT = CodeGen.Current(gen);
        f.WriteTo(OUT, "\"");
        if (!escapeMode)
        {
            f.WriteTo(OUT, "%S", S);
        }
        else if (gen.LiteralTextMode == CodeGen.BoxLtm)
        {
            for (var i = 0; i < Str.Len(S); i++)
            {
                var c = Str.GetAt(S, i);
                if (c >= 0x100) f.WriteTo(OUT, "@{%04x}", unchecked((int)c));
                else
                {
                    switch (c)
                    {
                        case '@': f.WriteTo(OUT, "@{40}"); break;
                        case '"': f.WriteTo(OUT, "~"); break;
                        case '^': f.WriteTo(OUT, "@{5E}"); break;
                        case '~': f.WriteTo(OUT, "@{7E}"); break;
                        case '\\': f.WriteTo(OUT, "@{5C}"); break;
                        case '\t': f.WriteTo(OUT, " "); break;
                        case '\n': f.WriteTo(OUT, "\"\n\""); break;
                        case Characters.NewlineInString: f.WriteTo(OUT, "\"\n\""); break;
                        default: Streams.PutC(c, OUT); break;
                    }
                }
            }
        }
        else if (gen.LiteralTextMode == CodeGen.PrintingLtm)
        {
            // As value mode, except that @, ^ and ~ must be escaped in decimal, and a
            // character after such an escape in hexadecimal so that it is not read as
            // a further digit
            var escChar = false;
            for (var i = 0; i < Str.Len(S); i++)
            {
                var c = Str.GetAt(S, i);
                if (c >= 0x100) f.WriteTo(OUT, "@{%04x}", unchecked((int)c));
                else
                {
                    switch (c)
                    {
                        case '@': f.WriteTo(OUT, "@@64"); escChar = true; continue;
                        case '"': f.WriteTo(OUT, "~"); break;
                        case '^': f.WriteTo(OUT, "@@94"); escChar = true; continue;
                        case '~': f.WriteTo(OUT, "@@126"); escChar = true; continue;
                        case '\\': f.WriteTo(OUT, "@{5C}"); break;
                        case '\t': f.WriteTo(OUT, " "); break;
                        case '\n': f.WriteTo(OUT, "^"); break;
                        case Characters.NewlineInString: f.WriteTo(OUT, "^"); break;
                        default:
                            if (escChar) f.WriteTo(OUT, "@{%02x}", unchecked((int)c));
                            else Streams.PutC(c, OUT);
                            break;
                    }
                }
                escChar = false;
            }
        }
        else
        {
            for (var i = 0; i < Str.Len(S); i++)
            {
                var c = Str.GetAt(S, i);
                if (c >= 0x100) f.WriteTo(OUT, "@{%04x}", unchecked((int)c));
                else
                {
                    switch (c)
                    {
                        case '@': f.WriteTo(OUT, "@{40}"); break;
                        case '"': f.WriteTo(OUT, "~"); break;
                        case '^': f.WriteTo(OUT, "@{5E}"); break;
                        case '~': f.WriteTo(OUT, "@{7E}"); break;
                        case '\\': f.WriteTo(OUT, "@{5C}"); break;
                        case '\t': f.WriteTo(OUT, " "); break;
                        case '\n': f.WriteTo(OUT, "^"); break;
                        case Characters.NewlineInString: f.WriteTo(OUT, "^"); break;
                        default: Streams.PutC(c, OUT); break;
                    }
                }
            }
        }
        f.WriteTo(OUT, "\"");
    }

    /// <summary>Names of constants are compiled just as themselves.</summary>
    public static void CompileLiteralSymbol(CodeGenerator gtr, CodeGeneration gen, InterSymbol A)
    {
        var OUT = CodeGen.Current(gen);
        gen.Module.Foundation.WriteTo(OUT, "%S", InterSymbol.Trans(A));
    }
}
