// Ported from Inform 7, runtime module: Chapter 5/Literal Patterns.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

using static RuntimeModule;
using static Quiddity.Pipeline.KitHierarchy;

/// <summary>Upstream's <c>literal_pattern_compilation_data</c>.</summary>
public sealed class LiteralPatternCompilationData
{
    public PackageRequest? LpPackage;
    public InterName? PrintFnIname;
    public InterName? ParseFnIname;
    public int ParseFnRequired;
    public ParseNode? WhereCreated;
}

/// <summary>Upstream's <c>digit_manager</c>.</summary>
public sealed class DigitManager : Allocated
{
    public InterName? FunctionIname;
    public TextStream? Text;
    public int Category;
}

public sealed partial class RuntimeModule
{
    public const int DigitPrinterNsdf = 0; // DIGIT_PRINTER_NSDF
    public const int ValuesPrinterNsdf = 1; // VALUES_PRINTER_NSDF
    public const int DigitReaderNsdf = 2; // DIGIT_READER_NSDF
    public const int NoDefinedNsdfValues = 3; // NO_DEFINED_NSDF_VALUES

    public int LiteralPatternParsingEnabled; // literal_pattern_parsing_enabled
    public Dict?[] DigitsInameD = new Dict?[4]; // digits_iname_D
}

/// <summary>Compiled code to print and parse values expressed as literals (upstream's <c>RTLiteralPatterns::</c>).</summary>
public static partial class RTLiteralPatterns
{
    public static LiteralPatternCompilationData? NewCompilationData(CompilerModule cm, LiteralPattern? lp) =>
        new()
        {
            LpPackage = null,
            PrintFnIname = null,
            ParseFnIname = null,
            ParseFnRequired = 0,
            WhereCreated = cm.Syntax.CurrentSentence,
        };

    public static PackageRequest? Package(CompilerModule cm, LiteralPattern? lp)
    {
        if (lp is null) InternalErrorException.Raise("null lp", "inform7/runtime-module/Chapter 5/Literal Patterns.w", 33);
        lp!.CompilationData.LpPackage ??=
            Hierarchy.LocalPackageTo(cm, LiteralPatternsHap, lp.CompilationData.WhereCreated);
        return lp.CompilationData.LpPackage;
    }

    public static InterName? PrintFnIname(CompilerModule cm, LiteralPattern? lp)
    {
        lp!.CompilationData.PrintFnIname ??= Hierarchy.MakeInameIn(cm, LpPrintFnHl, Package(cm, lp));
        return lp.CompilationData.PrintFnIname;
    }

    public static InterName? ParseFnIname(CompilerModule cm, LiteralPattern? lp, int require)
    {
        lp!.CompilationData.ParseFnIname ??= Hierarchy.MakeInameIn(cm, LpParseFnHl, Package(cm, lp));
        if ((require != 0) && (lp.CompilationData.ParseFnRequired == 0))
        {
            lp.CompilationData.ParseFnRequired = 1;
            var desc = Str.New();
            cm.Foundation.WriteTo(desc, "literal pattern '%W' parser", lp.PrototypeText);
            Sequence.Queue(cm, ParserCompilationAgent, lp, desc);
        }
        return lp.CompilationData.ParseFnIname;
    }

    public static void EnableParsing(CompilerModule cm) => cm.Runtime.LiteralPatternParsingEnabled = 1;

