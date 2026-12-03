// Ported from Inform 7, runtime module: Chapter 4/Text Literals.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public sealed partial class RuntimeModule
{
    public int WnQuoteSuppressed = -1; // wn_quote_suppressed
}

public static partial class TextLiterals
{
    public static InterName? SmallBlock(CompilerModule cm, InterName? content)
    {
        var smallBlock = Enclosures.NewSmallBlockForConstant(cm);
        CompileSBArray(cm, smallBlock, content, 0);
        return smallBlock;
    }

    public static void CompileSBArray(CompilerModule cm, InterName? at, InterName? content, int perishable)
    {
        var save = EmitArrays.BeginUnchecked(cm, at);
        if (perishable != 0)
            EmitArrays.InameEntry(cm, Hierarchy.Find(cm, KitHierarchy.ConstantPerishableTextStorageHl));
        else
            EmitArrays.InameEntry(cm, Hierarchy.Find(cm, KitHierarchy.ConstantPackedTextStorageHl));
        EmitArrays.InameEntry(cm, content);
        EmitArrays.End(cm, save);
    }

    public static InterName? LongBlock(CompilerModule cm, InterName? at, TextStream? whatever)
    {
        var save = EmitArrays.BeginUnchecked(cm, at);
        TheHeap.EmitBlockValueHeader(cm, cm.Kinds.KText, 1, Str.Len(whatever) + 1);
        for (var i = 0; i < Str.Len(whatever); i++)
            EmitArrays.NumericEntry(cm, Str.GetAt(whatever, i));
        EmitArrays.NumericEntry(cm, 0);
        EmitArrays.End(cm, save);
        var smallBlock = Enclosures.NewSmallBlockForConstant(cm);
        save = EmitArrays.BeginUnchecked(cm, smallBlock);
        EmitArrays.InameEntry(cm, Hierarchy.Find(cm, KitHierarchy.ConstantUnpackedTextStorageHl));
        EmitArrays.InameEntry(cm, at);
        EmitArrays.End(cm, save);
        return smallBlock;
    }

    public static InterName? DefaultText(CompilerModule cm) =>
        SmallBlock(cm, Hierarchy.Find(cm, KitHierarchy.EmptyTextPackedHl));

    public static void SuppressQuoteExpansion(CompilerModule cm, Wording W) =>
        cm.Runtime.WnQuoteSuppressed = Wordings.FirstWn(W);

    public static int SuppressingOn(CompilerModule cm, Wording W)
    {
        var wn = cm.Runtime.WnQuoteSuppressed;
        if (wn >= 0 && Wordings.FirstWn(W) == wn) return 1;
        return 0;
    }

    public static InterName? ToValue(CompilerModule cm, Wording W) => ToValueInner(cm, W, 0);

    public static InterName? ToValueUnescaped(CompilerModule cm, Wording W) => ToValueInner(cm, W, 1);

    public static InterName? ToValueInner(CompilerModule cm, Wording W, int unesc)
    {
        var w1 = Wordings.FirstWn(W);
        var lexer = cm.Words.Lexer;
        if (Wide.Cmp(lexer.WordText(w1).AsSpan(), WideText.FromString("\"\"").AsSpan()) == 0)
            return DefaultText(cm);
        var unpacked = true;
        if (TargetVMs.Is16Bit(Task.Vm(cm))) unpacked = false;
        var lit = RuntimeModule.TextLiteralHl;
        if (unpacked) lit = RuntimeModule.UtextLiteralHl;
        var contentIname = Enclosures.NewIname(cm, RuntimeModule.LiteralsHap, lit);
        if (Task.WrapsExistingStoryfile(cm) != 0)
        {
            Emit.TextConstantLiteral(cm, contentIname, Str.Literal("--"));
            return SmallBlock(cm, contentIname);
        }
        var TLT = Str.New();
        var options = ValuesModule.CtDequote;
        if (SuppressingOn(cm, W) == 0)
        {
            if (unesc == 0) options += ValuesModule.CtExpandApostrophes;
            if (RTBibliographicData.InBibliographicMode(cm) != 0)
            {
                options += ValuesModule.CtRecogniseApostropheSubstitution;
                options += ValuesModule.CtRecogniseUnicodeSubstitution;
            }
        }
        if (unpacked) TranscodeText.FromWideStringForEmission(cm, TLT, lexer.WordText(w1));
        else TranscodeText.FromWideString(cm, TLT, lexer.WordText(w1), options);
        InterName? result;
        if (unpacked)
        {
            result = LongBlock(cm, contentIname, TLT);
        }
        else
        {
            Emit.TextConstantLiteral(cm, contentIname, TLT);
            result = SmallBlock(cm, contentIname);
        }
        return result;
    }
}
