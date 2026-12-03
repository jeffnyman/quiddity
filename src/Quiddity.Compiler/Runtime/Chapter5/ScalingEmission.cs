// Ported from Inform 7, kinds module: Chapter 3/Scaled Arithmetic Values.w
// (the functions compiled only when the core module is present)
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

using static Quiddity.Pipeline.KitHierarchy;

/// <summary>
/// The parts of upstream's <c>Kinds::Scalings::</c> which emit Inter code, and so
/// belong with the compiler rather than with <c>Quiddity.Kinds</c>: converting between
/// values and quanta, overflow-checked scaling, threshold tests, and printing a
/// scaled value. Upstream compiles these only when the core module is present.
/// </summary>
public static partial class KindsScalingsEmission
{
    public static void CompileScaleAndAdd(CompilerModule cm, InterSymbol? var, InterSymbol? sgnVar,
        int scaleFactor, int toAdd, InterSymbol? varToAdd, InterSymbol? label)
    {
        var KV = cm.Kinds.KValue;
        if (scaleFactor > 1)
        {
            var max = 2147483647L;
            if (TargetVMs.Is16Bit(Task.Vm(cm))) max = 32767L;
            EmitCode.Inv(cm, Primitives.IfelseBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.EqBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, sgnVar);
            EmitCode.ValNumber(cm, 1);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            OverflowCheck(cm, var, scaleFactor, toAdd, varToAdd, label, max);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            max++;
            OverflowCheck(cm, var, scaleFactor, toAdd, varToAdd, label, max);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KV, var);
        EmitCode.Inv(cm, Primitives.PlusBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.TimesBip);
        EmitCode.Down(cm);
        EmitCode.ValNumber(cm, (uint)scaleFactor);
        EmitCode.ValSymbol(cm, KV, var);
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.PlusBip);
        EmitCode.Down(cm);
        EmitCode.ValNumber(cm, (uint)toAdd);
        EmitCode.ValSymbol(cm, KV, varToAdd);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    private static void OverflowCheck(CompilerModule cm, InterSymbol? var, int scaleFactor, int toAdd,
        InterSymbol? varToAdd, InterSymbol? label, long max)
    {
        var KV = cm.Kinds.KValue;
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.OrBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.GtBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV, var);
        EmitCode.ValNumber(cm, (uint)(max / scaleFactor));
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.AndBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV, var);
        EmitCode.ValNumber(cm, (uint)(max / scaleFactor));
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.GtBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.PlusBip);
        EmitCode.Down(cm);
        EmitCode.ValNumber(cm, (uint)toAdd);
        EmitCode.ValSymbol(cm, KV, varToAdd);
        EmitCode.Up(cm);
        EmitCode.ValNumber(cm, (uint)(max / scaleFactor));
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.JumpBip);
        EmitCode.Down(cm);
        EmitCode.Lab(cm, label);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    public static void CompileQuantaToValue(CompilerModule cm, ScalingTransformation sc,
        InterName? vVar, InterSymbol? sgnVar, InterSymbol? xVar, InterSymbol? label)
    {
        var KV = cm.Kinds.KValue;
        if (sc.UseIntegerScaling)
        {
            CompileScaleAndAdd(cm, InterNames.ToSymbol(vVar!), sgnVar, sc.IntM, sc.IntO, xVar, label);
        }
        else
        {
            if (sc.RealM != 1.0)
            {
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefIname(cm, KV, vVar);
                EmitCode.Call(cm, Hierarchy.Find(cm, RealNumberTyTimesHl));
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, KV, vVar);
                EmitCode.ValReal(cm, sc.RealM);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }
            if (sc.RealO != 0.0)
            {
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefIname(cm, KV, vVar);
                EmitCode.Call(cm, Hierarchy.Find(cm, RealNumberTyPlusHl));
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, KV, vVar);
                EmitCode.ValReal(cm, sc.RealO);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.Call(cm, Hierarchy.Find(cm, RealNumberTyNanHl));
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KV, vVar);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.JumpBip);
            EmitCode.Down(cm);
            EmitCode.Lab(cm, label);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
    }

    public static void CompileValueToQuanta(CompilerModule cm, ScalingTransformation sc,
        InterSymbol? vVar, InterSymbol? rVar)
    {
        var KV = cm.Kinds.KValue;
        if (sc.UseIntegerScaling)
        {
            if (sc.IntO != 0)
            {
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, KV, vVar);
                EmitCode.Inv(cm, Primitives.MinusBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KV, vVar);
                EmitCode.ValNumber(cm, (uint)sc.IntO);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }
            if (sc.IntM != 1)
            {
                if (rVar is not null)
                {
                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefSymbol(cm, KV, rVar);
                    EmitCode.Inv(cm, Primitives.ModuloBip);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, KV, vVar);
                    EmitCode.ValNumber(cm, (uint)sc.IntM);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                }
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, KV, vVar);
                EmitCode.Inv(cm, Primitives.DivideBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KV, vVar);
                EmitCode.ValNumber(cm, (uint)sc.IntM);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }
        }
        else
        {
            // Upstream tests int_M here, though it then subtracts real_O
            if (sc.IntM != 0.0)
            {
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, KV, vVar);
                EmitCode.Call(cm, Hierarchy.Find(cm, RealNumberTyMinusHl));
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KV, vVar);
                EmitCode.ValReal(cm, sc.RealO);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }
            if (sc.RealM != 1.0)
            {
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, KV, vVar);
                EmitCode.Call(cm, Hierarchy.Find(cm, RealNumberTyDivideHl));
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KV, vVar);
                EmitCode.ValReal(cm, sc.RealM);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }
        }
    }

    public static void CompileThresholdTest(CompilerModule cm, ScalingTransformation sc,
        InterSymbol? vVar, uint op)
    {
        var KV = cm.Kinds.KValue;
        EmitCode.Inv(cm, op);
        EmitCode.Down(cm);
        if (sc.UseIntegerScaling)
        {
            EmitCode.Call(cm, Hierarchy.Find(cm, NumberTyAbsHl));
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, vVar);
            EmitCode.Up(cm);
            EmitCode.ValNumber(cm, (uint)KindsScalings.Quantum(sc));
        }
        else
        {
            EmitCode.Call(cm, Hierarchy.Find(cm, RealNumberTyCompareHl));
            EmitCode.Down(cm);
            EmitCode.Call(cm, Hierarchy.Find(cm, RealNumberTyAbsHl));
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, vVar);
            EmitCode.Up(cm);
            EmitCode.ValReal(cm, KindsScalings.RealQuantum(sc));
            EmitCode.Up(cm);
            EmitCode.ValNumber(cm, 0);
        }
        EmitCode.Up(cm);
    }

    public static void CompilePrintInQuanta(CompilerModule cm, ScalingTransformation sc,
        InterSymbol? vVar, InterSymbol? rVar, InterSymbol? sVar)
    {
        var KV = cm.Kinds.KValue;
        CompileValueToQuanta(cm, sc, vVar, rVar);
        if (sc.UseIntegerScaling)
        {
            EmitCode.Inv(cm, Primitives.PrintnumberBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, vVar);
            EmitCode.Up(cm);

            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.GtBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, rVar);
            EmitCode.ValNumber(cm, 0);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            PrintDecimalExpansion(cm, sc, rVar, sVar);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        else
        {
            EmitCode.Call(cm, Hierarchy.Find(cm, RealNumberTySayHl));
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, vVar);
            EmitCode.Up(cm);
        }
    }

    private static void StoreDividedBy10(CompilerModule cm, InterSymbol? v)
    {
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, cm.Kinds.KValue, v);
        EmitCode.Inv(cm, Primitives.DivideBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, cm.Kinds.KValue, v);
        EmitCode.ValNumber(cm, 10);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    private static void PrintDecimalExpansion(CompilerModule cm, ScalingTransformation sc,
        InterSymbol? rVar, InterSymbol? sVar)
    {
        var KV = cm.Kinds.KValue;
        EmitCode.Inv(cm, Primitives.PrintBip);
        EmitCode.Down(cm);
        EmitCode.ValText(cm, Str.Literal("."));
        EmitCode.Up(cm);

        var M = sc.IntM;
        var cl10M = 1; while (M > cl10M) cl10M *= 10;

        var C = Str.New();
        cm.Foundation.WriteTo(C, "M = %d, ceiling(log_10(M)) = %d", M, cl10M);
        EmitCode.Comment(cm, C);

        if (cl10M % M == 0)
        {
            // Use an exact method, since the multiplier divides a power of 10
            var t = cl10M / M;
            if (t != 1)
            {
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, KV, rVar);
                EmitCode.Inv(cm, Primitives.TimesBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KV, rVar);
                EmitCode.ValNumber(cm, (uint)t);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }

            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KV, sVar);
            EmitCode.ValNumber(cm, (uint)cl10M);
            EmitCode.Up(cm);

            EmitCode.Inv(cm, Primitives.WhileBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.AndBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.EqBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.ModuloBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, rVar);
            EmitCode.ValNumber(cm, 10);
            EmitCode.Up(cm);
            EmitCode.ValNumber(cm, 0);
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.GtBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, rVar);
            EmitCode.ValNumber(cm, 0);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            StoreDividedBy10(cm, rVar);
            StoreDividedBy10(cm, sVar);
            EmitCode.Up(cm);
            EmitCode.Up(cm);

            EmitCode.Inv(cm, Primitives.WhileBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.LtBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, rVar);
            EmitCode.Inv(cm, Primitives.DivideBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, sVar);
            EmitCode.ValNumber(cm, 10);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.PrintBip);
            EmitCode.Down(cm);
            EmitCode.ValText(cm, Str.Literal("0"));
            EmitCode.Up(cm);
            StoreDividedBy10(cm, sVar);
            EmitCode.Up(cm);
            EmitCode.Up(cm);

            EmitCode.Inv(cm, Primitives.PrintnumberBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, rVar);
            EmitCode.Up(cm);
        }
        else
        {
            // Use an approximate method, since we can't have an exact one in all cases
            var R = 1;
            while (R <= M)
            {
                R *= 10;
                var g = KindsDimensions.Gcd(R, M);
                EmitCode.Inv(cm, Primitives.PrintnumberBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.ModuloBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.PlusBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.ModuloBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.DivideBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.TimesBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KV, rVar);
                EmitCode.ValNumber(cm, (uint)(R / g));
                EmitCode.Up(cm);
                EmitCode.ValNumber(cm, (uint)(M / g));
                EmitCode.Up(cm);
                EmitCode.ValNumber(cm, 10);
                EmitCode.Up(cm);
                EmitCode.ValNumber(cm, 10);
                EmitCode.Up(cm);
                EmitCode.ValNumber(cm, 10);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }
        }
    }
}