    public static void Compile(CompilerModule cm)
    {
        foreach (var lp in cm.Foundation.Memory.LoopOver<LiteralPattern>())
        {
            var desc = Str.New();
            cm.Foundation.WriteTo(desc, "literal pattern '%W'", lp.PrototypeText);
            Sequence.Queue(cm, CompilationAgent, lp, desc);
        }
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var lp = (LiteralPattern)t!.Data!;

        {
            var iname = RTLiteralPatterns.PrintFnIname(cm, lp);
            var save = ImperativeFunctions.Begin(cm, iname);
            var value_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("value"));
            var rem_s = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("rem"));
            var S_s = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("S"));


            {
                RTLiteralPatterns.CommentUseOfLp(cm, lp);
                int ec = 0, oc = 0;
                for (int tc = 0; tc < lp.NoLpTokens; tc++)
                {
                    if (lp.LpElements[ec].PreambleOptional != 0)

                    {
                        if (oc == ec)
                        {
                            var lpe = lp.LpElements[ec];
                            if (ec == 0)
                            {
                                EmitCode.Inv(cm, Primitives.IfBip);
                                EmitCode.Down(cm);
                                EmitCode.Inv(cm, Primitives.EqBip);
                                EmitCode.Down(cm);

                                {
                                    if (lpe.ElementOffset != 0)
                                    {
                                        EmitCode.Inv(cm, Primitives.PlusBip);
                                        EmitCode.Down(cm);
                                    }
                                    if (lpe.ElementRange >= 0)
                                    {
                                        EmitCode.Inv(cm, Primitives.ModuloBip);
                                        EmitCode.Down(cm);
                                    }
                                    EmitCode.Inv(cm, Primitives.DivideBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                                    EmitCode.ValNumber(cm, (uint)(lpe.ElementMultiplier));
                                    EmitCode.Up(cm);
                                    if (lpe.ElementRange >= 0)
                                    {
                                        EmitCode.ValNumber(cm, (uint)(lpe.ElementRange));
                                        EmitCode.Up(cm);
                                    }
                                    if (lpe.ElementOffset != 0)
                                    {
                                        EmitCode.ValNumber(cm, (uint)(lpe.ElementOffset));
                                        EmitCode.Up(cm);
                                    }

                                }
                                EmitCode.ValNumber(cm, 0);
                                EmitCode.Up(cm);
                                EmitCode.Code(cm);
                                EmitCode.Down(cm);
                                EmitCode.Rtrue(cm);
                                EmitCode.Up(cm);
                                EmitCode.Up(cm);
                            }
                            else
                            {
                                EmitCode.Inv(cm, Primitives.IfBip);
                                EmitCode.Down(cm);
                                EmitCode.Inv(cm, Primitives.EqBip);
                                EmitCode.Down(cm);

                                {
                                    if (lpe.ElementOffset != 0)
                                    {
                                        EmitCode.Inv(cm, Primitives.PlusBip);
                                        EmitCode.Down(cm);
                                    }
                                    if (lpe.ElementRange >= 0)
                                    {
                                        EmitCode.Inv(cm, Primitives.ModuloBip);
                                        EmitCode.Down(cm);
                                    }
                                    EmitCode.Inv(cm, Primitives.DivideBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                                    EmitCode.ValNumber(cm, (uint)(lpe.ElementMultiplier));
                                    EmitCode.Up(cm);
                                    if (lpe.ElementRange >= 0)
                                    {
                                        EmitCode.ValNumber(cm, (uint)(lpe.ElementRange));
                                        EmitCode.Up(cm);
                                    }
                                    if (lpe.ElementOffset != 0)
                                    {
                                        EmitCode.ValNumber(cm, (uint)(lpe.ElementOffset));
                                        EmitCode.Up(cm);
                                    }

                                }
                                EmitCode.ValNumber(cm, 0);
                                EmitCode.Up(cm);
                                EmitCode.Code(cm);
                                EmitCode.Down(cm);
                                EmitCode.Rtrue(cm);
                                EmitCode.Up(cm);
                                EmitCode.Up(cm);
                            }
                            oc = ec + 1;
                        }

                    }
                    if ((tc > 0) && (lp.LpTokens[tc].NewWordAt != 0))
                    {
                        EmitCode.Inv(cm, Primitives.PrintBip);
                        EmitCode.Down(cm);
                        EmitCode.ValText(cm, Str.Literal(" "));
                        EmitCode.Up(cm);
                    }
                    switch (lp.LpTokens[tc].LptType)
                    {
                        case ValuesModule.WordLpt:
                            {
                                var T = Str.New();
                                TranscodeText.FromWideString(cm, T, cm.Words.Lexer.WordRawText(lp.LpTokens[tc].TokenWn), ValuesModule.CtRaw);
                                EmitCode.Inv(cm, Primitives.PrintBip);
                                EmitCode.Down(cm);
                                EmitCode.ValText(cm, T);
                                EmitCode.Up(cm);

                            }
            ; break;
                        case ValuesModule.CharacterLpt:
                            {
                                var T = Str.New();
                                var tiny_string = Str.New();
                                Streams.PutC(lp.LpTokens[tc].TokenChar, tiny_string);
                                TranscodeText.FromStream(cm, T, tiny_string, ValuesModule.CtRaw);
                                EmitCode.Inv(cm, Primitives.PrintBip);
                                EmitCode.Down(cm);
                                EmitCode.ValText(cm, T);
                                EmitCode.Up(cm);

                            }
            ; break;
                        case ValuesModule.ElementLpt:
                            {
                                var lpe = lp.LpElements[ec];
                                if (lpe.ElementOptional != 0)

                                {
                                    if (oc == ec)
                                    {
                                        // (upstream redeclares lpe here, as the same element)
                                        if (ec == 0)
                                        {
                                            EmitCode.Inv(cm, Primitives.IfBip);
                                            EmitCode.Down(cm);
                                            EmitCode.Inv(cm, Primitives.EqBip);
                                            EmitCode.Down(cm);

                                            {
                                                if (lpe.ElementOffset != 0)
                                                {
                                                    EmitCode.Inv(cm, Primitives.PlusBip);
                                                    EmitCode.Down(cm);
                                                }
                                                if (lpe.ElementRange >= 0)
                                                {
                                                    EmitCode.Inv(cm, Primitives.ModuloBip);
                                                    EmitCode.Down(cm);
                                                }
                                                EmitCode.Inv(cm, Primitives.DivideBip);
                                                EmitCode.Down(cm);
                                                EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                                                EmitCode.ValNumber(cm, (uint)(lpe.ElementMultiplier));
                                                EmitCode.Up(cm);
                                                if (lpe.ElementRange >= 0)
                                                {
                                                    EmitCode.ValNumber(cm, (uint)(lpe.ElementRange));
                                                    EmitCode.Up(cm);
                                                }
                                                if (lpe.ElementOffset != 0)
                                                {
                                                    EmitCode.ValNumber(cm, (uint)(lpe.ElementOffset));
                                                    EmitCode.Up(cm);
                                                }

                                            }
                                            EmitCode.ValNumber(cm, 0);
                                            EmitCode.Up(cm);
                                            EmitCode.Code(cm);
                                            EmitCode.Down(cm);
                                            EmitCode.Rtrue(cm);
                                            EmitCode.Up(cm);
                                            EmitCode.Up(cm);
                                        }
                                        else
                                        {
                                            EmitCode.Inv(cm, Primitives.IfBip);
                                            EmitCode.Down(cm);
                                            EmitCode.Inv(cm, Primitives.EqBip);
                                            EmitCode.Down(cm);

                                            {
                                                if (lpe.ElementOffset != 0)
                                                {
                                                    EmitCode.Inv(cm, Primitives.PlusBip);
                                                    EmitCode.Down(cm);
                                                }
                                                if (lpe.ElementRange >= 0)
                                                {
                                                    EmitCode.Inv(cm, Primitives.ModuloBip);
                                                    EmitCode.Down(cm);
                                                }
                                                EmitCode.Inv(cm, Primitives.DivideBip);
                                                EmitCode.Down(cm);
                                                EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                                                EmitCode.ValNumber(cm, (uint)(lpe.ElementMultiplier));
                                                EmitCode.Up(cm);
                                                if (lpe.ElementRange >= 0)
                                                {
                                                    EmitCode.ValNumber(cm, (uint)(lpe.ElementRange));
                                                    EmitCode.Up(cm);
                                                }
                                                if (lpe.ElementOffset != 0)
                                                {
                                                    EmitCode.ValNumber(cm, (uint)(lpe.ElementOffset));
                                                    EmitCode.Up(cm);
                                                }

                                            }
                                            EmitCode.ValNumber(cm, 0);
                                            EmitCode.Up(cm);
                                            EmitCode.Code(cm);
                                            EmitCode.Down(cm);
                                            EmitCode.Rtrue(cm);
                                            EmitCode.Up(cm);
                                            EmitCode.Up(cm);
                                        }
                                        oc = ec + 1;
                                    }

                                }
                                oc = ec + 1;
                                if ((lp.NoLpElements == 1) && (lpe.ElementRange == -1) &&
                                    (Str.Len(lpe.DigitsText) == 0) && (lpe.Values == null))
                                {
                                    KindsScalingsEmission.CompilePrintInQuanta(cm, lp.Scaling, value_s, rem_s, S_s);
                                }
                                else
                                {
                                    if ((ec == 0) && (lp.NumberSigned != 0))
                                    {
                                        EmitCode.Inv(cm, Primitives.IfBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.AndBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.LtBip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                                        EmitCode.ValNumber(cm, 0);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.EqBip);
                                        EmitCode.Down(cm);

                                        {
                                            if (lpe.ElementOffset != 0)
                                            {
                                                EmitCode.Inv(cm, Primitives.PlusBip);
                                                EmitCode.Down(cm);
                                            }
                                            if (lpe.ElementRange >= 0)
                                            {
                                                EmitCode.Inv(cm, Primitives.ModuloBip);
                                                EmitCode.Down(cm);
                                            }
                                            EmitCode.Inv(cm, Primitives.DivideBip);
                                            EmitCode.Down(cm);
                                            EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                                            EmitCode.ValNumber(cm, (uint)(lpe.ElementMultiplier));
                                            EmitCode.Up(cm);
                                            if (lpe.ElementRange >= 0)
                                            {
                                                EmitCode.ValNumber(cm, (uint)(lpe.ElementRange));
                                                EmitCode.Up(cm);
                                            }
                                            if (lpe.ElementOffset != 0)
                                            {
                                                EmitCode.ValNumber(cm, (uint)(lpe.ElementOffset));
                                                EmitCode.Up(cm);
                                            }

                                        }
                                        EmitCode.ValNumber(cm, 0);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Code(cm);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.PrintBip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValText(cm, Str.Literal("-"));
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                    }

                                    {
                                        if (lpe.PrintWithLeadingZeros != 0)
                                        {
                                            int max_printable = lpe.ElementRange + lpe.ElementOffset;
                                            if (lpe.MaxDigits < 1000000)
                                            {
                                                int b = 1;
                                                for (int d = 1; d <= lpe.MaxDigits; d++)
                                                    b = b * lpe.NumberBase;
                                                max_printable = b - 1;
                                            }
                                            int pow = 1;
                                            while (max_printable > pow)
                                                pow = pow * lpe.NumberBase;
                                            for (; pow > 1; pow = pow / lpe.NumberBase)
                                                if (max_printable > pow)
                                                {
                                                    EmitCode.Inv(cm, Primitives.IfBip);
                                                    EmitCode.Down(cm);
                                                    EmitCode.Inv(cm, Primitives.LtBip);
                                                    EmitCode.Down(cm);

                                                    {
                                                        if (lpe.ElementOffset != 0)
                                                        {
                                                            EmitCode.Inv(cm, Primitives.PlusBip);
                                                            EmitCode.Down(cm);
                                                        }
                                                        if (lpe.ElementRange >= 0)
                                                        {
                                                            EmitCode.Inv(cm, Primitives.ModuloBip);
                                                            EmitCode.Down(cm);
                                                        }
                                                        EmitCode.Inv(cm, Primitives.DivideBip);
                                                        EmitCode.Down(cm);
                                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                                                        EmitCode.ValNumber(cm, (uint)(lpe.ElementMultiplier));
                                                        EmitCode.Up(cm);
                                                        if (lpe.ElementRange >= 0)
                                                        {
                                                            EmitCode.ValNumber(cm, (uint)(lpe.ElementRange));
                                                            EmitCode.Up(cm);
                                                        }
                                                        if (lpe.ElementOffset != 0)
                                                        {
                                                            EmitCode.ValNumber(cm, (uint)(lpe.ElementOffset));
                                                            EmitCode.Up(cm);
                                                        }

                                                    }
                                                    EmitCode.ValNumber(cm, (uint)(pow));
                                                    EmitCode.Up(cm);
                                                    EmitCode.Code(cm);
                                                    EmitCode.Down(cm);
                                                    EmitCode.Inv(cm, Primitives.PrintcharBip);
                                                    EmitCode.Down(cm);
                                                    if (Str.Len(lpe.DigitsText) > 0)
                                                        EmitCode.ValNumber(cm, (uint)Str.GetAt(lpe.DigitsText, 0));
                                                    else
                                                        EmitCode.ValNumber(cm, (uint)'0');
                                                    EmitCode.Up(cm);
                                                    EmitCode.Up(cm);
                                                    EmitCode.Up(cm);
                                                }
                                        }

                                    }

                                    {
                                        if (lpe.Values is not null)
                                        {
                                            EmitCode.Call(cm, RTLiteralPatterns.ValuesIname(cm, lpe.Values.Source));
                                            EmitCode.Down(cm);

                                            {
                                                if (lpe.ElementRange >= 0)
                                                {
                                                    EmitCode.Inv(cm, Primitives.ModuloBip);
                                                    EmitCode.Down(cm);
                                                }
                                                EmitCode.Inv(cm, Primitives.DivideBip);
                                                EmitCode.Down(cm);
                                                EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                                                EmitCode.ValNumber(cm, (uint)(lpe.ElementMultiplier));
                                                EmitCode.Up(cm);
                                                if (lpe.ElementRange >= 0)
                                                {
                                                    EmitCode.ValNumber(cm, (uint)(lpe.ElementRange));
                                                    EmitCode.Up(cm);
                                                }

                                            }
                                            EmitCode.Up(cm);
                                        }
                                        else
                                        {
                                            if ((lpe.NumberBase == 10) && (Str.Len(lpe.DigitsText) == 0))
                                            {
                                                EmitCode.Inv(cm, Primitives.PrintnumberBip);
                                                EmitCode.Down(cm);

                                                {
                                                    if (lpe.ElementOffset != 0)
                                                    {
                                                        EmitCode.Inv(cm, Primitives.PlusBip);
                                                        EmitCode.Down(cm);
                                                    }
                                                    if (lpe.ElementRange >= 0)
                                                    {
                                                        EmitCode.Inv(cm, Primitives.ModuloBip);
                                                        EmitCode.Down(cm);
                                                    }
                                                    EmitCode.Inv(cm, Primitives.DivideBip);
                                                    EmitCode.Down(cm);
                                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                                                    EmitCode.ValNumber(cm, (uint)(lpe.ElementMultiplier));
                                                    EmitCode.Up(cm);
                                                    if (lpe.ElementRange >= 0)
                                                    {
                                                        EmitCode.ValNumber(cm, (uint)(lpe.ElementRange));
                                                        EmitCode.Up(cm);
                                                    }
                                                    if (lpe.ElementOffset != 0)
                                                    {
                                                        EmitCode.ValNumber(cm, (uint)(lpe.ElementOffset));
                                                        EmitCode.Up(cm);
                                                    }

                                                }
                                                EmitCode.Up(cm);
                                            }
                                            else
                                            {
                                                EmitCode.Call(cm, Hierarchy.Find(cm, PrintinbaseHl));
                                                EmitCode.Down(cm);

                                                {
                                                    if (lpe.ElementOffset != 0)
                                                    {
                                                        EmitCode.Inv(cm, Primitives.PlusBip);
                                                        EmitCode.Down(cm);
                                                    }
                                                    if (lpe.ElementRange >= 0)
                                                    {
                                                        EmitCode.Inv(cm, Primitives.ModuloBip);
                                                        EmitCode.Down(cm);
                                                    }
                                                    EmitCode.Inv(cm, Primitives.DivideBip);
                                                    EmitCode.Down(cm);
                                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                                                    EmitCode.ValNumber(cm, (uint)(lpe.ElementMultiplier));
                                                    EmitCode.Up(cm);
                                                    if (lpe.ElementRange >= 0)
                                                    {
                                                        EmitCode.ValNumber(cm, (uint)(lpe.ElementRange));
                                                        EmitCode.Up(cm);
                                                    }
                                                    if (lpe.ElementOffset != 0)
                                                    {
                                                        EmitCode.ValNumber(cm, (uint)(lpe.ElementOffset));
                                                        EmitCode.Up(cm);
                                                    }

                                                }
                                                EmitCode.ValNumber(cm, (uint)(lpe.NumberBase));
                                                EmitCode.ValNumber(cm, 0);
                                                if (Str.Len(lpe.DigitsText) > 0)
                                                    EmitCode.ValIname(cm, cm.Kinds.KValue,
                                                        RTLiteralPatterns.DigitsIname(cm, lpe.DigitsText));
                                                EmitCode.Up(cm);
                                            }
                                        }

                                    }
                                    if ((ec == 0) && (lp.NumberSigned != 0))
                                    {
                                        EmitCode.Inv(cm, Primitives.IfBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.LtBip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                                        EmitCode.ValNumber(cm, 0);
                                        EmitCode.Up(cm);
                                        EmitCode.Code(cm);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, value_s);
                                        EmitCode.Inv(cm, Primitives.MinusBip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValNumber(cm, 0);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                    }
                                }
                                ec++;

                            }
            ; break;
                        default: InternalErrorException.Raise("unknown literal pattern token type", "inform7/runtime-module/Chapter 5/Literal Patterns.w", 116); break;
                    }
                }

            }
            EmitCode.Rtrue(cm);
            ImperativeFunctions.End(cm, save);

        }
    }

    public static void ParserCompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var lp = (LiteralPattern)t!.Data!;
        if (cm.Runtime.LiteralPatternParsingEnabled != 0)
        {
            var iname = RTLiteralPatterns.ParseFnIname(cm, lp, 0);
            var save = ImperativeFunctions.Begin(cm, iname);
            var gprk = GPRs.NewKit(cm);
            GPRs.AddOriginalVar(cm, gprk);
            GPRs.AddStandardVars(cm, gprk);
            GPRs.AddLPVars(cm, gprk);
            var succeeded_label = EmitCode.ReserveLabel(cm, Str.Literal(".Succeeded"));
            var failed_label = EmitCode.ReserveLabel(cm, Str.Literal(".Failed"));

            {
                int tc, ec;
                RTLiteralPatterns.CommentUseOfLp(cm, lp);

                uint bufferbip;
                if (TargetVMs.Is16Bit(Task.Vm(cm)))
                    bufferbip = Primitives.LookupbyteBip;
                else
                    bufferbip = Primitives.LookupBip;

                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                EmitCode.ValNumber(cm, 0);
                EmitCode.Up(cm);
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                EmitCode.ValFalse(cm);
                EmitCode.Up(cm);
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.MatchedNumberS);
                EmitCode.ValNumber(cm, 0);
                EmitCode.Up(cm);

                for (tc = 0, ec = 0; tc < lp.NoLpTokens; tc++)
                {
                    int lookahead = -1;
                    if ((tc + 1 < lp.NoLpTokens) && (lp.LpTokens[tc + 1].LptType == ValuesModule.CharacterLpt))
                        lookahead = (int)(lp.LpTokens[tc + 1].TokenChar);
                    EmitCode.Inv(cm, Primitives.IfBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.EqBip);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                    EmitCode.ValFalse(cm);
                    EmitCode.Up(cm);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.CurWordS);
                    EmitCode.Call(cm, Hierarchy.Find(cm, NextwordstoppedHl));
                    EmitCode.Up(cm);
                    EmitCode.Inv(cm, Primitives.PostdecrementBip);
                    EmitCode.Down(cm);
                    EmitCode.RefIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                    EmitCode.Up(cm);
                    InterSymbol? to_label = null;
                    if ((lp.LpElements[ec].PreambleOptional != 0) &&
                        (lp.LpTokens[tc].LptType == ValuesModule.ElementLpt))
                        to_label = failed_label;
                    else if (LiteralPatterns.AtOptionalBreakPoint(cm, lp, ec, tc) != 0)
                        to_label = succeeded_label;
                    else
                        to_label = failed_label;
                    EmitCode.Inv(cm, Primitives.IfBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.EqBip);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurWordS);
                    EmitCode.ValNumber(cm, unchecked((uint)-1));
                    EmitCode.Up(cm);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.JumpBip);
                    EmitCode.Down(cm);
                    EmitCode.Lab(cm, to_label);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);

                    switch (lp.LpTokens[tc].LptType)
                    {
                        case ValuesModule.WordLpt:
                            {
                                EmitCode.Inv(cm, Primitives.IfBip);
                                EmitCode.Down(cm);
                                EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                                EmitCode.Code(cm);
                                EmitCode.Down(cm);
                                EmitCode.Inv(cm, Primitives.JumpBip);
                                EmitCode.Down(cm);
                                EmitCode.Lab(cm, failed_label);
                                EmitCode.Up(cm);
                                EmitCode.Up(cm);
                                EmitCode.Up(cm);

                                EmitCode.Inv(cm, Primitives.IfBip);
                                EmitCode.Down(cm);
                                EmitCode.Inv(cm, Primitives.NeBip);
                                EmitCode.Down(cm);
                                EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurWordS);
                                var N = Str.New();
                                cm.Foundation.WriteTo(N, "%N", lp.LpTokens[tc].TokenWn);
                                EmitCode.ValDword(cm, N);
                                EmitCode.Up(cm);
                                EmitCode.Code(cm);
                                EmitCode.Down(cm);
                                EmitCode.Inv(cm, Primitives.JumpBip);
                                EmitCode.Down(cm);
                                EmitCode.Lab(cm, failed_label);
                                EmitCode.Up(cm);
                                EmitCode.Up(cm);
                                EmitCode.Up(cm);

                                EmitCode.Inv(cm, Primitives.PostincrementBip);
                                EmitCode.Down(cm);
                                EmitCode.RefIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                EmitCode.Up(cm);

                            }
            ; break;
                        case ValuesModule.CharacterLpt:
                            {

                                {
                                    EmitCode.Inv(cm, Primitives.IfBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.EqBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                                    EmitCode.ValFalse(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Code(cm);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                                    EmitCode.ValTrue(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.ValNumber(cm, 0);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                    EmitCode.Call(cm, Hierarchy.Find(cm, WordaddressHl));
                                    EmitCode.Down(cm);
                                    EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.CurLenS);
                                    EmitCode.Call(cm, Hierarchy.Find(cm, WordlengthHl));
                                    EmitCode.Down(cm);
                                    EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);

                                }
                                uint lower_form = Characters.ToLower(lp.LpTokens[tc].TokenChar);
                                uint upper_form = Characters.ToUpper(lp.LpTokens[tc].TokenChar);

                                EmitCode.Inv(cm, Primitives.IfBip);
                                EmitCode.Down(cm);
                                if (upper_form != lower_form) { EmitCode.Inv(cm, Primitives.AndBip); EmitCode.Down(cm); }
                                EmitCode.Inv(cm, Primitives.NeBip);
                                EmitCode.Down(cm);
                                EmitCode.Inv(cm, bufferbip);
                                EmitCode.Down(cm);
                                EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                EmitCode.Inv(cm, Primitives.PostincrementBip);
                                EmitCode.Down(cm);
                                EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                EmitCode.Up(cm);
                                EmitCode.Up(cm);
                                EmitCode.ValNumber(cm, (uint)lower_form);
                                EmitCode.Up(cm);
                                if (upper_form != lower_form)
                                {
                                    EmitCode.Inv(cm, Primitives.NeBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, bufferbip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                    EmitCode.Inv(cm, Primitives.MinusBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.ValNumber(cm, 1);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.ValNumber(cm, (uint)upper_form);
                                    EmitCode.Up(cm);
                                }
                                if (upper_form != lower_form) { EmitCode.Up(cm); }
                                EmitCode.Code(cm);
                                EmitCode.Down(cm);
                                EmitCode.Inv(cm, Primitives.JumpBip);
                                EmitCode.Down(cm);
                                EmitCode.Lab(cm, failed_label);
                                EmitCode.Up(cm);
                                EmitCode.Up(cm);
                                EmitCode.Up(cm);


                                {
                                    EmitCode.Inv(cm, Primitives.IfBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.EqBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurLenS);
                                    EmitCode.Up(cm);
                                    EmitCode.Code(cm);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.PostincrementBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                                    EmitCode.ValFalse(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);

                                }

                            }
            ; break;
                        case ValuesModule.ElementLpt:
                            {

                                {
                                    EmitCode.Inv(cm, Primitives.IfBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.EqBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                                    EmitCode.ValFalse(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Code(cm);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                                    EmitCode.ValTrue(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.ValNumber(cm, 0);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                    EmitCode.Call(cm, Hierarchy.Find(cm, WordaddressHl));
                                    EmitCode.Down(cm);
                                    EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.CurLenS);
                                    EmitCode.Call(cm, Hierarchy.Find(cm, WordlengthHl));
                                    EmitCode.Down(cm);
                                    EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);

                                }
                                var lpe = lp.LpElements[ec++];
                                if (ec == 1)
                                {
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.SgnS);
                                    EmitCode.ValNumber(cm, 1);
                                    EmitCode.Up(cm);
                                }
                                EmitCode.Inv(cm, Primitives.IfBip);
                                EmitCode.Down(cm);
                                EmitCode.Inv(cm, Primitives.EqBip);
                                EmitCode.Down(cm);
                                EmitCode.Inv(cm, bufferbip);
                                EmitCode.Down(cm);
                                EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                EmitCode.Up(cm);
                                EmitCode.ValNumber(cm, (uint)'-');
                                EmitCode.Up(cm);
                                EmitCode.Code(cm);
                                EmitCode.Down(cm);
                                if ((lp.NumberSigned != 0) && (ec == 1))
                                {
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.SgnS);
                                    EmitCode.ValNumber(cm, unchecked((uint)-1));
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.PostincrementBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.Up(cm);
                                }
                                else
                                {
                                    EmitCode.Inv(cm, Primitives.JumpBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Lab(cm, failed_label);
                                    EmitCode.Up(cm);
                                }
                                EmitCode.Up(cm);
                                EmitCode.Up(cm);

                                if (KindsFloatingPoint.UsesFloatingPoint(cm.Kinds, lp.KindSpecified))

                                {
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                    EmitCode.ValFalse(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.XS);
                                    EmitCode.Inv(cm, Primitives.PlusBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);

                                    {
                                        EmitCode.Inv(cm, Primitives.WhileBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.AndBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.LtBip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurLenS);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.GeBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Call(cm, RTLiteralPatterns.DigitValueFunctionIname(cm, lpe));
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, bufferbip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.ValNumber(cm, 0);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Code(cm);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.PostincrementBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.PostincrementBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);

                                    }
                                    EmitCode.Inv(cm, Primitives.IfBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.EqBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                    EmitCode.ValNumber(cm, 0);
                                    EmitCode.Up(cm);
                                    EmitCode.Code(cm);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.JumpBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Lab(cm, failed_label);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);

                                    EmitCode.Inv(cm, Primitives.IfBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.EqBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurLenS);
                                    EmitCode.Up(cm);
                                    EmitCode.Code(cm);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.PostincrementBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.CurWordS);
                                    EmitCode.Call(cm, Hierarchy.Find(cm, NextwordstoppedHl));
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                    EmitCode.Inv(cm, Primitives.MinusBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                    EmitCode.ValNumber(cm, 2);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.IfBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.EqBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurWordS);
                                    EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, Then1_WdHl));
                                    EmitCode.Up(cm);
                                    EmitCode.Code(cm);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                    EmitCode.Inv(cm, Primitives.PlusBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                    EmitCode.ValNumber(cm, 2);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.PostincrementBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                                    EmitCode.ValFalse(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.PostincrementBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.Up(cm);

                                    {
                                        EmitCode.Inv(cm, Primitives.IfBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.EqBip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                                        EmitCode.ValFalse(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Code(cm);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                                        EmitCode.ValTrue(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                        EmitCode.ValNumber(cm, 0);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                        EmitCode.Call(cm, Hierarchy.Find(cm, WordaddressHl));
                                        EmitCode.Down(cm);
                                        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.CurLenS);
                                        EmitCode.Call(cm, Hierarchy.Find(cm, WordlengthHl));
                                        EmitCode.Down(cm);
                                        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);

                                    }

                                    {
                                        EmitCode.Inv(cm, Primitives.WhileBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.AndBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.LtBip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurLenS);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.GeBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Call(cm, RTLiteralPatterns.DigitValueFunctionIname(cm, lpe));
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, bufferbip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.ValNumber(cm, 0);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Code(cm);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.PostincrementBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.PostincrementBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);

                                    }
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);

                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.TotS);
                                    EmitCode.ValNumber(cm, 0);
                                    EmitCode.Up(cm);

                                    EmitCode.Inv(cm, Primitives.IfBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.EqBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurLenS);
                                    EmitCode.Up(cm);
                                    EmitCode.Code(cm);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.PostincrementBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.TotS);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.CurWordS);
                                    EmitCode.Call(cm, Hierarchy.Find(cm, NextwordstoppedHl));
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                                    EmitCode.ValFalse(cm);
                                    EmitCode.Up(cm);

                                    {
                                        EmitCode.Inv(cm, Primitives.IfBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.EqBip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                                        EmitCode.ValFalse(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Code(cm);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                                        EmitCode.ValTrue(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                        EmitCode.ValNumber(cm, 0);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                        EmitCode.Call(cm, Hierarchy.Find(cm, WordaddressHl));
                                        EmitCode.Down(cm);
                                        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.CurLenS);
                                        EmitCode.Call(cm, Hierarchy.Find(cm, WordlengthHl));
                                        EmitCode.Down(cm);
                                        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);

                                    }
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);

                                    EmitCode.Inv(cm, Primitives.IfBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.AndBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.LtBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurLenS);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.EqBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, bufferbip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.Up(cm);
                                    EmitCode.ValNumber(cm, (uint)'x');
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Code(cm);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                    EmitCode.Inv(cm, Primitives.PlusBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.PlusBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.TotS);
                                    EmitCode.Up(cm);
                                    EmitCode.ValNumber(cm, 1);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.PostincrementBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.Up(cm);

                                    EmitCode.Inv(cm, Primitives.IfBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.EqBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurLenS);
                                    EmitCode.Up(cm);
                                    EmitCode.Code(cm);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.PostincrementBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.CurWordS);
                                    EmitCode.Call(cm, Hierarchy.Find(cm, NextwordstoppedHl));
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                                    EmitCode.ValFalse(cm);
                                    EmitCode.Up(cm);

                                    {
                                        EmitCode.Inv(cm, Primitives.IfBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.EqBip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                                        EmitCode.ValFalse(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Code(cm);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                                        EmitCode.ValTrue(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                        EmitCode.ValNumber(cm, 0);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                        EmitCode.Call(cm, Hierarchy.Find(cm, WordaddressHl));
                                        EmitCode.Down(cm);
                                        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.CurLenS);
                                        EmitCode.Call(cm, Hierarchy.Find(cm, WordlengthHl));
                                        EmitCode.Down(cm);
                                        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);

                                    }
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);

                                    EmitCode.Inv(cm, Primitives.IfelseBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.AndBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.LtBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.PlusBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.ValNumber(cm, 3);
                                    EmitCode.Up(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurLenS);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.AndBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.EqBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, bufferbip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.Up(cm);
                                    EmitCode.ValNumber(cm, (uint)'1');
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.AndBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.EqBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, bufferbip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                    EmitCode.Inv(cm, Primitives.PlusBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.ValNumber(cm, 1);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.ValNumber(cm, (uint)'0');
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.EqBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, bufferbip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                    EmitCode.Inv(cm, Primitives.PlusBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.ValNumber(cm, 2);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.ValNumber(cm, (uint)'^');
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Code(cm);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                    EmitCode.Inv(cm, Primitives.PlusBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                    EmitCode.ValNumber(cm, 3);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.Inv(cm, Primitives.PlusBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.ValNumber(cm, 3);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.IfBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.AndBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.LtBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurLenS);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.OrBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.EqBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, bufferbip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.Up(cm);
                                    EmitCode.ValNumber(cm, (uint)'+');
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.EqBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, bufferbip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.Up(cm);
                                    EmitCode.ValNumber(cm, (uint)'-');
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Code(cm);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.PostincrementBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.PostincrementBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);

                                    {
                                        EmitCode.Inv(cm, Primitives.WhileBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.AndBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.LtBip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurLenS);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.GeBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Call(cm, RTLiteralPatterns.DigitValueFunctionIname(cm, lpe));
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, bufferbip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.ValNumber(cm, 0);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Code(cm);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.PostincrementBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.PostincrementBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);

                                    }
                                    EmitCode.Up(cm);
                                    EmitCode.Code(cm);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.PostdecrementBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);

                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.XS);
                                    EmitCode.Call(cm, Hierarchy.Find(cm, FloatparseHl));
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.XS);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                    EmitCode.ValTrue(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);

                                    EmitCode.Inv(cm, Primitives.IfBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.EqBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.XS);
                                    EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, FloatNanHl));
                                    EmitCode.Up(cm);
                                    EmitCode.Code(cm);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.JumpBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Lab(cm, failed_label);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);

                                    EmitCode.Inv(cm, Primitives.IfBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.EqBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.ValNumber(cm, 0);
                                    EmitCode.Up(cm);
                                    EmitCode.Code(cm);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                                    EmitCode.ValFalse(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);

                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.MatchedNumberS);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.XS);
                                    EmitCode.Up(cm);

                                }

                                else

                                {
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.TotS);
                                    EmitCode.ValNumber(cm, 0);
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                    EmitCode.ValFalse(cm);
                                    EmitCode.Up(cm);

                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.RvS);
                                    EmitCode.ValNumber(cm, 0);
                                    EmitCode.Up(cm);

                                    if (lpe.Values is not null)
                                    {
                                        var lname = Str.New();
                                        cm.Foundation.WriteTo(lname, ".Exit%d", lpe.ElementIndex);
                                        var exit_label = EmitCode.ReserveLabel(cm, lname);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.RvS);
                                        EmitCode.ValFalse(cm);
                                        EmitCode.Up(cm);
                                        var set = lpe.Values;
                                        for (int c = 0; c < LiteralPatterns.ElementValueCount(cm, set); c++)
                                        {
                                            var match = LiteralPatterns.ElementValueText(cm, set, c);
                                            for (int i = 0; i < Str.Len(match); i++)
                                            {
                                                EmitCode.Inv(cm, Primitives.IfBip);
                                                EmitCode.Down(cm);
                                                EmitCode.Inv(cm, Primitives.EqBip);
                                                EmitCode.Down(cm);
                                                EmitCode.Inv(cm, bufferbip);
                                                EmitCode.Down(cm);
                                                EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                                if (i > 0)
                                                {
                                                    EmitCode.Inv(cm, Primitives.PlusBip);
                                                    EmitCode.Down(cm);
                                                }
                                                EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                                if (i > 0)
                                                {
                                                    EmitCode.ValNumber(cm, (uint)i);
                                                    EmitCode.Up(cm);
                                                }
                                                EmitCode.Up(cm);
                                                EmitCode.ValNumber(cm, (uint)Characters.ToLower(Str.GetAt(match, i)));
                                                EmitCode.Up(cm);
                                                EmitCode.Code(cm);
                                                EmitCode.Down(cm);
                                            }
                                            EmitCode.Inv(cm, Primitives.StoreBip);
                                            EmitCode.Down(cm);
                                            EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.TotS);
                                            EmitCode.ValNumber(cm, (uint)LiteralPatterns.ElementValueEquivalent(cm, set, c));
                                            EmitCode.Up(cm);
                                            EmitCode.Inv(cm, Primitives.StoreBip);
                                            EmitCode.Down(cm);
                                            EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.RvS);
                                            EmitCode.ValTrue(cm);
                                            EmitCode.Up(cm);
                                            EmitCode.Inv(cm, Primitives.StoreBip);
                                            EmitCode.Down(cm);
                                            EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                            EmitCode.Inv(cm, Primitives.PlusBip);
                                            EmitCode.Down(cm);
                                            EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                            EmitCode.ValNumber(cm, (uint)Str.Len(match));
                                            EmitCode.Up(cm);
                                            EmitCode.Up(cm);
                                            EmitCode.Inv(cm, Primitives.JumpBip);
                                            EmitCode.Down(cm);
                                            EmitCode.Lab(cm, exit_label);
                                            EmitCode.Up(cm);

                                            for (int i = 0; i < Str.Len(match); i++)
                                            {
                                                EmitCode.Up(cm);
                                                EmitCode.Up(cm);
                                            }
                                        }
                                        EmitCode.Inv(cm, Primitives.IfBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.EqBip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.RvS);
                                        EmitCode.ValFalse(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Code(cm);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.JumpBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Lab(cm, failed_label);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.PlaceLabel(cm, exit_label);

                                    }

                                    else
                                    {
                                        EmitCode.Inv(cm, Primitives.WhileBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.AndBip);
                                        EmitCode.Down(cm);
                                        if (lpe.MaxDigits < 1000000)
                                        {
                                            EmitCode.Inv(cm, Primitives.LtBip);
                                            EmitCode.Down(cm);
                                            EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.RvS);
                                            EmitCode.ValNumber(cm, (uint)lpe.MaxDigits);
                                            EmitCode.Up(cm);
                                            EmitCode.Inv(cm, Primitives.AndBip);
                                            EmitCode.Down(cm);
                                        }
                                        EmitCode.Inv(cm, Primitives.LtBip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurLenS);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.GeBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Call(cm, RTLiteralPatterns.DigitValueFunctionIname(cm, lpe));
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, bufferbip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                        EmitCode.Up(cm);
                                        if (lpe.NumberBase != 10)
                                            EmitCode.ValNumber(cm, (uint)lpe.NumberBase);
                                        EmitCode.Up(cm);
                                        EmitCode.ValNumber(cm, 0);
                                        EmitCode.Up(cm);
                                        if (lpe.MaxDigits < 1000000)
                                        {
                                            EmitCode.Up(cm);
                                        }
                                        EmitCode.Up(cm);
                                        EmitCode.Code(cm);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                        EmitCode.Call(cm, RTLiteralPatterns.DigitValueFunctionIname(cm, lpe));
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, bufferbip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                        EmitCode.Up(cm);
                                        if (lpe.NumberBase != 10)
                                            EmitCode.ValNumber(cm, (uint)lpe.NumberBase);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        KindsScalingsEmission.CompileScaleAndAdd(cm, gprk.TotS, gprk.SgnS,
                                            lpe.NumberBase, 0, gprk.FS, failed_label);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                        EmitCode.ValTrue(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.PostincrementBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.PostincrementBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.RvS);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);

                                        EmitCode.Inv(cm, Primitives.IfBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.EqBip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                        EmitCode.ValFalse(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Code(cm);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.JumpBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Lab(cm, failed_label);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);

                                        if (lpe.MinDigits > 1)
                                        {
                                            EmitCode.Inv(cm, Primitives.IfBip);
                                            EmitCode.Down(cm);
                                            EmitCode.Inv(cm, Primitives.LtBip);
                                            EmitCode.Down(cm);
                                            EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.RvS);
                                            EmitCode.ValNumber(cm, (uint)lpe.MinDigits);
                                            EmitCode.Up(cm);
                                            EmitCode.Code(cm);
                                            EmitCode.Down(cm);
                                            EmitCode.Inv(cm, Primitives.JumpBip);
                                            EmitCode.Down(cm);
                                            EmitCode.Lab(cm, failed_label);
                                            EmitCode.Up(cm);
                                            EmitCode.Up(cm);
                                            EmitCode.Up(cm);
                                        }

                                        if (lpe.ElementOffset != 0)
                                        {
                                            EmitCode.Inv(cm, Primitives.StoreBip);
                                            EmitCode.Down(cm);
                                            EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.TotS);
                                            EmitCode.Inv(cm, Primitives.MinusBip);
                                            EmitCode.Down(cm);
                                            EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.TotS);
                                            EmitCode.ValNumber(cm, (uint)lpe.ElementOffset);
                                            EmitCode.Up(cm);
                                            EmitCode.Up(cm);
                                        }

                                        if (lpe.ElementRange > 0)
                                        {
                                            uint min_val = 0;
                                            uint max_val = (uint)(lpe.ElementRange);
                                            EmitCode.Inv(cm, Primitives.IfBip);
                                            EmitCode.Down(cm);
                                            EmitCode.Inv(cm, Primitives.LtBip);
                                            EmitCode.Down(cm);
                                            EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.TotS);
                                            EmitCode.ValNumber(cm, min_val);
                                            EmitCode.Up(cm);
                                            EmitCode.Code(cm);
                                            EmitCode.Down(cm);
                                            EmitCode.Inv(cm, Primitives.JumpBip);
                                            EmitCode.Down(cm);
                                            EmitCode.Lab(cm, failed_label);
                                            EmitCode.Up(cm);
                                            EmitCode.Up(cm);
                                            EmitCode.Up(cm);
                                            EmitCode.Inv(cm, Primitives.IfBip);
                                            EmitCode.Down(cm);
                                            EmitCode.Inv(cm, Primitives.GeBip);
                                            EmitCode.Down(cm);
                                            EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.TotS);
                                            EmitCode.ValNumber(cm, max_val);
                                            EmitCode.Up(cm);
                                            EmitCode.Code(cm);
                                            EmitCode.Down(cm);
                                            EmitCode.Inv(cm, Primitives.JumpBip);
                                            EmitCode.Down(cm);
                                            EmitCode.Lab(cm, failed_label);
                                            EmitCode.Up(cm);
                                            EmitCode.Up(cm);
                                            EmitCode.Up(cm);
                                        }

                                    }

                                    KindsScalingsEmission.CompileScaleAndAdd(cm, gprk.TotS, gprk.SgnS,
                                        lpe.ElementMultiplier, 0, gprk.MatchedNumberS, failed_label);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.MatchedNumberS);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.TotS);
                                    EmitCode.Up(cm);

                                    int M = KindsScalings.GetIntegerMultiplier(lp.Scaling);
                                    if (M > 1)
                                    {
                                        EmitCode.Inv(cm, Primitives.IfBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.EqBip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurLenS);
                                        EmitCode.Up(cm);
                                        EmitCode.Code(cm);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.PostincrementBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.CurWordS);
                                        EmitCode.Call(cm, Hierarchy.Find(cm, NextwordstoppedHl));
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                        EmitCode.Inv(cm, Primitives.MinusBip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                        EmitCode.ValNumber(cm, 2);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.IfBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.EqBip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurWordS);
                                        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, Then1_WdHl));
                                        EmitCode.Up(cm);
                                        EmitCode.Code(cm);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                        EmitCode.Inv(cm, Primitives.PlusBip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                        EmitCode.ValNumber(cm, 2);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                                        EmitCode.ValFalse(cm);
                                        EmitCode.Up(cm);

                                        {
                                            EmitCode.Inv(cm, Primitives.IfBip);
                                            EmitCode.Down(cm);
                                            EmitCode.Inv(cm, Primitives.EqBip);
                                            EmitCode.Down(cm);
                                            EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                                            EmitCode.ValFalse(cm);
                                            EmitCode.Up(cm);
                                            EmitCode.Code(cm);
                                            EmitCode.Down(cm);
                                            EmitCode.Inv(cm, Primitives.StoreBip);
                                            EmitCode.Down(cm);
                                            EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                                            EmitCode.ValTrue(cm);
                                            EmitCode.Up(cm);
                                            EmitCode.Inv(cm, Primitives.StoreBip);
                                            EmitCode.Down(cm);
                                            EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                            EmitCode.ValNumber(cm, 0);
                                            EmitCode.Up(cm);
                                            EmitCode.Inv(cm, Primitives.StoreBip);
                                            EmitCode.Down(cm);
                                            EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                            EmitCode.Call(cm, Hierarchy.Find(cm, WordaddressHl));
                                            EmitCode.Down(cm);
                                            EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                            EmitCode.Up(cm);
                                            EmitCode.Up(cm);
                                            EmitCode.Inv(cm, Primitives.StoreBip);
                                            EmitCode.Down(cm);
                                            EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.CurLenS);
                                            EmitCode.Call(cm, Hierarchy.Find(cm, WordlengthHl));
                                            EmitCode.Down(cm);
                                            EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                            EmitCode.Up(cm);
                                            EmitCode.Up(cm);
                                            EmitCode.Up(cm);
                                            EmitCode.Up(cm);

                                        }
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.XS);
                                        EmitCode.ValNumber(cm, 0);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                        EmitCode.ValNumber(cm, (uint)M);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.WhileBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.AndBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.GtBip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                        EmitCode.ValNumber(cm, 1);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.AndBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.EqBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.ModuloBip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                        EmitCode.ValNumber(cm, (uint)lpe.NumberBase);
                                        EmitCode.Up(cm);
                                        EmitCode.ValNumber(cm, 0);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.GeBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Call(cm, RTLiteralPatterns.DigitValueFunctionIname(cm, lpe));
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, bufferbip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                        EmitCode.Up(cm);
                                        if (lpe.NumberBase != 10)
                                            EmitCode.ValNumber(cm, (uint)lpe.NumberBase);
                                        EmitCode.Up(cm);
                                        EmitCode.ValNumber(cm, 0);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Code(cm);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.WS);
                                        EmitCode.Inv(cm, Primitives.DivideBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, Primitives.TimesBip);
                                        EmitCode.Down(cm);
                                        EmitCode.Call(cm, RTLiteralPatterns.DigitValueFunctionIname(cm, lpe));
                                        EmitCode.Down(cm);
                                        EmitCode.Inv(cm, bufferbip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurAddrS);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                        EmitCode.Up(cm);
                                        if (lpe.NumberBase != 10)
                                            EmitCode.ValNumber(cm, (uint)lpe.NumberBase);
                                        EmitCode.Up(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                        EmitCode.Up(cm);
                                        EmitCode.ValNumber(cm, (uint)lpe.NumberBase);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        KindsScalingsEmission.CompileScaleAndAdd(cm, gprk.XS, gprk.SgnS,
                                            1, 0, gprk.WS, failed_label);
                                        EmitCode.Inv(cm, Primitives.PostincrementBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                        EmitCode.Inv(cm, Primitives.DivideBip);
                                        EmitCode.Down(cm);
                                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.FS);
                                        EmitCode.ValNumber(cm, (uint)lpe.NumberBase);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                        EmitCode.Up(cm);
                                    }

                                }

                                {
                                    EmitCode.Inv(cm, Primitives.IfBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.EqBip);
                                    EmitCode.Down(cm);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.WposS);
                                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.CurLenS);
                                    EmitCode.Up(cm);
                                    EmitCode.Code(cm);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.PostincrementBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WnHl));
                                    EmitCode.Up(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                                    EmitCode.ValFalse(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);
                                    EmitCode.Up(cm);

                                }

                            }
            ; break;
                        default: InternalErrorException.Raise("unknown literal pattern token type", "inform7/runtime-module/Chapter 5/Literal Patterns.w", 441); break;
                    }
                }

                EmitCode.PlaceLabel(cm, succeeded_label);

                EmitCode.Inv(cm, Primitives.IfBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.MidWordS);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.JumpBip);
                EmitCode.Down(cm);
                EmitCode.Lab(cm, failed_label);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);

                EmitCode.Inv(cm, Primitives.IfBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.LtBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.SgnS);
                EmitCode.ValNumber(cm, 0);
                EmitCode.Up(cm);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, cm.Kinds.KValue, gprk.MatchedNumberS);
                if (KindsFloatingPoint.UsesFloatingPoint(cm.Kinds, lp.KindSpecified))
                {
                    EmitCode.Inv(cm, Primitives.BitwiseorBip);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.MatchedNumberS);
                    EmitCode.ValNumber(cm, 0x80000000);
                    EmitCode.Up(cm);
                }
                else
                {
                    EmitCode.Inv(cm, Primitives.TimesBip);
                    EmitCode.Down(cm);
                    EmitCode.ValNumber(cm, unchecked((uint)-1));
                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.MatchedNumberS);
                    EmitCode.Up(cm);
                }
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);

                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefIname(cm, cm.Kinds.KObject, Hierarchy.Find(cm, ParsedNumberHl));
                EmitCode.ValSymbol(cm, cm.Kinds.KValue, gprk.MatchedNumberS);
                EmitCode.Up(cm);

                KindsScalingsEmission.CompileQuantaToValue(cm, lp.Scaling,
                    Hierarchy.Find(cm, ParsedNumberHl), gprk.SgnS, gprk.XS, failed_label);

                EmitCode.Inv(cm, Primitives.IfdebugBip);
                EmitCode.Down(cm);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.IfBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.GeBip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, ParserTraceHl));
                EmitCode.ValNumber(cm, 3);
                EmitCode.Up(cm);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.PrintBip);
                EmitCode.Down(cm);
                EmitCode.ValText(cm, Str.Literal("  [parsed value "));
                EmitCode.Up(cm);
                EmitCode.Inv(cm, Primitives.PrintnumberBip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, cm.Kinds.KObject, Hierarchy.Find(cm, ParsedNumberHl));
                EmitCode.Up(cm);
                EmitCode.Inv(cm, Primitives.PrintBip);
                EmitCode.Down(cm);
                var EXP = Str.New();
                cm.Foundation.WriteTo(EXP, " by: %W]\n", lp.PrototypeText);
                EmitCode.ValText(cm, EXP);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);

                EmitCode.Inv(cm, Primitives.ReturnBip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, GprNumberHl));
                EmitCode.Up(cm);

            }
            EmitCode.PlaceLabel(cm, failed_label);
            EmitCode.Inv(cm, Primitives.ReturnBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, GprFailHl));
            EmitCode.Up(cm);
            ImperativeFunctions.End(cm, save);

        }
    }

    public static void PrintingRoutine(CompilerModule cm, InterName? iname, LiteralPattern? lpList)
    {
        var save = ImperativeFunctions.Begin(cm, iname);

        LiteralPattern? lp;
        int k;
        var value_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("value"));
        var which_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("which"));
        foreach (var lpn in cm.Foundation.Memory.LoopOver<LiteralPatternName>())
        {
            if (Wordings.Nonempty(lpn.NotationName))
            {
                k = 0;
                for (lp = lpList; lp is not null; lp = lp.NextForThisKind)
                    lp.MarkedForPrinting = 0;
                LiteralPatternName? lpn2;
                for (lpn2 = lpn; lpn2 is not null; lpn2 = lpn2.Next)
                    for (lp = lpList; lp is not null; lp = lp.NextForThisKind)
                        if (lp == lpn2.CanUseThisLp)
                        {
                            k++; lp.MarkedForPrinting = 1;
                        }
                if (k > 0)
                {
                    var C = Str.New();
                    cm.Foundation.WriteTo(C, "The named notation: %W", lpn.NotationName);
                    EmitCode.Comment(cm, C);
                    EmitCode.Inv(cm, Primitives.IfBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.EqBip);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, which_s);
                    EmitCode.ValNumber(cm, (uint)(lpn.AllocationId + 1));
                    EmitCode.Up(cm);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);

                    {
                        LiteralPattern? lpb = null;
                        for (lp = lpList; lp is not null; lp = lp.NextForThisKind)
                            if (lp.MarkedForPrinting != 0)
                                if (lp.Benchmark != 0)
                                    lpb = lp;

                        if ((lpb is not null) && (lpb.SingularFormOnly == 0))
                        {
                            EmitCode.Inv(cm, Primitives.IfBip);
                            EmitCode.Down(cm);
                            EmitCode.Inv(cm, Primitives.EqBip);
                            EmitCode.Down(cm);
                            EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                            EmitCode.ValNumber(cm, 0);
                            EmitCode.Up(cm);
                            EmitCode.Code(cm);
                            EmitCode.Down(cm);
                            EmitCode.Call(cm, RTLiteralPatterns.PrintFnIname(cm, lpb));
                            EmitCode.Down(cm);
                            EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                            EmitCode.Up(cm);
                            EmitCode.Rtrue(cm);
                            EmitCode.Up(cm);
                            EmitCode.Up(cm);
                        }

                        LiteralPattern? last_lp = null, last_primary = null, last_singular = null, last_plural = null;

                        for (lp = lpList; lp is not null; lp = lp.NextForThisKind)
                        {
                            if (lp.MarkedForPrinting != 0)
                            {
                                uint op = Primitives.GeBip; last_lp = lp;
                                if (lp.PrimaryAlternative != 0) { last_primary = lp; }
                                if (lp.SingularFormOnly != 0) { last_singular = lp; op = Primitives.EqBip; }
                                if (lp.PluralFormOnly != 0) { last_plural = lp; op = Primitives.GtBip; }
                                EmitCode.Inv(cm, Primitives.IfBip);
                                EmitCode.Down(cm);
                                KindsScalingsEmission.CompileThresholdTest(cm, lp.Scaling, value_s, op);
                                EmitCode.Code(cm);
                                EmitCode.Down(cm);
                                EmitCode.Call(cm, RTLiteralPatterns.PrintFnIname(cm, lp));
                                EmitCode.Down(cm);
                                EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                                EmitCode.Up(cm);
                                EmitCode.Rtrue(cm);
                                EmitCode.Up(cm);
                                EmitCode.Up(cm);
                            }
                        }

                        if (last_primary is not null) last_lp = last_primary;
                        if (last_lp is not null)
                        {
                            if ((last_lp.SingularFormOnly != 0) &&
                                (last_plural is not null) &&
                                (KindsScalings.Compare(last_plural.Scaling, last_lp.Scaling) == 0))
                            {
                                EmitCode.Call(cm, RTLiteralPatterns.PrintFnIname(cm, last_plural));
                                EmitCode.Down(cm);
                                EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                                EmitCode.Up(cm);
                                EmitCode.Rtrue(cm);
                            }
                            EmitCode.Call(cm, RTLiteralPatterns.PrintFnIname(cm, last_lp));
                            EmitCode.Down(cm);
                            EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                            EmitCode.Up(cm);
                            EmitCode.Rtrue(cm);
                        }

                    }
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                }
            }
        }


        {
            for (k = 0, lp = lpList; lp is not null; lp = lp.NextForThisKind)
            {
                int eligible = 0;
                if (lp.EquivalentUnit == 0) eligible = 1;
                if (eligible != 0) k++;
                lp.MarkedForPrinting = eligible;
            }

        }

        {
            LiteralPattern? lpb = null;
            for (lp = lpList; lp is not null; lp = lp.NextForThisKind)
                if (lp.MarkedForPrinting != 0)
                    if (lp.Benchmark != 0)
                        lpb = lp;

            if ((lpb is not null) && (lpb.SingularFormOnly == 0))
            {
                EmitCode.Inv(cm, Primitives.IfBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.EqBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                EmitCode.ValNumber(cm, 0);
                EmitCode.Up(cm);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                EmitCode.Call(cm, RTLiteralPatterns.PrintFnIname(cm, lpb));
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                EmitCode.Up(cm);
                EmitCode.Rtrue(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }

            LiteralPattern? last_lp = null, last_primary = null, last_singular = null, last_plural = null;

            for (lp = lpList; lp is not null; lp = lp.NextForThisKind)
            {
                if (lp.MarkedForPrinting != 0)
                {
                    uint op = Primitives.GeBip; last_lp = lp;
                    if (lp.PrimaryAlternative != 0) { last_primary = lp; }
                    if (lp.SingularFormOnly != 0) { last_singular = lp; op = Primitives.EqBip; }
                    if (lp.PluralFormOnly != 0) { last_plural = lp; op = Primitives.GtBip; }
                    EmitCode.Inv(cm, Primitives.IfBip);
                    EmitCode.Down(cm);
                    KindsScalingsEmission.CompileThresholdTest(cm, lp.Scaling, value_s, op);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    EmitCode.Call(cm, RTLiteralPatterns.PrintFnIname(cm, lp));
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                    EmitCode.Up(cm);
                    EmitCode.Rtrue(cm);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                }
            }

            if (last_primary is not null) last_lp = last_primary;
            if (last_lp is not null)
            {
                if ((last_lp.SingularFormOnly != 0) &&
                    (last_plural is not null) &&
                    (KindsScalings.Compare(last_plural.Scaling, last_lp.Scaling) == 0))
                {
                    EmitCode.Call(cm, RTLiteralPatterns.PrintFnIname(cm, last_plural));
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                    EmitCode.Up(cm);
                    EmitCode.Rtrue(cm);
                }
                EmitCode.Call(cm, RTLiteralPatterns.PrintFnIname(cm, last_lp));
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                EmitCode.Up(cm);
                EmitCode.Rtrue(cm);
            }

        }

        EmitCode.Rtrue(cm);
        ImperativeFunctions.End(cm, save);
    }

    public static void CommentUseOfLp(CompilerModule cm, LiteralPattern? lp)
    {
        var W = Str.New();
        cm.Foundation.WriteTo(W, "%W, ", lp!.PrototypeText);
        KindsScalings.Describe(cm.Foundation, W, lp.Scaling);
        EmitCode.Comment(cm, W);
    }

    public static InterName? DigitsIname(CompilerModule cm, TextStream? text) =>
        DigitsInameInner(cm, text, DigitPrinterNsdf);

    public static InterName? ValuesIname(CompilerModule cm, TextStream? text) =>
        DigitsInameInner(cm, text, ValuesPrinterNsdf);

    public static InterName? DigitValueFunctionIname(CompilerModule cm, LiteralPatternElement? lpe)
    {
        if ((lpe is not null) && (lpe.DigitsText is not null))
            return DigitsInameInner(cm, lpe.DigitsText, DigitReaderNsdf);
        return Hierarchy.Find(cm, DigittovalueHl);
    }

    public static InterName? DigitsInameInner(CompilerModule cm, TextStream? text, int cat)
    {
        cm.Runtime.DigitsInameD[cat] ??= Dictionaries.New(16, false);
        var D = cm.Runtime.DigitsInameD[cat];
        if (Dictionaries.Find(D, text) is not null)
            return (InterName?)Dictionaries.ReadValue(D, text);

        var PR = HierarchyLocations.AttachNewPackage(
            Emit.Tree(cm), null, Emit.CurrentEnclosure(cm), DigitManagersHap);
        var iname = Hierarchy.MakeInameIn(cm, DigitManagerHl, PR);
        var desc = Str.New();
        cm.Foundation.WriteTo(desc, "digit manager for <%S> cat %d", text, cat);
        var dm = cm.Foundation.Memory.Create<DigitManager>();
        dm.FunctionIname = iname;
        dm.Text = Str.Duplicate(text);
        dm.Category = cat;
        Sequence.Queue(cm, DmAgent, dm, desc);

        Dictionaries.Create(D, text);
        Dictionaries.WriteValue(D, text, iname);
        return iname;
    }

    public static void DmAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var dm = (DigitManager)t!.Data!;
        var save = ImperativeFunctions.Begin(cm, dm.FunctionIname);
        var value_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("value"));
        switch (dm.Category)
        {
            case DigitPrinterNsdf:
                {
                    EmitCode.Inv(cm, Primitives.SwitchBip);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    for (int c = 0; c < Str.Len(dm.Text); c++)
                    {
                        EmitCode.Inv(cm, Primitives.CaseBip);
                        EmitCode.Down(cm);
                        EmitCode.ValNumber(cm, (uint)c);
                        EmitCode.Code(cm);
                        EmitCode.Down(cm);
                        EmitCode.Inv(cm, Primitives.PrintcharBip);
                        EmitCode.Down(cm);
                        EmitCode.ValNumber(cm, (uint)Str.GetAt(dm.Text, c));
                        EmitCode.Up(cm);
                        EmitCode.Up(cm);
                        EmitCode.Up(cm);
                    }
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    EmitCode.Rtrue(cm);

                }
    ; break;
            case ValuesPrinterNsdf:
                {
                    EmitCode.Inv(cm, Primitives.SwitchBip);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    var set = LiteralPatterns.ParseValueSet(cm, dm.Text);
                    for (int c = 0; c < LiteralPatterns.ElementValueCount(cm, set); c++)
                    {
                        EmitCode.Inv(cm, Primitives.CaseBip);
                        EmitCode.Down(cm);
                        EmitCode.ValNumber(cm, (uint)LiteralPatterns.ElementValueEquivalent(cm, set, c));
                        EmitCode.Code(cm);
                        EmitCode.Down(cm);
                        EmitCode.Inv(cm, Primitives.PrintBip);
                        EmitCode.Down(cm);
                        EmitCode.ValText(cm, LiteralPatterns.ElementValueText(cm, set, c));
                        EmitCode.Up(cm);
                        EmitCode.Up(cm);
                        EmitCode.Up(cm);
                    }
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    EmitCode.Rtrue(cm);

                }
    ; break;
            case DigitReaderNsdf:
                {
                    EmitCode.Inv(cm, Primitives.SwitchBip);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    for (int c = 0; c < Str.Len(dm.Text); c++)
                    {
                        EmitCode.Inv(cm, Primitives.CaseBip);
                        EmitCode.Down(cm);
                        EmitCode.ValNumber(cm, (uint)Str.GetAt(dm.Text, c));
                        EmitCode.Code(cm);
                        EmitCode.Down(cm);
                        EmitCode.Inv(cm, Primitives.ReturnBip);
                        EmitCode.Down(cm);
                        EmitCode.ValNumber(cm, (uint)c);
                        EmitCode.Up(cm);
                        EmitCode.Up(cm);
                        EmitCode.Up(cm);
                    }
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    EmitCode.Inv(cm, Primitives.ReturnBip);
                    EmitCode.Down(cm);
                    EmitCode.ValNumber(cm, unchecked((uint)-1));
                    EmitCode.Up(cm);

                }
    ; break;
        }
        ImperativeFunctions.End(cm, save);
    }
}
