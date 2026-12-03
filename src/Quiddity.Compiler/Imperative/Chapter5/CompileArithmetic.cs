// Ported from Inform 7, imperative module: Chapter 5/Compile Arithmetic.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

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
    public static void PerformArithmeticEmit(CompilerModule cm, int op, Equation? eqn, ParseNode? X, EquationNode? EX, Kind? KX, ParseNode? Y, EquationNode? EY, Kind? KY) =>
        throw Seam.NotPorted("CompileArithmetic__perform_arithmetic_emit");

    public static OperandEmissionData? OperandData(CompilerModule cm, ParseNode? X, EquationNode? EX, Kind? KX, int promoteMe, Equation? eqn) =>
        throw Seam.NotPorted("CompileArithmetic__operand_data");

    public static void CompileBySchema(CompilerModule cm, int op, OperandEmissionData? oedX, OperandEmissionData? oedY) =>
        throw Seam.NotPorted("CompileArithmetic__compile_by_schema");

    public static void CompileOperand(CompilerModule cm, object? oedV) =>
        throw Seam.NotPorted("CompileArithmetic__compile_operand");

    public static void Schema(CompilerModule cm, TextStream? OUT, Kind? KX, Kind? KY, int operation, TextStream? X, TextStream? Y) =>
        throw Seam.NotPorted("CompileArithmetic__schema");
}
