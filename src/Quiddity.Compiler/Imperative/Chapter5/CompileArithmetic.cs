// Ported from Inform 7, imperative module: Chapter 5/Compile Arithmetic.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using PM = Quiddity.Problems.Problems;
using QKinds = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>operand_emission_data</c>.</summary>
public sealed class OperandEmissionData
{
    public ParseNode? X;
    public EquationNode? EX;
    public Kind? KX;
    public Equation? Eqn;
    public int PromoteMe;
    public Kind? RescaleDivideK;
    public Kind? RescaleMultiplyK;
    public int RescaleRoot;
}

public static partial class CompileArithmetic
{
    private const string W = "inform7/imperative-module/Chapter 5/Compile Arithmetic.w";

    public static void PerformArithmeticEmit(CompilerModule cm, int op, Equation? eqn, ParseNode? X, EquationNode? EX,
        Kind? KX, ParseNode? Y, EquationNode? EY, Kind? KY)
    {
        var km = cm.Kinds;
        var binary = true;
        if (KindsDimensions.ArithmeticOpIsUnary(op)) binary = false;
        bool useFp = false, promoteX = false, promoteY = false, demoteResult = false;
        var KR = KindsDimensions.ArithmeticOnKinds(km, KX, KY, op);
        if (KX is not null && KY is not null)
        {
            if ((KindsFloatingPoint.UsesFloatingPoint(km, KX) || KindsFloatingPoint.UsesFloatingPoint(km, KY))
                && !KindsFloatingPoint.UsesFloatingPoint(km, KR)
                && (op == KindsDimensions.TimesOperation || op == KindsDimensions.DivideOperation))
                demoteResult = true;
        }
        // Work out whether to use integer or real arithmetic, and whether to promote
        if (binary)
        {
            if (KindsFloatingPoint.UsesFloatingPoint(km, KX))
            {
                if (KindsFloatingPoint.UsesFloatingPoint(km, KY))
                {
                    useFp = true; promoteX = false; promoteY = false;
                }
                else
                {
                    useFp = true; promoteX = false; promoteY = true;
                }
            }
            else
            {
                if (KindsFloatingPoint.UsesFloatingPoint(km, KY))
                {
                    useFp = true; promoteX = true; promoteY = false;
                }
                else
                {
                    useFp = false; promoteX = false; promoteY = false;
                }
            }
        }
        else
        {
            if (KindsFloatingPoint.UsesFloatingPoint(km, KX))
            {
                useFp = true; promoteX = false; promoteY = false;
            }
            else
            {
                useFp = false; promoteX = false; promoteY = false;
            }
        }
        // Optimise promotions from number to real number
        if (promoteX && QKinds.Eq(KX, km.KNumber)) { promoteX = false; KX = km.KRealNumber; }
        if (promoteY && QKinds.Eq(KY, km.KNumber)) { promoteY = false; KY = km.KRealNumber; }

        if (demoteResult) KindsArithmeticEmission.BeginDeflotationEmit(cm, KR);
        // Set up the operands
        var oedX = OperandData(cm, X, EX, KX, promoteX ? 1 : 0, eqn)!;
        var oedY = OperandData(cm, Y, EY, KY, promoteY ? 1 : 0, eqn)!;
        if (!useFp)
        {
            switch (op)
            {
                case KindsDimensions.TimesOperation: oedX.RescaleMultiplyK = KY; break;
                case KindsDimensions.DivideOperation: oedX.RescaleDivideK = KY; break;
                case KindsDimensions.RootOperation: oedX.RescaleRoot = 2; break;
                case KindsDimensions.CubeRootOperation: oedX.RescaleRoot = 3; break;
            }
        }
        // Emit the code for the operation
        switch (op)
        {
            case KindsDimensions.EqualsOperation:
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.Reference(cm);
                EmitCode.Down(cm);
                CompileOperand(cm, oedX);
                EmitCode.Up(cm);
                CompileOperand(cm, oedY);
                EmitCode.Up(cm);
                break;
            case KindsDimensions.PowerOperation:
                if (useFp)
                {
                    CompileBySchema(cm, op, oedX, oedY);
                }
                else
                {
                    int p;
                    if (Y is not null) p = Rvalues.ToInt(cm, Y);
                    else p = Rvalues.ToInt(cm, EY!.LeafConstant);
                    if (p <= 0) EquationSolver.IssueProblemOnRoot(cm, eqn, EY);
                    else if (p == 1) CompileOperand(cm, oedX);
                    else
                    {
                        for (var i = 1; i < p; i++)
                        {
                            KindsArithmeticEmission.RescaleMultiplicationEmitOp(cm, KX, KX);
                            EmitCode.Inv(cm, Primitives.TimesBip);
                            EmitCode.Down(cm);
                            CompileOperand(cm, oedX);
                        }
                        CompileOperand(cm, oedX);
                        for (var i = 1; i < p; i++)
                        {
                            EmitCode.Up(cm);
                            KindsArithmeticEmission.RescaleMultiplicationEmitFactor(cm, KX, KX);
                        }
                    }
                }
                break;
            case AssertionsModule.ImplicitApplicationOperation:
                oedX.PromoteMe = 0;
                EmitCode.Inv(cm, Primitives.Indirect1Bip);
                EmitCode.Down(cm);
                CompileOperand(cm, oedX);
                CompileOperand(cm, oedY);
                EmitCode.Up(cm);
                break;
            case KindsDimensions.PlusOperation:
            case KindsDimensions.MinusOperation:
            case KindsDimensions.TimesOperation:
            case KindsDimensions.DivideOperation:
            case KindsDimensions.RemainderOperation:
            case KindsDimensions.ApproximateOperation:
            case KindsDimensions.RootOperation:
            case KindsDimensions.CubeRootOperation:
            case KindsDimensions.NegateOperation:
                CompileBySchema(cm, op, oedX, oedY);
                break;
            case KindsDimensions.RealRootOperation:
                CompileBySchema(cm, KindsDimensions.RootOperation, oedX, oedY);
                break;
            default:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("BelievedImpossible", W, 122),
                    "this doesn't seem to be an arithmetic operation",
                    "suggesting a problem with some inline definition.");
                break;
        }
        if (demoteResult) KindsArithmeticEmission.EndDeflotationEmit(cm, KR);
    }

    public static OperandEmissionData? OperandData(CompilerModule cm, ParseNode? X, EquationNode? EX, Kind? KX,
        int promoteMe, Equation? eqn) => new()
        {
            X = X,
            EX = EX,
            KX = KX,
            PromoteMe = promoteMe,
            Eqn = eqn,
            RescaleDivideK = null,
            RescaleMultiplyK = null,
            RescaleRoot = 0,
        };

    public static void CompileBySchema(CompilerModule cm, int op, OperandEmissionData? oedX, OperandEmissionData? oedY)
    {
        if (oedX!.RescaleMultiplyK is not null)
            KindsArithmeticEmission.RescaleMultiplicationEmitOp(cm, oedX.KX, oedY!.KX);
        var prototype = Str.New();
        Schema(cm, prototype, oedX.KX, oedY!.KX, op, Str.Literal("*1"), Str.Literal("*2"));
        var sch = Quiddity.Calculus.Schemas.New(cm.Calculus, "%S;", prototype);
        CompileSchemas.WithCallbacksInValContext(cm, sch, oedX, oedY, CompileOperand);
        if (oedX.RescaleMultiplyK is not null)
            KindsArithmeticEmission.RescaleMultiplicationEmitFactor(cm, oedX.KX, oedY.KX);
    }

    public static void CompileOperand(CompilerModule cm, object? oedV)
    {
        var oed = (OperandEmissionData)oedV!;
        var km = cm.Kinds;
        if (KindsBehaviour.UsesBlockValues(km, oed.KX))
        {
            EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.CopypvHl));
            EmitCode.Down(cm);
            Frames.EmitNewLocalValue(cm, oed.KX);
        }
        if (oed.PromoteMe != 0) KindsArithmeticEmission.BeginFlotationEmit(cm, oed.KX);
        if (oed.RescaleDivideK is not null) KindsArithmeticEmission.RescaleDivisionEmitOp(cm, oed.KX, oed.RescaleDivideK);
        else if (oed.RescaleRoot != 0) KindsArithmeticEmission.RescaleRootEmitOp(cm, oed.KX, oed.RescaleRoot);
        if (oed.X is not null) CompileValues.ToCodeValOfKind(cm, oed.X, oed.KX);
        else EquationSolver.CompileEnode(cm, oed.Eqn, oed.EX);
        if (oed.RescaleDivideK is not null) KindsArithmeticEmission.RescaleDivisionEmitFactor(cm, oed.KX, oed.RescaleDivideK);
        else if (oed.RescaleRoot != 0) KindsArithmeticEmission.RescaleRootEmitFactor(cm, oed.KX, oed.RescaleRoot);
        if (oed.PromoteMe != 0) KindsArithmeticEmission.EndFlotationEmit(cm, oed.KX);
        if (KindsBehaviour.UsesBlockValues(km, oed.KX))
        {
            EmitCode.Up(cm);
        }
    }

    public static void Schema(CompilerModule cm, TextStream? OUT, Kind? KX, Kind? KY, int operation, TextStream? X,
        TextStream? Y)
    {
        var km = cm.Kinds;
        var f = cm.Foundation;
        // upstream computes whether a time of day is being reduced modulo 1440, but does not use it
        var KT = TimesOfDay.Kind(cm);
        _ = KT is not null && QKinds.Eq(KX, KT);
        var modulus = KindsBehaviour.GetArithmeticModulus(KX);
        if (modulus > 0) f.WriteTo(OUT, "CongruenceClass(");
        var defn = KindsBehaviour.GetArithmeticSchema(km, operation, KX, KY);
        if (Str.Eq(defn, Str.Literal("none")))
        {
            ThrowProblem();
            return;
        }
        if (Str.Len(defn) == 0)
        {
            if (KindsFloatingPoint.UsesFloatingPoint(km, KX))
                defn = KindsBehaviour.GetArithmeticSchema(km, operation, km.KRealNumber, km.KRealNumber);
            else
                defn = KindsBehaviour.GetArithmeticSchema(km, operation, km.KNumber, km.KNumber);
        }
        if (Str.Len(defn) == 0 || Str.Eq(defn, Str.Literal("none")))
        {
            ThrowProblem();
            return;
        }
        f.WriteTo(OUT, "%S", defn);
        if (modulus > 0) f.WriteTo(OUT, ", %d)", modulus);
        return;

        // Throw problem message and return
        void ThrowProblem()
        {
            var pm = cm.Problems;
            f.WriteTo(OUT, "0");
            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            CoreProblems.QuoteKind(cm, 2, KX);
            CoreProblems.QuoteKind(cm, 3, KY);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                new Sigil("PM_ArithmeticImpossible", W, 271));
            switch (operation)
            {
                case KindsDimensions.PlusOperation:
                    PM.IssueProblemSegment(pm, "In '%1', I can't add %2 and %3.");
                    break;
                case KindsDimensions.MinusOperation:
                    PM.IssueProblemSegment(pm, "In '%1', I can't subtract %2 from %3.");
                    break;
                case KindsDimensions.TimesOperation:
                    PM.IssueProblemSegment(pm, "In '%1', I can't multiply %2 and %3.");
                    break;
                case KindsDimensions.DivideOperation:
                case KindsDimensions.RemainderOperation:
                    PM.IssueProblemSegment(pm, "In '%1', I can't divide %2 by %3.");
                    break;
                case KindsDimensions.ApproximateOperation:
                    PM.IssueProblemSegment(pm, "In '%1', I can't approximate %2 to %3.");
                    break;
                case KindsDimensions.RootOperation:
                    PM.IssueProblemSegment(pm, "In '%1', I can't take a square root of %2.");
                    break;
                case KindsDimensions.CubeRootOperation:
                    PM.IssueProblemSegment(pm, "In '%1', I can't take a cube root of %2.");
                    break;
                case KindsDimensions.NegateOperation:
                    PM.IssueProblemSegment(pm, "In '%1', I can't negate %2.");
                    break;
                default:
                    PM.IssueProblemSegment(pm, "In '%1', I can't perform this arithmetic operation on %2 and %3.");
                    break;
            }
            PM.IssueProblemEnd(pm);
        }
    }
}
