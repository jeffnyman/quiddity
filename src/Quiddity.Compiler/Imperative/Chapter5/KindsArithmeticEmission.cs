// Ported from Inform 7, kinds module: Chapter 3/Floating-Point Values.w and
// Chapter 3/Scaled Arithmetic Values.w (the parts compiled only with the core module).
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

/// <summary>
/// The functions of the kinds module which emit Inter code for promoting integers to
/// real numbers and back (upstream's <c>Kinds::FloatingPoint::*_flotation_emit</c>),
/// and for rescaling the results of arithmetic on scaled units
/// (<c>Kinds::Scalings::rescale_*_emit_*</c>). Upstream compiles them into the kinds
/// module only when the core module is present; since they need the compiler's code
/// emitter, they live here, beside their callers in arithmetic and equations.
/// </summary>
public static class KindsArithmeticEmission
{
    public static void BeginFlotationEmit(CompilerModule cm, Kind? K)
    {
        if (KindsBehaviour.ScaleFactor(cm.Kinds, K) != 1)
        {
            EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.RealNumberTyDivideHl));
            EmitCode.Down(cm);
        }
        EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.NumberTyToRealNumberTyHl));
        EmitCode.Down(cm);
    }

    public static void EndFlotationEmit(CompilerModule cm, Kind? K)
    {
        EmitCode.Up(cm);
        if (KindsBehaviour.ScaleFactor(cm.Kinds, K) != 1)
        {
            EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.NumberTyToRealNumberTyHl));
            EmitCode.Down(cm);
            EmitCode.ValNumber(cm, unchecked((uint)KindsBehaviour.ScaleFactor(cm.Kinds, K)));
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
    }

    public static void BeginDeflotationEmit(CompilerModule cm, Kind? K)
    {
        EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.RealNumberTyToNumberTyHl));
        EmitCode.Down(cm);
        if (KindsBehaviour.ScaleFactor(cm.Kinds, K) != 1)
        {
            EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.RealNumberTyTimesHl));
            EmitCode.Down(cm);
        }
    }

    public static void EndDeflotationEmit(CompilerModule cm, Kind? K)
    {
        if (KindsBehaviour.ScaleFactor(cm.Kinds, K) != 1)
        {
            EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.RealNumberTyToNumberTyHl));
            EmitCode.Down(cm);
            EmitCode.ValNumber(cm, unchecked((uint)KindsBehaviour.ScaleFactor(cm.Kinds, K)));
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        EmitCode.Up(cm);
    }

    public static void RescaleMultiplicationEmitOp(CompilerModule cm, Kind? kindx, Kind? kindy)
    {
        if (kindx is null || kindy is null) return;
        var kindo = KindsDimensions.ArithmeticOnKinds(cm.Kinds, kindx, kindy, KindsDimensions.TimesOperation);
        if (kindo is null) return;
        var kX = KindsBehaviour.ScaleFactor(cm.Kinds, kindx);
        var kY = KindsBehaviour.ScaleFactor(cm.Kinds, kindy);
        var kO = KindsBehaviour.ScaleFactor(cm.Kinds, kindo);
        if (unchecked(kX * kY) > kO)
        {
            EmitCode.Inv(cm, Primitives.DivideBip); EmitCode.Down(cm);
        }
        if (unchecked(kX * kY) < kO)
        {
            EmitCode.Inv(cm, Primitives.TimesBip); EmitCode.Down(cm);
        }
    }

    public static void RescaleMultiplicationEmitFactor(CompilerModule cm, Kind? kindx, Kind? kindy)
    {
        if (kindx is null || kindy is null) return;
        var kindo = KindsDimensions.ArithmeticOnKinds(cm.Kinds, kindx, kindy, KindsDimensions.TimesOperation);
        if (kindo is null) return;
        var kX = KindsBehaviour.ScaleFactor(cm.Kinds, kindx);
        var kY = KindsBehaviour.ScaleFactor(cm.Kinds, kindy);
        var kO = KindsBehaviour.ScaleFactor(cm.Kinds, kindo);
        if (unchecked(kX * kY) > kO)
        {
            EmitCode.ValNumber(cm, unchecked((uint)(kX * kY / kO)));
            EmitCode.Up(cm);
        }
        if (unchecked(kX * kY) < kO)
        {
            EmitCode.ValNumber(cm, unchecked((uint)(kO / kX / kY)));
            EmitCode.Up(cm);
        }
    }

    public static void RescaleDivisionEmitOp(CompilerModule cm, Kind? kindx, Kind? kindy)
    {
        if (kindx is null || kindy is null) return;
        var kindo = KindsDimensions.ArithmeticOnKinds(cm.Kinds, kindx, kindy, KindsDimensions.DivideOperation);
        if (kindo is null) return;
        var kX = KindsBehaviour.ScaleFactor(cm.Kinds, kindx);
        var kY = KindsBehaviour.ScaleFactor(cm.Kinds, kindy);
        var kO = KindsBehaviour.ScaleFactor(cm.Kinds, kindo);
        if (unchecked(kO * kY) > kX)
        {
            EmitCode.Inv(cm, Primitives.TimesBip);
            EmitCode.Down(cm);
        }
        if (unchecked(kO * kY) < kX)
        {
            EmitCode.Inv(cm, Primitives.DivideBip);
            EmitCode.Down(cm);
        }
    }

    public static void RescaleDivisionEmitFactor(CompilerModule cm, Kind? kindx, Kind? kindy)
    {
        if (kindx is null || kindy is null) return;
        var kindo = KindsDimensions.ArithmeticOnKinds(cm.Kinds, kindx, kindy, KindsDimensions.DivideOperation);
        if (kindo is null) return;
        var kX = KindsBehaviour.ScaleFactor(cm.Kinds, kindx);
        var kY = KindsBehaviour.ScaleFactor(cm.Kinds, kindy);
        var kO = KindsBehaviour.ScaleFactor(cm.Kinds, kindo);
        if (unchecked(kO * kY) > kX)
        {
            EmitCode.ValNumber(cm, unchecked((uint)(kO * kY / kX)));
            EmitCode.Up(cm);
        }
        if (unchecked(kO * kY) < kX)
        {
            EmitCode.ValNumber(cm, unchecked((uint)(kX / kO / kY)));
            EmitCode.Up(cm);
        }
    }

    public static void RescaleRootEmitOp(CompilerModule cm, Kind? kindx, int power)
    {
        if (kindx is null) return;
        Kind? kindo = null;
        if (power == 2) kindo = KindsDimensions.ArithmeticOnKinds(cm.Kinds, kindx, null, KindsDimensions.RootOperation);
        if (power == 3) kindo = KindsDimensions.ArithmeticOnKinds(cm.Kinds, kindx, null, KindsDimensions.CubeRootOperation);
        if (kindo is null) return;
        var kX = KindsBehaviour.ScaleFactor(cm.Kinds, kindx);
        var kO = KindsBehaviour.ScaleFactor(cm.Kinds, kindo);

        if (power == 2)
        {
            if (unchecked(kO * kO) > kX)
            {
                EmitCode.Inv(cm, Primitives.TimesBip); EmitCode.Down(cm);
            }
            if (unchecked(kO * kO) < kX)
            {
                EmitCode.Inv(cm, Primitives.DivideBip); EmitCode.Down(cm);
            }
        }
        else if (power == 3)
        {
            if (unchecked(kO * kO * kO) > kX)
            {
                EmitCode.Inv(cm, Primitives.TimesBip); EmitCode.Down(cm);
            }
            if (unchecked(kO * kO * kO) < kX)
            {
                EmitCode.Inv(cm, Primitives.DivideBip); EmitCode.Down(cm);
            }
        }
        else InternalErrorException.Raise("can only scale square and cube roots", "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w", 143);
    }

    public static void RescaleRootEmitFactor(CompilerModule cm, Kind? kindx, int power)
    {
        if (kindx is null) return;
        Kind? kindo = null;
        if (power == 2) kindo = KindsDimensions.ArithmeticOnKinds(cm.Kinds, kindx, null, KindsDimensions.RootOperation);
        if (power == 3) kindo = KindsDimensions.ArithmeticOnKinds(cm.Kinds, kindx, null, KindsDimensions.CubeRootOperation);
        if (kindo is null) return;
        var kX = KindsBehaviour.ScaleFactor(cm.Kinds, kindx);
        var kO = KindsBehaviour.ScaleFactor(cm.Kinds, kindo);

        if (power == 2)
        {
            if (unchecked(kO * kO) > kX)
            {
                EmitCode.ValNumber(cm, unchecked((uint)(kO * kO / kX)));
                EmitCode.Up(cm);
            }
            if (unchecked(kO * kO) < kX)
            {
                EmitCode.ValNumber(cm, unchecked((uint)(kX / kO / kO)));
                EmitCode.Up(cm);
            }
        }
        else if (power == 3)
        {
            if (unchecked(kO * kO * kO) > kX)
            {
                EmitCode.ValNumber(cm, unchecked((uint)(kO * kO * kO / kX)));
                EmitCode.Up(cm);
            }
            if (unchecked(kO * kO * kO) < kX)
            {
                EmitCode.ValNumber(cm, unchecked((uint)(kX / kO / kO / kO)));
                EmitCode.Up(cm);
            }
        }
        else InternalErrorException.Raise("can only scale square and cube roots", "services/kinds-module/Chapter 3/Scaled Arithmetic Values.w", 189);
    }
}
